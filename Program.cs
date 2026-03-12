using System.ComponentModel.DataAnnotations;

namespace porject_UML;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        Movie movie1 = new Movie ( "Inception",2010);
        movie1.Display();
    }
}
