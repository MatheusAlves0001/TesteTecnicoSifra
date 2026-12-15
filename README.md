# Execução do projeto

Para executar o projeto, basta abri-lo no Visual Studio e iniciá-lo utilizando o protocolo HTTPS.

# Autenticação

Para acessar os principais endpoints da aplicação, é necessário realizar a autenticação previamente por meio do endpoint **[POST] /api/autenticacao**, enviando o CPF e a senha cadastrados pelo usuário.

Caso as credenciais sejam válidas, um token JWT será gerado. Esse token deverá ser utilizado na autenticação do Swagger, por meio do botão **Authorize**, informando o token gerado no campo correspondente.

# Lista de desafios realizados

**1. FEATURE: Validar CPF do usuário**

Foi implementada uma validação de CPF no `CadastrarUsuarioUC`. Para isso, foi adicionado um novo método ao repositório de usuários, permitindo consultar a existência de CPFs já cadastrados.

Também foi implementada a remoção de caracteres especiais do CPF utilizando o método `Replace`.

**2. FEATURE: Validar ISBN do livro**

Foi implementada uma validação simples do ISBN antes de registrar um novo livro no banco de dados.

**3. BUG: Gerando multa mesmo quando o empréstimo é devolvido dentro do prazo**

Para corrigir o problema, foram realizados dois ajustes:

- **3.1:** Foi adicionada uma validação na função `EmprestimoEntity.CalcularMulta`, garantindo que o cálculo da multa seja iniciado somente quando a data de devolução for posterior à data prevista para devolução.
- **3.2:** Durante a consulta da entidade no banco de dados, a propriedade `Valor` não estava sendo preenchida no objeto retornado. Consequentemente, ao utilizar esse objeto para atualizar os dados no banco, o campo `Valor` era enviado com valor zero. Isso fazia com que o valor do empréstimo fosse perdido após o registro da devolução, comprometendo os cálculos dos valores totais (valor do empréstimo + multa).

**4. BUG: Permite emprestar um livro que já está emprestado**

Foi adicionada uma validação na rotina de cadastro de empréstimos para verificar a disponibilidade do livro antes de permitir um novo empréstimo.

**5. FEATURE: Listar todos os livros**

Foi desenvolvido um novo endpoint que permite consultar todos os livros cadastrados no sistema.

**6. FEATURE: Impedir novo empréstimo se o usuário possuir atrasos**

Foi adicionada uma validação na rotina de cadastro de empréstimos para verificar a situação dos empréstimos do usuário.

Caso exista algum empréstimo cuja data prevista para devolução seja anterior à data atual e cuja data efetiva de devolução ainda não tenha sido informada, uma exceção será lançada, impedindo a realização de um novo empréstimo.

**7. FEATURE: Ajustar regra de cálculo de multa**

Foi ajustada a lógica de cálculo de multas na função `EmprestimoEntity.CalcularMulta`.

A nova regra estabelece que:
- Para atrasos de até 3 dias, são cobrados R$ 2,00 por dia de atraso.
- Para atrasos superiores a 3 dias, são cobrados R$ 6,00 referentes aos três primeiros dias, acrescidos de R$ 3,50 por cada dia adicional.
- O valor total da multa é limitado a R$ 50,00.

Fórmula de cálculo para atrasos superiores a 3 dias:

`(3 * 2,00) + ((diasDeAtraso - 3) * 3,50)`

**8. FEATURE: Implementar autenticação (Bearer / API Token)**

Foi implementado um mecanismo de autenticação Bearer utilizando tokens JWT, permitindo validar a identidade dos usuários e controlar o acesso aos endpoints protegidos da API.

# Implementações extras

**1. Injeção de dependência (DI)**

Foi implementada a injeção de dependência utilizando interfaces, proporcionando maior modularidade, reduzindo o acoplamento entre componentes e facilitando futuras implementações e manutenções.

**2. Middleware para tratamento global de exceções**

Foi implementado um middleware para centralizar o tratamento de exceções da aplicação, padronizando as respostas de erro e evitando a necessidade de repetir tratamentos em diferentes endpoints.

**3. Simplificação da camada de acesso ao banco de dados**

A classe responsável pelo gerenciamento direto do banco de dados foi removida, substituindo sua utilização direta pela injeção de dependência de interfaces responsáveis pelas operações com o SQLite, simplificando a implementação e reduzindo o acoplamento do código.
