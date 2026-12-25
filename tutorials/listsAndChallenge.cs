//Lists tem alocação dinâmica.

List<string> names = ["<name>", "Ana", "Felipe"];
foreach (var name in names)
{
    Console.WriteLine($"Hello {name.ToUpper()}!");
}

Console.WriteLine(); //Imprime lista vazia
names.Add("Maria");
names.Add("Bill");
names.Remove("Ana");
foreach (var name in names)
{
    Console.WriteLine($"Hello {name.ToUpper()}!");
}

Console.WriteLine($"My name is {names[0]}.");
Console.WriteLine($"I've added {names[2]} and {names[3]} to the list."); //Acessando os elementos da lista ao invés dela inteira.

Console.WriteLine($"The list has {names.Count} people in it");

//Em listas grandes, posso usar "IndexOf" para procurar diferentes itens.
//Se o item não estiver na lista, "indexOf" retornará "-1".

var index = names.IndexOf("Felipe");
if (index == -1)
{
    Console.WriteLine($"When an item is not found, IndexOF return {index}");
}
else
{
    Console.WriteLine($"The name {names[index]} is at index {index}");
}

index = names.IndexOf("Not Found");
if (index == -1)
{
    Console.WriteLine($"When an item is not found, IndexOf returns {index}");
}
else
{
    Console.WriteLine($"The name {names[index]} is at index {index}");
}

names.Sort(); //Classifica/Organiza em ordem alfabética as strings.
foreach (var name in names)
{
    Console.WriteLine($"Hello {name.ToUpper()}!");
}

//Criando uma List do tipo inteiro.

List<int> fibonacciNumbers = [1,1];  /*List<tipo> varName = [element 1, element 2]*/

while ((fibonacciNumbers.Count) < 20)
{
    var previous = fibonacciNumbers[fibonacciNumbers.Count - 1]; //Poderia usar "int previous". /*fibonacciNumbers[2-1]*/
    var previous2 = fibonacciNumbers[fibonacciNumbers.Count - 2];//O var só pede ao compilador que descubra o tipo pelo lado direito da atribuição.
    /*fibonacciNumbers[2-2]*/

    fibonacciNumbers.Add(previous + previous2);
}

foreach (var item in fibonacciNumbers)
{
    Console.WriteLine(item);
} 