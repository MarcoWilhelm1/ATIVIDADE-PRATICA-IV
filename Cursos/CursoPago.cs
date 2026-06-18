namespace PlataformaCursos.Cursos;

public class CursoPago : Curso
{
    public decimal Preco { get; }

    public override string Tipo => "Pago";

    public CursoPago(int id, string nome, string descricao, decimal preco)
        : base(id, nome, descricao)
    {
        Preco = preco;
    }

    public override decimal ObterPreco() => Preco;
    public override bool RequerPagamento() => true;
}
