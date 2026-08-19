public abstract class Pessoa
{
    public string Nome { get; private set; }
    public string Cpf { get; }

    public Pessoa(string nome, string cpf)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ArgumentException("O nome não pode ser vazio.");
        }

        foreach (char caractere in nome)
        {
            if (!char.IsLetter(caractere) && !char.IsWhiteSpace(caractere))
            {
                throw new ArgumentException("O nome deve conter apenas letras e espaços.");
            }
        }

        if (string.IsNullOrWhiteSpace(cpf))
        {
            throw new ArgumentException("O CPF não pode ser vazio.");
        }

        if (cpf.Length != 11)
        {
            throw new ArgumentException("O CPF deve possuir 11 dígitos.");
        }

        foreach (char caractere in cpf)
        {
            if (!char.IsDigit(caractere))
            {
                throw new ArgumentException("O CPF deve conter apenas números.");
            }
        }

        Nome = nome;
        Cpf = cpf;
    }

    public void AlterarNome(string novoNome)
    {
        if (string.IsNullOrWhiteSpace(novoNome))
        {
            throw new ArgumentException("O nome não pode ser vazio.");
        }

        foreach (char caractere in novoNome)
        {
            if (!char.IsLetter(caractere) && !char.IsWhiteSpace(caractere))
            {
                throw new ArgumentException("O nome deve conter apenas letras e espaços.");
            }
        }

        Nome = novoNome;
    }
}