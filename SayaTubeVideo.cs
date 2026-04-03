public class SayaTubeVideo
{
    private static Random random = new Random();

    // Property
    public int Id { get; private set; }
    public string Title { get; private set; }
    public int PlayCount { get; private set; }

    // Constructor
    public SayaTubeVideo(string title)
    {
        try
        {
            // Cek title tidak null
            if (title == null)
            {
                throw new ArgumentNullException("Title tidak boleh null");
            }

            // Cek panjang title maksimal 200 karakter
            if (title.Length > 200)
            {
                throw new ArgumentException("Title maksimal 200 karakter");
            }

            // Assign property
            Title = title;
            Id = GenerateRandomId();
            PlayCount = 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            throw;
        }
    }

    // Method untuk increase play count
    public void IncreasePlayCount(int count)
    {
        try
        {
            // Cek count tidak negatif
            if (count < 0)
            {
                throw new ArgumentException("Count tidak boleh negatif");
            }

            // Cek count maksimal 25.000.000
            if (count > 25000000)
            {
                throw new ArgumentException("Count maksimal 25.000.000 per panggilan");
            }

            // Gunakan checked untuk deteksi overflow
            checked
            {
                PlayCount += count;
            }
        }
        catch (OverflowException ex)
        {
            Console.WriteLine("Error: PlayCount melebihi batas maksimum");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
            throw;
        }
    }

    // Method untuk print detail video
    public void PrintVideoDetails()
    {
        try
        {
            Console.WriteLine("--- SayaTube Video ---");
            Console.WriteLine("ID: " + Id);
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Play Count: " + PlayCount);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    // Method private untuk generate random id 5 digit
    private int GenerateRandomId()
    {
        return random.Next(10000, 100000);
    }
}

