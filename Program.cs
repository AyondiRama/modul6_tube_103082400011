using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Program awal modul 6");

        // bikin objek video sederhana
        SayaTubeVideo video = new SayaTubeVideo("Video pertama");

        video.IncreasePlayCount(10);
        video.PrintVideoDetails();
    }
}