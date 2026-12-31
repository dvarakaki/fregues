; Instalador do Freguês, feito com o Inno Setup 6 (https://jrsoftware.org/isinfo.php).
; Instala só para o usuário atual, então não pede senha de administrador.
; Os dados da loja ficam em outra pasta (%LOCALAPPDATA%\Fregues) e nunca são tocados daqui.

#define Programa "..\dist\Fregues.exe"
#define Versao GetFileProductVersion(Programa)
#define Site "https://github.com/dvarakaki/fregues"

[Setup]
; não mude: é por este código que uma versão nova encontra a que já está instalada
AppId={{36999A67-4A7D-48A8-821C-6F11DCEFCD4A}
AppName=Freguês
AppVersion={#Versao}
AppPublisher=Freguês
AppPublisherURL={#Site}
AppSupportURL={#Site}/issues
AppUpdatesURL={#Site}/releases/latest
VersionInfoVersion={#Versao}
VersionInfoDescription=Instalador do Freguês
PrivilegesRequired=lowest
MinVersion=10.0
DefaultDirName={autopf}\Fregues
DisableWelcomePage=no
DisableDirPage=yes
DisableProgramGroupPage=yes
DisableReadyPage=yes
ShowLanguageDialog=no
; a marca fica no fundo, à esquerda; as imagens saem de scripts/installer-images.mjs
WizardStyle=modern dynamic windows11 hidebevels
WizardBackColor=#ffffff
WizardBackColorDynamicDark=#15181e
WizardBackImageFile=instalador\fundo-claro-*.png
WizardBackImageFileDynamicDark=instalador\fundo-escuro-*.png
WizardImageFile=
WizardImageFileDynamicDark=
WizardSmallImageFile=
WizardSmallImageFileDynamicDark=
SetupIconFile=fregues.ico
UninstallDisplayIcon={app}\Fregues.exe
UninstallDisplayName=Freguês
OutputDir=..\dist
OutputBaseFilename=Fregues-Instalador
; com o programa aberto, pede para fechar em vez de fechar sozinho no meio de um pedido
AppMutex={code:Aberto}
CloseApplications=no

[Languages]
Name: "ptbr"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Messages]
ptbr.SetupWindowTitle=Instalador do Freguês
ptbr.WelcomeLabel1=Instalar o Freguês
ptbr.WelcomeLabel2=Pedidos, caixa, cardápio e estoque em um lugar só.%n%nÉ rápido e não pede senha de administrador.
ptbr.ClickNext=
ptbr.WizardInstalling=Instalando
ptbr.InstallingLabel=Só um instante.
ptbr.FinishedHeadingLabel=Tudo pronto
ptbr.ConfirmUninstall=Remover o Freguês deste computador?%n%nOs dados da loja continuam guardados, para o caso de instalar de novo.

[CustomMessages]
ptbr.Abrir=Abrir o Freguês agora

[Tasks]
Name: "desktop"; Description: "{cm:CreateDesktopIcon}"

[Files]
Source: "{#Programa}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Freguês"; Filename: "{app}\Fregues.exe"
Name: "{autodesktop}\Freguês"; Filename: "{app}\Fregues.exe"; Tasks: desktop

[Run]
Filename: "{app}\Fregues.exe"; Description: "{cm:Abrir}"; Flags: nowait postinstall skipifsilent

[Code]
function Pasta: String;
begin
  Result := GetEnv('FREGUES_PASTA');
  if Result = '' then Result := ExpandConstant('{localappdata}\Fregues');
end;

{ o mesmo nome que o Programa.cs cria enquanto o Freguês está aberto }
function Aberto(Param: String): String;
begin
  Result := AnsiLowercase(Pasta);
  StringChangeEx(Result, '\', '/', True);
  Result := 'Local\Fregues.' + Result + '.Aberto';
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if (CurUninstallStep = usPostUninstall) and DirExists(Pasta) then
    SuppressibleMsgBox('O Freguês foi removido, mas os dados da loja continuam guardados neste computador:' + #13#10#13#10 + Pasta + #13#10#13#10 +
      'Se instalar de novo, tudo volta como estava. Para apagar os dados também, apague essa pasta.', mbInformation, MB_OK, IDOK);
end;
