@echo off
rem Builds SpaceNet_Interface.dll (C#), the same one for all games. The .NET 4.0 targeting
rem pack is not required: reference assemblies are taken from the installed framework.
rem ildasm/ilasm come from the DllExport package (DllExportOurILAsm).
setlocal
call "%~dp0build_env.cmd" || exit /b 1
cd /d "%~dp0"
msbuild SpaceNet_Interface.sln /nologo /v:m /t:Rebuild /p:Configuration=Release /p:Platform=x86 /p:DllExportOurILAsm=true /p:FrameworkPathOverride="%SystemRoot%\Microsoft.NET\Framework\v4.0.30319" || exit /b 1
echo OK: %~dp0SpaceNet_Interface\bin\x86\Release\SpaceNet_Interface.dll
