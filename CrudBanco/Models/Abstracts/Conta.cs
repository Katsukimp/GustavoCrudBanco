public abstract class Conta
{
    public int Numero { get; }
    public decimal Saldo { get; protected set; }

    public Conta(int numero, decimal saldo)
    {
        if (saldo < 0)
        {
            throw new ArgumentException("O saldo não pode ser negativo.");
        }

        if (numero <= 0)
        {
            throw new ArgumentException("O número da conta deve ser maior que zero.");
        }

        Numero = numero;
        Saldo = saldo;

    }

    public bool Depositar(decimal valor)
    {
        if (valor > 0)
        {
            Saldo += valor;
            return true;
        }

        return false;

    }
    public abstract void Sacar(decimal valor);

    public bool Debitar(decimal valor)
    {
        if (valor > 0 && Saldo >= valor)
        {
            Saldo -= valor;
            return true;
        }

        return false;
    }

}