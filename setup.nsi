Unicode true
!include "MUI2.nsh"
!define MUI_ICON "logo.ico"
!define MUI_UNICON "logo.ico"
Name "HumanType"
OutFile "HumanType-Setup.exe"
RequestExecutionLevel user
InstallDir "$LOCALAPPDATA\HumanType"
BrandingText "Kalradia Team - berk0-07"
!define UNKEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\HumanType"
!define MUI_FINISHPAGE_RUN "$INSTDIR\HumanType.exe"
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"
Section
  SetOutPath "$INSTDIR"
  File "HumanType.exe"
  File "LICENSE.txt"
  WriteUninstaller "$INSTDIR\Kaldir.exe"
  CreateShortcut "$DESKTOP\HumanType.lnk" "$INSTDIR\HumanType.exe"
  CreateShortcut "$SMPROGRAMS\HumanType.lnk" "$INSTDIR\HumanType.exe"
  WriteRegStr HKCU "${UNKEY}" "DisplayName" "HumanType"
  WriteRegStr HKCU "${UNKEY}" "Publisher" "Kalradia Team - berk0-07"
  WriteRegStr HKCU "${UNKEY}" "UninstallString" '"$INSTDIR\Kaldir.exe"'
SectionEnd
Section "Uninstall"
  Delete "$INSTDIR\HumanType.exe"
  Delete "$INSTDIR\LICENSE.txt"
  Delete "$INSTDIR\Kaldir.exe"
  RMDir "$INSTDIR"
  Delete "$DESKTOP\HumanType.lnk"
  Delete "$SMPROGRAMS\HumanType.lnk"
  Delete "$APPDATA\HumanType.cfg"
  DeleteRegKey HKCU "${UNKEY}"
SectionEnd
