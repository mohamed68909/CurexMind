@echo off
title CurexMind Showcase - Desktop Recording (LinkedIn / Facebook)
cd /d "%~dp0"
echo ===================================================
echo ?? Starting Automated Desktop Recording (16:9 HD)...
echo Make sure CurexMind.Web is running on http://localhost:3000
echo ===================================================
node scripts/record-standalone.mjs desktop
pause
