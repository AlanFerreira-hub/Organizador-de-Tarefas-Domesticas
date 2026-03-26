🏠 Organizador de Tarefas Domésticas

Sistema simples de gerenciamento de tarefas domésticas desenvolvido em C#, utilizando conceitos de Programação Orientada a Objetos (POO) e boas práticas de modelagem de domínio.

📌 Objetivo do Projeto

Este projeto tem como objetivo simular um sistema responsável por:

👤 Cadastro de usuários

📝 Criação e gerenciamento de tarefas domésticas

🔄 Controle de status das tarefas

📅 Controle de vencimento

✅ Conclusão e reabertura de tarefas

❌ Exclusão de tarefas

O foco principal é a modelagem correta das entidades, aplicando encapsulamento, validações e regras de negócio dentro das classes.


🧱 Estrutura do Projeto

O projeto está organizado dentro do namespace:

OrganizadordeTarefasDomesticas.Models

Contém as seguintes classes principais:

Usuario

TarefaDomestica

SistemaTarefas

Program


👤 Classe Usuario

Representa um usuário do sistema.

📌 Propriedades
Guid Id
string Nome
string Email
bool Ativo
DateTime DataCriacao

🔐 Regras Importantes

Nome deve ter no mínimo 3 caracteres.

Email deve conter @ e ..

Usuário é criado como ativo por padrão.

Data de criação usa DateTime.UtcNow.


⚙️ Comportamentos
✏️ Atualizar Nome

Valida se:

Não é vazio

Não é igual ao nome atual

✉️ Atualizar Email

Valida se:

Não é vazio

Formato válido

Diferente do atual

🔓 Ativar / Desativar

Controla o estado do usuário evitando ações inválidas:

Não permite ativar se já estiver ativo

Não permite desativar se já estiver desativado



📝 Classe TarefaDomestica

Representa uma tarefa doméstica do sistema.

📌 Propriedades
Guid Id
string Titulo
string Descricao
string Categoria
string Prioridade
string Status
Usuario Responsavel
Guid? ResponsavelId
DateTime DataCriacao
DateTime? DataVencimento
DateTime? DataConclusao
bool Excluida
bool Concluida

📊 Status possíveis

Pendente

EmAndamento

Concluida


⚙️ Regras de Negócio
✅ Criação

Título obrigatório (mínimo 3 caracteres)

Data de vencimento não pode ser no passado

Responsável deve existir e estar ativo

Status inicial é Pendente


🔄 Atualizar Detalhes

Não permite atualizar se:

A tarefa estiver excluída

👤 Atribuir Responsável

Usuário não pode ser nulo

Usuário precisa estar ativo

Tarefa não pode estar excluída


▶️ Iniciar Tarefa

Só pode iniciar se:

Status = Pendente

Não estiver excluída


✅ Concluir Tarefa

Não pode estar excluída

Não pode já estar concluída

Define DataConclusao

Atualiza status para Concluida


🔁 Reabrir Tarefa

Só tarefas concluídas podem ser reabertas

Status volta para Pendente

Remove data de conclusão


❌ Marcar Como Excluída

Realiza exclusão lógica (soft delete).

⏰ Verificar se está vencida

Uma tarefa está vencida se:

Status != "Concluida" && DateTime.UtcNow > DataVencimento



🏢 Classe SistemaTarefas

Simula a camada de aplicação do sistema.

Gerencia:

Lista de usuários

Lista de tarefas

Utiliza listas em memória:

private List<Usuario> ListaDeUsuarios
private List<TarefaDomestica> ListaDeTarefas

👤 Métodos de Usuário

CriarUsuario

ListarUsuarios

BuscarUsuarioPorId


📝 Métodos de Tarefa

CriarTarefa

ListarTarefas

BuscarTarefaPorId

AtualizarTarefa

ConcluirTarefa

ExcluirTarefa

ListarTarefasVencidas

ListarPorResponsavel


🚀 Classe Program

Classe principal que executa o sistema.

Fluxo executado:
var sistema = new SistemaTarefas();

var usuario = sistema.CriarUsuario("Alan", "alan@email.com");

var tarefa = sistema.CriarTarefa(
    "Lavar o carro",
    "Lavar e aspirar",
    "Casa",
    "Alta",
    usuario.Id,
    DateTime.Now.AddDays(1));

tarefa.DefinirResponsavel(usuario.Id);

sistema.ConcluirTarefa(tarefa.Id);

Console.WriteLine("Projeto executado com sucesso!");


🧠 Conceitos Aplicados

✔️ Encapsulamento
✔️ Validações no domínio
✔️ Regras de negócio protegidas
✔️ Uso de Guid como identificador
✔️ Soft delete
✔️ Métodos ricos (comportamento dentro da entidade)
✔️ Separação de responsabilidades
