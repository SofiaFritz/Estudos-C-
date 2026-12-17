------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

- API ASP.NET Core:

ControllerBase: Classe base dos Controllers.
[ApiController]: Indica que a classe é um Controller da API.
[Route()]: Define a rota do endpoint.

[HttpGet]: Endpoint de consulta.
[HttpPost]: Endpoint de criação ou execução de ação.
[HttpPut]: Endpoint de atualização.
[HttpDelete]: Endpoint de exclusão.

[FromBody]: Recebe dados enviados no corpo da requisição.

------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
  
- Classes e Estruturas:

class: Modelo para criar objetos.
abstract: Classe que só serve para ser herdada.
enum: Lista fixa de opções.

List<>: Representa uma lista de objetos.

- Modificadores:

public: Pode ser acessado de qualquer lugar.
private: Só pode ser acessado dentro da própria classe.
readonly: Permite atribuição apenas na declaração ou no construtor.

------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
  
- Propriedades:

get: Lê o valor.
set: Altera o valor.

{ get; set; }: Cria uma propriedade com leitura e escrita.

- Inicialização:

string.Empty: String vazia.
[]: Lista vazia.
Default!: Começa vazia.

new: Cria um objeto.

- Identificadores:

Guid: Tipo usado para identificadores únicos.
Guid.NewGuid(): Gera um identificador único.

- Métodos:

void: Método sem retorno

Métodos: Retorna um valor.

------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

- Coleções e LINQ:

FirstOrDefault(): Retorna o primeiro item encontrado ou null.
ToList(): Converte para lista.
Select(): Transforma dados.
Sum(): Soma valores.
Any(): Verifica se existe algum item.
Include(): Carrega dados relacionados de outra tabela junto com a consulta.
Where(): Filtra registros.
Join(): Relaciona dados de duas coleções.

- Repetição:

foreach: Percorre todos os itens de uma coleção.

- Datas:

DateTime: Representa data e hora.
AddDays(): Adiciona dias a uma data.

- Console:

Console.WriteLine(): Exibe texto no console.

- Banco de Dados (Entity Framework):

Add(): Adiciona registro ao contexto.
SaveChanges(): Salva alterações no banco.

DbContext: Representa a conexão e o contexto do banco de dados.
DbSet<>: Representa uma tabela do banco.
DbContextOptions:Objeto que contém as configurações do banco de dados.

Remove(): Remove um registro do contexto.

- Exceções:

Exception: Erro genérico.
throw: Lança uma exceção.
base: Chama a implementação da classe pai.
: Herança ou chamada do construtor pai.
BibliotecaException: Exceção base personalizada da aplicação.
NotFoundException: Exceção específica para recurso não encontrado.

Lambda Expression (=>): Forma simplificada de escrever uma função ou condição. (x => alguma coisa - Receba x e faça alguma coisa com ele.)

- Validação (FluentValidation):

RuleFor(): Campo que será validado.
NotEmpty(): Campo obrigatório.
GreaterThan(): Maior que.
WithMessage(): Mensagem personalizada.

------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

- Retornos HTTP:

Ok(): HTTP 200. ("A requisição foi executada com sucesso e os dados serão retornados.")
Created(): HTTP 201. ("O registro foi criado com sucesso.")
NoContent(): HTTP 204. ("A operação foi executada com sucesso, mas não há dados para retornar.")

------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

- Valores Numéricos:

m: Número do tipo decimal. (Ocupa 16 bytes.)
f: Indica que o número é um float. (Ocupa 4 bytes. - 6 a 7 casas decimais de precisão)
d: Indica que o número é um double. (Ocupa 8 bytes. - 15 a 16 casas decimais de precisão)
l: Indica um long.

------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

- Conceitos Arquiteturais: 

Request: Objeto recebido pela API.
Response: Objeto retornado pela API.
UseCase: Classe responsável pela regra de negócio.

------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------

Entity: Representa uma entidade do domínio.
EntityBase: Classe base compartilhada pelas entidades.
