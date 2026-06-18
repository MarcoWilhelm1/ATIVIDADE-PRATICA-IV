namespace PlataformaCursos.Models;

public class Aluno
{
    public int Id { get; }
    public string Nome { get; }
    public string Email { get; }
    public List<Matricula> Matriculas { get; } = [];

    public Aluno(int id, string nome, string email)
    {
        Id = id;
        Nome = nome;
        Email = email;
    }

    public override string ToString() => $"{Nome} ({Email})";
}
