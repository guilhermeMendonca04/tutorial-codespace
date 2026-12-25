decimal min = decimal.MinValue;
decimal max = decimal.MaxValue;
Console.WriteLine($"The range of the decimal type is {min} and {max}");

double a = 1.0;
double b = 3.0;
Console.WriteLine(a / b);


//o tipo decimal tem mais precisão com mais números depois da vírgula
decimal c = 1.0M; //sufixo M força o tipo decimal
decimal d = 3.0M;
Console.WriteLine(c / d);