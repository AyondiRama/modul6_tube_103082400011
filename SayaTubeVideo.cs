using System;

public class SayaTubeVideo
{
    public int Id;
    public string Title;
    public int PlayCount;

    public SayaTubeVideo(string title)
    {
        Random random = new Random();
        Id = random.Next(10000, 100000);
        Title = title;
        PlayCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        PlayCount += count;
    }

    public void PrintVideoDetails()
    {
        Console.WriteLine("ID: " + Id);
        Console.WriteLine("Title: " + Title);
        Console.WriteLine("PlayCount: " + PlayCount);
    }
}