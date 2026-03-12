using System.ComponentModel.DataAnnotations;

class Movie
{
    private string title; 
    private float durarion;
    public Movie(string title,float durarion)
    {
        this.title = title;
        this.durarion = durarion;
    }
    public string Title
    {
        get { return title; }
        set { title = value; }
    }
    public void Display()
    {
        Console.WriteLine($"Title: {title}, Duration: {durarion} minutes");
    }
} 