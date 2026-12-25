namespace NFEConsulta.Infrastructure;

/// <summary>
/// Regras do CNPJ alfanumerico: 12 posicoes com letras ou digitos e 2 digitos verificadores.
/// </summary>
internal static class CnpjAlfanumerico
{
    internal static string Limpar(string? value) =>
        string.Concat((value ?? string.Empty).Where(char.IsAsciiLetterOrDigit)).ToUpperInvariant();

    internal static bool EhValido(string cnpj)
    {
        if (cnpj.Length != 14
            || !cnpj.All(static c => char.IsAsciiDigit(c) || char.IsAsciiLetterUpper(c))
            || !char.IsAsciiDigit(cnpj[12])
            || !char.IsAsciiDigit(cnpj[13]))
        {
            return false;
        }

        return CalcularDigito(cnpj, 12) == cnpj[12] - '0'
            && CalcularDigito(cnpj, 13) == cnpj[13] - '0';
    }

    private static int CalcularDigito(string cnpj, int tamanho)
    {
        int soma = 0;
        int peso = 2;

        for (int i = tamanho - 1; i >= 0; i--)
        {
            soma += (cnpj[i] - '0') * peso;
            peso = peso == 9 ? 2 : peso + 1;
        }

        int resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
