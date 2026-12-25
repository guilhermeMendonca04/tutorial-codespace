//Tuplas são estruturas de dados que permitem agrupar valores de tipos diferentes
//Aridade é o número de elementos da tupla
//Exemplo:

var pessoa = ("Carlos", 25, 1.80);

Console.WriteLine(pessoa.Item1); // Carlos
Console.WriteLine(pessoa.Item2); // 25
Console.WriteLine(pessoa.Item3); // 1.8
Console.WriteLine(pessoa);


var pt = (X: 1, Y: 2);
var slope = (double)pt.Y / (double)pt.X;
Console.WriteLine($"A line from the origin to the point {pt} has a slope of {slope}.");
pt.X = pt.X + 5;
Console.WriteLine($"The point is now at {pt}.");

var pt2 = pt with { Y = 10 }; // with permite criar uma nova tupla que é uma cópia modificada da tupla original
Console.WriteLine($"The point 'pt2' is at {pt2}.");

var subscript = (A: 0, B: 0);
subscript = pt;
Console.WriteLine(subscript);

var namedData = (Name: "Morning observation", Temp: 17, Wind: 4);
var person = (FirstName: "", LastName: "");
var order = (Product: "guitar picks", style: "triangle", quantity: 500, UnitPrice: 0.10m);