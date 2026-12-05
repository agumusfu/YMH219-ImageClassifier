using System.Drawing.Drawing2D;
using ImageClassifier.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Services;

/// <summary>
/// Microsoft.ML kullanarak etiketli görüntü veri seti üzerinden model eğiten,
/// eğitilmiş modeli (.zip) kaydedip yükleyen ve tekli/toplu görüntü tahmini yapan servis.
/// </summary>
public class ImageClassifierService : IDisposable
{
    private readonly MLContext _mlContext;
    private ITransformer? _model;
    private DataViewSchema? _modelSchema;
    private PredictionEngine<ImageInput, ImagePrediction>? _predictionEngine;
    private string[] _classLabels = Array.Empty<string>();
    private bool _disposed;

    public string ModelFilePath { get; }
    public bool IsModelLoaded => _model != null && _predictionEngine != null;
    public IReadOnlyList<string> ClassLabels => _classLabels;

    public ImageClassifierService()
    {
        _mlContext = new MLContext(seed: 42);
        string modelDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-ImageClassifier");
        Directory.CreateDirectory(modelDir);
        ModelFilePath = Path.Combine(modelDir, "image_classifier_model_v3.zip");
    }

    public (bool Success, string Message) TryLoadExistingModel()
    {
        try
        {
            if (!File.Exists(ModelFilePath))
                return (false, "Kayıtlı model bulunamadı. Veri setinden model eğitiliyor...");

            _model = _mlContext.Model.Load(ModelFilePath, out _modelSchema);
            _predictionEngine?.Dispose();
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageInput, ImagePrediction>(_model);
            ExtractClassLabels();
            return (true, $"Eğitilmiş model yüklendi ({_classLabels.Length} sınıf).");
        }
        catch (Exception ex)
        {
            return (false, $"Model yüklenirken hata oluştu: {ex.Message}");
        }
    }

    public (bool Success, string Message, double Accuracy) TrainFromDirectory(string datasetDir)
    {
        try
        {
            if (!Directory.Exists(datasetDir))
                return (false, $"Veri seti klasörü bulunamadı: {datasetDir}", 0);

            var samples = new List<ImageInput>();
            var categories = Directory.GetDirectories(datasetDir);
            if (categories.Length < 2)
                return (false, "Eğitim için en az 2 kategori klasörü gereklidir.", 0);

            foreach (string catDir in categories)
            {
                string label = Path.GetFileName(catDir);
                var files = Directory.GetFiles(catDir, "*.*")
                    .Where(f => IsSupportedImage(f));

                foreach (string file in files)
                {
                    float[]? features = ExtractFeatures(file);
                    if (features != null)
                    {
                        samples.Add(new ImageInput { Features = features, Label = label });
                    }
                }
            }

            if (samples.Count < 4)
                return (false, "Eğitim için yeterli geçerli görüntü bulunamadı.", 0);

            IDataView fullData = _mlContext.Data.LoadFromEnumerable(samples);
            var split = _mlContext.Data.TrainTestSplit(fullData, testFraction: 0.2, seed: 42);

            var pipeline = _mlContext.Transforms.Conversion.MapValueToKey("LabelKey", nameof(ImageInput.Label))
                .Append(_mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                    labelColumnName: "LabelKey",
                    featureColumnName: nameof(ImageInput.Features),
                    l1Regularization: 0.01f,
                    l2Regularization: 0.05f))
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            _model = pipeline.Fit(split.TrainSet);
            _modelSchema = split.TrainSet.Schema;

            var testPreds = _model.Transform(split.TestSet);
            var metrics = _mlContext.MulticlassClassification.Evaluate(testPreds, labelColumnName: "LabelKey");

            // Tüm veri seti üzerinde son modeli eğitip diske kaydet
            _model = pipeline.Fit(fullData);
            _mlContext.Model.Save(_model, fullData.Schema, ModelFilePath);

            _predictionEngine?.Dispose();
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<ImageInput, ImagePrediction>(_model);
            ExtractClassLabels();

            return (true,
                $"Model başarıyla eğitildi ({samples.Count} görüntü, {_classLabels.Length} kategori, Doğruluk: {metrics.MacroAccuracy:P1}).",
                metrics.MacroAccuracy);
        }
        catch (Exception ex)
        {
            return (false, $"Model eğitimi sırasında hata oluştu: {ex.Message}", 0);
        }
    }

    public (bool Success, ClassificationResult? Result, string Message) PredictImage(string imagePath)
    {
        if (!IsModelLoaded || _predictionEngine == null)
            return (false, null, "Önce bir model yüklenmeli veya eğitilmelidir.");

        if (!File.Exists(imagePath))
            return (false, null, $"Görüntü dosyası bulunamadı: {imagePath}");

        try
        {
            float[]? features = ExtractFeatures(imagePath);
            if (features == null)
                return (false, null, $"Geçersiz veya okunamayan görüntü dosyası: {Path.GetFileName(imagePath)}");

            var prediction = _predictionEngine.Predict(new ImageInput { Features = features });
            float[] probs = NormalizeProbabilities(prediction.Score);

            var classScores = new Dictionary<string, float>();
            for (int i = 0; i < probs.Length && i < _classLabels.Length; i++)
            {
                classScores[_classLabels[i]] = probs[i];
            }

            float maxProb = probs.Length > 0 ? probs.Max() : 0f;
            var result = new ClassificationResult
            {
                FilePath = imagePath,
                PredictedLabel = prediction.PredictedLabel,
                Confidence = maxProb,
                ClassScores = classScores.OrderByDescending(k => k.Value)
                                         .ToDictionary(k => k.Key, v => v.Value)
            };

            return (true, result, "Tahmin tamamlandı.");
        }
        catch (Exception ex)
        {
            return (false, null, $"Tahmin sırasında hata oluştu: {ex.Message}");
        }
    }

    public List<ClassificationResult> PredictFolder(string folderPath)
    {
        var results = new List<ClassificationResult>();
        if (!Directory.Exists(folderPath) || !IsModelLoaded) return results;

        var files = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
            .Where(IsSupportedImage);

        foreach (string file in files)
        {
            var (ok, res, _) = PredictImage(file);
            if (ok && res != null) results.Add(res);
        }
        return results;
    }

    private void ExtractClassLabels()
    {
        if (_predictionEngine == null) return;
        try
        {
            var labelBuffer = new VBuffer<ReadOnlyMemory<char>>();
            _predictionEngine.OutputSchema["Score"].Annotations.GetValue("SlotNames", ref labelBuffer);
            _classLabels = labelBuffer.DenseValues().Select(v => v.ToString()).ToArray();
        }
        catch
        {
            _classLabels = Array.Empty<string>();
        }
    }

    private static float[]? ExtractFeatures(string imagePath)
    {
        try
        {
            using var original = new Bitmap(imagePath);
            Rectangle cropRect = FindForegroundBounds(original);
            using var resized = new Bitmap(ImageInput.FeatureWidth, ImageInput.FeatureHeight);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(original,
                    new Rectangle(0, 0, ImageInput.FeatureWidth, ImageInput.FeatureHeight),
                    cropRect,
                    GraphicsUnit.Pixel);
            }

            float[] features = new float[ImageInput.FeatureLength];
            // Renkten bağımsız şekil silüeti + kenar gradyanı + normalize parlaklık (3 kanal x 16x16 = 768)
            float[,] lum = new float[ImageInput.FeatureHeight, ImageInput.FeatureWidth];
            float minL = 1f, maxL = 0f;
            for (int y = 0; y < ImageInput.FeatureHeight; y++)
            {
                for (int x = 0; x < ImageInput.FeatureWidth; x++)
                {
                    Color c = resized.GetPixel(x, y);
                    float l = (0.299f * c.R + 0.587f * c.G + 0.114f * c.B) / 255f;
                    lum[y, x] = l;
                    if (l < minL) minL = l;
                    if (l > maxL) maxL = l;
                }
            }

            float range = Math.Max(0.05f, maxL - minL);
            int idx = 0;
            for (int y = 0; y < ImageInput.FeatureHeight; y++)
            {
                for (int x = 0; x < ImageInput.FeatureWidth; x++)
                {
                    float normL = (lum[y, x] - minL) / range;
                    float gx = x < ImageInput.FeatureWidth - 1 ? Math.Abs(lum[y, x + 1] - lum[y, x]) : 0f;
                    float gy = y < ImageInput.FeatureHeight - 1 ? Math.Abs(lum[y + 1, x] - lum[y, x]) : 0f;
                    float mask = normL > 0.45f ? 1f : 0f;
                    features[idx++] = normL;
                    features[idx++] = mask;
                    features[idx++] = Math.Min(1f, (gx + gy) * 2.5f);
                }
            }
            return features;
        }
        catch
        {
            return null;
        }
    }

    private static Rectangle FindForegroundBounds(Bitmap bmp)
    {
        int w = bmp.Width, h = bmp.Height;
        // Köşe piksellerinden arka plan parlaklığını tahmin et
        float bgLum = (GetLum(bmp.GetPixel(0, 0)) + GetLum(bmp.GetPixel(w - 1, 0))
                     + GetLum(bmp.GetPixel(0, h - 1)) + GetLum(bmp.GetPixel(w - 1, h - 1))) / 4f;

        int minX = w, minY = h, maxX = -1, maxY = -1;
        int step = Math.Max(1, Math.Min(w, h) / 64);
        for (int y = 0; y < h; y += step)
        {
            for (int x = 0; x < w; x += step)
            {
                if (Math.Abs(GetLum(bmp.GetPixel(x, y)) - bgLum) > 0.18f)
                {
                    if (x < minX) minX = x;
                    if (y < minY) minY = y;
                    if (x > maxX) maxX = x;
                    if (y > maxY) maxY = y;
                }
            }
        }

        if (maxX - minX < w / 8 || maxY - minY < h / 8)
            return new Rectangle(0, 0, w, h);

        int pad = Math.Max(2, step * 2);
        int rx = Math.Max(0, minX - pad);
        int ry = Math.Max(0, minY - pad);
        int rw = Math.Min(w - rx, (maxX - minX) + pad * 2);
        int rh = Math.Min(h - ry, (maxY - minY) + pad * 2);
        return new Rectangle(rx, ry, rw, rh);
    }

    private static float GetLum(Color c)
        => (0.299f * c.R + 0.587f * c.G + 0.114f * c.B) / 255f;

    private static float[] NormalizeProbabilities(float[] scores)
    {
        if (scores == null || scores.Length == 0) return Array.Empty<float>();

        // LbfgsMaximumEntropy zaten [0, 1] aralığında ve toplamı ~1 olan olasılıklar döndürür;
        // ikinci kez Softmax uygulamak olasılıkları yapay olarak düşürür.
        float sum = scores.Sum();
        bool alreadyProbabilities = scores.All(s => s >= -0.001f && s <= 1.001f) && sum > 0.95f && sum < 1.05f;
        if (alreadyProbabilities)
        {
            return scores.Select(s => Math.Clamp(s, 0f, 1f)).ToArray();
        }

        float max = scores.Max();
        double expSum = 0;
        double[] exps = new double[scores.Length];
        for (int i = 0; i < scores.Length; i++)
        {
            exps[i] = Math.Exp(scores[i] - max);
            expSum += exps[i];
        }
        float[] probs = new float[scores.Length];
        for (int i = 0; i < scores.Length; i++)
        {
            probs[i] = expSum > 0 ? (float)(exps[i] / expSum) : 0f;
        }
        return probs;
    }

    private static bool IsSupportedImage(string path)
        => path.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
        || path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
        || path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
        || path.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _predictionEngine?.Dispose();
        GC.SuppressFinalize(this);
    }
}
