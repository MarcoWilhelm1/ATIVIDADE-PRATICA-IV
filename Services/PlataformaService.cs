using PlataformaCursos.Cursos;
using PlataformaCursos.Models;
using PlataformaCursos.Pagamentos;

namespace PlataformaCursos.Services;

public class PlataformaService
{
    public List<Aluno> Alunos { get; } = [];
    public List<Curso> Cursos { get; } = [];
    public List<Matricula> Matriculas { get; } = [];

    private int _proximoIdMatricula = 1;

    public void CadastrarAluno(Aluno aluno) => Alunos.Add(aluno);
    public void CadastrarCurso(Curso curso) => Cursos.Add(curso);

    public Matricula Matricular(Aluno aluno, Curso curso, IPagamento? pagamento = null)
    {
        if (Matriculas.Any(m => m.Aluno.Id == aluno.Id && m.Curso.Id == curso.Id))
            throw new InvalidOperationException("Aluno já matriculado neste curso.");

        var matricula = Matricula.CriarComPagamento(_proximoIdMatricula++, aluno, curso, pagamento);
        Matriculas.Add(matricula);
        return matricula;
    }

    public void RegistrarProgresso(Matricula matricula, int aulaId)
    {
        matricula.ConcluirAula(aulaId);
    }

    public List<Matricula> ObterMatriculasDoAluno(Aluno aluno) =>
        Matriculas.Where(m => m.Aluno.Id == aluno.Id).ToList();
}
