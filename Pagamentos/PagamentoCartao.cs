namespace PlataformaCursos.Pagamentos;

public class PagamentoCartao : IPagamento
{
    public string Metodo => "Cartão";
    public string NumeroCartao { get; }

    public PagamentoCartao(string numeroCartao)
    {
        NumeroCartao = numeroCartao;
    }

    public bool Processar(decimal valor)
    {
        Console.WriteLine($"  Pagamento de R$ {valor:F2} aprovado via Cartão (****{NumeroCartao[^4..]}).");
        return true;
    }
}
