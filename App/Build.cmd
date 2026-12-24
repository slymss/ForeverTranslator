@echo off
setlocal
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe /win32icon:"%~dp0ForeverTranslator.ico" /out:"%~dp0ForeverTranslator.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll /reference:System.Security.dll "%~dp0Program.cs" "%~dp0Bridge.cs" "%~dp0Ocr.cs" "%~dp0Matrix.cs" "%~dp0MatrixDecoder.cs" "%~dp0Toasts.cs" "%~dp0OutgoingBridge.cs" "%~dp0History.cs" "%~dp0Preferences.cs" "%~dp0Glossary.cs" "%~dp0WorldVocabulary.cs" "%~dp0Phrasebook.cs" "%~dp0ActionLanguage.cs" "%~dp0ClassTargets.cs" "%~dp0SlangActions.cs" "%~dp0SlangNouns.cs" "%~dp0ClassColors.cs"
pause
