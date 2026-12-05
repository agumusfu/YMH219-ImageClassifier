using Microsoft.ML.Data;

namespace ImageClassifier.Models;

/// <summary>
/// ML.NET eğitim ve tahmin hattına verilen 16x16 ölçeklenmiş görüntü öznitelik vektörü (768 boyutlu RGB).
/// </summary>
public class ImageInput
{
    public const int FeatureWidth = 16;
    public const int FeatureHeight = 16;
    public const int FeatureLength = FeatureWidth * FeatureHeight * 3; // 768

    [VectorType(FeatureLength)]
    public float[] Features { get; set; } = new float[FeatureLength];

    public string Label { get; set; } = string.Empty;
}
