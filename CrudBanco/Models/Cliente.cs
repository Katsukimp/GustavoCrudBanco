public class Cliente : Pessoa
{
    public List<Conta> Contas { get; private set; } = new();
    public List<Investimento> Investimentos { get; private set; } = new();

    public Cliente(string nome, string cpf)
        : base(nome, cpf)
    {

    }
    public void AdicionarConta(Conta conta) => Contas.Add(conta);
    public Conta? BuscarConta(int numero)
    {
        foreach (Conta conta in Contas)
            if (conta.Numero == numero)
                return conta;

        return null;
    }

    public void AdicionarInvestimento(Investimento investimento) => Investimentos.Add(investimento);

    public Investimento? BuscarInvestimento(int numero)
    {
        foreach (Investimento investimento in Investimentos)
            if (investimento.Codigo == numero)
                return investimento;
        return null;
    }
    public bool RemoverInvestimento(int codigo)
    {
        var investimento = BuscarInvestimento(codigo);

        if (investimento != null && investimento.ValorAplicado == 0)
        {
            Investimentos.Remove(investimento);
            return true;
        }

        return false;
    }
}