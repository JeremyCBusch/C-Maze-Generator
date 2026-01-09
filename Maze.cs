using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace ConsoleApp1
{
    class Maze
    {
        public struct Coords
        {
            public Coords(int y, int x)
            {
                X = x;
                Y = y;
            }

            public int X;
            public int Y;

        }

        enum wallType
        {
            vertical,
            horizontal
        }


        int size;
        bool[,] verticalWalls;
        bool[,] horizontalWalls;
        bool[,] visitedNodes;

        Coords[] travelOffsets = [new Coords(0,1), new Coords(0, -1), new Coords(1, 0), new Coords(-1, 0)];
        int[] travelOptions = [1, 2, 3, 4];
        wallType[] offsetIndexToWallType = [wallType.vertical, wallType.vertical, wallType.horizontal, wallType.horizontal];


        public Maze(int newSize)
        {
            size = newSize;
            verticalWalls = new bool[newSize,newSize+1];
            horizontalWalls = new bool[newSize+1, newSize];
            visitedNodes = new bool[newSize,newSize];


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

            for (int i = 0; i < visitedNodes.GetLength(0); i++)
            {
                for (int j = 0; j < visitedNodes.GetLength(1); j++)
                {
                    visitedNodes[i, j] = false;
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
                        else { Console.Write(" ");  }
                    }
                    verticalIndex++;
                    Console.WriteLine("");
                }

                printingHorizontalWalls = !printingHorizontalWalls;
            }
        }

        //create function to check if node has been visited
        private bool isNodeVisted (Coords node)
        {
            for (int i = 0; i < visitedNodes.GetLength(0); i++)
            {
                for (int j = 0; j < visitedNodes.GetLength(1); j++)
                {
                    if (i == node.Y && j == node.X) { return visitedNodes[i, j]; }
                }
            }

            return false;
        }

        private void breakWall(Coords previous, Coords next)
        {
            // ---
            // vertical walls
            // --- 

            // moving right
            if (next.X > previous.X)
            {
                verticalWalls[next.Y, next.X] = false;
            }
            //moving left
            else if (next.X < previous.X)
            {
                verticalWalls[next.Y, next.X+1] = false;
            }

            // ---
            // horizontal walls
            // ---
            
            // moving down
            else if (next.Y > previous.Y) 
            {
                horizontalWalls[next.Y, next.X] = false;
            }
            //moving up
            else
            {
                horizontalWalls[next.Y + 1, next.X] = false;
            }
        }

        public bool indexesAllUsed(bool[] indexUsedArray)
        {
            for (int i = 0; i < indexUsedArray.Length; i++)
            {
                if (indexUsedArray[i] == false) { return false; }
            }
            return true;
        }

        public void Initialize()
        {
            Console.WriteLine("gonna start the maze here");
            verticalWalls[size - 1, 0] = false; // bottom left corner open
            verticalWalls[0, size] = false;   // top right corner open

            Coords currentCoords = new Coords(size - 1, 0);

            Stack<Coords> visitedPath = new Stack<Coords>(); // create array visited indexes (nodes) in stack order

            visitedPath.Push(new Coords(size - 1, 0));
            visitedNodes[size - 1, 0] = true;

            Random rnd = new Random();

            // create the while loop
            Coords prospectiveCoords;
            prospectiveCoords.Y = 0;
            prospectiveCoords.X = 0;

            int pathOption;
            bool[] pathIndexesUsed = [false, false, false, false];

            while (visitedPath.Count != 0)
            {
                // we could see if we could randomize the array of traveloptions and then pop them off from left to the right 
                int[] localTravelOptions = travelOptions;
                Console.WriteLine("entered first loop");
                // get random adjacent index of current one
                while (!isNodeVisted(prospectiveCoords) && !indexesAllUsed(pathIndexesUsed) )
                {
                    // we 
                    pathOption = rnd.Next(0, 4);
                    pathIndexesUsed[pathOption] = true;
                    Console.WriteLine("pathOption: " + pathOption);

                    

                    prospectiveCoords.X = currentCoords.X + travelOffsets[pathOption].X;
                    prospectiveCoords.Y = currentCoords.Y + travelOffsets[pathOption].Y;
                    Console.WriteLine("finding next node");
                }

                // start poppping and starting over
                if (indexesAllUsed(pathIndexesUsed) && isNodeVisted(prospectiveCoords)) 
                {
                    Coords[] tempArray = visitedPath.ToArray();

                    currentCoords.X = tempArray[tempArray.Length - 2].X;
                    currentCoords.Y = tempArray[tempArray.Length - 2].Y;

                    visitedPath.Pop();
                }
                // start advancing to the next node
                else
                {
                    Console.WriteLine("bouta break some walls");
                    breakWall(currentCoords, prospectiveCoords);

                    // set node as visited
                    currentCoords.X = prospectiveCoords.X;
                    currentCoords.Y = prospectiveCoords.Y;

                    visitedNodes[currentCoords.Y, currentCoords.X] = true;

                    visitedPath.Push(new Coords(currentCoords.Y, currentCoords.X));

                }
                


            }






        // remove wall

        // if no adjacent unvisited node exists pop from the stack move to it and check again

        // if stack is empty end and return

    }


    }
}
