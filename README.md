**Execução do projeto**

Para executar o projeto, basta inicia-lo com o Visual Studio e executa-lo com o protocolo HTTPS.

**Autenticação**

Para que os endpoints principais possam ser acessados, é necessário primeiramente se autenticar em **[POST] api/autenticacao** enviando o CPF e a senha 
cadastrada pelo usuário.

Caso o CPF e senha estejam corretos, um token JWT será gerado e poderá ser utilizado ao clicar no botão de **autenticação** do Swagger e inserir o token.

**Lista de desafios realizados**

1. FEATURE: Validar CPF do usuário -> Em CadastrarUsuarioUC foi inserida uma validação de CPF. Para isso, um novo método no repositório de usuários foi criado
possibilitando a pesquisa por CPFs semelhantes.

Também foi adicionado um Replace para limpar os caracteres especiais do CPF.

2. Validar ISBN do livro -> Foi implementada uma validação simples antes de registrar um novo livro no banco dedados.

3. BUG: Gerando multa mesmo quando o empréstimo é devolvido no prazo -> Para a correção do bug, dois ajustes foram feitos:
2.1 -> Foi inserida uma validação na função EmprestimoEntity.CalcularMulta que inicia o cálculo de multa apenas caso a data de devolução seja maior que a data
prevista de devolução.
2.2 -> Ao buscar a entidade no banco de dados, a propriedade Valor não estava sendo preenchida no objeto modelo. Ao utilizar a entidade modelo para atualizar os
dados no banco, o campo Valor era enviado zerado, fazendo com que o valor de empréstimo nunca estivesse preenchido após o registro de devolução e afetando os
calculos totais (valor + multa).

4. Permite emprestar um livro que já está emprestado -> Foi inserida uma validação na rotina de cadastro de empréstimos que valida a disponibilidade do livro.

5. FEATURE: Listar todos os livros -> Um novo endpoint foi adicionado, permitindo que todos os livros cadastrados possam ser consultados.

6. FEATURE: Impedir novo empréstimo se o usuário tiver atraso -> Foi inserida na rotina de cadastro de empréstimo uma validação que avalia os empréstimos do
usuário. Caso exista empréstimo com a data prevista para devolução inferior à data atual E a data de devolução esteja vazia, uma excessão é retornada.

7. FEATURE: Ajustar regra de multa -> Foram ajustadas as lógicas de caálculo de multas na função EmprestimoEntity.CalcularMulta. Caso o atraso seja de até 3 dias
são somad0s R$ 2,00 para cada dia de atraso. Em situações da atrasos superiores a estes, o valor dos 3 dias multiplicado e os dias posteriores são somados com
novos valores até o limite de R$50,00 (3* 2,00) + ( (diasDeAtraso - 3) * 3.50m).

8. FEATURE: Implementar autenticação (Bearer / API Token) -> Autenticação Bearer implementada com token JWT. Na autenticação do usuário.

**Implementações extras**
1. Implementei DI com interfaces para permitir melhor modularidade do código, reduzir linhas de código e facilitar implementações.
2. Implementei Middleware para tratamento global de exceções.
3. Removi a classe de DB. Agora o código apenas injeta a interface referênte ao banco MySql Lite de forma simples e com menos código.
