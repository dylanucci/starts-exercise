using ConsoleApp1;
using System.Security.Cryptography;

var fieldCount = Convert.ToInt32(Console.ReadLine());
var columnCount = Convert.ToInt32(Console.ReadLine());

object[,] numberArray = new object[columnCount, fieldCount];

for (int i = 0; i < fieldCount; i++)
{
    for (int j = 0; j < columnCount; j++)
    {
        numberArray[i, j] = "x";
    }
}

var matriz = new Matriz(numberArray, columnCount, fieldCount);

matriz.printArray();

for (int i = 0; i < fieldCount; i++)
{
    for (int j = 0; j < columnCount; j++)
    {
        numberArray[i, j] = "x";
    }
}

