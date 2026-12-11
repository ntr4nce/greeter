
namespace Greeter;

internal class Program
{
    static void Main(string[] args)
    {
        string name = args.Length > 0 ? args[0] : "world";
        Console.WriteLine(Greet(name));
        Console.WriteLine("Stoyan");

        // --- Maria: call your method below ---

        // --- Ivan: call your method below ---

        // --- Elena: call your method below ---

    }

    static string Greet(string name)
    {
        return $"Hello, {name}!";
    }

    // --- Maria: write your method below ---

    // --- Ivan: write your method below ---

    // --- Elena: write your method below ---

}
