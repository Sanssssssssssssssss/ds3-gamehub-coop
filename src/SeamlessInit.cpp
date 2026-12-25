#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <cwchar>
#include <cstdio>

// Standalone ASI adapter for the public Seamless Co-op ME2 entry point.
// Modelled on the call convention in me3's host.rs and native.rs.
namespace {
struct Connector {};
struct Extension;
static Connector connector;
static Extension* extension;
using Initialize = bool (__cdecl*)(const Connector*, Extension**);
static wchar_t directory[MAX_PATH];
static ULONGLONG start;

void Record(const char* stage, DWORD value = 0) {
    wchar_t file[MAX_PATH];
    if (swprintf_s(file, L"%lsSeamlessInit.log", directory) < 0) return;
    HANDLE log = CreateFileW(file, FILE_APPEND_DATA, FILE_SHARE_READ | FILE_SHARE_WRITE,
                             nullptr, OPEN_ALWAYS, FILE_ATTRIBUTE_NORMAL, nullptr);
    if (log == INVALID_HANDLE_VALUE) return;
    char message[180];
    int len = sprintf_s(message, "%lu +%llu ms  %s %lu\r\n", GetCurrentProcessId(),
                        GetTickCount64() - start, stage, value);
    DWORD written;
    if (len > 0) WriteFile(log, message, static_cast<DWORD>(len), &written, nullptr);
    CloseHandle(log);
}

DWORD WINAPI Start(void* module) {
    start = GetTickCount64();
    wchar_t exe[MAX_PATH];
    const DWORD size = GetModuleFileNameW(nullptr, exe, MAX_PATH);
    if (size == 0 || size >= MAX_PATH) return 1;
    const auto leaf = wcsrchr(exe, L'\\');
    if (!leaf || _wcsicmp(leaf + 1, L"DarkSoulsIII.exe")) return 0;
    const DWORD n = GetModuleFileNameW(static_cast<HMODULE>(module), directory, MAX_PATH);
    if (!n || n >= MAX_PATH - 40) return 2;
    auto slash = wcsrchr(directory, L'\\');
    if (!slash) return 3;
    slash[1] = 0;
    Record("ASI ready");
    wchar_t delayFile[MAX_PATH];
    swprintf_s(delayFile, L"%lsSeamlessInit.delay", directory);
    DWORD delay = 250;
    FILE* settings = nullptr;
    if (!_wfopen_s(&settings, delayFile, L"r") && settings) {
        unsigned long ms;
        if (fscanf_s(settings, "%lu", &ms) == 1 && ms <= 60000) delay = ms;
        fclose(settings);
    }
    Record("delay_ms", delay);
    Sleep(delay);
    if (GetModuleHandleW(L"ds3sc.dll")) {
        Record("another loader already active, skipping");
        return 4;
    }
    Record("steam_api64 loaded", GetModuleHandleW(L"steam_api64.dll") != nullptr);
    Record("steamclient64 loaded", GetModuleHandleW(L"steamclient64.dll") != nullptr);
    Record("d3d11 loaded", GetModuleHandleW(L"d3d11.dll") != nullptr);
    wchar_t plugin[MAX_PATH];
    swprintf_s(plugin, L"%lsSeamlessCoop\\ds3sc.dll", directory);
    if (GetFileAttributesW(plugin) == INVALID_FILE_ATTRIBUTES) {
        Record("ds3sc.dll unavailable", GetLastError());
        return 5;
    }
    auto lib = LoadLibraryW(plugin);
    if (!lib) {
        Record("LoadLibrary failed", GetLastError());
        return 5;
    }
    Record("DLL loaded");
    auto sym = GetProcAddress(lib, "modengine_ext_init");
    if (!sym) {
        Record("entry point missing", GetLastError());
        return 6;
    }
    Initialize init;
    static_assert(sizeof(init) == sizeof(sym));
    memcpy(&init, &sym, sizeof(init));
    Record("calling modengine_ext_init");
    const bool ok = init(&connector, &extension);
    Record("modengine_ext_init returned", ok);
    Record("extension present", extension != nullptr);
    if (!ok || !extension) {
        Record("initialization incomplete");
        return 7;
    }
    Sleep(8000);
    Record("process alive after init");
    return 0;
}
}

BOOL WINAPI DllMain(HMODULE self, DWORD why, LPVOID) {
    if (why == DLL_PROCESS_ATTACH) {
        DisableThreadLibraryCalls(self);
        HANDLE worker = CreateThread(nullptr, 0, Start, self, 0, nullptr);
        if (worker) CloseHandle(worker);
    }
    return TRUE;
}
