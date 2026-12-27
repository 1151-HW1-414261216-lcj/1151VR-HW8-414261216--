using System.IO;
using UnityEditor;
using UnityEngine;

public class MakeHw8Sprites : EditorWindow
{
    [MenuItem("Tools/HW8/Generate Sprites")]
    public static void Generate()
    {
        string dir = "Assets/Sprites";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        // 1. 背景 (bg)
        var bg = new Texture2D(256, 256);
        for (int y = 0; y < 256; y++)
        for (int x = 0; x < 256; x++)
            bg.SetPixel(x, y, Color.Lerp(new Color(0.55f, 0.82f, 0.98f), new Color(0.88f, 0.96f, 1f), y / 255f));
        SavePng(bg, $"{dir}/bg.png");

        // 2. 雲朵 (cloud)
        var cloud = MakeBlank(192, 64);
        DrawCircle(cloud, 55, 30, 26, Color.white);
        DrawCircle(cloud, 96, 36, 30, Color.white);
        DrawCircle(cloud, 138, 30, 25, Color.white);
        DrawRect(cloud, 55, 10, 138, 34, Color.white);
        SavePng(cloud, $"{dir}/cloud.png");

        // 3. 終點旗 (flag)
        var flag = MakeBlank(64, 128);
        DrawRect(flag, 14, 10, 22, 118, new Color(0.35f, 0.25f, 0.18f));
        DrawRect(flag, 22, 66, 56, 114, new Color(0.95f, 0.25f, 0.25f));
        SavePng(flag, $"{dir}/flag.png");

        // 4. 貓咪走路三張影格 (cat_walk1 ~ cat_walk3)
        for (int i = 0; i < 3; i++)
        {
            var cat = MakeBlank(64, 64);
            // 身體與頭
            DrawCircle(cat, 32, 30, 16, new Color(1f, 0.72f, 0.35f));
            DrawCircle(cat, 42, 44, 11, new Color(1f, 0.72f, 0.35f));
            // 眼睛
            DrawRect(cat, 45, 45, 48, 49, Color.black);
            // 左右腳依影格位移
            int leftFootY = (i == 0) ? 14 : (i == 1) ? 8 : 12;
            int rightFootY = (i == 0) ? 8 : (i == 1) ? 14 : 10;
            DrawRect(cat, 22, leftFootY, 29, 22, new Color(0.9f, 0.6f, 0.25f));
            DrawRect(cat, 35, rightFootY, 42, 22, new Color(0.9f, 0.6f, 0.25f));
            SavePng(cat, $"{dir}/cat_walk{i + 1}.png");
        }

        AssetDatabase.Refresh();
        Debug.Log("HW8 Sprites generated in Assets/Sprites!");
    }

    static Texture2D MakeBlank(int w, int h)
    {
        var t = new Texture2D(w, h);
        var clear = new Color(0, 0, 0, 0);
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
            t.SetPixel(x, y, clear);
        return t;
    }

    static void DrawRect(Texture2D t, int x0, int y0, int x1, int y1, Color c)
    {
        for (int y = Mathf.Max(0, y0); y < Mathf.Min(t.height, y1); y++)
        for (int x = Mathf.Max(0, x0); x < Mathf.Min(t.width, x1); x++)
            t.SetPixel(x, y, c);
    }

    static void DrawCircle(Texture2D t, int cx, int cy, int r, Color c)
    {
        for (int y = Mathf.Max(0, cy - r); y < Mathf.Min(t.height, cy + r); y++)
        for (int x = Mathf.Max(0, cx - r); x < Mathf.Min(t.width, cx + r); x++)
            if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r)
                t.SetPixel(x, y, c);
    }

    static void SavePng(Texture2D t, string path)
    {
        t.Apply();
        File.WriteAllBytes(path, t.EncodeToPNG());
    }
}