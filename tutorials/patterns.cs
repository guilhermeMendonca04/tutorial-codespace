/* String com três aspas (raw string, C# 11+): permite colocar o texto todo sem se
   preocupar com formatação. Com várias linhas, as aspas de abertura e de fechamento
   ficam cada uma em sua própria linha. */
string bankRecords = """
    DEPOSIT,   10000, Initial balance
    DEPOSIT,     500, regular deposit
    WITHDRAWAL, 1000, rent
    DEPOSIT,    2000, freelance payment
    WITHDRAWAL,  300, groceries
    DEPOSIT,     700, gift from friend
    WITHDRAWAL,  150, utility bill
    DEPOSIT,    1200, tax refund
    WITHDRAWAL,  500, car maintenance
    DEPOSIT,     400, cashback reward
    WITHDRAWAL,  250, dining out
    DEPOSIT,    3000, bonus payment
    WITHDRAWAL,  800, loan repayment
    DEPOSIT,     600, stock dividends
    WITHDRAWAL,  100, subscription fee
    DEPOSIT,    1500, side hustle income
    WITHDRAWAL,  200, fuel expenses
    DEPOSIT,     900, refund from store
    WITHDRAWAL,  350, shopping
    DEPOSIT,    2500, project milestone payment
    WITHDRAWAL,  400, entertainment
    """;

// ===== VERSÃO 1: tudo em um único while, comparando strings =====
Console.WriteLine("--- Versão 1: while + strings ---");

double currentBalance = 0.0;
var reader = new StringReader(bankRecords); // Lê a string como se fosse um arquivo.

string? line; // O "?" indica que a variável pode receber null.
while ((line = reader.ReadLine()) != null) // Lê uma linha por vez; null = fim do texto.
{
    if (string.IsNullOrWhiteSpace(line)) continue; // Pula linhas vazias.

    string[] parts = line.Split(','); // Corta a linha em cada vírgula.

    string? transactionType = parts[0]?.Trim(); // Trim remove os espaços das pontas.
    if (double.TryParse(parts[1].Trim(), out double amount)) // Tenta converter texto em número.
    {
        if (transactionType?.ToUpper() is "DEPOSIT")
            currentBalance += amount;
        else if (transactionType?.ToUpper() is "WITHDRAWAL")
            currentBalance -= amount;

        Console.WriteLine($"{line.Trim()} => Parsed Amount: {amount}, New Balance: {currentBalance}");
    }
}

// ===== VERSÃO 2: método com yield return + enum =====
Console.WriteLine();
Console.WriteLine("--- Versão 2: yield return + enum ---");

currentBalance = 0.0; // Zera o saldo. Sem "double", pois a variável já existe.

// A cada volta, o foreach pede UMA transação ao método.
foreach (var transaction in TransactionRecords(bankRecords))
{
    if (transaction.type == TransactionType.Deposit) // Compara enum, não texto.
        currentBalance += transaction.amount;
    else if (transaction.type == TransactionType.Withdrawal)
        currentBalance -= transaction.amount;

    Console.WriteLine($"{transaction.type} => Parsed Amount: {transaction.amount}, New Balance: {currentBalance}");
}

// Só lê e interpreta o texto; quem calcula o saldo é o foreach acima.
// IEnumerable<...> = sequência percorrível. (type, amount) = tupla, dois valores juntos.
static IEnumerable<(TransactionType type, double amount)> TransactionRecords(string inputText)
{
    var reader = new StringReader(inputText);
    string? line;
    while ((line = reader.ReadLine()) is not null) // O mesmo que "!= null".
    {
        if (string.IsNullOrWhiteSpace(line)) continue;

        string[] parts = line.Split(',');
        
        string? transactionType = parts[0]?.Trim();

        /* YIELD RETURN: um return que não encerra o método.
        Ele entrega um valor, pausa e depois continua de onde parou.
         - return comum: entrega um valor e o método acaba.
         - yield return: entrega um valor por vez, conforme o foreach pede.
         - O método precisa devolver uma sequência, como IEnumerable<...>.

         Neste código:
         1. O foreach pede uma transação.
         2. O método lê uma linha, entrega (tipo, valor) e pausa.
         3. O foreach atualiza o saldo e pede a próxima.
         4. Repete até acabar o texto. */
        
        if (double.TryParse(parts[1].Trim(), out double amount))
        {
            // yield return: entrega o item e pausa; depois continua deste ponto.
            if (transactionType?.ToUpper() is "DEPOSIT")
                yield return (TransactionType.Deposit, amount);
            else if (transactionType?.ToUpper() is "WITHDRAWAL")
                yield return (TransactionType.Withdrawal, amount);
            else
                yield return (TransactionType.Invalid, amount); // Tipo desconhecido.
        }
        else
        {
            yield return (TransactionType.Invalid, 0.0); // O valor não é um número.
        }
    }
}

// Lista fixa de valores com nome. Tipos ficam sempre no FINAL do Program.cs.

/* ENUM: lista de opções com nome.
   A variável guarda uma das opções definidas aqui, em vez de um texto qualquer.
   - Uso: TransactionType.Deposit
   - Por dentro, cada opção é um número: Deposit = 0, Withdrawal = 1, Invalid = 2
   - Vantagem: se eu errar o nome da opção, o código nem compila.
   - No Program.cs, o enum fica sempre no final do arquivo. */
public enum TransactionType
{
    Deposit,    // 0
    Withdrawal, // 1
    Invalid     // 2
}


