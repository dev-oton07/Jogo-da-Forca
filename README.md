# Jogo da Forca (C# / Windows Forms)

Jogo da Forca com manutenção do dicionário de palavras e dicas, desenvolvido em C# com Windows Forms. As palavras ficam armazenadas em uma **lista duplamente ligada genérica ordenada**, carregada de um arquivo texto e gravada de volta ao fechar o programa.

Projeto acadêmico da disciplina **TI221 – Estrutura de Dados** (3º semestre), do Colégio Técnico de Campinas (COTUCA/Unicamp), desenvolvido em dupla em maio e junho de 2025.

## Objetivo

Aplicar conceitos de Estrutura de Dados em um programa com interface gráfica: a lista ligada é usada tanto para manter o cadastro de palavras (inclusão, busca, alteração, exclusão e navegação) quanto como fonte das palavras sorteadas no jogo.

## Funcionalidades

O programa tem três abas.

**Cadastro**
- Inclusão de palavra e dica, sempre mantendo a lista em ordem alfabética (palavras repetidas são recusadas).
- Busca de uma palavra no dicionário.
- Alteração da dica do registro atual.
- Exclusão do registro atual, com confirmação.
- Navegação pelos registros: início, anterior, próximo e final, com indicação de posição (`Registro: n/total`) na barra de status.

**Listagem**
- Exibe todas as palavras em ordem crescente ou decrescente (percorrendo a lista nos dois sentidos).

**Forca**
- Sorteia uma palavra do dicionário; o jogador escolhe letras em um teclado na tela (inclui letras acentuadas e Ç).
- Cada letra correta vale +1 ponto e cada erro vale −1 ponto. A cada erro uma parte do boneco aparece.
- A partida é perdida com **8 erros** ou quando o **tempo de 120 segundos** se esgota. O cronômetro começa ao clicar em *Iniciar*.
- A opção *Com dica* exibe a dica da palavra sorteada.
- Ao terminar, é possível iniciar nova partida e voltar às abas de cadastro e listagem.

## Tecnologias

- C# e .NET Framework 4.8
- Windows Forms (`DataGridView`, `TabControl`, `ToolStrip`, `Timer`, `OpenFileDialog`/`SaveFileDialog`)
- Visual Studio (solução `apListaLigada.sln`)

## Conceitos aplicados

- **Lista duplamente ligada** com nós `NoDuplo<Dado>` e ponteiros `Ant`/`Prox`.
- **Generics com restrições** (`where Dado : IComparable<Dado>, IRegistro`) e uso de interface (`IRegistro`) para definir o formato de gravação em arquivo.
- **Inserção ordenada** e busca em lista ordenada, com tratamento dos casos início, meio, fim, lista vazia e valor repetido.
- Remoção de nós (primeiro, meio, último e único).
- Percurso nos dois sentidos e **indexador** (`lista[i]`).
- **Persistência em arquivo texto de formato fixo** (palavra em 29 posições + dica).
- Separação entre a estrutura de dados (`ListaDupla`, `NoDuplo`, `Palavra`) e a interface (`Form1`).
- Programação orientada a eventos em Windows Forms.

Observação: a estrutura de lista ligada (`ListaDupla`, `NoDuplo`, `IRegistro`) parte de um modelo trabalhado na disciplina. O restante (jogo, cronômetro, boneco, integração com a interface) foi desenvolvido pela dupla, conforme o relatório em `docs/`.

## Organização dos arquivos

```
.
├── README.md
├── .gitignore
├── docs/
│   └── relatorio_JogoDaForca.pdf   # relatório da disciplina
└── apForca/
    ├── apListaLigada.sln
    ├── apDicionarioDePalavras.csproj
    ├── Program.cs                  # ponto de entrada
    ├── Form1.cs / Form1.Designer.cs / Form1.resx   # interface e jogo (FrmForca)
    ├── ListaDupla.cs               # lista duplamente ligada genérica
    ├── NoDuplo.cs                  # nó da lista
    ├── Palavra.cs                  # registro palavra + dica
    ├── IRegistro.cs                # contrato de gravação em arquivo
    ├── palavrasEDicas.txt          # dicionário de exemplo (50 palavras)
    ├── Resources/                  # imagens da forca e do boneco (GIF)
    └── Properties/
```

## Requisitos

- Windows
- Visual Studio com a carga de trabalho **Desenvolvimento para desktop com .NET** e o .NET Framework 4.8

## Como executar

<!-- TODO (autor): confirmar estes passos no seu Visual Studio antes de publicar. -->

1. Clone o repositório e abra `apForca/apListaLigada.sln` no Visual Studio.
2. Compile e execute (F5).
3. Na abertura, o programa pede o arquivo de palavras: selecione `apForca/palavrasEDicas.txt`.
4. Ao fechar o programa, ele pergunta onde gravar o dicionário atualizado.

## Formato do arquivo de palavras

Arquivo de texto (UTF-8), uma palavra por linha: a palavra ocupa as **primeiras 29 posições** (completada com espaços) e a dica começa na posição 30.

```
abacate                      Fruta verde com caroço grande
computador                   Máquina usada para processar dados
```

A palavra deve ter de 3 a 29 caracteres. As palavras são tratadas em minúsculas. Linhas em branco ou fora do formato são ignoradas na leitura.

## Limitações conhecidas

- Funciona apenas no Windows (Windows Forms em .NET Framework).
- O programa não tem testes automatizados; a lista ligada foi verificada com testes de console externos ao repositório.
- As palavras do jogo devem conter apenas letras: os botões de espaço e de hífen do teclado não têm função.
- A busca e o acesso por índice percorrem a lista a partir do início, com custo O(n).
- O botão *Cancelar* da aba de cadastro não tem função.
- Existem imagens em `Resources/` que não são usadas pelo jogo.

## Possíveis melhorias

- Usar um arquivo de palavras padrão, sem exigir a seleção a cada execução.
- Remover ou implementar o botão *Cancelar*.
- Criar testes automatizados para `ListaDupla`.
- Dar suporte a palavras compostas.

## Autores

- Davi Oton Pereira Rodrigues
- Isabelly Gomes de Oliveira
