namespace PlataformaCursos.Cursos;

public class CursoGratuito : Curso
{
    public override string Tipo => "Gratuito";

    public CursoGratuito(int id, string nome, string descricao)
        : base(id, nome, descricao) { }

    public override decimal ObterPreco() => 0m;
    public override bool RequerPagamento() => false;
}
