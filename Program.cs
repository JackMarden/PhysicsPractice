using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Physics Practice");

        HashMap map = new HashMap();

        // 101 and 106 both land in bucket 1 so this should collide
        // then the 2nd 101 should get yelled at
        map.Insert(new PhysicsProblem(101, "What is the unit of force?", "Newton"));
        map.Insert(new PhysicsProblem(106, "What is the unit of energy?", "Joule"));
        map.Insert(new PhysicsProblem(101, "duplicate test", "test"));

        Console.WriteLine("done inserting");
    }
}
