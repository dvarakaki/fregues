<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="logo/logo-no-escuro.svg">
  <img src="logo/logo.svg" alt="Freguês" height="88">
</picture>

**Gestão simples para food trucks e pequenos lojistas.**<br>
Pedidos, mesas, caixa, cardápio e estoque em um lugar só.

[![CI](https://github.com/dvarakaki/fregues/actions/workflows/ci.yml/badge.svg)](https://github.com/dvarakaki/fregues/actions/workflows/ci.yml)
[![Site](https://github.com/dvarakaki/fregues/actions/workflows/pages.yml/badge.svg)](https://github.com/dvarakaki/fregues/actions/workflows/pages.yml)
[![Versão](https://img.shields.io/github/v/release/dvarakaki/fregues?label=vers%C3%A3o)](https://github.com/dvarakaki/fregues/releases/latest)
[![Licença MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-blue)](LICENSE)

### [Baixar para Windows](https://github.com/dvarakaki/fregues/releases/latest) · [Abrir a demonstração](https://dvarakaki.github.io/fregues/)

<a href="https://dvarakaki.github.io/fregues/docs/video/fregues.mp4"><img src="docs/video/previa.webp" alt="Vídeo do Freguês: o pedido é lançado, sai na cozinha, o painel chama a senha e o caixa fecha" width="880"></a>

**[▶ Assistir com som](https://dvarakaki.github.io/fregues/docs/video/fregues.mp4)** (40 segundos)

<img src="docs/screenshots/inicio.webp" alt="Tela inicial com vendas do dia, pedidos prontos e previsão do tempo" width="880">

</div>

> [!NOTE]
> O Freguês funciona **sem internet**. Não há servidor, banco de dados nem login: tudo fica salvo no próprio computador. A nota fiscal ainda é só uma simulação, sem valor fiscal.

## O que já faz

| Área | Recursos |
| --- | --- |
| **Primeiros passos** | Configuração inicial em 5 passos, dicas em cada tela na primeira vez e uma lista do que falta |
| **Início** | Vendas e lucro do dia, chamada de senha com a foto do pedido, previsão do tempo no horário da loja e notícias do varejo |
| **Visão geral** | Por dia, semana, mês, ano ou datas escolhidas, comparando com o período anterior: vendido, lucro, o que mais e menos saiu, formas de pagamento e os dias e horários mais fortes |
| **Pedidos** | Mesas, comandas ou o nome que a loja usar, senhas, adicionais e observações por item, e pagamento de um pedido ou da mesa inteira, junto ou dividido entre as pessoas |
| **Impressora** | O pedido para a cozinha e a senha para o cliente, com o logo da loja, em uma impressora térmica, no programa de Windows |
| **Painel de senhas** | Tela para TV ou tablet com fotos, vídeos e sons escolhidos pela loja, chamando com a voz do computador ou com a da própria pessoa, gravada no sistema |
| **Caixa** | Abertura e fechamento contando cédulas e moedas, com sobra ou falta calculada na hora |
| **Cardápio** | Nome, foto, custo e preço editados direto na lista, com o lucro de cada produto e categorias dentro de categorias |
| **Adicionais** | O que soma no preço e o que já vem e o cliente pode tirar, por categoria ou por produto |
| **Estoque** | Produtos, ingredientes e embalagens, com baixa automática a cada venda e alerta quando está acabando |
| **Vendas** | Histórico de cada venda, com o mesmo filtro de período |
| **Minha loja** | Nome, logo, foto, cor, horários, taxas da maquininha e cópia de segurança |

A forma de pagamento é só um registro: o sistema não cobra nem se conecta a maquininhas.

## Telas

| Pedido | Fechar o caixa |
| :---: | :---: |
| <img src="docs/screenshots/pedido.webp" alt="Tela de pedido com fotos dos produtos e a conta ao lado"> | <img src="docs/screenshots/caixa.webp" alt="Fechamento do caixa com contagem de cédulas e moedas"> |
| **Cardápio** | **Painel de senhas** |
| <img src="docs/screenshots/cardapio.webp" alt="Lista de produtos com custo, preço e lucro"> | <img src="docs/screenshots/painel.webp" alt="Painel mostrando a senha chamada para o cliente"> |
| **Visão geral** | **Adicionais** |
| <img src="docs/screenshots/visao-geral.webp" alt="Visão geral do mês com vendido, lucro, vendas e produtos, e o gráfico por dia comparado com o mês anterior"> | <img src="docs/screenshots/adicionais.webp" alt="Escolha dos adicionais ao lançar um lanche, com o que soma no preço e o que dá para tirar"> |

<details>
<summary>No celular</summary>
<br>
<img src="docs/screenshots/celular.webp" alt="Tela inicial no celular" width="320">
</details>

## Como usar no Windows

1. Baixe o `Fregues-Instalador.exe` na [última versão](https://github.com/dvarakaki/fregues/releases/latest).
2. Abra o arquivo e siga os passos. Não precisa de senha de administrador.
3. Abra o **Freguês** pelo Menu Iniciar ou pelo ícone na área de trabalho.

Para atualizar, feche o Freguês e instale a versão nova por cima. Para remover, use **Aplicativos instalados**, nas configurações do Windows.

Prefere não instalar? O `Fregues.exe`, na mesma página, abre direto e usa os mesmos dados.

Na primeira vez, o Windows pode avisar que não conhece o programa, porque ele não tem assinatura digital paga. Escolha **Mais informações** e **Executar assim mesmo**.

Funciona no Windows 10 e 11. Se faltar o [WebView2](https://developer.microsoft.com/pt-br/microsoft-edge/webview2/), que já vem no Windows 11, o programa avisa e mostra onde baixar.

Os dados ficam em `%LOCALAPPDATA%\Fregues`, só neste computador e neste usuário do Windows, sem limite de vendas. Atualizar ou desinstalar não apaga nada; apagar essa pasta apaga tudo.

### Impressora térmica

Funciona com duas impressoras, uma só ou as duas juntas, sem instalar driver:

- **Bematech MP-4200 TH**, no cabo USB, papel de 80 mm.
- **Bisofice portátil (MPT-II)**, no Bluetooth, papel de 58 mm. Antes, ligue a impressora e adicione o aparelho **MPT-II** nas configurações de Bluetooth do Windows.

A aba **Impressoras** diz se cada uma está pronta, sem papel ou com a tampa aberta, e imprime um teste. Nela também se escolhe, para cada papel:

- em qual impressora ele sai e quantas cópias;
- o que aparece, como logo, endereço, nome do cliente, hora, produtos e total;
- um texto seu no começo e no fim.

O papel aparece na tela e muda junto com as escolhas. Até você mudar, com as duas impressoras o pedido da cozinha sai na Bisofice e a senha do cliente na Bematech.

No pedido há dois botões:

- **Cozinha:** o que preparar, em letra grande, com adicionais, o que tirar e observações. Se o pedido mudar depois, o próximo papel leva só o que entrou ou saiu.
- **Cliente:** o logo da loja, a senha bem grande, os itens e o total. Também sai ao cobrar, com o pagamento, a divisão da conta e o troco, ou depois, em **Vendas**. Não tem valor fiscal.

Em **Impressoras** dá para deixar os dois automáticos ao cobrar.

### Cópia de segurança

Em **Minha loja**, **Salvar cópia** guarda tudo em um arquivo `.fregues`, com as fotos e os vídeos do painel. Deixe em um pendrive: se o computador quebrar, abra essa cópia em outro.

O programa também guarda sozinho uma cópia por dia, dos últimos 30 dias, e uma antes de trocar ou apagar tudo. Essas ficam no mesmo computador, então não substituem o pendrive.

A previsão do tempo e as notícias são as únicas partes que usam a internet. Sem ela, somem da tela e o resto continua igual.

O programa começa vazio, pronto para a sua loja: ponha o nome, monte o cardápio e abra o caixa. Se fizer vendas de teste antes, apague em **Minha loja**, **Zerar vendas e pedidos**; o cardápio fica. Os dados de exemplo aparecem só na [demonstração](https://dvarakaki.github.io/fregues/).

## Como rodar no navegador

Para desenvolver, basta um servidor local simples. Com o [Python](https://www.python.org/) 3:

```
git clone https://github.com/dvarakaki/fregues.git
cd fregues
python -m http.server 5180 --bind 127.0.0.1
```

Abra <http://localhost:5180>.

## Como gerar o .exe

No Windows, com o [SDK do .NET](https://dotnet.microsoft.com/download) 10:

```
dotnet build desktop -c Release
```

O programa sai em `dist/Fregues.exe`, com o site inteiro dentro dele.

Para gerar também o instalador, com o [Inno Setup](https://jrsoftware.org/isinfo.php) 6 instalado:

```
& "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe" desktop\instalador.iss
```

Ele sai em `dist/Fregues-Instalador.exe`. Se o Inno Setup foi instalado para todos os usuários, ele fica em `C:\Program Files (x86)\Inno Setup 6`.

## Como é feito

HTML, CSS e JavaScript puros, sem framework. No Windows, uma janela em C# mostra essas mesmas páginas com o WebView2.

| Caminho | Conteúdo |
| --- | --- |
| `index.html` | O sistema da loja |
| `painel.html` | O painel que o cliente vê |
| `desktop/` | O programa de Windows e o instalador |
| `fontes/`, `fotos/` | A letra e as fotos de exemplo, para abrir sem internet |
| `logo/` | A marca em SVG |
| `scripts/check.mjs` | Conferência usada na integração contínua |
| `scripts/installer-images.mjs` | Desenha o fundo do instalador a partir da marca |
| `prototipo-v1.html` | A primeira versão, guardada como referência |

No Windows, os dados ficam em um arquivo JSON compactado, trocado de uma vez só a cada mudança para não se perder se faltar luz. No navegador, ficam no `localStorage`, que aceita uns 5 MB. As fotos, os vídeos e os sons do painel ficam no `IndexedDB` nos dois.

## Próximos passos

- [ ] Emissão real de nota fiscal (NFC-e)

## Projeto

- [Histórico de versões](CHANGELOG.md)
- [Como contribuir](CONTRIBUTING.md)
- [Segurança](SECURITY.md)

## Créditos

Previsão do tempo: [Open-Meteo](https://open-meteo.com/). Notícias: [Mercado & Consumo](https://mercadoeconsumo.com.br/) e [Agência Brasil](https://agenciabrasil.ebc.com.br/). Fotos de exemplo: [Unsplash](fotos/CREDITOS.md). Letra: [Archivo](https://github.com/Omnibus-Type/Archivo), sob a [licença OFL](fontes/OFL.txt). Imagens das cédulas e moedas: [Banco Central do Brasil](https://www.bcb.gov.br/).

O código está sob a [licença MIT](LICENSE).
