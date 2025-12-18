@echo off
setlocal

:: 自动获取当前父文件夹名字
for %%I in (.) do set "ZIP_NAME=%%~nxI"

echo Removing %ZIP_NAME%.zip...
if exist "%ZIP_NAME%.zip" (
    del "%ZIP_NAME%.zip"
    echo %ZIP_NAME%.zip removed.
) else (
    echo %ZIP_NAME%.zip does not exist.
)

echo.
echo Removing Release folder...
if exist "Release" (
    rmdir /s /q "Release"
    echo Release folder removed.
) else (
    echo Release folder does not exist.
)

echo.
echo Publishing project...
dotnet publish -c Release /p:PublishProfile=FolderProfile

echo.
echo Creating %ZIP_NAME%.zip...
7z a "%ZIP_NAME%.zip" ./Release/*

echo READY
copy /Y "%ZIP_NAME%.zip" "D:\Workspace\GitHub\Shelterguide\Software\%ZIP_NAME%_App\%ZIP_NAME%.zip"

endlocal
pause