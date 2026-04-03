using System;
using System.Collections.Generic;
using System.Linq;

public class SayaTubeUser
{
    private static Random random = new Random();

    // Property
    public int Id { get; private set; }
    public string Username { get; private set; }
    public List<SayaTubeVideo> uploadedVideos { get; private set; }

    // Constructor
    public SayaTubeUser(string username)
    {
        try
        {
            // Cek username tidak null
            if (username == null)
            {
                throw new ArgumentNullException("Username tidak boleh null");
            }

            // Cek panjang username maksimal 100 karakter
            if (username.Length > 100)
            {
                throw new ArgumentException("Username maksimal 100 karakter");
            }

            Username = username;
            Id = GenerateRandomId();
            uploadedVideos = new List<SayaTubeVideo>();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            throw;
        }
    }

    // Method untuk add video
    public void AddVideo(SayaTubeVideo video)
    {
        try
        {
            // Cek video tidak null
            if (video == null)
            {
                throw new ArgumentNullException("Video tidak boleh null");
            }

            uploadedVideos.Add(video);
            Console.WriteLine("Video berhasil ditambahkan");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            throw;
        }
    }

    // Method untuk get total play count dari semua video
    public int GetTotalVideoPlayCount()
    {
        try
        {
            int total = 0;
            foreach (var video in uploadedVideos)
            {
                total += video.PlayCount;
            }
            return total;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            throw;
        }
    }

    // Method untuk print semua video (maksimal 8)
    public void PrintAllVideoPlaycount()
    {
        try
        {
            // Ambil maksimal 8 video
            var videosToPrint = uploadedVideos.Take(8).ToList();

            if (videosToPrint.Count == 0)
            {
                Console.WriteLine("Tidak ada video untuk ditampilkan");
                return;
            }

            Console.WriteLine("=== Video dari " + Username + " ===");
            for (int i = 0; i < videosToPrint.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + videosToPrint[i].Title + " - PlayCount: " + videosToPrint[i].PlayCount);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Method private untuk generate random id
    private int GenerateRandomId()
    {
        return random.Next(10000, 100000);
    }
}
