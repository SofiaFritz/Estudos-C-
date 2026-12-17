// Inicialização API

using Microsoft.EntityFrameworkCore;                  // Importa o namespace do Entity Framework Core para manipulação do banco de dados

var builder = WebApplication.CreateBuilder(args);     // Cria o builder da aplicação web
 
// Controllers - Faz a configuração dos controladores da aplicação

builder.Services.AddControllers();                                           // Adiciona suporte a controladores na aplicação

// Banco de dados

builder.Services.AddDbContext<BibliotecaDbContext>(options =>                // Configura o contexto do banco de dados da biblioteca
{
    options.UseSqlite("Data Source = biblioteca.db");                        // Configura o uso do banco de dados SQLite com o arquivo biblioteca.db
});

// Swagger - Ele é utilizado para gerar a documentação interativa da API

builder.Services.AddEndpointsApiExplorer();            // Adiciona o explorador de endpoints para o Swagger
builder.Services.AddSwaggerGen();                      // Adiciona o gerador de documentação do Swagger

var app = builder.Build();                             // Cria a aplicação a partir do builder

app.UseSwagger();                                      // Habilita o middleware do Swagger
app.UseSwaggerUI();                                    // Habilita a interface do Swagger UI

// Controllers - Faz a configuração dos controladores da aplicação

app.MapControllers();                                  // Mapeia os controladores para os endpoints da aplicação

app.Run();                                             // Inicia a aplicação web

// Controller de autores - Faz a representação do controlador para gerenciar os autores

[ApiController]
[Route("api/[controller]")]

public class AuthorController : ControllerBase
{
    [HttpPost]

    public IActionResult Register([FromBody] RequestAuthorJson request)          // Endpoint para registrar um novo autor
    {
        var useCase = new RegisterAuthorUseCase();                    // Cria uma instância do caso de uso de cadastro de autor

        var response = useCase.Execute(request);                      // Executa o caso de uso de cadastro de autor e obtém a resposta

        return Created(string.Empty, response);                       // Retorna a resposta com status 201 (Created) e os dados do autor cadastrado
    }
}

// Controller Livro - Faz a representação do controlador para gerenciar os livros

[ApiController]
[Route("api/book")]

public class BookController : ControllerBase
{
    [HttpPost("authorId")]

    public IActionResult Register(Guid authorId, [FromBody] RequestBookJson request)          // Endpoint para registrar um novo livro
    {
        var useCase = new RegisterBookUseCase();                    // Cria uma instância do caso de uso de cadastro de livro

        var response = useCase.Execute(authorId, request);          // Executa o caso de uso de cadastro de livro e obtém a resposta

        return Created(string.Empty, response);                     // Retorna a resposta com status 201 (Created) e os dados do livro cadastrado
    }

    // Controller de aluguel de livros - Faz a representação do controlador para alugar livros

    [HttpPost("{id}/rent/{clientId}")]

    public IActionResult Rent(Guid clientId, Guid id)
    {
        var useCase = new RentBookUseCase();                        // Cria uma instância do caso de uso de aluguel de livro

        useCase.Execute(clientId, id);                              // Executa o caso de uso de aluguel de livro com os identificadores do cliente e do livro

        return NoContent();                                         // Retorna a resposta com status 204 (No Content) indicando que o aluguel foi realizado com sucesso
    }

    // Controller de devolução de livros - Faz a representação do controlador para devolver livros

    [HttpPost("{id}/return")]

    public IActionResult Return(Guid id)
    {
        var useCase = new ReturnBookUseCase();                        // Cria uma instância do caso de uso de devolução de livro

        useCase.Execute(id);                                         // Executa o caso de uso de devolução de livro com o identificador do livro

        return NoContent();                                          // Retorna a resposta com status 204 (No Content) indicando que a devolução foi realizada com sucesso
    }

    // Controller de livros disponíveis - Faz a representação do controlador para listar livros disponíveis

    [HttpGet("available")]

    public IActionResult GetAvailable()
    {
        var useCase = new GetAvailableBookUseCase();                 // Cria uma instância do caso de uso de obtenção de livros disponíveis

        return Ok(useCase.Execute());
    }

    // Controller da lista de livros - Faz a representação do controlador para listar todos os livros cadastrados

    [HttpGet]

    public IActionResult GetAll()                                  // Endpoint para listar todos os livros cadastrados
    {
        var usecase = new ListBooksUseCase();                    // Cria uma instância do caso de uso de listagem de todos os livros

        var response = usecase.Execute();                          // Executa o caso de uso de obtenção de todos os livros e obtém a resposta

        return Ok(response);                                       // Retorna a resposta com status 200 (OK) e os dados de todos os livros cadastrados
    }

    // Controller de busca - Faz a representação do controlador para buscar livros por critérios específicos

    [HttpGet("{id}")]

    public IActionResult GetById(Guid id)                           // Endpoint para buscar um livro pelo seu identificador
    {
        var useCase = new GetBookByIdUseCase();                     // Cria uma instância do caso de uso de obtenção de livro pelo ID

        var response = useCase.Execute(id);                         // Executa o caso de uso de obtenção de livro pelo ID e obtém a resposta

        return Ok(response);                                        // Retorna a resposta com status 200 (OK) e os dados do livro encontrado
    }

    // Controller de atualização - Faz a representação do controlador para atualizar livros existentes

    [HttpPut("{id}")]

    public IActionResult Update(Guid id, [FromBody] RequestBookJson request)         // Endpoint para atualizar um livro existente
    {
        var useCase = new UpdateBookUseCase();                                       // Cria uma instância do caso de uso de atualização de livro

        useCase.Execute(id, request);                                                // Executa o caso de uso de atualização de livro com o ID e os dados fornecidos

        return NoContent();                                                          // Retorna a resposta com status 204 (No Content) indicando que a atualização foi bem-sucedida
    }

    // Controller exclução - Faz a representação do controlador para excluir livros existentes

    [HttpDelete("{id}")]

    public IActionResult Delete(Guid id)
    {
        var useCase = new DeleteBookUseCase();                                 // Cria uma instância do caso de uso de exclusão de livro

        useCase.Execute(id);                                                   // Executa o caso de uso de exclusão de livro com o ID fornecido

        return NoContent();                                                    // Retorna a resposta com status 204 (No Content) indicando que a exclusão foi bem-sucedida
    }
}


// Controller EndPoint - Faz a representação do controlador para gerenciar os endpoints da aplicação

[ApiController]
[Route("api/client")]

public class ClientController : ControllerBase
{
    [HttpPost]

    public IActionResult Register([FromBody] RequestClientJson request)          // Endpoint para registrar um novo cliente
    {
        var useCase = new RegisterClientUseCase();                               // Cria uma instância do caso de uso de cadastro de cliente

        var response = useCase.Execute(request);                                 // Executa o caso de uso de cadastro de cliente e obtém a resposta

        return Created(string.Empty, response);                                  // Retorna a resposta com status 201 (Created) e os dados do cliente cadastrado
    }
    
    [HttpGet("{id}/summary")]

    public IActionResult Summary(Guid id)                // Endpoint para obter o resumo de um cliente
    {
        var useCase = new GetClientSummaryUseCase();                 // Cria uma instância do caso de uso de obtenção do resumo do cliente

        var response = useCase.Execute(id);             // Executa o caso de uso de obtenção do resumo do cliente e obtém a resposta

        return Ok(response);                            // Retorna a resposta com status 200 (OK) e os dados do resumo do cliente
    }

    [HttpGet("{id}/history")]

    public IActionResult History(Guid id)                          // Endpoint para obter o histórico de aluguel de um cliente
    {
        var useCase = new GetClientHistoryUseCase();               // Cria uma instância do caso de uso de obtenção do histórico de aluguel do cliente

        return Ok(useCase.Execute(id));                            // Executa o caso de uso de obtenção do histórico de aluguel do cliente e retorna a resposta com status 200 (OK)
    }

    [HttpGet("{id}/fine")]

    public IActionResult Fine(Guid id)
    {
        var useCase = new GetClientFineUseCase();

        return Ok(useCase.Execute(id));
    }
}

// Emtidade base - Faz a representação da entidade base com um identificador único

public abstract class EntityBase
{
    public Guid Id { get; set; } = Guid.NewGuid();              // Gera identificador único para a entidade
}

// Autor - Faz a representação da entidade Autor com nome e lista de livros

public class Author : EntityBase
{
    public string Name { get; set; } = string.Empty;          // Nome do autor

    public List<Book> Books { get; set; } = [];               // Lista de livros do autor
}

// Livro - Faz a representação da entidade Livro com título, preço e referência ao autor

public class Book : EntityBase
{
    public string Title { get; set; } = string.Empty;          // Título do livro

    public decimal Price { get; set; }

    public Guid AuthorId { get; set; }                         // Identificador do autor do livro

    public Author Author { get; set; } = null!;                // Autor do livro não pode ser nulo

    public BookStatus Status { get; set; }                     // Status do livro
}

// Cliente - Faz a representação da entidade Cliente com nome e lista de livros

public class Client : EntityBase
{
    public string Name { get; set; } = string.Empty;           // Nome do cliente

    public List<Book> Books { get; set; } = [];                // Lista de livros do cliente
}

// Empréstimo - Faz a representação da entidade Empréstimo com referência ao cliente e ao livro, além da data do empréstimo

public class BookRental : EntityBase
{
    public Guid ClientId { get; set; }

    public Guid BookId { get; set; }

    public DateTime RentalDate { get; set; }                        // Data do empréstimo

    public Client Client { get; set; } = null!;                     // Cliente não pode ser nulo

    public Book Book { get; set; } = null!;                         // Livro não pode ser nulo
}

public class RentalHistory : EntityBase
{
    public Guid ClientId { get; set; }

    public Guid BookId { get; set; }

    public DateTime RentalDate { get; set; }                        // Data do empréstimo

    public DateTime? ReturnDate { get; set; }                       // Data da devolução do livro, pode ser nula se o livro ainda não foi devolvido

    public decimal CalculateFine()
    {
        var daysLate = (DateTime.Now - RentalDate.AddDays(7)).Days;         // Calcula o número de dias de atraso com base na data de aluguel e um período de 7 dias

        if (daysLate <= 0)                               // Se não houver dias de atraso, não há multa a ser aplicada
        {
            return 0;                                    // Retorna 0 quando não há dias de atraso
        }

        return daysLate * 1.5m;                                             // Calcula a multa com base nos dias de atraso, assumindo uma taxa de 1,5 por dia
    }
}

// Request - Faz a representação da requisição para cadastro de autor 

public class RequestAuthorJson
{
    public string Name { get; set; } = string.Empty;           // Nome do autor
}

// Response - Faz a representação da resposta após o cadastro de um autor

public class ResponseAuthorJson
{
    public Guid Id { get; set;}

    public string Name { get; set; } = string.Empty;           // Nome do autor

    public decimal TotalBooksPrice { get; set; }               // Preço total de todos os livros do autor
}

// Request livro - Faz a representação da requisição para cadastro de um livro

public class RequestBookJson
{
    public string Title { get; set; } = string.Empty;           

    public decimal Price { get; set; }                         
}

// Response - Faz a representação da resposta após o cadastro de um livro

public class ResponseBookJson
{
    public Guid Id { get; set; }                                // Identificador do livro

    public string Title { get; set; } = string.Empty;           // Título do livro

    public decimal Price { get; set; }                          // Preço do livro
}

// Request Cliente - Faz a representação da requisição para cadastro de um cliente

public class RequestClientJson
{
    public string Name { get; set; } = string.Empty;           // Nome do cliente
}

// Response Cliente - Faz a representação da resposta após o cadastro de um cliente

public class ResponseClientJson
{
    public Guid Id { get; set; }                                // Identificador do cliente

    public string Name { get; set; } = string.Empty;            // Nome do cliente
}

// Response Cliente - Faz a representação da resposta após o cadastro de um cliente

public class ResponseClientSummaryJson
{
    public Guid ClientId { get; set; }                              

    public string ClientName { get; set; } = string.Empty;           

    public int TotalBooks { get; set;}                               // Total de livros alugados pelo cliente

    public decimal TotalPrice { get; set; }                          // Preço total de todos os livros alugados pelo cliente

    public bool HasLateBooks { get; set; }                           // Indica se o cliente possui livros atrasados

    public List<ResponseBookSummaryJson> Books { get; set; } = [];   // Lista de livros alugados pelo cliente, não pode ser nula
}

// Response Book Summary - Faz a representação da resposta resumida de um livro, incluindo título, preço e status

public class ResponseBookSummaryJson
{
    public string Title { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public BookStatus Status { get; set; }
}

// Response Rental History - Faz a representação da resposta do histórico de aluguel de um livro, incluindo título, data de aluguel e data de devolução

public class ResponseRentalHistoryJson
{
    public string Title { get; set; } = string.Empty;                     // Título do livro alugado

    public DateTime RentalDate { get; set; }                              // Data do aluguel do livro

    public DateTime? ReturnDate { get; set; } = null;                     // Data de devolução do livro, pode ser nula se o livro ainda não foi devolvido
}

//

public class ResponseFineJson
{
    public decimal TotalFine { get; set; }                               // Valor total das multas do cliente
}

// Get Client Summary Use Case - Faz a obtenção do resumo de um cliente, incluindo o total de livros alugados, o preço total e a lista de títulos dos livros alugados

public class GetClientSummaryUseCase
{
    public ResponseClientSummaryJson Execute(Guid clientId)       // Executa o caso de uso de obtenção do resumo do cliente
    {
        var dbContext = new BibliotecaDbContext();

        var client = dbContext.Clients.Include(c => c.Books).FirstOrDefault(c => c.Id == clientId);                 // Obtém o cliente com os livros alugados pelo identificador fornecido

        if (client is null)
        {
            throw new NotFoundException("Cliente não encontrado");                     // Lança uma exceção se o cliente não for encontrado
        }

        foreach (var book in client.Books)                                            // Itera sobre os livros alugados pelo cliente
            Console.WriteLine($"{book.Title} - {book.Status}");                       // Exibe o título e o status do livro no console

        return new ResponseClientSummaryJson
        
        {
            ClientId = client.Id,
            ClientName = client.Name,                                      

            TotalBooks = client.Books.Count,                              // Calcula o total de livros alugados pelo cliente
            TotalPrice = client.Books.Sum(b => b.Price),                  // Calcula o preço total de todos os livros alugados pelo cliente
            
            HasLateBooks = client.Books.Any(b => b.Status == BookStatus.Atrasado),       // Verifica se o cliente possui livros atrasados
 
            Books = client.Books.Select(book => new ResponseBookSummaryJson      // Cria um resumo de cada livro alugado pelo cliente
            {
                Title = book.Title,
                Price = book.Price,
                Status = book.Status
            }).ToList()                                                   // Converte a seleção de livros em uma lista
        };
    }
}

// Get Client History Use Case - Faz a obtenção do histórico de aluguel de um cliente, incluindo título do livro, data de aluguel e data de devolução

public class GetClientHistoryUseCase
{
    public List<ResponseRentalHistoryJson> Execute(Guid clientId)       // Executa o caso de uso de obtenção do histórico de aluguel de um cliente
    {
        var dbContext = new BibliotecaDbContext();                     // Cria uma instância do contexto do banco de dados
        
        return dbContext.RentalHistories.Where(h => h.ClientId == clientId).Join(dbContext.Books, h => h.BookId, b => b.Id, (h, b) => new ResponseRentalHistoryJson{        // Cria um resumo do histórico de aluguel de cada livro do cliente
            Title = b.Title,
            RentalDate = h.RentalDate,
            ReturnDate = h.ReturnDate
        }).ToList();
    }
}

// Verify Client Fines Use Case - Faz a verificação das multas de um cliente

public class GetClientFineUseCase
{
    public ResponseFineJson Execute(Guid clientId)       // Executa o caso de uso de obtenção das multas de um cliente
    {
        var dbContext = new BibliotecaDbContext();

        var totalFine = dbContext.RentalHistories.Where(h => h.ClientId == clientId && h.ReturnDate == null).ToList().Sum(h => h.CalculateFine());

        return new ResponseFineJson
        {
            TotalFine = totalFine
        };
    }
}

// Get Available Books Use Case - Faz a obtenção dos livros disponíveis na biblioteca

public class GetAvailableBookUseCase
{
    public List<ResponseBookJson> Execute()       // Executa o caso de uso de obtenção dos livros disponíveis
    {
        var dbContext = new BibliotecaDbContext();            // Cria uma instância do contexto do banco de dados

        return dbContext.Books.Where(book => book.Status == BookStatus.Livre).Select(book => new ResponseBookJson{
            Id = book.Id,
            Title = book.Title,
            Price = book.Price
        }).ToList();
    }
}

// DbContext - Faz a representação do contexto do banco de dados da biblioteca, contendo os conjuntos de autores e livros

public class BibliotecaDbContext : DbContext
{
    public DbSet<Author> Authors { get; set; } = default!;         // Conjunto de autores no banco de dados não pode ser nulo

    public DbSet<Book> Books { get; set; } = default!;             // Conjunto de livros no banco de dados não pode ser nulo

    public DbSet<Client> Clients { get; set; } = default!;           // Conjunto de clientes no banco de dados não pode ser nulo

    public DbSet<BookRental> BookRentals { get; set; } = default!;   // Conjunto de empréstimos de livros no banco de dados não pode ser nulo
    
    public DbSet<RentalHistory> RentalHistories { get; set; } = default!;   // Conjunto de históricos de empréstimos no banco de dados não pode ser nulo

    public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options)               // Construtor que recebe as opções do contexto do banco de dados
    {
    }
}

// Biblioteca Exception - Representa uma exceção específica da biblioteca

public class BibliotecaException : Exception
{
    public BibliotecaException(string message) : base(message)
    {
    }
}

// Use Case de Cadastro - Faz o cadastro de um novo autor no banco de dados

public class RegisterAuthorUseCase
{
    public ResponseAuthorJson Execute(RequestAuthorJson request)       // Executa o caso de uso de cadastro de autor
    {
        var dbContext = new BibliotecaDbContext();                     // Cria uma instância do contexto do banco de dados

        var author = new Author                                        // Cria uma nova instância da entidade Author
        {
            Name = request.Name                                        // Define o nome do autor com base na requisição
        };

        dbContext.Authors.Add(author);                                 // Adiciona o autor ao contexto do banco de dados

        dbContext.SaveChanges();                                       // Salva as alterações no banco de dados

        return new ResponseAuthorJson                                  // Retorna a resposta com os dados do autor cadastrado
        {
            Id = author.Id,                                            // Define o identificador do autor na resposta
            Name = author.Name                                         // Define o nome do autor na resposta
        }
    }
}

// Use Case de Cadastro do Livro - Faz o cadastro de um novo livro no banco de dados

public class RegisterBookUseCase
{
    public ResponseBookJson Execute(Guid authorid, RequestBookJson request)       // Executa o caso de uso de cadastro de livro
    {
        var dbContext = new BibliotecaDbContext();                                // Cria uma instância do contexto do banco de dados

        var author = AuthorService.GetAuthorById(dbContext, authorid);            // Busca o autor pelo identificador no banco de dados

        var book = new Book                                             // Cria uma nova instância da entidade Book
        {
            Title = request.Title,                                      // Define o título do livro com base na requisição
            Price = request.Price,                                      // Define o preço do livro com base na requisição
            AuthorId = author.Id,                                       // Define o autor do livro
            Status = BookStatus.Livre                                   // Define o status inicial do livro como Disponível
        };

        dbContext.Books.Add(book);                                      // Adiciona o livro ao contexto do banco de dados

        dbContext.SaveChanges();                                        // Salva as alterações no banco de dados

        return new ResponseBookJson                                     // Retorna a resposta com os dados do livro cadastrado
        {
            Id = book.Id,                                               // Define o identificador do livro na resposta
            Title = book.Title,                                         // Define o título do livro na resposta
            Price = book.Price,                                         // Define o preço do livro na resposta
        };
    }
}

// Status do Livro - Faz a obtenção do status de um livro, incluindo informações como disponibilidade e localização

public enum BookStatus                 // Enumeração que representa os possíveis status de um livro
{
    Livre = 1,
    Emprestado = 2,
    Devolvido = 3,
    Atrasado = 4
}

// Use Case de Cadastro - Faz o cadastro de um novo cliente no banco de dados

public class RegisterClientUseCase
{
    public ResponseClientJson Execute(RequestClientJson request)
    {
        var dbContext = new BibliotecaDbContext();                     // Cria uma instância do contexto do banco de dados

        var client = new Client                                        // Cria uma nova instância da entidade Client
        {     
            Name = request.Name                                        // Define o nome do cliente com base na requisição
        };

        dbContext.Clients.Add(client);                                  // Adiciona o cliente ao contexto do banco de dados

        dbContext.SaveChanges();        

        return new ResponseClientJson
        {
            Id = client.Id,                                            // Define o identificador do cliente na resposta
            Name = client.Name                                         // Define o nome do cliente na resposta
        };
    }
}

// Caso de Uso de Aluguel de Livro - Faz o aluguel de um livro para um cliente, atualizando o status do livro no banco de dados

public class RentBookUseCase
{
    public void Execute(Guid clientId, Guid bookId)                   // Executa o caso de uso de aluguel de livro para um cliente
    {
        var dbContext = new BibliotecaDbContext();

        var book = dbContext.Books.FirstOrDefault(b => b.Id == bookId);          // Busca o livro pelo identificador no banco de dados

        if (book is null)
        {
            throw new NotFoundException("Livro não encontrado.");
        }

        if (book.Status != BookStatus.Livre)
        {
            throw new Exception("Livro não está disponível para empréstimo.");
        }

        book.Status = BookStatus.Emprestado;                                // Atualiza o status do livro para Empréstimo

        var history = new RentalHistory                                     // Cria uma instância do histórico de aluguel
        {
            ClientId = clientId,                                            // Define o identificador do cliente que alugou o livro
            BookId = bookId,                                                // Define o identificador do livro alugado
            RentalDate = DateTime.Now                                       // Define a data do aluguel como a data atual
        };

        dbContext.RentalHistories.Add(history);                             // Adiciona o histórico de aluguel ao contexto do banco de dados

        dbContext.SaveChanges();
    }
}

// Caso de Uso de Devolução de Livro - Faz a devolução de um livro, atualizando o status do livro no banco de dados

public class ReturnBookUseCase
{
    public void Execute(Guid bookId)
    {
        var dbContext = new BibliotecaDbContext();

        var book = dbContext.Books.FirstOrDefault(b => b.Id == bookId);          // Busca o livro pelo identificador no banco de dados

        if (book is null)
        {
            throw new NotFoundException("Livro não encontrado.");
        }

        book.Status = BookStatus.Devolvido;                                     // Atualiza o status do livro para Devolvido

        var history = dbContext.RentalHistories.FirstOrDefault(h => h.BookId == bookId && h.ReturnDate == null);   // Busca o histórico de aluguel do livro que ainda não foi devolvido

        if (history is not null)
        {
            history.ReturnDate = DateTime.Now;                                  // Atualiza a data de devolução no histórico de aluguel
        }

        dbContext.SaveChanges();                                                // Salva as alterações no banco de dados
    }
}

// Validação - Faz a validação dos dados de requisição para cadastro de autor

public class RegisterAuthorValidator : AbstractValidator<RequestAuthorJson>         // Validador para o caso de uso de cadastro de autor
{
    public RegisterAuthorValidator()                                                // Construtor do validador
    {
        RuleFor(author => author.Name).NotEmpty().WithMessage("O nome do autor é obrigatório.");            // Valida se o nome do autor não está vazio
    }
}

// Exceção - Faz a representação de uma exceção lançada quando um recurso não é encontrado

public class NotFoundException : BibliotecaException                  // Exceção lançada quando um recurso não é encontrado
{
    public NotFoundException(string message) : base (message)         // Construtor da exceção que recebe uma mensagem de erro
    {
    }
}

// Busca Autor - Faz a busca de um autor no banco de dados pelo identificador

public class GetAuthorByIdUseCase
{
    public ResponseAuthorJson Execute(Guid id)                         // Executa o caso de uso de busca de autor pelo identificador
    {
        var dbContext = new BibliotecaDbContext();            // Cria uma instância do contexto do banco de dados

        var author = AuthorService.GetAuthorById(dbContext, id);      // Busca o autor pelo identificador no banco de dados

        return new ResponseAuthorJson                                 // Retorna a resposta com os dados do autor encontrado
        {
            Id = author.Id,
            Name = author.Name
        };
    }
}

// Atualização - Faz a atualização dos dados de um autor no banco de dados pelo identificador

public class UpdateAuthorUseCase
{
    public void Execute(Guid id,RequestAuthorJson request)                  // Executa o caso de uso de atualização de autor
    {
        var dbContext = new BibliotecaDbContext();

        var author = AuthorService.GetAuthorById(dbContext, id);            // Busca o autor pelo identificador no banco de dados

        author.Name = request.Name;                                         // Atualiza o nome do autor com o valor fornecido na requisição

        dbContext.SaveChanges();                                            // Salva as alterações no banco de dados
    }
}

// Exclusão - Faz a remoção de um autor do banco de dados pelo identificador

public class DeleteAuthorUseCase
{
    public void Execute(Guid id)
    {
        var dbContext = new BibliotecaDbContext();

        var author = AuthorService.GetAuthorById(dbContext,id);          // Busca o autor pelo identificador no banco de dados

        dbContext.Authors.Remove(author);                                // Remove o autor do banco de dados

        dbContext.SaveChanges();
    }
}

// Serviço de Autor - Faz a representação de métodos auxiliares para operações relacionadas a autores, como busca pelo identificador

public static class AuthorService
{
    public static Author GetAuthorById(BibliotecaDbContext dbContext,Guid id)            // Busca um autor pelo identificador no banco de dados
    {
        var author = dbContext.Authors.FirstOrDefault(a => a.Id == id);                  // Busca o autor pelo identificador no banco de dados

        if (author is null)
        {
            throw new NotFoundException("Autor não encontrado.");                        // Lança uma exceção caso o autor não seja encontrado no banco de dados
        }

        return author;                              // Retorna o autor encontrado no banco de dados
    }
}

// Listar livros - Faz a listagem de todos os livros cadastrados no banco de dados

public class ListBooksUseCase
{
    public List<ResponseBookJson> Execute()
    {
        var dbContext = new BibliotecaDbContext();                           // Cria uma instância do contexto do banco de dados

        return dbContext.Books.Select(book => new ResponseBookJson
        {
            Id = book.Id,
            Title = book.Title,
            Price = book.Price
        }).ToList();
    }
}

// Buscar livros - Faz a busca de um livro pelo seu identificador no banco de dados

public class GetBookByIdUseCase
{
    public ResponseBookJson Execute(Guid id)                          // Executa o caso de uso de busca de um livro pelo seu identificador
    {
        var dbContext = new BibliotecaDbContext();

        var book = dbContext.Books.FirstOrDefault(b => b.Id == id);                  // Busca o livro pelo identificador no banco de dados

        if (book is null)
        {
            throw new NotFoundException("Livro não encontrado.");                        // Lança uma exceção caso o livro não seja encontrado no banco de dados
        }
        
        return new ResponseBookJson
        {
            Id = book.Id,
            Title = book.Title,
            Price = book.Price
        };
    }
}

// Atualiza livro - Faz a atualização dos dados de um livro no banco de dados

public class UpdateBookUseCase
{
    public void Execute(Guid id, RequestBookJson request)
    {
        var dbContext = new BibliotecaDbContext();

        var book = dbContext.Books.FirstOrDefault(b => b.Id == id);                  // Busca o livro pelo identificador no banco de dados

        if (book is null)
        {
            throw new NotFoundException("Livro não encontrado.");                        // Lança uma exceção caso o livro não seja encontrado no banco de dados
        }

        book.Title = request.Title;                                                   // Atualiza o título do livro
        book.Price = request.Price;                                                   // Atualiza o preço do livro

        dbContext.SaveChanges();                                                      // Salva as alterações no banco de dados
    }
}

// Excluir livro - Faz a exclusão de um livro do banco de dados

public class DeleteBookUseCase
{
    public void Execute(Guid id)
    {
        var dbContext = new BibliotecaDbContext();

        var book = dbContext.Books.FirstOrDefault(b => b.Id == id);                  // Busca o livro pelo identificador no banco de dados

        if (book is null)
        {
            throw new NotFoundException("Livro não encontrado.");                        // Lança uma exceção caso o livro não seja encontrado no banco de dados
        }

        dbContext.Books.Remove(book);                                                // Remove o livro do banco de dados

        dbContext.SaveChanges();                                                     // Salva as alterações no banco de dados
    }
}

// Validador de Livro - Faz a validação dos dados de um livro antes do cadastro

public class RegisterBookValidator : AbstractValidator<RequestBookJson>           // Faz a validação dos dados de um livro antes do cadastro
{
    public RegisterBookValidator()
    {
        RuleFor(book => book.Title).NotEmpty();                         // Valida se o título do livro não está vazio

        RuleFor(book => book.Price).GreaterThan(0).WithMessage("O preço do livro deve ser maior que zero.");       // Valida se o preço do livro é maior que zero
    }
}
