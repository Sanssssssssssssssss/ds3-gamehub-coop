#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <cwchar>
#include <cstdio>

// A dry run must never start the game or load code from a supplied kit.
static int CheckFiles() {
    const wchar_t* files[] = {
        L"DarkSoulsIII.exe", L"dinput8.dll", L"SeamlessInit.asi",
        L"SeamlessCoop\\ds3sc.dll", L"SeamlessCoop\\ds3sc_settings.ini",
        L"SeamlessCoop\\locale\\english.json", L"steam_api64.dll",
        L"steamclient64.dll", L"gbe_steam_api64.dll",
        L"steam_settings\\custom_broadcasts.txt", L"LANProfile\\settings\\listen_port.txt"
    };
    FILE* report = nullptr;
    if (_wfopen_s(&report, L"GameHub-check.txt", L"w")) return 21;
    int missing = 0;
    for (auto path : files) {
        const auto attributes = GetFileAttributesW(path);
        if (attributes == INVALID_FILE_ATTRIBUTES || (attributes & FILE_ATTRIBUTE_DIRECTORY)) {
            fwprintf(report, L"Missing: %ls\n", path);
            ++missing;
        }
    }
    fwprintf(report, L"Missing files: %d\n", missing);
    fclose(report);
    return missing ? 20 : 0;
}

// Keep the existing GameHub entry and its container. Start the original EXE once.
int WINAPI wWinMain(HINSTANCE, HINSTANCE, PWSTR args, int) {
    wchar_t path[MAX_PATH];
    auto size = GetModuleFileNameW(nullptr, path, MAX_PATH);
    if (!size || size >= MAX_PATH - 20) return 1;
    auto leaf = wcsrchr(path, L'\\');
    if (!leaf) return 2;
    *leaf = 0;
    if (!SetCurrentDirectoryW(path)) return 3;
    if (args && *args) {
        // Windows PowerShell 5.1 may append whitespace after the final argument.
        args += wcsspn(args, L" \t");
        size_t end = wcslen(args);
        while (end && (args[end-1] == L' ' || args[end-1] == L'\t')) --end;
        if ((end == 7 && !_wcsnicmp(args, L"--check", 7)) ||
            (end == 9 && !_wcsnicmp(args, L"\"--check\"", 9))) return CheckFiles();
        if (!_wcsnicmp(args, L"--check", 7) || !_wcsnicmp(args, L"\"--check", 8)) return 22;
    }
#if defined(TEST_DXVK_LOG)
    wchar_t dxlog[MAX_PATH];
    swprintf_s(dxlog, L"%ls\\DS3Diag", path);
    if (!CreateDirectoryW(dxlog, nullptr) && GetLastError() != ERROR_ALREADY_EXISTS) return 8;
    SetEnvironmentVariableW(L"DXVK_LOG_PATH", dxlog);
    SetEnvironmentVariableW(L"DXVK_LOG_LEVEL", L"info");
#endif
    wcscat_s(path, L"\\DarkSoulsIII.exe");
    STARTUPINFOW si{};
    si.cb = sizeof(si);
    PROCESS_INFORMATION pi{};
    if (!CreateProcessW(path, nullptr, nullptr, nullptr, FALSE, 0,
                        nullptr, nullptr, &si, &pi)) return static_cast<int>(GetLastError());
    CloseHandle(pi.hThread);
    const auto wait = WaitForSingleObject(pi.hProcess, INFINITE);
    DWORD status = 0;
    if (wait == WAIT_FAILED || !GetExitCodeProcess(pi.hProcess, &status)) status = GetLastError();
    CloseHandle(pi.hProcess);
    return static_cast<int>(status);
}
