using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class Matriz
    {
        public object[,] array { get; set; } = null!;
        private int _starsCount { get; set; }
        public int columnCount { get; set; }
        public int fieldCount { get; set; } 

        public Matriz(object[,] array, int columnCount, int fieldCount)
        {
            this.array = array;
            this.columnCount = columnCount;
            this.fieldCount = fieldCount;
        }

        public void printArray()
        {
            string result = "";

            for (int i = 0; i < fieldCount; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    result += $"{array[i, j]} ";
                }
                result += $"\n";
            }
            Console.WriteLine(result);
        }
        public string getStars()
        {
            if (array == null) throw new Exception("el array esta vacio");
            throw new NotImplementedException();
        }
    }
}
