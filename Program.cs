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

        // 106 is 2nd in the chain so this checks get actually walks it
        PhysicsProblem p = map.Get(106);
        if (p != null)
        {
            Console.WriteLine(p.id + ": " + p.question + " -> " + p.answer);
        }

        // 999 isn't a thing, should come back null
        PhysicsProblem p2 = map.Get(999);
        if (p2 == null)
        {
            Console.WriteLine("No problem with ID 999");
        }
    }
}
