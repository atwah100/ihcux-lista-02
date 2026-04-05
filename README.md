Terminal de Suporte Proativo

Este projeto foi desenvolvido em C# (.NET Console) com o objetivo de criar um protótipo de um Terminal de Diagnóstico de Rede mais acessível e fácil de usar. A proposta foi melhorar a experiência do usuário, evitando erros e oferecendo ajuda clara durante a utilização do sistema.

O sistema apresenta um menu de comandos rápidos para que o técnico não precise memorizar comandos complexos. Também foi implementado um comando de ajuda (help ou ?) que exibe explicações das funcionalidades disponíveis sem sair da tela atual.

Além disso, ações críticas como reiniciar servidor e formatar unidade possuem confirmação extra para evitar erros acidentais. O programa também valida o formato do IP digitado e sugere o padrão correto caso o usuário informe um valor inválido.

As cores foram utilizadas para indicar estados do sistema:

Verde: Sucesso
Amarelo: Atenção
Vermelho: Perigo

O sistema foi desenvolvido pensando em UX Writing, com mensagens claras e instrutivas, e também em resiliência, tratando entradas inesperadas para evitar falhas.

Este protótipo demonstra como pequenas melhorias na interface e na comunicação podem tornar um sistema mais seguro, intuitivo e eficiente para o usuário.
