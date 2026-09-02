@echo off
title CurexMind Showcase - AI Voiceover Generator
cd /d "%~dp0"
echo ===================================================
echo ??? Generating AI Neural Arabic Voiceovers...
echo ===================================================
py scripts/generate-voiceover.py
pause
