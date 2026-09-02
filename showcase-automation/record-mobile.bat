@echo off
title CurexMind Showcase - Mobile Recording (TikTok / Reels)
cd /d "%~dp0"
echo ===================================================
echo ?? Starting Automated Mobile Recording (9:16)...
echo Make sure CurexMind.Web is running on http://localhost:3000
echo ===================================================
node scripts/record-standalone.mjs mobile
pause
