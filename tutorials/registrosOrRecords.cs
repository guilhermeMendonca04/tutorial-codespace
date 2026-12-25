//record compara valores e não referências/posições

Point pt3 = new Point(1,1);
var pt4 = pt3 with {Y = 10}; //pt4 tem os mesmos valores que pt3, exceto que Y é atribuído a 10
double slopeResult = pt4.Slope();
Console.WriteLine($"The slope of {pt4} is {slopeResult}");
Console.WriteLine($"The two points are {pt3} and {pt4}");

public record Point(int X, int Y) //Um record é uma maneira de criar um tipo(record) de dado.

{
    public double Slope() => (double)Y / (double)X;
}

/*
Tupla (Tuple):
É um agrupamento de valores que podem possuir tipos diferentes.
Não exige a criação prévia de um tipo personalizado.

Record:
É uma maneira de definir um tipo personalizado, com propriedades
e comportamentos. Para utilizá-lo, podemos criar uma instância
(objeto) desse tipo.

Propriedades são dados e comportamentos são métodos/funções.

Class, List e Arrays trabalham com ponteiros, não valores reais.
*/