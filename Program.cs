using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Minta input nama user
        Console.Write("Masukkan nama: ");
        string nama = Console.ReadLine();

        // Validasi nama tidak kosong
        if (string.IsNullOrEmpty(nama))
        {
            Console.WriteLine("Nama tidak boleh kosong");
            return;
        }

        // Buat user baru
        SayaTubeUser user = new SayaTubeUser(nama);
        Console.WriteLine("User berhasil dibuat: " + user.Username);
        Console.WriteLine();

        // Minta input jumlah video
        Console.Write("Masukkan jumlah video (minimal 10): ");
        int jumlahVideo = 0;

        try
        {
            jumlahVideo = int.Parse(Console.ReadLine());

            // Validasi minimal 10 video
            if (jumlahVideo < 10)
            {
                Console.WriteLine("Jumlah video minimal 10");
                return;
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Input harus berupa angka");
            return;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            return;
        }

        // List untuk menyimpan video
        List<SayaTubeVideo> videos = new List<SayaTubeVideo>();

        // Perulangan untuk input video
        for (int i = 1; i <= jumlahVideo; i++)
        {
            Console.Write("Judul film ke-" + i + ": ");
            string judulFilm = Console.ReadLine();

            // Validasi judul tidak kosong
            if (string.IsNullOrEmpty(judulFilm))
            {
                Console.WriteLine("Judul film tidak boleh kosong");
                i--;
                continue;
            }

            // Buat judul otomatis dengan format
            string judulLengkap = "Review Film " + judulFilm + " oleh " + user.Username;

            try
            {
                // Buat video baru
                SayaTubeVideo video = new SayaTubeVideo(judulLengkap);

                // Minta input play count
                Console.Write("Jumlah play: ");
                int playCount = int.Parse(Console.ReadLine());

                // Validasi play count tidak negatif
                if (playCount < 0)
                {
                    Console.WriteLine("Play count tidak boleh negatif");
                    i--;
                    continue;
                }

                // Increase play count jika ada
                if (playCount > 0)
                {
                    video.IncreasePlayCount(playCount);
                }

                // Tambah ke list dan ke user
                videos.Add(video);
                user.AddVideo(video);
                Console.WriteLine();
            }
            catch (FormatException)
            {
                Console.WriteLine("Play count harus berupa angka");
                i--;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                i--;
            }
        }

        // Output hasil
        Console.WriteLine();
        Console.WriteLine("=== Semua Video ===");
        user.PrintAllVideoPlaycount();

        Console.WriteLine();
        Console.WriteLine("=== Total Play Count ===");
        int totalPlayCount = user.GetTotalVideoPlayCount();
        Console.WriteLine("Total play count semua video: " + totalPlayCount);

        Console.WriteLine();
        Console.WriteLine("Program selesai");
    }
}

