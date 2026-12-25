#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <cwchar>
// Keep the existing GameHub entry and its container. Start the original EXE once.
int WINAPI wWinMain(HINSTANCE, HINSTANCE, PWSTR, int) {
    wchar_t path[MAX_PATH];
    auto size = GetModuleFileNameW(nullptr, path, MAX_PATH);
    if (!size || size >= MAX_PATH - 20) return 1;
    auto leaf = wcsrchr(path, L'\\');
    if (!leaf) return 2;
    *leaf = 0;
    if (!SetCurrentDirectoryW(path)) return 3;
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
    WaitForSingleObject(pi.hProcess, INFINITE);
    DWORD status = 0;
    GetExitCodeProcess(pi.hProcess, &status);
    CloseHandle(pi.hProcess);
    return static_cast<int>(status);
}