public class ContaCorrente : Conta
{
    public ContaCorrente(int numero, decimal saldo)
        : base(numero, saldo)
    {
    }

    public override void Sacar(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("O valor do saque deve ser maior que zero.");

        if (Saldo < valor + 5)
            throw new SaldoInsuficienteException("Saldo insuficiente para realizar o saque incluindo a taxa de R$5,00.");

        Saldo -= valor + 5;
    }
}