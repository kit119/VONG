@echo off
rem beng brle cyrl deva gujr guru han ipa khmr knda lann laos mlym mon mymr romn sidh sinh taml telu thai tibt viet
dotnet new console -n %~n1
copy %1 %~n1\Program.cs /y
cd %~n1
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:PublishReadyToRun=false -p:IncludeNativeLibrariesForSelfExtract=true -o ../static
cd ..
move static\%~n1.exe
for %%V IN (deva\*.xml) DO %~n1.exe "%%V" %~n1