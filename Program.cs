using ConsoleApp1;
using System;
using System.Security.Cryptography;

var columnCount = Convert.ToInt32(Console.ReadLine());
var fieldCount = Convert.ToInt32(Console.ReadLine());

var matriz = new Matriz(new object[fieldCount, columnCount], columnCount, fieldCount);


for (int i = 0; i < fieldCount; i++)
{
    for (int j = 0; j < columnCount; j++)
    {
        var num = Convert.ToInt32(Console.ReadLine());
        matriz.setValue(i, j, num);
    }
}

Console.WriteLine(matriz.printArray(matriz.array));
Console.WriteLine(matriz.printWithStars());