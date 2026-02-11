using System;

public class AgendaTelefonica
{
    private Dictionary<string, string> contatos = new Dictionary<string, string>();

    public void Inserir(string nome, string numero)
    {
        contatos[nome] = numero;
    }

    public string BuscarNumero(string nome)
    {
        return contatos.ContainsKey(nome)
            ? contatos[nome]
            : "Não encontrado.";
    }

    public void Remover(string nome)
    {
        if (contatos.Remove(nome))
            Console.WriteLine("Removido com sucesso");
        else
            Console.WriteLine("Não encontrado");
    }

    public int Tamanho()
    {
        return contatos.count;
    }

    public void listarcontatos()
    {
        foreach (var contato in contatos)
        {
            Console.WriteLine($"Nome: {contato.key} | Número: {contato.Value}";
        }
    }

}

class program
{
    static void Main(string[] args)
    {
        AgendaTelefonica agenda = new AgendaTelefonica();

        agenda.Inserir(
    }
}