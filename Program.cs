class Program
{
    static void Main(string[] args)
    {
        // 1. Créer le réalisateur
        Director director1 = new Director("Thony", "Jordan", "USA");

        // 2. Créer le film en lui passant le réalisateur
        Movie movie1 = new Movie("Inception", 2010, director1);

        // 3. Afficher les infos
        movie1.Display();
        director1.Display();
    }
}