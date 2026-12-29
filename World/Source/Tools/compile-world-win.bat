@echo off
cd /d "%~dp0"
set "targetfile=..\..\World.exe"

if exist "%targetfile%" (
	echo Deleting binary...
	del "%targetfile%" 1>NUL 2>NUL
	
	if exist "%targetfile%" (
		echo Failed!
		echo.
		echo Is "%targetfile%" in use?
		echo.
		goto end
	) else (
		echo Success.
		echo.
	)
)

set "ROSLYN_DIR=C:\Program Files (x86)\Microsoft Visual Studio\18\BuildTools\MSBuild\Current\Bin\Roslyn"
set "ROSLYN_CSC=%ROSLYN_DIR%\csc.exe"
set "FW_DIR=C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
set "CLIENT_DATA_DIR=D:\games\Ultima Memento Client\Data Files"

if not exist "..\..\Data\Files" (
	mklink /J "..\..\Data\Files" "%CLIENT_DATA_DIR%"
)

if not exist "..\..\Roslyn" (
	mklink /J "..\..\Roslyn" "%ROSLYN_DIR%"
)

echo Compiling...
"%ROSLYN_CSC%" /nologo /optimize /unsafe /t:exe /out:"%targetfile%" /win32icon:..\System\icon.ico /d:NEWTIMERS /d:NEWPARENT /langversion:latest /r:"%FW_DIR%\System.dll" /r:"%FW_DIR%\System.Core.dll" /r:"%FW_DIR%\System.Drawing.dll" /r:"%FW_DIR%\System.Windows.Forms.dll" /r:"%FW_DIR%\System.Xml.dll" /r:"%FW_DIR%\Microsoft.CSharp.dll" /r:"..\..\Microsoft.CodeDom.Providers.DotNetCompilerPlatform.dll" /recurse:..\System\*.cs /main:Server.Core

if errorlevel 1 (
	echo.
	echo Compilation failed! Skipping World.exe.
	goto end
)

if not exist "%targetfile%" (
	echo.
	echo "%targetfile%" not found! Skipping World.exe.
	goto end
)

echo.
echo Starting World.exe...
pushd "..\.."
start "" "World.exe"
popd

:end
@REM pause