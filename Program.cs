using System;

class Program
{
    static void Main()
    {
        SayaTubeUser user = new SayaTubeUser("Ayon");

        SayaTubeVideo video1 = new SayaTubeVideo("Review Film Naruto oleh Ayon");
        SayaTubeVideo video2 = new SayaTubeVideo("Review Film Avengers oleh Ayon");

        video1.IncreasePlayCount(100);
        video2.IncreasePlayCount(200);

        user.AddVideo(video1);
        user.AddVideo(video2);

        video1.PrintVideoDetails();
        video2.PrintVideoDetails();

        user.PrintAllVideoPlaycount();

        Console.WriteLine("Total play count: " + user.GetTotalVideoPlayCount());
    }
}