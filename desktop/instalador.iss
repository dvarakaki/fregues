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
ptbr.WelcomeLabel2=Pedidos, caixa, cardápio e estoque em um lugar só.%n%nSão três passos rápidos, sem senha de administrador.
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
ptbr.Depois=%n%nAo abrir, ele ajuda a montar a sua loja: nome, cor, formas de pagamento e os primeiros produtos.
ptbr.Passo=Passo %1 de 3
ptbr.Avancar=&Avançar
ptbr.AtalhosTitulo=Como você quer abrir?
ptbr.AtalhosDiz=Dá para mudar depois.
ptbr.NaMesaOpcao=Ícone na área de trabalho
ptbr.NaMesaDiz=Para abrir com dois cliques.
ptbr.JuntoOpcao=Abrir junto com o Windows
ptbr.JuntoDiz=Bom para o computador que fica só na loja.
ptbr.LigarTitulo=O que dá para ligar
ptbr.LigarDiz=Nada disso é obrigatório para começar.
ptbr.Cabo=Impressora com cabo USB
ptbr.CaboDiz=Bematech MP-4200 TH: ligue o cabo e pronto.
ptbr.Sem=Impressora sem fio
ptbr.SemDiz=Bisofice MPT-II: pareie no Bluetooth do Windows.
ptbr.SemAbre=Abrir o Bluetooth do Windows
ptbr.TV=TV para chamar as senhas
ptbr.TVDiz=Ligue como segunda tela, pelo cabo HDMI.
ptbr.Abrir=Abrir o Freguês agora

[Tasks]
Name: "desktop"; Description: "{cm:CreateDesktopIcon}"
Name: "junto"; Description: "{cm:JuntoOpcao}"; Flags: unchecked

[Files]
Source: "{#Programa}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Freguês"; Filename: "{app}\Fregues.exe"
Name: "{autodesktop}\Freguês"; Filename: "{app}\Fregues.exe"; Tasks: desktop
Name: "{userstartup}\Freguês"; Filename: "{app}\Fregues.exe"; Tasks: junto

[Run]
Filename: "{app}\Fregues.exe"; Description: "{cm:Abrir}"; Flags: nowait postinstall skipifsilent

[Code]
var
  Atalho, Junto: TNewCheckBox;
  Passo: TNewStaticText;
  Atalhos, Ligar: TWizardPage;

function JaInstalado: Boolean;
begin
  Result := RegKeyExists(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{#StringChange(SetupSetting("AppId"), "{{", "{")}_is1');
end;

function Pasta: String;
begin
  Result := GetEnv('FREGUES_PASTA');
  if Result = '' then Result := ExpandConstant('{localappdata}\Fregues');
end;

{ quem removeu e instala de novo ainda tem os dados, e o Freguês não pergunta nada ao abrir }
function Nova: Boolean;
begin
  Result := not FileExists(Pasta + '\loja.json.gz');
end;

procedure Titulo(L: TNewStaticText);
begin
  L.Font.Name := 'Segoe UI Semibold';
  L.Font.Style := [];
  L.Font.Size := 18;
end;

function Texto(Pagina: TWizardPage; Frase: String; X, Y, Largura, Alto: Integer; Forte: Boolean): TNewStaticText;
begin
  Result := TNewStaticText.Create(Pagina);
  Result.Parent := Pagina.Surface;
  Result.AutoSize := False;
  Result.WordWrap := True;
  Result.SetBounds(X, Y, Largura, Alto);
  Result.Caption := Frase;
  if Forte then Result.Font.Name := 'Segoe UI Semibold';
end;

function Opcao(Frase, Diz: String; Y, Largura: Integer; Marcada: Boolean): TNewCheckBox;
begin
  Result := TNewCheckBox.Create(Atalhos);
  Result.Parent := Atalhos.Surface;
  Result.SetBounds(0, Y, Largura, ScaleY(22));
  Result.Caption := Frase;
  Result.Checked := Marcada;
  Texto(Atalhos, Diz, ScaleX(20), Y + ScaleY(23), Largura - ScaleX(20), ScaleY(20), False);
end;

procedure AbreBluetooth(Sender: TObject);
var
  Erro: Integer;
begin
  ShellExec('open', 'ms-settings:bluetooth', '', '', SW_SHOWNORMAL, ewNoWait, Erro);
end;

{ quem está atualizando já escolheu tudo isto: vai direto }
procedure CriaPassos(Largura: Integer);
var
  Elo: TNewStaticText;
begin
  Atalhos := CreateCustomPage(wpWelcome, CustomMessage('AtalhosTitulo'), CustomMessage('AtalhosDiz'));
  Atalho := Opcao(CustomMessage('NaMesaOpcao'), CustomMessage('NaMesaDiz'), ScaleY(4), Largura, not JaInstalado or FileExists(ExpandConstant('{autodesktop}\Freguês.lnk')));
  Junto := Opcao(CustomMessage('JuntoOpcao'), CustomMessage('JuntoDiz'), ScaleY(60), Largura, FileExists(ExpandConstant('{userstartup}\Freguês.lnk')));

  Ligar := CreateCustomPage(Atalhos.ID, CustomMessage('LigarTitulo'), CustomMessage('LigarDiz'));
  Texto(Ligar, CustomMessage('Cabo'), 0, 0, Largura, ScaleY(20), True);
  Texto(Ligar, CustomMessage('CaboDiz'), 0, ScaleY(19), Largura, ScaleY(20), False);
  Texto(Ligar, CustomMessage('Sem'), 0, ScaleY(50), Largura, ScaleY(20), True);
  Texto(Ligar, CustomMessage('SemDiz'), 0, ScaleY(69), Largura, ScaleY(20), False);
  Elo := Texto(Ligar, CustomMessage('SemAbre'), 0, ScaleY(88), Largura, ScaleY(20), False);
  Elo.Font.Style := [fsUnderline];
  Elo.Cursor := crHand;
  Elo.OnClick := @AbreBluetooth;
  Texto(Ligar, CustomMessage('TV'), 0, ScaleY(120), Largura, ScaleY(20), True);
  Texto(Ligar, CustomMessage('TVDiz'), 0, ScaleY(139), Largura, ScaleY(20), False);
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

  Passo := TNewStaticText.Create(WizardForm);
  Passo.Parent := WizardForm;
  Passo.SetBounds(Esquerda, Alto - ScaleY(28), Largura, ScaleY(18));
  CriaPassos(Largura);
end;

function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := (PageID = wpSelectTasks) or (JaInstalado and ((PageID = Atalhos.ID) or (PageID = Ligar.ID)));
end;

{ a lista de tarefas só é montada depois da primeira tela, então a escolha é aplicada aqui }
function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if WizardSilent then Exit;
  if Atalho.Checked then WizardSelectTasks('desktop') else WizardSelectTasks('!desktop');
  if Junto.Checked then WizardSelectTasks('junto') else WizardSelectTasks('!junto');
end;

procedure CurPageChanged(CurPageID: Integer);
var
  Esquerda, Largura: Integer;
begin
  if CurPageID = wpWelcome then begin
    WizardForm.NextButton.Caption := CustomMessage('Avancar');
    if JaInstalado then WizardForm.NextButton.Caption := CustomMessage('BotaoAtualizar');
    WizardForm.ActiveControl := WizardForm.NextButton;
  end;
  if CurPageID = Atalhos.ID then WizardForm.NextButton.Caption := CustomMessage('Avancar');
  if CurPageID = Ligar.ID then WizardForm.NextButton.Caption := SetupMessage(msgButtonInstall);
  Passo.Visible := not JaInstalado and ((CurPageID = wpWelcome) or (CurPageID = Atalhos.ID) or (CurPageID = Ligar.ID));
  if CurPageID = wpWelcome then Passo.Caption := FmtMessage(CustomMessage('Passo'), ['1'])
  else if CurPageID = Atalhos.ID then Passo.Caption := FmtMessage(CustomMessage('Passo'), ['2'])
  else Passo.Caption := FmtMessage(CustomMessage('Passo'), ['3']);
  { o Inno arruma esta tela sozinho ao abrir, então ela só pode ser ajustada agora }
  if CurPageID = wpFinished then begin
    Esquerda := WizardForm.WelcomeLabel1.Left;
    Largura := WizardForm.WelcomeLabel1.Width;
    if WizardIsTaskSelected('desktop') then WizardForm.FinishedLabel.Caption := CustomMessage('NaMesa')
    else WizardForm.FinishedLabel.Caption := CustomMessage('NoMenu');
    if Nova then WizardForm.FinishedLabel.Caption := WizardForm.FinishedLabel.Caption + CustomMessage('Depois');
    WizardForm.FinishedLabel.SetBounds(Esquerda, WizardForm.WelcomeLabel2.Top, Largura, ScaleY(110));
    WizardForm.RunList.SetBounds(Esquerda, WizardForm.WelcomeLabel1.Top + ScaleY(168), Largura, ScaleY(40));
    WizardForm.NextButton.Left := WizardForm.CancelButton.Left;
    WizardForm.ActiveControl := WizardForm.NextButton;
  end;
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
