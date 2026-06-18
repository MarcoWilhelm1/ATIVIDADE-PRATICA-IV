using PlataformaCursos.Cursos;
using PlataformaCursos.Pagamentos;

namespace PlataformaCursos.Models;

public class Matricula
{
    public int Id { get; }
    public Aluno Aluno { get; }
    public Curso Curso { get; }
    public DateTime DataMatricula { get; }
    public HashSet<int> AulasConcluidas { get; } = [];

    public Matricula(int id, Aluno aluno, Curso curso)
    {
        Id = id;
        Aluno = aluno;
        Curso = curso;
        DataMatricula = DateTime.Now;
        aluno.Matriculas.Add(this);
    }

    public double CalcularProgresso()
    {
        if (Curso.Aulas.Count == 0) return 0;
        return (double)AulasConcluidas.Count / Curso.Aulas.Count * 100;
    }

    public void ConcluirAula(int aulaId)
    {
        if (!Curso.Aulas.Any(a => a.Id == aulaId))
            throw new InvalidOperationException("Aula não pertence a este curso.");

        AulasConcluidas.Add(aulaId);
    }

    public bool EstaConcluida() =>
        Curso.Aulas.Count > 0 && AulasConcluidas.Count == Curso.Aulas.Count;

    public static Matricula CriarComPagamento(int id, Aluno aluno, Curso curso, IPagamento? pagamento)
    {
        if (curso.RequerPagamento())
        {
            if (pagamento is null)
                throw new InvalidOperationException("Curso pago requer um método de pagamento.");

            if (!pagamento.Processar(curso.ObterPreco()))
                throw new InvalidOperationException("Pagamento recusado.");
        }

        return new Matricula(id, aluno, curso);
    }
}
