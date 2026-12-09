using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace BestJam.EditorTools
{
    /// <summary>
    /// Turns the delivered JPEG portraits into transparent, consistently framed PNGs
    /// and prepares clue close-ups from the source images.
    /// </summary>
    public static class GameArtPipeline
    {
        private const string Root = "Assets/Game/Art";
        private const string CharacterSource = Root + "/Source/Characters";
        private const string CharacterOutput = Root + "/Characters";
        private const string ClueSource = Root + "/Source/Clues";
        private const string ClueOutput = Root + "/Clues";
        private const string Backgrounds = Root + "/Backgrounds";

        [MenuItem("BestJam/Game/Process Art")]
        public static void ProcessAll()
        {
            Directory.CreateDirectory(CharacterOutput);
            Directory.CreateDirectory(ClueOutput);

            ProcessCharacter("CH_01_gleb.jpeg", "CH_01_gleb_neutral.png");
            ProcessCharacter("CH_02_elena.jpeg", "CH_02_elena_neutral.png");
            ProcessCharacter("CH_03_pavel.jpeg", "CH_03_pavel_neutral.png");
            ProcessCharacter("CH_04_nina.jpeg", "CH_04_nina_neutral.png");
            ProcessCharacter("CH_07_director.jpeg", "CH_07_director_neutral.png");

            Crop(ClueSource + "/CL_01_blood_trace.jpeg", ClueOutput + "/CL_01_blood_trace.png", 0.30f, 0.13f, 0.60f, 0.58f);
            CopyClue("CL_02_body.jpeg", "CL_02_body.jpeg");
            CopyClue("CL_04_empty_mark.jpeg", "CL_04_empty_mark.jpeg");
            CopyClue("CL_03_tea_cup.jpeg", "CL_03_tea_cup.jpeg");
            CopyClue("CL_08_keys.jpeg", "CL_08_keys.jpeg");
            CopyClue("CL_09_statue.jpeg", "CL_09_statue.jpeg");
            CopyClue("CL_10_phone.jpeg", "CL_10_phone.jpeg");
            CopyClue("CL_11_debt.jpeg", "CL_11_debt.jpeg");

            Crop(ClueSource + "/CL_05_06_documents.jpeg", ClueOutput + "/CL_05_note.png", 0.55f, 0.12f, 0.84f, 0.40f);
            Crop(ClueSource + "/CL_05_06_documents.jpeg", ClueOutput + "/CL_06_finances.png", 0.08f, 0.08f, 0.58f, 0.78f);
            Crop(ClueSource + "/CL_07_08_logs.jpeg", ClueOutput + "/CL_07_camera_log.png", 0.56f, 0.16f, 0.95f, 0.90f);

            Crop(Backgrounds + "/BG_06_A_storage.jpeg", ClueOutput + "/CL_12_mannequin.png", 0.47f, 0.35f, 0.74f, 0.90f);

            AssetDatabase.Refresh();
            Debug.Log("[BestJam] Character portraits and clue close-ups processed.");
        }

        private static void ProcessCharacter(string sourceName, string outputName)
        {
            if (File.Exists(CharacterOutput + "/" + outputName))
            {
                return; // Already aligned by the art pass.
            }

            string sourcePath = CharacterSource + "/" + sourceName;
            if (!File.Exists(sourcePath))
            {
                Debug.LogWarning("[BestJam] Missing character source: " + sourcePath);
                return;
            }

            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(source, File.ReadAllBytes(sourcePath)))
            {
                Debug.LogWarning("[BestJam] Could not load " + sourcePath);
                return;
            }

            int width = source.width;
            int height = source.height;
            Color32[] pixels = source.GetPixels32();
            bool[] background = new bool[pixels.Length];
            var stack = new int[pixels.Length];
            int stackCount = 0;

            for (int x = 0; x < width; x++)
            {
                TrySeed(x, 0, width, height, pixels, background, stack, ref stackCount);
                TrySeed(x, height - 1, width, height, pixels, background, stack, ref stackCount);
            }

            for (int y = 0; y < height; y++)
            {
                TrySeed(0, y, width, height, pixels, background, stack, ref stackCount);
                TrySeed(width - 1, y, width, height, pixels, background, stack, ref stackCount);
            }

            while (stackCount > 0)
            {
                int index = stack[--stackCount];
                int x = index % width;
                int y = index / width;

                TrySeed(x - 1, y, width, height, pixels, background, stack, ref stackCount);
                TrySeed(x + 1, y, width, height, pixels, background, stack, ref stackCount);
                TrySeed(x, y - 1, width, height, pixels, background, stack, ref stackCount);
                TrySeed(x, y + 1, width, height, pixels, background, stack, ref stackCount);
            }

            for (int i = 0; i < pixels.Length; i++)
            {
                if (background[i])
                {
                    pixels[i].a = 0;
                }
            }

            var output = new Texture2D(width, height, TextureFormat.RGBA32, false);
            output.SetPixels32(pixels);
            output.Apply(false, false);
            File.WriteAllBytes(CharacterOutput + "/" + outputName, output.EncodeToPNG());

            Object.DestroyImmediate(source);
            Object.DestroyImmediate(output);
        }

        private static void TrySeed(
            int x,
            int y,
            int width,
            int height,
            Color32[] pixels,
            bool[] background,
            int[] stack,
            ref int stackCount)
        {
            if (x < 0 || y < 0 || x >= width || y >= height)
            {
                return;
            }

            int index = y * width + x;
            if (background[index] || !IsBackground(pixels[index]))
            {
                return;
            }

            background[index] = true;
            stack[stackCount++] = index;
        }

        private static bool IsBackground(Color32 color)
        {
            int max = Mathf.Max(color.r, Mathf.Max(color.g, color.b));
            int min = Mathf.Min(color.r, Mathf.Min(color.g, color.b));
            return max >= 196 && max - min <= 26;
        }

        private static void CopyClue(string sourceName, string outputName)
        {
            string sourcePath = ClueSource + "/" + sourceName;
            string outputPath = ClueOutput + "/" + outputName;
            if (!File.Exists(sourcePath))
            {
                Debug.LogWarning("[BestJam] Missing clue source: " + sourcePath);
                return;
            }

            File.Copy(sourcePath, outputPath, true);
        }

        private static void Crop(string sourcePath, string outputPath, float x0, float y0, float x1, float y1)
        {
            if (!File.Exists(sourcePath))
            {
                Debug.LogWarning("[BestJam] Missing crop source: " + sourcePath);
                return;
            }

            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            if (!ImageConversion.LoadImage(source, File.ReadAllBytes(sourcePath)))
            {
                Debug.LogWarning("[BestJam] Could not load " + sourcePath);
                return;
            }

            int sw = source.width;
            int sh = source.height;
            int sx = Mathf.Clamp(Mathf.RoundToInt(x0 * sw), 0, sw - 1);
            int sy = Mathf.Clamp(Mathf.RoundToInt(y0 * sh), 0, sh - 1);
            int ex = Mathf.Clamp(Mathf.RoundToInt(x1 * sw), sx + 1, sw);
            int ey = Mathf.Clamp(Mathf.RoundToInt(y1 * sh), sy + 1, sh);
            int cw = ex - sx;
            int ch = ey - sy;

            Color32[] sourcePixels = source.GetPixels32();
            var cropPixels = new Color32[cw * ch];

            for (int y = 0; y < ch; y++)
            {
                int sourceRow = (sy + y) * sw + sx;
                int cropRow = y * cw;
                for (int x = 0; x < cw; x++)
                {
                    cropPixels[cropRow + x] = sourcePixels[sourceRow + x];
                }
            }

            var output = new Texture2D(cw, ch, TextureFormat.RGBA32, false);
            output.SetPixels32(cropPixels);
            output.Apply(false, false);
            File.WriteAllBytes(outputPath, output.EncodeToPNG());

            Object.DestroyImmediate(source);
            Object.DestroyImmediate(output);
        }
    }
}
