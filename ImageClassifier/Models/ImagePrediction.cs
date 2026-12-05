using Microsoft.ML.Data;

namespace ImageClassifier.Models;

/// <summary>
/// ML.NET çoklu sınıf tahmin çıktısı.
/// </summary>
public class ImagePrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    [ColumnName("Score")]
    public float[] Score { get; set; } = Array.Empty<float>();
}

/// <summary>
/// Arayüzde ve dosya dışa aktarımında kullanılan tahmin sonucu özeti.
/// </summary>
public class ClassificationResult
{
    public string FilePath { get; set; } = string.Empty;
    public string FileName => Path.GetFileName(FilePath);
    public string PredictedLabel { get; set; } = string.Empty;
    public float Confidence { get; set; }
    public Dictionary<string, float> ClassScores { get; set; } = new();
    public DateTime Timestamp { get; set; } = DateTime.Now;

    public string ToSummaryLine()
        => $"[{Timestamp:HH:mm:ss}] {FileName} -> {PredictedLabel} ({Confidence:P1})";
}
