namespace PlataformaCursos.Pagamentos;

public class PagamentoPix : IPagamento
{
    public string Metodo => "Pix";
    public string ChavePix { get; }

    public PagamentoPix(string chavePix)
    {
        ChavePix = chavePix;
    }

    public bool Processar(decimal valor)
    {
        Console.WriteLine($"  Pagamento de R$ {valor:F2} confirmado via Pix (chave: {ChavePix}).");
        return true;
    }
}
