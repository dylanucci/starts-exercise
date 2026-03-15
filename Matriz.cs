using System;
using System.Collections;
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
        public int columnCount { get; set; }
        public int fieldCount { get; set; } 

        public Matriz(object[,] array, int columnCount, int fieldCount)
        {
            this.array = array;
            this.columnCount = columnCount;
            this.fieldCount = fieldCount;

            for (int i = 0; i < this.fieldCount; i++)
            {
                for (int j = 0; j < this.columnCount; j++)
                {
                    setValue(i, j, "x");
                }
            }
        }

        public string printArray(object[,] anyArray)
        {
            string result = "";

            for (int i = 0; i < fieldCount; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    result += $"{anyArray[i, j]} ";
                }
                result += $"\n";
            }
            return result;
        }
        public string printWithStars()
        {
            object[,] arrayWithStars = new object[fieldCount, columnCount];


            var result = printArray(array);

            for (int i = 0; i < fieldCount; i++)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    var dictio = getCords(i, j);
                    var sumResult = 0;

                    sumResult += (int)array[i, j];

                    foreach (var kv in dictio)
                    {
                        try
                        {
                            dictio.TryGetValue(kv.Key, out Cord cord);
                            var num = (int)array[cord.xPosition, cord.yPosition];
                            sumResult += num;

                        }
                        catch (Exception ex)
                        {
                            dictio.Remove(kv.Key);
                        }
                    }

                    if (isThereStar(sumResult)) arrayWithStars[i, j] = "*";
                    else arrayWithStars[i, j] = "x";    
                }  
            }

            var mid = columnCount / 2;

            for (int i = 0; i<mid; i++)
            {
                result += $"  |\n" ;
            }
            result += @"  \/" + $"\n";
            var resultWithStars = printArray(arrayWithStars);
            result += resultWithStars;

            return result;
        }

        public void setValue(int x, int y, object value)
        {
            array[x, y] = value;
        }


        private bool isThereStar(int num)
        {
            if (num / 5 > 10) return true;
            else return false;
        }

        private Dictionary<int, Cord> getCords(int x, int y)
        {
            var dictio = new Dictionary<int, Cord>();

            var upField = x - 1;
            var downField = x + 1;

            dictio.Add(1, new Cord(upField, y));
            dictio.Add(2, new Cord(downField, y));

            dictio.Add(3, new Cord(upField, y + 1));
            dictio.Add(4, new Cord(upField, y - 1));

            dictio.Add(5, new Cord(downField, y + 1));
            dictio.Add(6, new Cord(downField, y - 1));
            dictio.Add(7, new Cord(x, y + 1));
            dictio.Add(8, new Cord(x, y - 1));

            return dictio;
        }

    }
}
