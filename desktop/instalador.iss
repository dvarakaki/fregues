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
ptbr.Atualizar=Atualizar o Freguês
ptbr.Atualiza=A versão {#Versao} vai entrar no lugar da que está instalada.%n%nSeus produtos, vendas e ajustes continuam como estão.
ptbr.BotaoAtualizar=&Atualizar
ptbr.NaMesa=O Freguês está na área de trabalho e no Menu Iniciar.
ptbr.NoMenu=O Freguês está no Menu Iniciar.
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
var
  Atalho: TNewCheckBox;

function JaInstalado: Boolean;
begin
  Result := RegKeyExists(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{#StringChange(SetupSetting("AppId"), "{{", "{")}_is1');
end;

procedure Titulo(L: TNewStaticText);
begin
  L.Font.Name := 'Segoe UI Semibold';
  L.Font.Style := [];
  L.Font.Size := 18;
end;

{ tudo fica à direita da faixa azul, que ocupa 226 de 596 do fundo }
procedure InitializeWizard;
var
  Esquerda, Largura, Alto: Integer;
begin
  Esquerda := MulDiv(WizardForm.ClientWidth, 226, 596) + ScaleX(32);
  Largura := WizardForm.ClientWidth - Esquerda - ScaleX(28);
  Alto := ScaleY(92);

  Titulo(WizardForm.WelcomeLabel1);
  WizardForm.WelcomeLabel1.SetBounds(Esquerda, Alto, Largura, ScaleY(40));
  WizardForm.WelcomeLabel2.SetBounds(Esquerda, Alto + ScaleY(48), Largura, ScaleY(110));
  if JaInstalado then begin
    WizardForm.WelcomeLabel1.Caption := CustomMessage('Atualizar');
    WizardForm.WelcomeLabel2.Caption := CustomMessage('Atualiza');
  end;

  { a escolha do atalho fica na primeira tela, em vez de ter uma tela só para ela }
  Atalho := TNewCheckBox.Create(WizardForm);
  Atalho.Parent := WizardForm.WelcomePage;
  Atalho.SetBounds(Esquerda, Alto + ScaleY(168), Largura, ScaleY(22));
  Atalho.Caption := CustomMessage('CreateDesktopIcon');
  Atalho.Checked := not JaInstalado or FileExists(ExpandConstant('{autodesktop}\Freguês.lnk'));
  Atalho.Visible := not (JaInstalado and Atalho.Checked);

  WizardForm.MainPanel.SetBounds(Esquerda, Alto - ScaleY(8), Largura, ScaleY(84));
  Titulo(WizardForm.PageNameLabel);
  WizardForm.PageNameLabel.SetBounds(0, ScaleY(8), Largura, ScaleY(40));
  WizardForm.PageDescriptionLabel.SetBounds(0, ScaleY(56), Largura, ScaleY(24));
  WizardForm.InnerNotebook.SetBounds(Esquerda, Alto + ScaleY(84), Largura, WizardForm.InnerPage.ClientHeight - Alto - ScaleY(92));
  WizardForm.StatusLabel.Visible := False;
  WizardForm.FilenameLabel.Visible := False;
  WizardForm.ProgressGauge.SetBounds(0, ScaleY(8), Largura, ScaleY(8));

  Titulo(WizardForm.FinishedHeadingLabel);
  WizardForm.FinishedHeadingLabel.SetBounds(Esquerda, Alto, Largura, ScaleY(40));
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := PageID = wpSelectTasks;
end;

{ a lista de tarefas só é montada depois da primeira tela, então a escolha é aplicada aqui }
function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if WizardSilent then Exit;
  if Atalho.Checked then WizardSelectTasks('desktop') else WizardSelectTasks('!desktop');
end;

procedure CurPageChanged(CurPageID: Integer);
var
  Esquerda, Largura: Integer;
begin
  if CurPageID = wpWelcome then begin
    WizardForm.NextButton.Caption := SetupMessage(msgButtonInstall);
    if JaInstalado then WizardForm.NextButton.Caption := CustomMessage('BotaoAtualizar');
    WizardForm.ActiveControl := WizardForm.NextButton;
  end;
  { o Inno arruma esta tela sozinho ao abrir, então ela só pode ser ajustada agora }
  if CurPageID = wpFinished then begin
    Esquerda := WizardForm.WelcomeLabel1.Left;
    Largura := WizardForm.WelcomeLabel1.Width;
    if WizardIsTaskSelected('desktop') then WizardForm.FinishedLabel.Caption := CustomMessage('NaMesa')
    else WizardForm.FinishedLabel.Caption := CustomMessage('NoMenu');
    WizardForm.FinishedLabel.SetBounds(Esquerda, WizardForm.WelcomeLabel2.Top, Largura, ScaleY(80));
    WizardForm.RunList.SetBounds(Esquerda, Atalho.Top, Largura, ScaleY(40));
    WizardForm.NextButton.Left := WizardForm.CancelButton.Left;
    WizardForm.ActiveControl := WizardForm.NextButton;
  end;
end;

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
