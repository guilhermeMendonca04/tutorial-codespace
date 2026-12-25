int mes = 7;
string estacao;   // declarada fora para poder ser usada depois do switch

switch (mes)
{
    case 12:
    case 1:
    case 2:
        estacao = "Verão";
        break;    // obrigatório: encerra o case

    case 3:
    case 4:
    case 5:
        estacao = "Outono";
        break;

    case 6:
    case 7:
    case 8:
        estacao = "Inverno";
        break;

    case 9:
    case 10:
    case 11:
        estacao = "Primavera";
        break;

    default:      // quando nenhum case bate
        estacao = "Mês inválido";
        break;
}

Console.WriteLine($"Mês {mes}: {estacao}");   // Mês 7: Inverno

/*switch (variável)
{
    case valor:
        comandos;
        break;
    default:
        comandos;
        break;
}*/

int mes = 7;

string estacao = mes switch
{
    12 or 1 or 2  => "Verão",
    3 or 4 or 5   => "Outono",
    6 or 7 or 8   => "Inverno",
    9 or 10 or 11 => "Primavera",
    _             => "Mês inválido"   // '_' é o "default"
};   // ponto e vírgula aqui no final

Console.WriteLine($"Mês {mes}: {estacao}");   // Mês 7: Inverno

/*tipo variável = valorTestado switch
{
    valor1 => resultado1,
    valor2 => resultado2,
    _      => resultadoPadrao
}*/