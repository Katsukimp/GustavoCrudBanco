public class Banco
{
    public List<Cliente> Clientes { get; private set; } = new();


    public bool CadastrarCliente(Cliente cliente)
    {
        Cliente clienteExistente = BuscarCliente(cliente.Cpf);

        if (clienteExistente != null)
        {
            return false;
        }

        Clientes.Add(cliente);
        return true;
    }

    public Cliente BuscarCliente(string cpf)
    {
        foreach (Cliente cliente in Clientes)
        {
            if (cliente.Cpf == cpf)
            {
                return cliente;
            }
        }
        return null;
    }

    public Conta BuscarConta(int numero)
    {
        foreach (Cliente cliente in Clientes)
        {
            Conta conta = cliente.BuscarConta(numero);

            if (conta != null)
            {
                return conta;
            }
        }

        return null;
    }
    public void ListarClientes()
    {
        int contador = 1;
        foreach (Cliente cliente in Clientes)
        {
            Console.WriteLine($"{contador}º cliente \nNome: {cliente.Nome} \nCpf: {cliente.Cpf} \nContas: {cliente.Contas.Count} \nInvestimentos: {cliente.Investimentos.Count}");
            Console.WriteLine();
            contador++;
        }
    }
}
