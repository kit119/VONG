@echo off
set lang=%2
set path=%path%;c:\Program Files\Google\Chrome\Application\
set dir=d:\Chatchawan\VONG\%lang%
set web=http://localhost:8000/%lang%
rem set opt=--headless --disable-gpu --print-to-pdf-no-header
set opt=--headless --disable-gpu --no-pdf-header-footer --virtual-time-budget=1000 --run-all-compositor-stages-before-draw 
set inp=%1
set pdf=%~n1.pdf
set htm=%~n1.htm
set txt=%~n1.txt

echo %inp% ... %out%
chrome %opt% --print-to-pdf="%dir%\%pdf%" "%web%/%inp%"
cpdfsqueeze "%dir%\%pdf%" "%dir%\%pdf%" | grep Final
chrome %opt% --dump-dom "%web%/%inp%" > "%dir%\%htm%"
pandoc -s "%dir%\%htm%" -t plain  -o ""%dir%\%txt%"