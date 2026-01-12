@echo off
dotnet publish -r win-x64 -c Release --no-self-contained /p:IncludeNativeLibrariesForSelfExtract=true /p:DebugSymbols=false /p:DebugType=none /p:PublishSingleFile=true
pause
exit