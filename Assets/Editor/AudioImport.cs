using UnityEditor;
using UnityEngine;

/// <summary>Long recordings stay compressed in memory; short ones are ready to play at once.</summary>
public class AudioImport : AssetPostprocessor
{
    private void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith("Assets/Resources/Audio/")) return;
        var importer = (AudioImporter)assetImporter;
        string name = System.IO.Path.GetFileName(assetPath);
        bool isLong = name.StartsWith("music_") || name.StartsWith("amb_");
        AudioImporterSampleSettings settings = importer.defaultSampleSettings;
        settings.loadType = isLong ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
        settings.compressionFormat = AudioCompressionFormat.Vorbis;
        settings.quality = isLong ? 0.55f : 0.7f;
        importer.defaultSampleSettings = settings;
        importer.loadInBackground = isLong;
    }
}
