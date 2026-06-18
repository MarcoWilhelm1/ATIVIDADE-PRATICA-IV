namespace PlataformaCursos.Pagamentos;

public interface IPagamento
{
    string Metodo { get; }
    bool Processar(decimal valor);
}
