@echo off
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /codepage:65001 /target:winexe /win32icon:logo.ico /out:HumanType.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll HumanType.cs
pause
