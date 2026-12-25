//WorkWithIntegers();
OrderPrecedence();

int a = 7;
int b = 4;
int c = 3;
int d = (a + b) / c;
int e = (a + b) % c;
Console.WriteLine($"quotient: {d}"); //quociente
Console.WriteLine($"remainder: {e}"); //resto da divisão inteira, no caso, 2

int max = int.MaxValue;
int min = int.MinValue;
Console.WriteLine($"The range of integers is {min} to {max}");

int what = max + 3;
Console.WriteLine($"An example of overflow: {what}"); //overflow/estouro/subfluxo

void WorkWithIntegers()
{
//addition
int a = 18;
int b = 6;
int c = a + b;
Console.WriteLine($"Adição: {c}");

//subtraction
c = a - b;
Console.WriteLine($"Subtração: {c}");

//multiplication
c = a*b;
Console.WriteLine($"Multiplicação: {c}");

//division
c = a/b;
Console.WriteLine($"Divisão: {c}");
}

void OrderPrecedence()
{
    int a = 5;
    int b = 4;
    int c = 2;
    int d = a + b * c;
    Console.WriteLine(d);

    d = (a + b) * c;
    Console.WriteLine(d);

    d = (a + b) - 6 * c + (12 * 4) / 3 + 12;
    Console.WriteLine(d);

    int e = 7;
    int f = 4;
    int g = 3;
    int h = (e + f) / g;
    Console.WriteLine(h);
}