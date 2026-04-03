using System;
using System.Collections.Generic;

public class SayaTubeUser
{
    public int Id;
    public string Username;
    public List<SayaTubeVideo> uploadedVideos;

    public SayaTubeUser(string username)
    {
        Random random = new Random();
        Id = random.Next(10000, 100000);
        Username = username;
        uploadedVideos = new List<SayaTubeVideo>();
    }

    public void AddVideo(SayaTubeVideo video)
    {
        uploadedVideos.Add(video);
    }

    public int GetTotalVideoPlayCount()
    {
        int total = 0;
        foreach (var video in uploadedVideos)
        {
            total += video.PlayCount;
        }
        return total;
    }

    public void PrintAllVideoPlaycount()
    {
        Console.WriteLine("User: " + Username);
        int i = 1;
        foreach (var video in uploadedVideos)
        {
            Console.WriteLine("Video " + i + ": " + video.Title);
            i++;
        }
    }
}