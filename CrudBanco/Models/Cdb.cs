public class Cdb : Investimento, IResgatavel
{
    public Cdb(int codigo, decimal valorAplicado)
        : base(codigo, valorAplicado)
    {
    }
    public override void AplicarRendimento()
    {
        ValorAplicado += ValorAplicado * 0.012m;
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