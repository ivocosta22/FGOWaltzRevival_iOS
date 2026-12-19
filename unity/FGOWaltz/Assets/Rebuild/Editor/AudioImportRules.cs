// Import settings for the rebuild's audio. Songs: Vorbis, decompressed on load (the dance clock
// reads AudioSource.timeSamples, which is exact for decompressed clips), loaded when played.
// Scenario voices (Resources/Voice/Vo101_NNNN_NNN): Vorbis 0.5, compressed in memory.
using UnityEditor;
using UnityEngine;

namespace Rebuild
{
    public class AudioImportRules : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            var imp = (AudioImporter)assetImporter;
            if (assetPath.StartsWith("Assets/GameData/Resources/Voice/"))
            {
                // scenario voices: short lines, kept compressed in memory, loaded when played
                var v = imp.defaultSampleSettings;
                v.loadType = AudioClipLoadType.CompressedInMemory;
                v.compressionFormat = AudioCompressionFormat.Vorbis;
                v.quality = 0.5f;
                v.preloadAudioData = false;
                imp.defaultSampleSettings = v;
                imp.loadInBackground = true;
                return;
            }
            if (assetPath.StartsWith("Assets/GameData/Resources/SE/"))
            {
                // sound effects: short, decoded up front so they start without delay
                var e = imp.defaultSampleSettings;
                e.loadType = AudioClipLoadType.DecompressOnLoad;
                e.compressionFormat = AudioCompressionFormat.ADPCM;
                e.preloadAudioData = true;
                imp.defaultSampleSettings = e;
                return;
            }
            if (assetPath.StartsWith("Assets/GameData/Resources/BGM/"))
            {
                // menu music: streamed; loop points are applied by Rebuild.Audio.Sound
                var b = imp.defaultSampleSettings;
                b.loadType = AudioClipLoadType.Streaming;
                b.compressionFormat = AudioCompressionFormat.Vorbis;
                b.quality = 0.6f;
                b.preloadAudioData = false;
                imp.defaultSampleSettings = b;
                return;
            }
            // Versions: the Exhibition's song versions (Sg###_2/3)
            if (!assetPath.StartsWith("Assets/GameData/Audio/Songs/") && !assetPath.StartsWith("Assets/GameData/Audio/Versions/")) return;
            var s = imp.defaultSampleSettings;
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = 0.8f;
            s.preloadAudioData = false;
            imp.defaultSampleSettings = s;
            imp.loadInBackground = false;
        }
    }
}
