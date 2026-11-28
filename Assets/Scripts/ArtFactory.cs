using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Procedurally generates every 2D sprite ("model") used by the game and
/// applies the same stylised colour palette as the original 3D game. Each
/// sprite is drawn into a Texture2D and returned as a Sprite. If a matching
/// authored PNG exists under Resources/Sprites it is preferred, otherwise the
/// procedural art is used so the game always runs.
/// </summary>
public static class ArtFactory
{
    public const float PixelsPerUnit = 100f;

    // Palette
    public static readonly Color TrunkBrown   = new Color(0.40f, 0.26f, 0.14f);
    public static readonly Color FoliageGreen = new Color(0.20f, 0.50f, 0.16f);
    public static readonly Color FoliageLight = new Color(0.30f, 0.62f, 0.24f);
    public static readonly Color AppleRed     = new Color(0.85f, 0.10f, 0.08f);
    public static readonly Color StemBrown    = new Color(0.35f, 0.22f, 0.10f);
    public static readonly Color LeafGreen    = new Color(0.25f, 0.55f, 0.18f);
    public static readonly Color SkinPeach    = new Color(0.96f, 0.76f, 0.62f);
    public static readonly Color ClothesBlue  = new Color(0.22f, 0.36f, 0.70f);
    public static readonly Color HatTan       = new Color(0.62f, 0.46f, 0.26f);
    public static readonly Color BootsDark    = new Color(0.16f, 0.12f, 0.10f);
    public static readonly Color WoodBrown    = new Color(0.45f, 0.30f, 0.17f);
    public static readonly Color RoofDark     = new Color(0.24f, 0.17f, 0.12f);
    public static readonly Color Dark         = new Color(0.06f, 0.05f, 0.05f);
    public static readonly Color SoilBrown    = new Color(0.35f, 0.25f, 0.15f);
    public static readonly Color SoilDark     = new Color(0.27f, 0.19f, 0.11f);
    public static readonly Color GroundGreen  = new Color(0.36f, 0.55f, 0.28f);

    static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

    // Typed helpers --------------------------------------------------------
    public static Sprite Soil()      { return GetSprite("Soil"); }
    public static Sprite Apple()     { return GetSprite("Apple"); }
    public static Sprite Worker()    { return GetSprite("FarmWorker"); }
    public static Sprite Warehouse() { return GetSprite("OldWoodenWarehouse"); }
    public static Sprite Tree(string key) { return GetSprite(key); }

    public static Sprite GetSprite(string key)
    {
        if (cache.TryGetValue(key, out Sprite s))
            return s;

        // Prefer an authored PNG "model" if one was imported as a sprite.
        s = Resources.Load<Sprite>("Sprites/" + key);
        if (s != null)
        {
            cache[key] = s;
            return s;
        }

        switch (key)
        {
            case "Soil": s = MakeSoil(); break;
            case "Apple": s = MakeApple(); break;
            case "FarmWorker": s = MakeWorker(); break;
            case "OldWoodenWarehouse": s = MakeWarehouse(); break;
            default: s = MakeTree(key); break;
        }

        cache[key] = s;
        return s;
    }

    // Model makers ---------------------------------------------------------
    static Sprite MakeSoil()
    {
        var c = new Canvas(3.4f, 3.4f);
        c.FillCircle(0f, 0f, 1.5f, SoilDark);
        c.FillCircle(0f, 0f, 1.28f, SoilBrown);
        return c.ToSprite("Soil");
    }

    static Sprite MakeApple()
    {
        var c = new Canvas(0.8f, 0.8f);
        c.FillCircle(0f, 0f, 0.18f, AppleRed);
        c.FillLine(0f, 0.12f, 0f, 0.30f, 0.05f, StemBrown);
        c.FillEllipse(0.10f, 0.28f, 0.09f, 0.05f, LeafGreen);
        return c.ToSprite("Apple");
    }

    static Sprite MakeWorker()
    {
        var c = new Canvas(1.6f, 1.6f);
        c.FillEllipse(-0.18f, -0.30f, 0.10f, 0.13f, BootsDark);
        c.FillEllipse( 0.18f, -0.30f, 0.10f, 0.13f, BootsDark);
        c.FillCircle(-0.30f, 0.05f, 0.09f, ClothesBlue);
        c.FillCircle( 0.30f, 0.05f, 0.09f, ClothesBlue);
        c.FillCircle(0f, 0f, 0.26f, ClothesBlue);
        c.FillCircle(0f, 0.22f, 0.15f, SkinPeach);
        c.FillCircle(0f, 0.24f, 0.20f, HatTan);
        c.FillCircle(0f, 0.26f, 0.13f, HatTan);
        c.FillCircle(0f, 0.42f, 0.04f, SkinPeach);
        return c.ToSprite("FarmWorker");
    }

    static Sprite MakeWarehouse()
    {
        var c = new Canvas(9.2f, 7.2f);
        c.FillRect(0f, 0f, 8.0f, 6.0f, WoodBrown);
        for (float y = -2.4f; y <= 2.4f; y += 0.9f)
            c.FillRect(0f, y, 8.0f, 0.10f, RoofDark);
        c.FillRect(0f, 0f, 0.18f, 6.0f, RoofDark);
        c.FillRect(2.6f, 2.4f, 0.6f, 0.6f, RoofDark);
        c.FillRect(-4.0f, 0f, 0.7f, 2.2f, Dark);
        c.FillRect(-4.45f, 0f, 0.5f, 2.6f, WoodBrown);
        c.FillRect(-2.3f, -2.0f, 0.7f, 0.5f, RoofDark);
        c.FillRect( 2.3f, -2.0f, 0.7f, 0.5f, RoofDark);
        return c.ToSprite("OldWoodenWarehouse");
    }

    static Sprite MakeTree(string key)
    {
        string[] parts = key.Split('_'); // Tree, Size, Level
        string size = parts.Length > 1 ? parts[1] : "Small";
        string level = parts.Length > 2 ? parts[2] : "Barren";

        float trunkR, canopyR;
        switch (size)
        {
            case "Medium": trunkR = 0.16f; canopyR = 1.9f; break;
            case "Large": trunkR = 0.30f; canopyR = 3.3f; break;
            default: trunkR = 0.08f; canopyR = 0.9f; break;
        }

        int lvl;
        switch (level)
        {
            case "Healthy": lvl = 1; break;
            case "Lush": lvl = 2; break;
            default: lvl = 0; break;
        }

        float canvasSize = canopyR * 2.4f;
        var c = new Canvas(canvasSize, canvasSize);
        var rnd = new System.Random((size == "Small" ? 0 : size == "Medium" ? 1 : 2) * 10 + lvl);

        int branches = 7;
        for (int i = 0; i < branches; i++)
        {
            float ang = i * (Mathf.PI * 2f / branches) + (float)rnd.NextDouble() * 0.4f;
            float len = canopyR * (0.55f + 0.25f * (float)rnd.NextDouble());
            float bw = Mathf.Max(0.015f, trunkR * 0.4f);
            c.FillLine(0f, 0f, Mathf.Cos(ang) * len, Mathf.Sin(ang) * len, bw, TrunkBrown);
        }

        c.FillCircle(0f, 0f, trunkR, TrunkBrown);

        if (lvl > 0)
        {
            int blobs = lvl == 1 ? 9 : 20;
            for (int i = 0; i < blobs; i++)
            {
                float ang = (float)rnd.NextDouble() * Mathf.PI * 2f;
                float dist = (float)rnd.NextDouble() * canopyR * 0.85f;
                float br = canopyR * (0.22f + 0.22f * (float)rnd.NextDouble());
                Color col = rnd.NextDouble() < 0.5 ? FoliageGreen : FoliageLight;
                c.FillCircle(Mathf.Cos(ang) * dist, Mathf.Sin(ang) * dist, br, col);
            }
        }

        return c.ToSprite(key);
    }

    // Canvas + raster ------------------------------------------------------
    class Canvas
    {
        Color[] buf;
        int w, h;
        float ppu;

        public Canvas(float worldW, float worldH)
        {
            ppu = PixelsPerUnit;
            w = Mathf.Max(4, Mathf.CeilToInt(worldW * ppu));
            h = Mathf.Max(4, Mathf.CeilToInt(worldH * ppu));
            buf = new Color[w * h];
            for (int i = 0; i < buf.Length; i++) buf[i] = Color.clear;
        }

        float CX { get { return w * 0.5f; } }
        float CY { get { return h * 0.5f; } }

        public Sprite ToSprite(string name)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels(buf);
            t.Apply();
            t.name = name;
            t.filterMode = FilterMode.Bilinear;
            t.wrapMode = TextureWrapMode.Clamp;
            return Sprite.Create(t, new Rect(0f, 0f, w, h), new Vector2(0.5f, 0.5f), ppu);
        }

        public void FillCircle(float wx, float wy, float r, Color c) { Raster.FillCircle(buf, w, h, CX + wx * ppu, CY + wy * ppu, r * ppu, c); }
        public void FillEllipse(float wx, float wy, float rx, float ry, Color c) { Raster.FillEllipse(buf, w, h, CX + wx * ppu, CY + wy * ppu, rx * ppu, ry * ppu, c); }
        public void FillRect(float wcx, float wcy, float ww, float wh, Color c) { Raster.FillRect(buf, w, h, CX + wcx * ppu, CY + wcy * ppu, ww * ppu, wh * ppu, c); }
        public void FillLine(float x0, float y0, float x1, float y1, float thick, Color c) { Raster.FillLine(buf, w, h, CX + x0 * ppu, CY + y0 * ppu, CX + x1 * ppu, CY + y1 * ppu, thick * ppu, c); }
    }

    static class Raster
    {
        static void Blend(Color[] buf, int w, int h, int x, int y, Color c, float a)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            if (a <= 0.0001f) return;
            int i = y * w + x;
            Color d = buf[i];
            float da = d.a;
            float outA = a + da * (1f - a);
            if (outA <= 0.0001f) { buf[i] = Color.clear; return; }
            float inv = 1f / outA;
            buf[i] = new Color(
                (c.r * a + d.r * da * (1f - a)) * inv,
                (c.g * a + d.g * da * (1f - a)) * inv,
                (c.b * a + d.b * da * (1f - a)) * inv,
                outA);
        }

        public static void FillCircle(Color[] buf, int w, int h, float cx, float cy, float r, Color c)
        {
            int x0 = Mathf.FloorToInt(cx - r) - 1, x1 = Mathf.CeilToInt(cx + r) + 1;
            int y0 = Mathf.FloorToInt(cy - r) - 1, y1 = Mathf.CeilToInt(cy + r) + 1;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    Blend(buf, w, h, x, y, c, Mathf.Clamp01(r - d + 0.5f));
                }
        }

        public static void FillEllipse(Color[] buf, int w, int h, float cx, float cy, float rx, float ry, Color c)
        {
            int x0 = Mathf.FloorToInt(cx - rx) - 1, x1 = Mathf.CeilToInt(cx + rx) + 1;
            int y0 = Mathf.FloorToInt(cy - ry) - 1, y1 = Mathf.CeilToInt(cy + ry) + 1;
            float minR = Mathf.Min(rx, ry);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float nx = (x + 0.5f - cx) / rx, ny = (y + 0.5f - cy) / ry;
                    float d = Mathf.Sqrt(nx * nx + ny * ny);
                    Blend(buf, w, h, x, y, c, Mathf.Clamp01((1f - d) * minR + 0.5f));
                }
        }

        public static void FillRect(Color[] buf, int w, int h, float cx, float cy, float rw, float rh, Color c)
        {
            int x0 = Mathf.FloorToInt(cx - rw * 0.5f), x1 = Mathf.CeilToInt(cx + rw * 0.5f);
            int y0 = Mathf.FloorToInt(cy - rh * 0.5f), y1 = Mathf.CeilToInt(cy + rh * 0.5f);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    Blend(buf, w, h, x, y, c, 1f);
        }

        public static void FillLine(Color[] buf, int w, int h, float x0, float y0, float x1, float y1, float thick, Color c)
        {
            float vx = x1 - x0, vy = y1 - y0;
            float len2 = vx * vx + vy * vy;
            float half = thick * 0.5f;
            int minx = Mathf.FloorToInt(Mathf.Min(x0, x1) - half) - 1, maxx = Mathf.CeilToInt(Mathf.Max(x0, x1) + half) + 1;
            int miny = Mathf.FloorToInt(Mathf.Min(y0, y1) - half) - 1, maxy = Mathf.CeilToInt(Mathf.Max(y0, y1) + half) + 1;
            for (int y = miny; y <= maxy; y++)
                for (int x = minx; x <= maxx; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float t = len2 > 1e-6f ? Mathf.Clamp01(((px - x0) * vx + (py - y0) * vy) / len2) : 0f;
                    float dx = px - (x0 + vx * t), dy = py - (y0 + vy * t);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    Blend(buf, w, h, x, y, c, Mathf.Clamp01(half - d + 0.5f));
                }
        }
    }
}
