using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OrganizadordeTarefasDomesticas.Models
{

    
    public class Usuario
    {
    public Guid Id { get; private set; }
    public string Nome { get; private set; }
    public string Email { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime DataCriacao{get; private set;}
    
   
    
    public Usuario(string nome, string email)
    {
        ValidarNome(nome);
        ValidarEmail(email);

        Id = Guid.NewGuid();
        Nome = nome.Trim();
        Email = email.Trim().ToLower();
        Ativo = true;
        DataCriacao = DateTime.UtcNow;
    }


    // ✏️ Atualizar Nome
    public void AtualizarNome(string novoNome)
    {
        ValidarNome(novoNome);

        if (Nome == novoNome.Trim())
            throw new InvalidOperationException("O nome informado é igual ao atual.");

        Nome = novoNome.Trim();
    }
    // ✉️ Atualizar Email
    public void AtualizarEmail(string novoEmail)
        {
            
          ValidarEmail(novoEmail);

          if (Email == novoEmail.Trim())
              throw new InvalidOperationException("O Email informado é igual ao atual");
              Email = novoEmail.Trim();
          

        }

        // 🔓 Ativar usuário
    public void Ativar()
    {
        if (Ativo)
            throw new InvalidOperationException("O usuário já está ativo.");

        Ativo = true;
    }

    public void Desativar()
     {
            
        if(!Ativo)
           throw new InvalidOperationException("O usuário já está desativado");
           Ativo = false;
             
     }

      // 🔎 Métodos privados de validação


      private void ValidarNome(string nome)
    {

      if(string.IsNullOrWhiteSpace(nome))
        throw new ArgumentException("O nome não pode ser vazio.");

      if(nome.Trim().Length < 3 )
      throw new ArgumentException("O nome deve ter pelo menos 3 caracteres.");


            
    }

    private void ValidarEmail(string email)
    {

        if(string.IsNullOrWhiteSpace(email))
         throw new ArgumentException("O email não pode ser vazio.");


         if (!email.Contains("@") || !email.Contains("."))
         throw new ArgumentException(" Email Iválido"); 

    }

    
    }


}