double a = 19; //tipo double possui até 15 dígitos "significativos" enquanto float de 6 à 7
double b = 23;
double c = 8;
double d = (a + b) / c;
Console.WriteLine(d);

double max = double.MaxValue;
double min = double.MinValue;
Console.WriteLine($"The range of double is {min} to {max}");

double third = 1.0 / 3.0;
Console.WriteLine($"Realizando um teste de arredondamento: {third}");