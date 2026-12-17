# Introdução ao C#, .NET e APIs

Anotações sobre a linguagem C#, a plataforma .NET, conceitos de Programação Orientada a Objetos (POO) e criação de APIs.

---

## C#

Linguagem de alto nível, o que significa que a sintaxe utilizada para desenvolver é muito mais próxima da linguagem humana do que da linguagem de máquina.

### Objetivos
1. Ser simples.
2. Ser moderna.
3. Ser econômica.
4. Ser flexível.
5. Ser mais organizada.

### Tipos de linguagem C
* **C++:** Dá suporte à orientação a objetos.
* **C#:** Completamente orientada a objetos.

### Orientação a Objetos
Faz com que o código seja mais fácil de manter, compartilhar e reutilizar.

### Linguagem tipada
Necessita da declaração dos tipos das variáveis, e o compilador confere essas informações antes da execução.

---

## .NET

O **.NET** é uma plataforma que possui um conjunto de classes e bibliotecas prontas para serem utilizadas no desenvolvimento.

---

## POO (Programação Orientada a Objetos)

### Herança
Diz respeito à reutilização de código, permitindo a criação de uma hierarquia de classes.

```csharp
public class Carro : Veiculo
{

}

```

Todos os atributos e métodos acessíveis da classe `Veiculo` poderão ser utilizados na classe `Carro`.

### Encapsulamento

Conceito que visa controlar o acesso tanto dos atributos (dados) quanto dos comportamentos (métodos), através da definição de modificadores de acesso:

**Para classes/projetos:**

| Modificador | Descrição |
| --- | --- |
| `public` | Público: qualquer classe pode instanciar, acessar ou modificar, mesmo de outro projeto. |
| `internal` | Interno: acessível apenas por classes que pertencem ao mesmo projeto. |

**Para métodos e dados:**

| Modificador | Descrição |
| --- | --- |
| `private` | Privado: apenas a própria classe consegue acessar o dado ou método. |
| `protected` | Protegido: somente a classe que definiu o método/dado e suas classes filhas podem enxergar e utilizar. |

### Abstração

Foca em analisar o essencial para um objeto, sem se preocupar com detalhes internos. Permite forçar todas as classes filhas da classe base a implementar um determinado método.

### Polimorfismo

Significa "várias formas" (permite que métodos com o mesmo nome tenham comportamentos diferentes dependendo da classe).

> **Atenção:** Podem ser criados diversos projetos que tenham acesso um ao outro, **desde que** não tenham dependências cíclicas (ou seja, não podem fazer referência mútua entre si).

---

## API (Interface de Programação de Aplicação)

Comunica-se recebendo requisições (chamadas) e devolvendo respostas para outros softwares que a chamaram.

### Interoperabilidade

A API não se importa com a linguagem de programação de quem a chama.

### Interface / Contrato

1. **Como será feita a comunicação?**
Através do **HTTP**, um protocolo de comunicação.
2. **Em qual formato os dados serão recebidos e devolvidos?**
Normalmente no formato **JSON**.
3. **Como acessar as funcionalidades?**
Cada funcionalidade é um recurso chamado de **endpoint**. Cada endpoint possui uma URL (link):
```text
[https://meuprojeto.com.br/api/devices](https://meuprojeto.com.br/api/devices)

```


O protocolo HTTP exige que toda chamada a uma URL passe um método.

### Métodos HTTP

Exemplo de base URL: `https://meuprojeto.com.br/api/users`

| Método | Ação |
| --- | --- |
| `POST` | Criar um novo recurso (ex: criando uma pessoa) |
| `PUT` | Atualizar dados existentes |
| `DELETE` | Deletar um recurso (ex: deletar uma pessoa) |
| `GET` | Recuperar/buscar dados |

---

## Estrutura de um Projeto API em .NET

### Arquivos de Configuração

* **`appsettings.json`:** Define credenciais e configurações globais. Qualquer alteração feita aqui será refletida em todos os ambientes. Caso seja colocado em `appsettings.Development.json`, só será executado no ambiente de desenvolvimento (*Development*).
* **`launchSettings.json`:** Define o ambiente de execução e fica localizado dentro da pasta `Properties`.

### Organização do Código

* **Properties:** Uma organização/agrupamento de configurações de um determinado contexto.
* **Controller:** Responsável por agrupar os *endpoints*.
* **Namespace:** Nome e caminho onde o arquivo/API está localizado.
```csharp
namespace ProjetoAPI.Teste.Ola;

```


Dentro de `Ola` estará a classe correspondente àquele arquivo.
* **Using:** Utilizado para importar e usar uma classe de outro namespace/biblioteca. Se a classe estiver no mesmo namespace, não é necessário declarar o `using`.
```csharp
using Microsoft.AspNetCore.Mvc;

namespace ProjetoAPI.Teste.Ola;

```
