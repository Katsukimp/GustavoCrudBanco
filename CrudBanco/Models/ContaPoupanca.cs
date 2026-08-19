public class ContaPoupanca : Conta
{
    public ContaPoupanca(int numero, decimal saldo)
        : base(numero, saldo)
    {
    }
    public override void Sacar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        if (Saldo < valor)
            throw new SaldoInsuficienteException("Saldo insuficiente para realizar o saque.");

        Saldo -= valor;
    }
}