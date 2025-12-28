// Program.cs
using System.Diagnostics;
using System.Text;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System;


public class Program
{
    // Tanımlanan 9 roman/metin dosyasının listesi (2 Türkçe, 7 İngilizce)
    private static readonly string[] FileNames = new string[]
    {
        "DEĞİŞİM.txt",
        "BİLİM İŞ BAŞINDA.txt",
        "grimms-fairy-tales_1.txt",
        "grimms-fairy-tales_2.txt",
        "grimms-fairy-tales_3.txt",
        "grimms-fairy-tales_4.txt",
        "grimms-fairy-tales_5.txt",
        "grimms-fairy-tales_6.txt",
        "grimms-fairy-tales_7.txt"
    };

    public static void Main(string[] args)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        // KRİTİK AYAR: Konsolun çıktı kodlamasını UTF-8 olarak ayarlama. 
        // Analiz edilen Latinleştirilmiş metinlerin (mudur, icin) bile düzgün basılmasını sağlar.
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;


        Console.WriteLine("--- CME4408 Assignment 1: N-gram Analysis ---");

        AnalyzeCorpus(FileNames);

        Console.WriteLine("\nAnaliz tamamlandı. Rapor verileri yukarıda listelenmiştir.");
        Console.ReadLine();
    }

    private static void AnalyzeCorpus(string[] files)
    {
        foreach (string fileName in files)
        {
            Console.WriteLine($"\n========================================================");
            Console.WriteLine($"Analiz Edilen Dosya: {fileName}");
            Console.WriteLine($"========================================================");

            Stopwatch stopwatch = new Stopwatch();

            // 1. Dosya Okuma ve Temizleme (Tokenizasyon) - Süresini ayrı ölçelim
            stopwatch.Start();
            // TextProcessor.cs ISO-8859-9 ile okuma yapacaktır.
            List<string> tokens = TextProcessor.ReadAndCleanFile(fileName);
            stopwatch.Stop();
            long preprocessingTime = stopwatch.ElapsedMilliseconds;

            Console.WriteLine($"[Süre] Ön İşleme ve Tokenizasyon: {preprocessingTime} ms");
            Console.WriteLine($"Toplam Kelime Sayısı (Token): {tokens.Count}");


            if (tokens.Count == 0)
            {
                Console.WriteLine("Dosya içeriği boş veya okunamadı. Sonraki dosyaya geçiliyor.");
                continue;
            }

            // 2. N-gram Analizi ve Test (N=1, 2, 3 için)
            for (int n = 1; n <= 3; n++)
            {
                Console.WriteLine($"\n--- {n}-Gram Sonuçları ---");

                stopwatch.Restart();
                Dictionary<string, int> ngrams = NgramProcessor.GenerateAndCountNgrams(tokens, n);
                stopwatch.Stop();
                long totalTime = stopwatch.ElapsedMilliseconds;

                // Top 10 öğeyi al
                List<KeyValuePair<string, int>> top10 = NgramProcessor.GetTopNgrams(ngrams);

                // Konsola Çıktı Yazdırma (Rapor İçin Temel Veri)
                Console.WriteLine($"Toplam Çalışma Süresi ({n}-gram): {totalTime} ms");
                Console.WriteLine($"Toplam Farklı {n}-Gram Sayısı: {ngrams.Count}");

                Console.WriteLine("En Sık Görülen İlk 10 (Öğe - Sayısı):");
                int rank = 1;
                foreach (var item in top10)
                {
                    // Artık normalleştirilmiş kelimeler (mudur, icin) burada görünecektir.
                    Console.WriteLine($"  {rank}. '{item.Key}' - {item.Value} kez");
                    rank++;
                }
            }
        }
    }
}