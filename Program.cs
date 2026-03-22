namespace OrganizadordeTarefasDomesticas.Models;
class Program
{
     public static void Main()
    {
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
    }
}