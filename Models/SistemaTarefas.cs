using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrganizadordeTarefasDomesticas.Models
{



    public class SistemaTarefas
{
    private List<TarefaDomestica> ListaDeTarefas = new();
    private List<Usuario> ListaDeUsuarios = new();

    // -------------------
    // USUÁRIOS
    // -------------------

    public Usuario CriarUsuario(string nome, string email)
    {
        var usuario = new Usuario(nome, email);
        ListaDeUsuarios.Add(usuario);
        return usuario;
    }

    public List<Usuario> ListarUsuarios()
    {
        return ListaDeUsuarios.ToList();
    }

    public Usuario BuscarUsuarioPorId(Guid id)
    {
        return ListaDeUsuarios.FirstOrDefault(u => u.Id == id);
    }

    // -------------------
    // TAREFAS
    // -------------------

    public TarefaDomestica CriarTarefa(
        string titulo,
        string descricao,
        string categoria,
        string prioridade,
        Guid usuarioId,
        DateTime? dataVencimento)
    {
        var usuario = BuscarUsuarioPorId(usuarioId);

        if (usuario == null)
        throw new Exception("Usuário não encontrado");

       
        var tarefa = new TarefaDomestica(
            titulo,
            descricao,
            categoria,
            prioridade,
            usuario,
            dataVencimento);

        ListaDeTarefas.Add(tarefa);
        return tarefa;
    }

    public List<TarefaDomestica> ListarTarefas()
    {
        return ListaDeTarefas.ToList();
    }

    public TarefaDomestica BuscarTarefaPorId(Guid id)
    {
        return ListaDeTarefas.FirstOrDefault(t => t.Id == id);
    }

    public void AtualizarTarefa(
        Guid id,
        string titulo,
        string descricao,
        string categoria,
        string prioridade,
        DateTime? dataVencimento)
    {
        var tarefa = BuscarTarefaPorId(id);

        if (tarefa == null)
            throw new Exception("Tarefa não encontrada");

        tarefa.AtualizarDetalhes(
            titulo,
            descricao,
            categoria,
            prioridade,
            dataVencimento);
    }

    public void ConcluirTarefa(Guid id)
    {
        var tarefa = BuscarTarefaPorId(id);

        if (tarefa == null)
            throw new Exception("Tarefa não encontrada");

        tarefa.Concluir();
    }

    public void ExcluirTarefa(Guid id)
    {
        var tarefa = BuscarTarefaPorId(id);

        if (tarefa == null)
            throw new Exception("Tarefa não encontrada");

        ListaDeTarefas.Remove(tarefa);
    }

    public List<TarefaDomestica> ListarTarefasVencidas()
    {
        return ListaDeTarefas
            .Where(t => t.DataVencimento < DateTime.Now && !t.Concluida)
            .ToList();
    }

    public List<TarefaDomestica> ListarPorResponsavel(Guid usuarioId)
    {
        return ListaDeTarefas
            .Where(t => t.ResponsavelId == usuarioId)
            .ToList();
    }
}


}















































































    // public class SistemaTarefas
    // {
        
    //    // 📌 Armazenamento em memória
    //    // Como não existe banco de dados:
    //    // Estamos usando listas
    //    // Tudo fica em memória
    //    // Funciona enquanto a aplicação estiver rodando
    // private readonly List<Usuario> ListaDeUsuarios = new();
    // private readonly List<TarefaDomestica> ListaDeTarefas = new();

    // // ==============================
    // // 👤 USUÁRIOS
    // // ==============================
    //  // O var é usado para evitar repetição de tipo
    //  // O uso do var é recomendado quando o tipo do lado direito é bem óbvio 
    //  // ToList: Converte uma coleção enumerável (IEnumerable) em uma List. Executa o filtro (Where), Percorre todos os elementos, Cria uma nova List<T> e Copia os resultados para dentro dela.
    //  // Where(): Ele retorna uma coleçao enumeravel.
    // public Usuario CriarUsuario(string nome, string email)
    // {
    //     var usuario = new Usuario(nome, email);
    //     ListaDeUsuarios.Add(usuario);
    //     return usuario;
    // }

    // public List<Usuario> ListarUsuarios()
    // {
    //     return ListaDeUsuarios.ToList();
    // }
    // // FirstOrDefault(...) É um método do LINQ que significa: Retorne o primeiro elemento que atende a condição. Se não existir, retorne o valor padrão.
    // // (u => u.Id == id): Essa parte é uma expressão lambda. Para cada usuário u da lista, verifique se o Id dele é igual ao id informado.
    // // var usuario = ListaDeUsuarios.FirstOrDefault(u => u.Id == id); 

    // public Usuario BuscarUsuarioPorId(Guid id)
    // {
    //     var usuario = ListaDeUsuarios.FirstOrDefault(u => u.Id == id);

    //     if (usuario == null)
    //         throw new Exception("Usuário não encontrado.");

    //     return usuario;
    // }


    // // ==============================
    // // 📋 TAREFAS
    // // ==============================

    // public TarefaDomestica CriarTarefa(
    //     string titulo,
    //     string descricao,
    //     string categoria,
    //     string prioridade,
    //     DateTime? dataVencimento)
    // {
    //     var tarefa = new TarefaDomestica(
    //     titulo,
    //     descricao,
    //     categoria,
    //     prioridade,
    //     dataVencimento);
        
    //     ListaDeTarefas.Add(tarefa);
    //     return tarefa;
    // }

    // // .Where(t => !t.Excluida) Duvida
    // public List<TarefaDomestica> ListarTarefas()
    // {
    //     return ListaDeTarefas
    //         .Where(t => !t.Excluida)
    //         .ToList();
    // }

    // public TarefaDomestica BuscarTarefaPorId(Guid id)
    // {
    //     var tarefa = ListaDeTarefas.FirstOrDefault(t => t.Id == id);

    //     if (tarefa == null)
    //         throw new Exception("Tarefa não encontrada.");

    //     return tarefa;
    // }


    // public void AtualizarTarefa(
    //     Guid id,
    //     string titulo,
    //     string descricao,
    //     string categoria,
    //     string prioridade,
    //     DateTime? dataVencimento)
    // {
    //     var tarefa = BuscarTarefaPorId(id);

    //     tarefa.AtualizarDetalhes( 
    //         titulo,
    //         descricao,
    //         categoria,
    //         prioridade,
    //         dataVencimento);
    // }

    // public void ConcluirTarefa(Guid id)
    // {
    //     var tarefa = BuscarTarefaPorId(id);
    //     tarefa.Concluir();
    // }

    // public void ExcluirTarefa(Guid id)
    // {
    //     var tarefa = BuscarTarefaPorId(id);
    //     tarefa.MarcarComoExcluida();
    // }


    // public List<TarefaDomestica> ListarTarefasVencidas()
    // {
    //     return ListaDeTarefas
    //         .Where(t => !t.Excluida && t.EstaVencida()) // Duvida 
    //         .ToList();
    // }

    
    //    public List<TarefaDomestica> ListarPorResponsavel(Guid usuarioId) // Duvida 
    //  {
    //     return ListaDeTarefas
    //         .Where(t => 
    //             !t.Excluida &&
    //             t.Responsavel != null &&
    //             t.Responsavel.Id == usuarioId)
    //         .ToList();



    //   }


    // }
