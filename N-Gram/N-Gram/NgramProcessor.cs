// NgramProcessor.cs
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class NgramProcessor
{
    // Temel N-gram oluşturma ve sayma algoritması
    public static Dictionary<string, int> GenerateAndCountNgrams(List<string> tokens, int n)
    {
        Dictionary<string, int> ngrams = new Dictionary<string, int>();

        // n-gram, n adet kelimeden oluşur. Bu nedenle döngü, listedeki (tokens.Count - n + 1) kadar çalışmalıdır.
        for (int i = 0; i <= tokens.Count - n; i++)
        {
            // Yeni ve daha verimli String.Join kullanımı (n > 1 için)
            // Performansı artırmak için StringBuilder kullanmak daha iyidir ancak kodun temizliği için String.Join kullanıldı.
            string n_gram = string.Join(" ", tokens.GetRange(i, n));

            // Frekansı artırma veya yeni n-gram'ı ekleme (O(1) ortalama zaman karmaşıklığı)
            if (ngrams.ContainsKey(n_gram))
            {
                ngrams[n_gram]++;
            }
            else
            {
                ngrams.Add(n_gram, 1);
            }
        }

        return ngrams;
    }

    // En sık kullanılan ilk 10 N-gram'ı listeleyen metot
    public static List<KeyValuePair<string, int>> GetTopNgrams(Dictionary<string, int> ngrams, int topCount = 10)
    {
        // LINQ kullanarak Dictionary'i frekansa göre büyükten küçüğe sıralayalım ve ilk 10'u alalım.
        return ngrams.OrderByDescending(kv => kv.Value)
                     .Take(topCount)
                     .ToList();
    }
}