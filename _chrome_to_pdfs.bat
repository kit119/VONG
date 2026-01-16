@echo off
dir /b deva\*.xml | rush -j 1 _chrome_print {} %1