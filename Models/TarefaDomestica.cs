using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrganizadordeTarefasDomesticas.Models
{

  public class TarefaDomestica
  {

    public Guid Id { get; private set; }
    public string Titulo { get; private set; }
    public string Descricao { get; private set; }
    public string Categoria { get; private set; }
    public string Prioridade { get; private set; }
    public string Status { get; private set; }
    public Usuario Responsavel { get; private set; }
    public DateTime DataCriacao { get; private set; }
    public DateTime? DataVencimento { get; private set; }
    public DateTime? DataConclusao { get; private set; }
    public bool Excluida { get; private set; }
    public bool Concluida { get; private set; }
   

    public TarefaDomestica(
        
        string titulo,
        string descricao,
        string categoria,
        string prioridade,
        Usuario responsavel,
        DateTime? dataVencimento)
    {
        ValidarTitulo(titulo);
        ValidarDataVencimento(dataVencimento);
        ValidarResponsavel(responsavel);

        Id = Guid.NewGuid();
        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();
        Categoria = categoria;
        Prioridade = prioridade;
        Responsavel = responsavel;
        DataCriacao = DateTime.UtcNow;
        DataVencimento = dataVencimento;
        Status = "Pendente";
        Excluida = false;
    }

    // ---------------------------
    // Atualizar detalhes
    // ---------------------------
    public void AtualizarDetalhes(
        string titulo,
        string descricao,
        string categoria,
        string prioridade,
        DateTime? dataVencimento)
    {
        if (Excluida)
            throw new InvalidOperationException("Não é possível alterar uma tarefa excluída.");

        ValidarTitulo(titulo);
        ValidarDataVencimento(dataVencimento);

        Titulo = titulo.Trim();
        Descricao = descricao?.Trim();
        Categoria = categoria;
        Prioridade = prioridade;
        DataVencimento = dataVencimento;
    }
    public Guid? ResponsavelId { get; private set; }

public void DefinirResponsavel(Guid usuarioId)
{
    ResponsavelId = usuarioId;
}

    // ---------------------------
    // Atribuir responsável
    // ---------------------------
    public void AtribuirResponsavel(Usuario usuario)
    {
        if (Excluida)
            throw new InvalidOperationException("Não é possível atribuir responsável a uma tarefa excluída.");

        ValidarResponsavel(usuario);

        Responsavel = usuario;
    }

    // ---------------------------
    // Iniciar tarefa
    // ---------------------------
    public void Iniciar()
    {
        if (Excluida)
            throw new InvalidOperationException("Tarefa excluída não pode ser iniciada.");

        if (Status != "Pendente")
            throw new InvalidOperationException("Apenas tarefas pendentes podem ser iniciadas.");

        Status = "EmAndamento";
    }

    // ---------------------------
    // Concluir tarefa
    // ---------------------------
    public void Concluir()
    {
        if (Excluida)
            throw new InvalidOperationException("Tarefa excluída não pode ser concluída.");

        if (Status == "Concluida")
            throw new InvalidOperationException("A tarefa já está concluída.");

        Status = "Concluida";
        DataConclusao = DateTime.UtcNow;
    }

    // ---------------------------
    // Reabrir tarefa
    // ---------------------------
    public void Reabrir()
    {
        if (Excluida)
            throw new InvalidOperationException("Tarefa excluída não pode ser reaberta.");

        if (Status != "Concluida")
            throw new InvalidOperationException("Somente tarefas concluídas podem ser reabertas.");

        Status = "Pendente";
        DataConclusao = null;
    }

    // ---------------------------
    // Marcar como excluída
    // ---------------------------
    public void MarcarComoExcluida()
    {
        if (Excluida)
            throw new InvalidOperationException("A tarefa já está excluída.");

        Excluida = true;
    }

    // ---------------------------
    // Verificar se está vencida
    // ---------------------------
    public bool EstaVencida()
    {
        if (Excluida)
            return false;

        return Status != "Concluida" && DateTime.UtcNow > DataVencimento;
    }

    // ---------------------------
    // Métodos privados de validação
    // ---------------------------
    private void ValidarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("O título não pode ser vazio.");

        if (titulo.Trim().Length < 3)
            throw new ArgumentException("O título deve ter pelo menos 3 caracteres.");
    }

   private void ValidarDataVencimento(DateTime? dataVencimento)
{
    if (dataVencimento.HasValue && dataVencimento.Value < DateTime.Now)
        throw new Exception("Data de vencimento não pode ser no passado");
}

    private void ValidarResponsavel(Usuario usuario)
    {
        if (usuario == null)
            throw new ArgumentException("Responsável inválido.");

        if (!usuario.Ativo)
            throw new InvalidOperationException("Não é possível atribuir tarefa a usuário inativo.");
    }
}
}

  