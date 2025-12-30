using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleApp1
{
    class Printer
    {
        int size;
        bool[,] verticalWalls;
        bool[,] horizontalWalls;

        public Printer(int newSize)
        {
            size = newSize;
            verticalWalls = new bool[newSize,newSize+1];
            horizontalWalls = new bool[newSize+1, newSize];

            for (int i = 0; i < horizontalWalls.GetLength(0); i++)
            {
                for (int j = 0; j < horizontalWalls.GetLength(1); j++)
                {
                    horizontalWalls[i, j] = true;
                }
            }

            for (int i = 0; i < verticalWalls.GetLength(0); i++)
            {
                for (int j = 0; j < verticalWalls.GetLength(1); j++)
                {
                    verticalWalls[i, j] = true;
                }
            }

        }

        public void print()
        {
            Console.WriteLine("going to print soon");
            Console.WriteLine(size);

            bool done = false;
            int horizontalIndex = 0;
            int verticalIndex = 0;
            bool printingHorizontalWalls = true;

            while (!done)
            {
                bool starting = true;
                
                if (printingHorizontalWalls)
                {
                    for (int i = 0; i < horizontalWalls.GetLength(1); i++)
                    {
                        if (horizontalWalls[horizontalIndex,i]) { Console.Write("---"); }
                    }
                    horizontalIndex++;
                    Console.WriteLine("-");

                    done = (horizontalIndex >= horizontalWalls.GetLength(0));

                }
                else
                {
                    for (int i = 0; i < verticalWalls.GetLength(1); i++)
                    {
                        if (starting) { starting = false; }
                        else { Console.Write("  "); }


                        if (verticalWalls[verticalIndex, i]) { Console.Write("|"); }
                    }
                    verticalIndex++;
                    Console.WriteLine("");
                }

                printingHorizontalWalls = !printingHorizontalWalls;


            }



        }


    }
}
