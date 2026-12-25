FindDivisibleNumbersPerThree();

void FindDivisibleNumbersPerThree()
{
    int soma = 0;
    for (int num = 0; num <= 20; num++)
    {
        if (num % 3 == 0)
        {
            soma = soma + num;
        }
    }

    Console.WriteLine($"A soma dos números inteiros de um à vinte divisíveis por três é: {soma}");

}