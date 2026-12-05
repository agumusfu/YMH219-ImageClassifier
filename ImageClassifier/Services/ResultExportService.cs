using System.Text;
using ImageClassifier.Models;

namespace ImageClassifier.Services;

/// <summary>
/// Tekli veya toplu görüntü sınıflandırma sonuçlarını StreamWriter ile .txt dosyasına kaydeden servis.
/// </summary>
public class ResultExportService
{
    public (bool Success, string Message) ExportResults(string filePath, IEnumerable<ClassificationResult> results)
    {
        try
        {
            var list = results.ToList();
            if (list.Count == 0)
                return (false, "Kaydedilecek tahmin sonucu bulunmuyor.");

            string? dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
            writer.WriteLine("=================================================================");
            writer.WriteLine("  YMH 219 - ML.NET Görüntü Sınıflandırma Sonuçları");
            writer.WriteLine($"  Kaydedilme Tarihi: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine($"  Toplam Tahmin:     {list.Count}");
            writer.WriteLine("=================================================================");
            writer.WriteLine();

            foreach (var res in list)
            {
                writer.WriteLine(res.ToSummaryLine());
                if (res.ClassScores.Count > 0)
                {
                    string allScores = string.Join(", ", res.ClassScores.Select(kv => $"{kv.Key}: {kv.Value:P1}"));
                    writer.WriteLine($"   -> Sınıf Skorları: {allScores}");
                }
            }

            return (true, $"Tahmin sonuçları kaydedildi:\n{filePath}");
        }
        catch (Exception ex)
        {
            return (false, $"Sonuçlar kaydedilirken hata oluştu: {ex.Message}");
        }
    }
}
