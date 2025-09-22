API Cadastro de Clientes


API em .NET  para gerenciar clientes, permitindo criar, ler, atualizar e deletar registros. Utiliza Entity Framework Core para persistência de dados e segue arquitetura Controller → Service → Repository/DbContext.

Tecnologias

.NET 9

C#

Entity Framework Core

MySQL

Endpoints

GET	/api/clientes	Lista todos os clientes

GET	/api/clientes/{id}	Busca um cliente por ID

POST	/api/clientes	Cria um novo cliente

PUT	/api/clientes/{id}	Atualiza um cliente existente

DELETE	/api/clientes/{id}	Remove um cliente
