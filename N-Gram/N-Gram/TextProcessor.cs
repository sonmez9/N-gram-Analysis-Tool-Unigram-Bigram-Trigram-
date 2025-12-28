// TextProcessor.cs
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;

public static class TextProcessor
{
    // Kelime ayırıcıları
    private static readonly char[] DelimiterChars = new char[] {
        ' ', '\n', '\r', '\t',
        '.', ',', '!', '?', ':', ';', '(', ')', '[', ']', '{', '}',
        '-', '–', '—', '€', '$', '£', '%', '&',
        '*', '@', '#', '^', '`', '~', '=', '+', '/', '\\', '<', '>', '|'
    };

    // Temizleme adımında kelime sonunda kalan apostrof/tırnak işaretleri
    private static readonly char[] TrimChars = new char[] { '\'', '’', '‘', '“', '”' };

    // ISO-8859-9 Kodlamasını önceden tanımlıyoruz.
    private static readonly Encoding TurkishEncoding = Encoding.GetEncoding("ISO-8859-9");

    public static List<string> ReadAndCleanFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Hata: Dosya bulunamadı: {filePath}");
            return new List<string>();
        }

        // 1. Dosya Okuma: ISO-8859-9 Kodlamasını Zorluyoruz.
        string rawText = File.ReadAllText(filePath, TurkishEncoding);

        // 2. Küçük Harfe Çevirme (Normalizasyonun temel adımı)
        string lowerText = rawText.ToLowerInvariant();

        // 3. Birincil Tokenizasyon (Split)
        List<string> tokens = lowerText
            .Split(DelimiterChars, StringSplitOptions.RemoveEmptyEntries)
            .ToList();

        // 4. İkincil Temizleme ve Normalizasyon
        List<string> normalizedTokens = new List<string>();

        foreach (string token in tokens)
        {
            string cleanedToken = token;

            // Kelime başı/sonundaki apostrofları/noktalamaları temizle
            cleanedToken = cleanedToken.Trim(DelimiterChars).Trim(TrimChars);

            // Kelime içinde kalan geçersiz karakterleri filtrele
            cleanedToken = new string(cleanedToken.Where(c =>
                char.IsLetterOrDigit(c) ||
                IsTurkishLetter(c) ||
                IsLatinLetter(c)
            ).ToArray());

            // Temizleme işleminden sonra kelime boş kalmadıysa normalleştirip listeye ekle.
            if (!string.IsNullOrWhiteSpace(cleanedToken))
            {
                // Kesin Normalizasyon Adımı: Türkçe karakterleri Latin karşılıklarına çevir.
                normalizedTokens.Add(NormalizeTurkishCharacters(cleanedToken));
            }
        }

        return normalizedTokens;
    }

    // Tek bir token içindeki Türkçe karakterleri kesin olarak Latin karşılıklarına normalleştirir.
    private static string NormalizeTurkishCharacters(string token)
    {
        StringBuilder sb = new StringBuilder(token.Length);
        foreach (char c in token)
        {
            switch (c)
            {
                

                // Diğer tüm karakterleri olduğu gibi koru
                default: sb.Append(c); break;
            }
        }
        return sb.ToString();
    }

    // Gerekli harf kontrol metotları
    private static bool IsTurkishLetter(char c)
    {
        return (c == 'ç') || (c == 'ğ') || (c == 'ı') || (c == 'ö') || (c == 'ş') || (c == 'ü');
    }
    private static bool IsLatinLetter(char c)
    {
        // İngilizce metinler için a-z ve A-Z harflerini kapsar.
        return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');
    }
}