using System;
using System.Collections.Generic;

class Film
{
    public string Isim { get; set; }
    public double ImdbPuani { get; set; }
}

class Program
{
    static void Main()
    {
        List<Film> filmler = new List<Film>();

        while (true)
        {
            // Film adı al
            Console.Write("Film adı: ");
            string isim = Console.ReadLine();

            // IMDb puanı al
            Console.Write("IMDb puanı: ");
            double imdb = Convert.ToDouble(Console.ReadLine());

            // Film nesnesi oluşturup listeye ekle
            Film yeniFilm = new Film { Isim = isim, ImdbPuani = imdb };
            filmler.Add(yeniFilm);

            // Kullanıcıya devam edip etmeyeceğini sor
            Console.Write("Yeni bir film eklemek istiyor musunuz? (evet/hayır): ");
            string cevap = Console.ReadLine().ToLower();

            if (cevap != "evet")
                break;
        }

        Console.WriteLine("\n--- Tüm Filmler ---");
        foreach (var film in filmler)
        {
            Console.WriteLine($"{film.Isim} - IMDb: {film.ImdbPuani}");
        }

        Console.WriteLine("\n--- IMDb puanı 4 ile 9 arasındaki filmler ---");
        foreach (var film in filmler)
        {
            if (film.ImdbPuani >= 4 && film.ImdbPuani <= 9)
                Console.WriteLine($"{film.Isim} - IMDb: {film.ImdbPuani}");
        }

        Console.WriteLine("\n--- İsmi 'A' ile başlayan filmler ---");
        foreach (var film in filmler)
        {
            if (film.Isim.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                Console.WriteLine($"{film.Isim} - IMDb: {film.ImdbPuani}");
        }
    }
}