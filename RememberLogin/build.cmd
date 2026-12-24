@echo off
rem Builds Remember Login.exe and TechToolUser.Login.dll with the compiler included in Windows (.NET Framework 4).
rem Both files must be kept together: the program copies the DLL to the Tech Tool folder.
rem
rem Usage: build.cmd ["Tech Tool folder"]
rem Tech Tool must be installed, because one of its files is used as a reference. It is only read, never copied.
setlocal
set "REFERENCE=SharedDlls\VolvoIt.Baf.Utility.dll"
set "TECHTOOL="
if not "%~1"=="" set "TECHTOOL=%~f1"
cd /d "%~dp0"
if not defined TECHTOOL if exist "..\%REFERENCE%" set "TECHTOOL=.."
if not defined TECHTOOL set "TECHTOOL=%ProgramFiles(x86)%\Tech Tool\Tech Tool"
if not exist "%TECHTOOL%\%REFERENCE%" goto missing

set "FW=%WINDIR%\Microsoft.NET\Framework\v4.0.30319"
"%FW%\csc.exe" /nologo /target:library /out:TechToolUser.Login.dll "/lib:%FW%\WPF" /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll "/r:%FW%\System.Xaml.dll" /r:System.Security.dll "/r:%TECHTOOL%\%REFERENCE%" src\LoginDll\*.cs src\Shared\*.cs || exit /b 1
"%FW%\csc.exe" /nologo /target:winexe "/out:Remember Login.exe" /win32manifest:src\App\app.manifest /win32icon:src\App\RememberLogin.ico @src\App\resources.rsp /r:System.Security.dll src\App\*.cs src\Shared\*.cs || exit /b 1
echo Build succeeded.
exit /b 0

:missing
echo File not found: "%TECHTOOL%\%REFERENCE%"
echo Install Tech Tool, or give its folder: build.cmd "D:\Path\To\Tech Tool"
exit /b 1
