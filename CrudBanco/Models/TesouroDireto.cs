public class TesouroDireto : Investimento, IResgatavel
{
    public TesouroDireto(int codigo, decimal valorAplicado)
        : base(codigo, valorAplicado)
    {
    }
    public override void AplicarRendimento()
    {
        ValorAplicado += ValorAplicado * 0.008m;
    }

    public bool Resgatar(decimal valor)
    {
        if (ValorAplicado >= valor && valor > 0)
        {
            ValorAplicado -= valor;
            return true;
        }

        return false;
    }
}