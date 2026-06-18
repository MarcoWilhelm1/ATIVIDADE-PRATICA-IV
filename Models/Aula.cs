namespace PlataformaCursos.Models;

public class Aula
{
    public int Id { get; }
    public string Titulo { get; }
    public int DuracaoMinutos { get; }

    public Aula(int id, string titulo, int duracaoMinutos)
    {
        Id = id;
        Titulo = titulo;
        DuracaoMinutos = duracaoMinutos;
    }

    public override string ToString() => $"Aula {Id}: {Titulo} ({DuracaoMinutos} min)";
}
