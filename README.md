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

### [Abrir a demonstração](https://dvarakaki.github.io/fregues/)

<img src="docs/screenshots/inicio.webp" alt="Tela inicial com vendas do dia, pedidos prontos e previsão do tempo" width="880">

</div>

> [!NOTE]
> O Freguês é um **protótipo de interface**. Não há servidor nem login: tudo fica salvo no navegador de quem está usando. A nota fiscal é só uma simulação, sem valor fiscal.

## O que já faz

| Área | Recursos |
| --- | --- |
| **Início** | Vendas e lucro do dia, pedidos prontos, previsão do tempo no horário da loja e notícias do varejo |
| **Pedidos** | Mesas, comandas e senhas, observações por item e pagamento de um pedido ou da mesa inteira |
| **Painel de senhas** | Tela para TV ou tablet com fotos, vídeos, sons e voz escolhidos pela loja |
| **Caixa** | Abertura e fechamento contando cédulas e moedas, com sobra ou falta calculada na hora |
| **Cardápio** | Nome, foto, custo e preço editados direto na lista, com o lucro de cada produto |
| **Estoque** | Baixa automática a cada venda e aviso quando está acabando |
| **Vendas** | Histórico, formas de pagamento, mais vendidos e últimos sete dias |
| **Minha loja** | Nome, logo, foto, cor, horários e taxas da maquininha |

A forma de pagamento é só um registro: o sistema não cobra nem se conecta a maquininhas.

## Telas

| Pedido | Fechar o caixa |
| :---: | :---: |
| <img src="docs/screenshots/pedido.webp" alt="Tela de pedido com fotos dos produtos e a conta ao lado"> | <img src="docs/screenshots/caixa.webp" alt="Fechamento do caixa com contagem de cédulas e moedas"> |
| **Cardápio** | **Painel de senhas** |
| <img src="docs/screenshots/cardapio.webp" alt="Lista de produtos com custo, preço e lucro"> | <img src="docs/screenshots/painel.webp" alt="Painel mostrando a senha chamada para o cliente"> |

<details>
<summary>No celular</summary>
<br>
<img src="docs/screenshots/celular.webp" alt="Tela inicial no celular" width="320">
</details>

## Como rodar

Não há nada para instalar além de um servidor local simples. Com o [Python](https://www.python.org/) 3:

```
git clone https://github.com/dvarakaki/fregues.git
cd fregues
python -m http.server 5180 --bind 127.0.0.1
```

Abra <http://localhost:5180>. O sistema já vem com dados de exemplo; para apagar, vá em **Minha loja** e escolha **Começar do zero**.

## Como é feito

HTML, CSS e JavaScript puros, sem framework e sem etapa de build.

| Caminho | Conteúdo |
| --- | --- |
| `index.html` | O sistema da loja |
| `painel.html` | O painel que o cliente vê |
| `logo/` | A marca em SVG |
| `scripts/check.mjs` | Conferência usada na integração contínua |
| `prototipo-v1.html` | A primeira versão, guardada como referência |

Os dados ficam no `localStorage`; as fotos, os vídeos e os sons do painel, no `IndexedDB`.

## Próximos passos

- [ ] Servidor, banco de dados e login
- [ ] Uso em vários aparelhos ao mesmo tempo
- [ ] Emissão real de nota fiscal (NFC-e)

## Projeto

- [Histórico de versões](CHANGELOG.md)
- [Como contribuir](CONTRIBUTING.md)
- [Segurança](SECURITY.md)

## Créditos

Previsão do tempo: [Open-Meteo](https://open-meteo.com/). Notícias: [Mercado & Consumo](https://mercadoeconsumo.com.br/) e [Agência Brasil](https://agenciabrasil.ebc.com.br/). Fotos de exemplo: [Unsplash](fotos/CREDITOS.md). Letra: [Archivo](https://github.com/Omnibus-Type/Archivo), sob a [licença OFL](fontes/OFL.txt). Imagens das cédulas e moedas: [Banco Central do Brasil](https://www.bcb.gov.br/).

O código está sob a [licença MIT](LICENSE).
