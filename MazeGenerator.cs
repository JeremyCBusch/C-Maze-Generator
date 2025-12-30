using ConsoleApp1;

class MazeGenerator
{
    //string color = "!@#!@#!@#!@#";

    static void Main(string[] args)
    {
        //MazeGenerator mazeGenerator = new MazeGenerator();

        Console.Write("Enter size of maze: ");

        // Read the input and store it in a string variable
        string strSize = Console.ReadLine();

        int size;
        bool success = int.TryParse(strSize, out size);

        if (success)
        {
            Printer printer = new Printer(size);
            printer.print();
            //Console.WriteLine($"Successfully parsed: {size}");
        }


        //Console.WriteLine(mazeGenerator.color);
    }
}