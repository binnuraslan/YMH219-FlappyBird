using System.Globalization;
using System.Text;

namespace GeceUcusu.Services;

/// <summary>
/// Her zorluk seviyesinin en yüksek skorunu yerel bir metin dosyasında saklar.
/// Dosya biçimi: her satırda "Zorluk=Skor".
/// </summary>
public sealed class HighScoreStore
{
    private readonly string _filePath;
    private readonly Dictionary<string, int> _scores = new(StringComparer.OrdinalIgnoreCase);

    public HighScoreStore(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-GeceUcusu",
            "en-yuksek-skor.txt");
    }

    public string FilePath => _filePath;

    /// <summary>Son okuma/yazma hatasının açıklaması; hata yoksa null.</summary>
    public string? LastError { get; private set; }

    public int Get(string difficultyName)
    {
        return _scores.TryGetValue(difficultyName, out int score) ? score : 0;
    }

    /// <summary>Dosyadaki skorları okur. Dosya yoksa boş listeyle devam edilir.</summary>
    public void Load()
    {
        _scores.Clear();
        LastError = null;

        if (!File.Exists(_filePath))
            return;

        try
        {
            foreach (string line in File.ReadAllLines(_filePath, Encoding.UTF8))
            {
                string[] parts = line.Split('=', 2);
                if (parts.Length == 2
                    && int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int score)
                    && score >= 0)
                {
                    _scores[parts[0].Trim()] = score;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LastError = $"En yüksek skor okunamadı: {ex.Message}";
        }
    }

    /// <summary>Skor rekor ise kaydeder ve true döner.</summary>
    public bool TrySetRecord(string difficultyName, int score)
    {
        if (score <= Get(difficultyName))
            return false;

        _scores[difficultyName] = score;
        Save();
        return true;
    }

    private void Save()
    {
        LastError = null;

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            IEnumerable<string> lines = _scores.Select(pair =>
                $"{pair.Key}={pair.Value.ToString(CultureInfo.InvariantCulture)}");
            File.WriteAllLines(_filePath, lines, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LastError = $"En yüksek skor kaydedilemedi: {ex.Message}";
        }
    }
}
