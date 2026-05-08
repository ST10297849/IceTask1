using System;

class IceTask1 {

    static void Main() {

        Console.WriteLine("Enter Name");
        var n = Console.ReadLine();

        Console.WriteLine("Score 1");
        var x = int.Parse(Console.ReadLine());

        Console.WriteLine("Score 1");
        var y = int.Parse(Console.ReadLine());

        Console.WriteLine("Score 1");
        var z = int.Parse(Console.ReadLine());

        var avg = (y + x + z) / 3;

        var g = "F";

            if (avg >= 90) g = "A";
        else if (avg >= 80) g = "B";
        else if (avg >= 70) g = "C";
        else if (avg >= 60) g = "D";

        Console.WriteLine(n);
        Console.WriteLine("grade" + g);

    }
}


