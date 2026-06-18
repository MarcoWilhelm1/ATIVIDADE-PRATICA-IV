using PlataformaCursos.Models;

namespace PlataformaCursos.Cursos;

public abstract class Curso
{
    public int Id { get; }
    public string Nome { get; }
    public string Descricao { get; }
    public List<Aula> Aulas { get; } = [];

    protected Curso(int id, string nome, string descricao)
    {
        Id = id;
        Nome = nome;
        Descricao = descricao;
    }

    public abstract string Tipo { get; }
    public abstract decimal ObterPreco();
    public abstract bool RequerPagamento();

    public void AdicionarAula(Aula aula) => Aulas.Add(aula);

    public override string ToString() => $"[{Tipo}] {Nome} - {Aulas.Count} aula(s)";
}
