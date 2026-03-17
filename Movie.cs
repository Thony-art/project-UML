using System.ComponentModel.DataAnnotations;
using System.Reflection;

class Movie
{
    private string title; 
    private float duration;
    private Director director;
    public Movie(string title,float duration,Director director)
    {
        this.title = title;
        this.duration = duration;
        this.director = director;
    }
    public string GetTitle()
    {
        return title;
    }
    public void SetTitle(string title)
    {
        this.title = title; 
    }
      public float GetDuration()
    {
        return duration;
    }
    public void SetDurartion(float duration)
    {
        this.duration = duration;
    }
    public Director GetDirector()
    {
        return director;
    }
    public void SetDirector(Director director)
    {
        this.director = director;
    }
    
   
    public void Display()
    {
        Console.WriteLine($"Title: {title}, Duration: {duration} minutes,Director: {director.GetFirstName()} {director.GetLastName()}");
    }
}   