public abstract class Investimento
{
    public int Codigo { get; private set; }
    public decimal ValorAplicado { get; protected set; }

    public Investimento(int codigo, decimal valorAplicado)
    {
        if (codigo <= 0)
        {
            throw new ArgumentException("O código do investimento deve ser maior que zero.");
        }

        if (valorAplicado <= 0)
        {
            throw new ArgumentException("O valor aplicado deve ser maior que zero.");
        }

        Codigo = codigo;
        ValorAplicado = valorAplicado;
    }
    public decimal ConsultarValor()
    {
        return ValorAplicado;
    }

    public abstract void AplicarRendimento();
}