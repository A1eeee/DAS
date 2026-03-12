namespace C_Sharp;

class Program
{
    private static bool Run()
    {
        DuplicateInteger duplicateInteger = new();
        return duplicateInteger.HasDuplicate(new int[] { 1, 2, 3, 3 });
    }

    static void Main(string[] args)
    {
        Console.WriteLine(Run());
    }
}
