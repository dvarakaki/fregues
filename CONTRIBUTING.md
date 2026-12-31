# Como contribuir

## Rodar o projeto

Siga [Como rodar no navegador](README.md#como-rodar-no-navegador) e recarregue a página a cada mudança. Para testar no programa de Windows, veja [Como gerar o .exe](README.md#como-gerar-o-exe) e use a variável de ambiente `FREGUES_PASTA` para apontar outra pasta de dados e não mexer nos seus.

Antes de enviar, confira as páginas (precisa do Node.js 20 ou mais novo):

```
node scripts/check.mjs
```

## Commits

Em inglês, no padrão [Conventional Commits](https://www.conventionalcommits.org/pt-br/), com uma mudança por commit:

```
feat(stock): warn when a product is running low
```

- **Tipos:** `feat`, `fix`, `style`, `refactor`, `docs`, `test`, `build`, `ci`, `chore`
- **Escopos:** `home`, `orders`, `panel`, `cash`, `menu`, `stock`, `sales`, `store`, `weather`, `news`, `brand`, `ui`, `data`, `desktop`
- Verbo no imperativo, letra minúscula e sem ponto final
- Mudança que quebra algo leva `!`: `feat(data)!: ...`

## Versões

O projeto segue o [Versionamento Semântico](https://semver.org/lang/pt-BR/). Cada versão tem uma tag `vX.Y.Z`, uma release com o instalador e o `Fregues.exe` e uma entrada no [CHANGELOG](CHANGELOG.md).

Para lançar, atualize o CHANGELOG e a `Version` em `desktop/Fregues.csproj` e envie a tag. O GitHub compila o programa e o instalador e publica a release sozinho.

## Interface

- Tudo funciona sem internet: letras, fotos e scripts ficam no projeto
- Textos em português simples, como a loja fala no balcão
- Valores sempre em reais; no código, dinheiro é guardado em centavos
- Funciona de 320 px até telas grandes, no claro e no escuro
