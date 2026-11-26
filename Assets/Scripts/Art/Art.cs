using System;
using System.Collections.Generic;
using UnityEngine;

namespace SunnyFarm
{
    /// <summary>
    /// A tiny software painter used to draw all game art at runtime.
    /// It keeps the project free of paid/licensed art assets.
    /// </summary>
    public class Painter
    {
        public readonly int W, H;
        public readonly Color32[] Pixels;
        static readonly Color32 Clear32 = new Color32(0, 0, 0, 0);

        public Painter(int w, int h)
        {
            W = w; H = h;
            Pixels = new Color32[w * h];
            for (int i = 0; i < Pixels.Length; i++) Pixels[i] = Clear32;
        }

        public void Fill(Color c)
        {
            Color32 c32 = c;
            for (int i = 0; i < Pixels.Length; i++) Pixels[i] = c32;
        }

        public void Set(int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            Pixels[y * W + x] = c;
        }

        public void Blend(int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            float sa = c.a;
            if (sa <= 0f) return;
            int idx = y * W + x;
            Color d = Pixels[idx];
            float outA = sa + d.a * (1f - sa);
            if (outA <= 0.0001f) { Pixels[idx] = Clear32; return; }
            float r = (c.r * sa + d.r * d.a * (1f - sa)) / outA;
            float g = (c.g * sa + d.g * d.a * (1f - sa)) / outA;
            float b = (c.b * sa + d.b * d.a * (1f - sa)) / outA;
            Pixels[idx] = new Color(r, g, b, outA);
        }

        public void Rect(float x, float y, float w, float h, Color c)
        {
            int x0 = Mathf.FloorToInt(x), x1 = Mathf.CeilToInt(x + w);
            int y0 = Mathf.FloorToInt(y), y1 = Mathf.CeilToInt(y + h);
            for (int yy = y0; yy < y1; yy++)
                for (int xx = x0; xx < x1; xx++)
                    if (xx >= x && xx < x + w && yy >= y && yy < y + h) Blend(xx, yy, c);
        }

        public void RoundRect(float x, float y, float w, float h, float r, Color c)
        {
            r = Mathf.Min(r, Mathf.Min(w, h) * 0.5f);
            float cx = x + w * 0.5f, cy = y + h * 0.5f;
            float hx = w * 0.5f - r, hy = h * 0.5f - r;
            int x0 = Mathf.FloorToInt(x - 1), x1 = Mathf.CeilToInt(x + w + 1);
            int y0 = Mathf.FloorToInt(y - 1), y1 = Mathf.CeilToInt(y + h + 1);
            for (int yy = y0; yy < y1; yy++)
            {
                for (int xx = x0; xx < x1; xx++)
                {
                    float dx = Mathf.Abs(xx + 0.5f - cx) - hx;
                    float dy = Mathf.Abs(yy + 0.5f - cy) - hy;
                    dx = Mathf.Max(dx, 0f); dy = Mathf.Max(dy, 0f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01(r + 0.7f - dist);
                    if (dist <= r + 0.7f) { var cc = c; cc.a *= alpha; Blend(xx, yy, cc); }
                }
            }
        }

        public void Ellipse(float cx, float cy, float rx, float ry, Color c)
        {
            int x0 = Mathf.FloorToInt(cx - rx - 1), x1 = Mathf.CeilToInt(cx + rx + 1);
            int y0 = Mathf.FloorToInt(cy - ry - 1), y1 = Mathf.CeilToInt(cy + ry + 1);
            float minR = Mathf.Max(1f, Mathf.Min(rx, ry));
            for (int yy = y0; yy < y1; yy++)
            {
                for (int xx = x0; xx < x1; xx++)
                {
                    float dx = (xx + 0.5f - cx) / rx;
                    float dy = (yy + 0.5f - cy) / ry;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float alpha = Mathf.Clamp01((1f - d) * minR + 0.65f);
                    if (alpha > 0f) { var cc = c; cc.a *= alpha; Blend(xx, yy, cc); }
                }
            }
        }

        public void Circle(float cx, float cy, float r, Color c) { Ellipse(cx, cy, r, r, c); }

        public void RotatedEllipse(float cx, float cy, float rx, float ry, float angleDeg, Color c)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            float ca = Mathf.Cos(rad), sa = Mathf.Sin(rad);
            float extent = Mathf.Max(rx, ry) + 1f;
            int x0 = Mathf.FloorToInt(cx - extent), x1 = Mathf.CeilToInt(cx + extent);
            int y0 = Mathf.FloorToInt(cy - extent), y1 = Mathf.CeilToInt(cy + extent);
            float minR = Mathf.Max(1f, Mathf.Min(rx, ry));
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    float dx = x + .5f - cx, dy = y + .5f - cy;
                    float lx = (dx * ca + dy * sa) / rx;
                    float ly = (-dx * sa + dy * ca) / ry;
                    float d = Mathf.Sqrt(lx * lx + ly * ly);
                    float alpha = Mathf.Clamp01((1f - d) * minR + .65f);
                    if (alpha > 0f) { var cc = c; cc.a *= alpha; Blend(x, y, cc); }
                }
        }

        public void Ring(float cx, float cy, float outer, float inner, Color c)
        {
            int x0 = Mathf.FloorToInt(cx - outer - 1), x1 = Mathf.CeilToInt(cx + outer + 1);
            int y0 = Mathf.FloorToInt(cy - outer - 1), y1 = Mathf.CeilToInt(cy + outer + 1);
            for (int yy = y0; yy < y1; yy++)
                for (int xx = x0; xx < x1; xx++)
                {
                    float d = Mathf.Sqrt((xx + .5f - cx) * (xx + .5f - cx) + (yy + .5f - cy) * (yy + .5f - cy));
                    float a = Mathf.Clamp01(Mathf.Min(d - inner + 0.65f, outer - d + 0.65f));
                    if (a > 0) { var cc = c; cc.a *= a; Blend(xx, yy, cc); }
                }
        }

        public void Line(Vector2 a, Vector2 b, float width, Color c)
        {
            float r = width * 0.5f;
            float minX = Mathf.Min(a.x, b.x) - r - 2, maxX = Mathf.Max(a.x, b.x) + r + 2;
            float minY = Mathf.Min(a.y, b.y) - r - 2, maxY = Mathf.Max(a.y, b.y) + r + 2;
            Vector2 ab = b - a;
            float len2 = Mathf.Max(0.0001f, ab.sqrMagnitude);
            int x0 = Mathf.FloorToInt(minX), x1 = Mathf.CeilToInt(maxX);
            int y0 = Mathf.FloorToInt(minY), y1 = Mathf.CeilToInt(maxY);
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    Vector2 p = new Vector2(x + .5f, y + .5f);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len2);
                    Vector2 closest = a + ab * t;
                    float d = Vector2.Distance(p, closest);
                    float alpha = Mathf.Clamp01(r + 0.7f - d);
                    if (alpha > 0) { var cc = c; cc.a *= alpha; Blend(x, y, cc); }
                }
        }

        public void Poly(Vector2[] pts, Color c)
        {
            if (pts == null || pts.Length < 3) return;
            float minY = float.MaxValue, maxY = float.MinValue, minX = float.MaxValue, maxX = float.MinValue;
            foreach (var p in pts) { minY = Mathf.Min(minY, p.y); maxY = Mathf.Max(maxY, p.y); minX = Mathf.Min(minX, p.x); maxX = Mathf.Max(maxX, p.x); }
            int y0 = Mathf.FloorToInt(minY), y1 = Mathf.CeilToInt(maxY);
            var xs = new List<float>();
            for (int y = y0; y <= y1; y++)
            {
                xs.Clear();
                float scan = y + .5f;
                for (int i = 0; i < pts.Length; i++)
                {
                    Vector2 a = pts[i], b = pts[(i + 1) % pts.Length];
                    if ((a.y <= scan && b.y > scan) || (b.y <= scan && a.y > scan))
                    {
                        float t = (scan - a.y) / (b.y - a.y);
                        xs.Add(a.x + (b.x - a.x) * t);
                    }
                }
                xs.Sort();
                for (int i = 0; i + 1 < xs.Count; i += 2)
                {
                    int xa = Mathf.CeilToInt(xs[i] - 0.5f);
                    int xb = Mathf.FloorToInt(xs[i + 1] - 0.5f);
                    for (int x = xa; x <= xb; x++) Blend(x, y, c);
                }
            }
        }

        public void PolyOutline(Vector2[] pts, float width, Color c)
        {
            if (pts == null) return;
            for (int i = 0; i < pts.Length; i++) Line(pts[i], pts[(i + 1) % pts.Length], width, c);
        }

        public void Star(float cx, float cy, float outer, float inner, int points, Color c, float rotationDeg = 90f)
        {
            var pts = new Vector2[points * 2];
            for (int i = 0; i < points * 2; i++)
            {
                float rad = (rotationDeg + i * 180f / points) * Mathf.Deg2Rad;
                float r = (i % 2 == 0) ? outer : inner;
                pts[i] = new Vector2(cx + Mathf.Cos(rad) * r, cy + Mathf.Sin(rad) * r);
            }
            Poly(pts, c);
        }

        public void Arc(Vector2 center, float radius, float width, float startDeg, float endDeg, Color c, int segments = 24)
        {
            Vector2 prev = center + new Vector2(Mathf.Cos(startDeg * Mathf.Deg2Rad), Mathf.Sin(startDeg * Mathf.Deg2Rad)) * radius;
            for (int i = 1; i <= segments; i++)
            {
                float a = Mathf.Lerp(startDeg, endDeg, i / (float)segments) * Mathf.Deg2Rad;
                Vector2 p = center + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * radius;
                Line(prev, p, width, c);
                prev = p;
            }
        }

        public void NoiseKnobs(System.Random rng, int count, float minX, float maxX, float minY, float maxY, float minR, float maxR, Color c)
        {
            for (int i = 0; i < count; i++)
            {
                float x = Mathf.Lerp(minX, maxX, (float)rng.NextDouble());
                float y = Mathf.Lerp(minY, maxY, (float)rng.NextDouble());
                float r = Mathf.Lerp(minR, maxR, (float)rng.NextDouble());
                Circle(x, y, r, c);
            }
        }

        public Sprite ToSprite(float pixelsPerUnit, Vector2 pivot, Vector4 border = default(Vector4))
        {
            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.name = "Painted_" + W + "x" + H;
            tex.SetPixels32(Pixels);
            tex.Apply(false, false);
            var mesh = SpriteMeshType.FullRect;
            return Sprite.Create(tex, new Rect(0, 0, W, H), pivot, pixelsPerUnit, 0, mesh, border);
        }
    }

    public static class Art
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache() { Cache.Clear(); }

        public static Sprite Cached(string key, Func<Sprite> make)
        {
            if (Cache.TryGetValue(key, out var s) && s != null) return s;
            s = make();
            Cache[key] = s;
            return s;
        }

        public static Sprite FromPainter(string key, Painter p, float ppu, Vector2 pivot, Vector4 border = default(Vector4))
        {
            return Cached(key, () => p.ToSprite(ppu, pivot, border));
        }

        public static Color C(string hex) { return GameDB.Hex(hex); }
        public static Color C(string hex, float a) { var c = GameDB.Hex(hex); c.a = a; return c; }

        // ---------- UI primitives ----------
        static Sprite _rounded;
        public static Sprite Rounded
        {
            get
            {
                if (_rounded != null) return _rounded;
                var p = new Painter(128, 128);
                p.RoundRect(0, 0, 128, 128, 34, Color.white);
                _rounded = p.ToSprite(100f, new Vector2(.5f, .5f), new Vector4(42, 42, 42, 42));
                return _rounded;
            }
        }

        static Sprite _circle;
        public static Sprite Circle
        {
            get
            {
                if (_circle != null) return _circle;
                var p = new Painter(128, 128);
                p.Circle(64, 64, 63, Color.white);
                _circle = p.ToSprite(128f, new Vector2(.5f, .5f));
                return _circle;
            }
        }

        static Sprite _softShadow;
        public static Sprite SoftShadow
        {
            get
            {
                if (_softShadow != null) return _softShadow;
                var p = new Painter(128, 128);
                for (int i = 0; i < 40; i++)
                {
                    float a = 0.02f;
                    p.Ellipse(64, 64, 62 - i, 30 - i * 0.6f, new Color(0, 0, 0, a));
                }
                _softShadow = p.ToSprite(128f, new Vector2(.5f, .5f));
                return _softShadow;
            }
        }

        static Sprite _white;
        public static Sprite White
        {
            get
            {
                if (_white != null) return _white;
                var p = new Painter(4, 4);
                p.Fill(Color.white);
                _white = p.ToSprite(4f, new Vector2(.5f, .5f));
                return _white;
            }
        }

        static Sprite _bar;
        public static Sprite Bar
        {
            get
            {
                if (_bar != null) return _bar;
                var p = new Painter(128, 40);
                p.RoundRect(0, 0, 128, 40, 20, Color.white);
                _bar = p.ToSprite(128f, new Vector2(0f, .5f), new Vector4(20, 0, 20, 0));
                return _bar;
            }
        }

        static Sprite _bubble;
        public static Sprite Bubble
        {
            get
            {
                if (_bubble != null) return _bubble;
                var p = new Painter(160, 160);
                p.Ellipse(80, 91, 67, 59, new Color(.25f, .16f, .08f, .18f));
                p.RoundRect(20, 44, 120, 100, 40, Color.white);
                p.Poly(new[] { new Vector2(67, 56), new Vector2(93, 56), new Vector2(80, 25) }, Color.white);
                p.RoundRect(24, 48, 112, 92, 37, new Color(1f, .98f, .9f, 1f));
                p.Poly(new[] { new Vector2(70, 58), new Vector2(90, 58), new Vector2(80, 32) }, new Color(1f, .98f, .9f, 1f));
                _bubble = p.ToSprite(300f, new Vector2(.5f, .05f));
                return _bubble;
            }
        }

        static Sprite _arrow;
        public static Sprite BigArrow
        {
            get
            {
                if (_arrow != null) return _arrow;
                var p = new Painter(160, 200);
                p.Ellipse(80, 30, 30, 12, new Color(0, 0, 0, .14f));
                var pts = new[]
                {
                    new Vector2(80, 12), new Vector2(140, 82), new Vector2(102, 82),
                    new Vector2(102, 160), new Vector2(58, 160), new Vector2(58, 82), new Vector2(20, 82)
                };
                p.Poly(pts, new Color(.42f, .24f, .08f, 1f));
                var inner = new[]
                {
                    new Vector2(80, 25), new Vector2(126, 76), new Vector2(94, 76),
                    new Vector2(94, 148), new Vector2(66, 148), new Vector2(66, 76), new Vector2(34, 76)
                };
                p.Poly(inner, new Color(1f, .78f, .24f, 1f));
                p.Poly(new[] { new Vector2(80, 32), new Vector2(105, 62), new Vector2(80, 62) }, new Color(1f, .9f, .55f, 1f));
                _arrow = p.ToSprite(320f, new Vector2(.5f, 0f));
                return _arrow;
            }
        }

        // ---------- Icons ----------
        public static Sprite Icon(string id)
        {
            if (string.IsNullOrEmpty(id)) id = "star";
            string key = "icon_" + id;
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var p = new Painter(128, 128);
            DrawIcon(p, id);
            var s = p.ToSprite(128f, new Vector2(.5f, .5f));
            Cache[key] = s;
            return s;
        }

        public static Sprite Avatar(int seed)
        {
            string key = "avatar_" + seed;
            if (Cache.TryGetValue(key, out var cached) && cached != null) return cached;
            var p = new Painter(128, 128);
            Color[] bg = { C("#FFD36E"), C("#9ADB6C"), C("#8ED8F8"), C("#FFA9A2"), C("#C9A7F5"), C("#FFC38F") };
            Color[] skin = { C("#F7C9A3"), C("#EBB68D"), C("#D99A6C"), C("#F3C7A5"), C("#C98455") };
            Color[] hair = { C("#5B3A26"), C("#2F2A26"), C("#7A4B2A"), C("#C97C3C"), C("#3C2D24") };
            Color[] shirt = { C("#E9573F"), C("#4C9FDC"), C("#6FB23F"), C("#B05CC9"), C("#E7A62F") };
            int s = Mathf.Abs(seed);
            p.Circle(64, 64, 62, bg[s % bg.Length]);
            p.Circle(64, 58, 44, skin[s % skin.Length]);
            // hair cap
            p.Ellipse(64, 88, 45, 27, hair[(s / 3) % hair.Length]);
            p.Rect(19, 48, 18, 30, hair[(s / 3) % hair.Length]);
            p.Rect(91, 48, 18, 30, hair[(s / 3) % hair.Length]);
            p.Rect(38, 14, 52, 34, shirt[s % shirt.Length]);
            p.Circle(49, 62, 5, C("#3A2A20"));
            p.Circle(79, 62, 5, C("#3A2A20"));
            p.Circle(49, 64, 2, Color.white);
            p.Circle(79, 64, 2, Color.white);
            p.Arc(new Vector2(64, 50), 14, 4, 200, 340, C("#9B5B43"));
            // hat for some
            if (s % 4 == 0)
            {
                p.Ellipse(64, 100, 35, 9, C("#E8C06A"));
                p.RoundRect(42, 97, 44, 19, 8, C("#F4D27C"));
            }
            var sp = p.ToSprite(128f, new Vector2(.5f, .5f));
            Cache[key] = sp;
            return sp;
        }

        static void DrawIcon(Painter p, string id)
        {
            switch (id)
            {
                case "coin":
                case "coins":
                    p.Circle(64, 60, 52, C("#B26A0A"));
                    p.Circle(64, 64, 50, C("#FFC93C"));
                    p.Circle(64, 64, 42, C("#FFD85C"));
                    p.Star(64, 65, 24, 10, 5, C("#E39A1D"));
                    p.Star(64, 66, 18, 7, 5, C("#FFF0A8"));
                    p.Ellipse(44, 87, 13, 8, new Color(1, 1, 1, .4f));
                    break;
                case "gem":
                    p.Poly(new[] { new Vector2(64, 120), new Vector2(118, 68), new Vector2(64, 16), new Vector2(10, 68) }, C("#14638A"));
                    p.Poly(new[] { new Vector2(64, 112), new Vector2(109, 68), new Vector2(64, 26), new Vector2(19, 68) }, C("#40D0F5"));
                    p.Poly(new[] { new Vector2(64, 112), new Vector2(109, 68), new Vector2(64, 68) }, C("#77E5FF"));
                    p.Poly(new[] { new Vector2(64, 112), new Vector2(19, 68), new Vector2(64, 68) }, C("#24B7E4"));
                    p.Poly(new[] { new Vector2(19, 68), new Vector2(64, 68), new Vector2(64, 26) }, C("#1B95C6"));
                    p.Poly(new[] { new Vector2(92, 72), new Vector2(106, 62), new Vector2(94, 54) }, new Color(1, 1, 1, .7f));
                    break;
                case "star":
                    p.Star(64, 66, 54, 25, 5, C("#B1730D"));
                    p.Star(64, 68, 48, 21, 5, C("#FFD34E"));
                    p.Star(64, 70, 34, 15, 5, C("#FFEB92"));
                    break;
                case "gear":
                    for (int i = 0; i < 8; i++)
                    {
                        float a = i * Mathf.PI / 4f;
                        p.Line(new Vector2(64 + Mathf.Cos(a) * 30, 64 + Mathf.Sin(a) * 30), new Vector2(64 + Mathf.Cos(a) * 55, 64 + Mathf.Sin(a) * 55), 22, C("#7B4A23"));
                        p.Line(new Vector2(64 + Mathf.Cos(a) * 30, 64 + Mathf.Sin(a) * 30), new Vector2(64 + Mathf.Cos(a) * 53, 64 + Mathf.Sin(a) * 53), 14, C("#C78B45"));
                    }
                    p.Circle(64, 64, 34, C("#7B4A23"));
                    p.Circle(64, 64, 28, C("#C9904B"));
                    p.Circle(64, 64, 13, C("#6B3B1C"));
                    break;
                case "cart":
                    p.Circle(38, 28, 16, C("#4A2B16"));
                    p.Circle(38, 28, 9, C("#B77A3B"));
                    p.Circle(92, 28, 16, C("#4A2B16"));
                    p.Circle(92, 28, 9, C("#B77A3B"));
                    p.Rect(20, 45, 88, 41, C("#8A4E24"));
                    p.Rect(26, 51, 76, 30, C("#D18A42"));
                    for (int i = 0; i < 4; i++) p.Rect(28 + i * 19, 51, 9, 30, C("#F7D6A0"));
                    p.Poly(new[] { new Vector2(14, 104), new Vector2(114, 104), new Vector2(100, 72), new Vector2(28, 72) }, C("#E9573F"));
                    p.Rect(14, 102, 100, 8, C("#B23625"));
                    for (int i = 0; i < 3; i++) p.Poly(new[] { new Vector2(30 + i * 26, 104), new Vector2(44 + i * 26, 104), new Vector2(38 + i * 26, 72), new Vector2(24 + i * 26, 72) }, C("#FFF1D0"));
                    p.Rect(20, 42, 88, 8, C("#603617"));
                    break;
                case "barn":
                    p.Rect(18, 30, 92, 64, C("#C9442D"));
                    p.Poly(new[] { new Vector2(8, 92), new Vector2(64, 122), new Vector2(120, 92), new Vector2(108, 78), new Vector2(64, 102), new Vector2(20, 78) }, C("#7E2B20"));
                    p.Rect(18, 30, 92, 8, C("#8E3222"));
                    p.Rect(52, 30, 24, 38, C("#F7E7C8"));
                    p.Line(new Vector2(52, 30), new Vector2(76, 68), 4, C("#B23625"));
                    p.Line(new Vector2(76, 30), new Vector2(52, 68), 4, C("#B23625"));
                    p.Rect(30, 74, 18, 14, C("#FFE7A0"));
                    p.Rect(80, 74, 18, 14, C("#FFE7A0"));
                    p.Star(64, 92, 11, 5, 5, C("#FFE9A8"));
                    break;
                case "bag":
                case "storage":
                    p.Poly(new[] { new Vector2(34, 20), new Vector2(94, 20), new Vector2(112, 100), new Vector2(16, 100) }, C("#8B4F25"));
                    p.RoundRect(16, 20, 96, 88, 26, C("#C98745"));
                    p.Rect(42, 96, 44, 16, C("#9A5D2C"));
                    p.Line(new Vector2(40, 99), new Vector2(88, 99), 8, C("#F1D49A"));
                    p.Circle(64, 62, 27, C("#FFD25A"));
                    p.Star(64, 63, 14, 6, 5, C("#D8941F"));
                    break;
                case "scroll":
                case "orders":
                    p.RoundRect(26, 20, 76, 90, 9, C("#E8C98E"));
                    p.RoundRect(31, 25, 66, 80, 6, C("#FFF4D4"));
                    p.Rect(22, 14, 84, 12, C("#B47432"));
                    p.Rect(22, 102, 84, 12, C("#B47432"));
                    for (int i = 0; i < 4; i++) p.Rect(42, 82 - i * 15, 44, 5, C("#C7A36C"));
                    p.Circle(40, 86, 4, C("#7FB43B"));
                    p.Circle(40, 71, 4, C("#7FB43B"));
                    p.Circle(40, 56, 4, C("#7FB43B"));
                    break;
                case "truck":
                    p.Rect(12, 46, 62, 51, C("#E9573F"));
                    p.RoundRect(68, 34, 46, 55, 10, C("#3F93C8"));
                    p.Poly(new[] { new Vector2(70, 89), new Vector2(102, 89), new Vector2(114, 68), new Vector2(70, 68) }, C("#8ED8F8"));
                    p.Rect(12, 34, 102, 14, C("#B23625"));
                    p.Circle(35, 30, 15, C("#3C2B20"));
                    p.Circle(35, 30, 8, C("#C7C1B8"));
                    p.Circle(93, 30, 15, C("#3C2B20"));
                    p.Circle(93, 30, 8, C("#C7C1B8"));
                    p.Rect(23, 56, 38, 26, C("#FFE0B8"));
                    p.Rect(76, 47, 26, 14, C("#FFE0B8"));
                    break;
                case "board":
                    p.Rect(24, 24, 10, 66, C("#7B4A23"));
                    p.Rect(94, 24, 10, 66, C("#7B4A23"));
                    p.RoundRect(14, 58, 100, 54, 8, C("#B97A38"));
                    p.RoundRect(20, 63, 88, 44, 6, C("#FFEFC5"));
                    p.Rect(30, 88, 52, 5, C("#9A6B36"));
                    p.Rect(30, 77, 66, 5, C("#9A6B36"));
                    p.Circle(92, 68, 9, C("#E9573F"));
                    break;
                case "house":
                    p.Rect(24, 26, 80, 58, C("#F8E3B8"));
                    p.Poly(new[] { new Vector2(12, 84), new Vector2(64, 118), new Vector2(116, 84), new Vector2(104, 72), new Vector2(64, 98), new Vector2(24, 72) }, C("#C8442E"));
                    p.Rect(56, 26, 24, 36, C("#8A4E24"));
                    p.Rect(33, 54, 18, 18, C("#8ED8F8"));
                    p.Rect(86, 54, 18, 18, C("#8ED8F8"));
                    p.Rect(38, 26, 44, 7, C("#B77A3B"));
                    break;
                case "silo":
                    p.RoundRect(38, 20, 52, 78, 16, C("#B8C9CE"));
                    p.Ellipse(64, 96, 26, 18, C("#8FA5AC"));
                    p.Ellipse(64, 100, 26, 12, C("#D7E2E4"));
                    for (int i = 0; i < 4; i++) p.Rect(38, 34 + i * 16, 52, 4, C("#8FA5AC"));
                    p.Rect(42, 24, 44, 10, C("#8D6A4A"));
                    p.Rect(56, 34, 16, 30, C("#7C9299"));
                    break;
                case "windmill":
                    p.Poly(new[] { new Vector2(42, 16), new Vector2(86, 16), new Vector2(76, 82), new Vector2(52, 82) }, C("#D8B47A"));
                    p.Poly(new[] { new Vector2(20, 78), new Vector2(108, 78), new Vector2(64, 112) }, C("#C8442E"));
                    p.Rect(56, 16, 16, 26, C("#7B4A23"));
                    p.Circle(64, 83, 9, C("#7B4A23"));
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * Mathf.PI / 2f + Mathf.PI / 4f;
                        Vector2 end = new Vector2(64 + Mathf.Cos(a) * 48, 83 + Mathf.Sin(a) * 48);
                        p.Line(new Vector2(64, 83), end, 7, C("#7B4A23"));
                        p.Line(new Vector2(64, 83), end, 4, C("#FFF0C8"));
                    }
                    p.Circle(64, 83, 7, C("#A86A30"));
                    break;
                case "bakery":
                    p.Rect(20, 26, 88, 60, C("#F3D9B0"));
                    p.Poly(new[] { new Vector2(10, 86), new Vector2(64, 114), new Vector2(118, 86), new Vector2(104, 72), new Vector2(64, 96), new Vector2(24, 72) }, C("#B05C3B"));
                    p.Rect(52, 26, 24, 34, C("#8A4E24"));
                    p.Rect(28, 54, 20, 18, C("#8ED8F8"));
                    p.Rect(80, 54, 20, 18, C("#8ED8F8"));
                    p.Rect(28, 68, 44, 8, C("#E9573F"));
                    p.Rect(30, 70, 8, 6, C("#FFF1D0"));
                    p.Rect(46, 70, 8, 6, C("#FFF1D0"));
                    p.Rect(62, 70, 8, 6, C("#FFF1D0"));
                    p.Rect(88, 94, 12, 20, C("#9B5B43"));
                    break;
                case "dairy":
                    p.RoundRect(40, 26, 48, 70, 10, C("#EAF4F6"));
                    p.Rect(40, 26, 48, 16, C("#A9D3E0"));
                    p.Rect(44, 88, 40, 10, C("#B8C9CE"));
                    p.RoundRect(54, 92, 20, 16, 5, C("#8FA5AC"));
                    p.Rect(48, 54, 32, 22, C("#4C9FDC"));
                    p.Circle(64, 65, 7, Color.white);
                    break;
                case "stall":
                    p.Rect(20, 25, 88, 45, C("#A86530"));
                    p.Rect(12, 70, 104, 10, C("#7B4A23"));
                    p.Poly(new[] { new Vector2(10, 80), new Vector2(118, 80), new Vector2(110, 110), new Vector2(18, 110) }, C("#E9573F"));
                    for (int i = 0; i < 3; i++) p.Poly(new[] { new Vector2(22 + i * 30, 80), new Vector2(38 + i * 30, 80), new Vector2(34 + i * 30, 110), new Vector2(18 + i * 30, 110) }, C("#FFF1D0"));
                    p.Circle(38, 26, 13, C("#4A2B16"));
                    p.Circle(90, 26, 13, C("#4A2B16"));
                    p.Circle(38, 26, 7, C("#C78B45"));
                    p.Circle(90, 26, 7, C("#C78B45"));
                    break;
                case "chicken":
                    p.Ellipse(58, 56, 34, 30, C("#F8F1E2"));
                    p.Circle(85, 78, 23, C("#FFF8EC"));
                    p.Circle(85, 95, 7, C("#E9573F"));
                    p.Poly(new[] { new Vector2(105, 78), new Vector2(122, 73), new Vector2(105, 68) }, C("#F5B83D"));
                    p.Circle(92, 82, 3, C("#3A2A20"));
                    p.Poly(new[] { new Vector2(44, 56), new Vector2(18, 67), new Vector2(30, 44) }, C("#E7DAC4"));
                    p.Ellipse(57, 51, 18, 16, C("#EDE2CB"));
                    p.Line(new Vector2(50, 28), new Vector2(50, 10), 3, C("#D59A2E"));
                    p.Line(new Vector2(67, 28), new Vector2(67, 10), 3, C("#D59A2E"));
                    p.Circle(47, 37, 5, C("#FFF8EC"));
                    break;
                case "cow":
                    p.Ellipse(64, 68, 44, 38, C("#FFF9F0"));
                    p.Ellipse(34, 82, 18, 12, C("#463C34"));
                    p.Ellipse(88, 54, 16, 11, C("#463C34"));
                    p.Ellipse(64, 52, 25, 19, C("#FFD9C6"));
                    p.Circle(54, 52, 4, C("#6B4237"));
                    p.Circle(74, 52, 4, C("#6B4237"));
                    p.Ellipse(64, 39, 13, 8, C("#E8A08D"));
                    p.Circle(52, 42, 2, C("#6B4237"));
                    p.Circle(76, 42, 2, C("#6B4237"));
                    p.Poly(new[] { new Vector2(20, 92), new Vector2(8, 106), new Vector2(30, 102) }, C("#F8F1E2"));
                    p.Poly(new[] { new Vector2(108, 92), new Vector2(120, 106), new Vector2(98, 102) }, C("#F8F1E2"));
                    p.Circle(52, 100, 4, C("#3A2A20"));
                    p.Circle(76, 100, 4, C("#3A2A20"));
                    break;
                case "egg":
                    p.Ellipse(64, 60, 36, 46, C("#E5D3B4"));
                    p.Ellipse(64, 64, 33, 43, C("#FFF8E8"));
                    p.Ellipse(51, 80, 9, 14, new Color(1, 1, 1, .7f));
                    p.Ellipse(64, 20, 34, 8, new Color(0, 0, 0, .12f));
                    break;
                case "milk":
                    p.RoundRect(42, 22, 44, 82, 10, C("#EAF4F6"));
                    p.Rect(48, 88, 32, 16, C("#D4E6EB"));
                    p.Rect(48, 104, 32, 8, C("#4C9FDC"));
                    p.Rect(42, 48, 44, 30, C("#7FBFE8"));
                    p.Circle(64, 63, 11, Color.white);
                    p.Ellipse(64, 63, 7, 9, C("#EAF4F6"));
                    p.Ellipse(52, 88, 6, 8, new Color(1, 1, 1, .7f));
                    break;
                case "wheat":
                    DrawWheatIcon(p);
                    break;
                case "corn":
                    p.Ellipse(64, 60, 25, 46, C("#F7C93C"));
                    for (int y = 0; y < 6; y++)
                        for (int x = 0; x < 4; x++)
                            p.Circle(49 + x * 10, 28 + y * 13, 5, C("#FFE071"));
                    p.Poly(new[] { new Vector2(42, 88), new Vector2(20, 112), new Vector2(56, 100) }, C("#5B9E34"));
                    p.Poly(new[] { new Vector2(86, 88), new Vector2(110, 112), new Vector2(76, 100) }, C("#73B840"));
                    p.Poly(new[] { new Vector2(40, 40), new Vector2(18, 70), new Vector2(48, 64) }, C("#6DAE3A"));
                    break;
                case "carrot":
                    p.Poly(new[] { new Vector2(42, 90), new Vector2(86, 90), new Vector2(66, 16) }, C("#E9782F"));
                    p.Poly(new[] { new Vector2(48, 88), new Vector2(72, 88), new Vector2(64, 20) }, C("#F59A4A"));
                    for (int i = 0; i < 3; i++) p.Line(new Vector2(50 + i * 10, 72 - i * 14), new Vector2(63 + i * 5, 70 - i * 14), 3, C("#D65F1E"));
                    p.Poly(new[] { new Vector2(64, 88), new Vector2(40, 118), new Vector2(64, 106) }, C("#58A03C"));
                    p.Poly(new[] { new Vector2(64, 88), new Vector2(88, 118), new Vector2(68, 104) }, C("#6BB548"));
                    p.Poly(new[] { new Vector2(64, 90), new Vector2(60, 122), new Vector2(72, 105) }, C("#4C8D34"));
                    break;
                case "tomato":
                    p.Circle(64, 56, 43, C("#C73A2E"));
                    p.Circle(64, 58, 38, C("#E9573F"));
                    p.Ellipse(47, 78, 11, 7, new Color(1, 1, 1, .28f));
                    for (int i = 0; i < 5; i++)
                    {
                        float a = (90 + i * 72) * Mathf.Deg2Rad;
                        p.Line(new Vector2(64, 96), new Vector2(64 + Mathf.Cos(a) * 24, 96 + Mathf.Sin(a) * 16), 7, C("#5E9C35"));
                    }
                    p.Rect(61, 96, 6, 16, C("#4C8D34"));
                    break;
                case "strawberry":
                    p.Poly(new[] { new Vector2(36, 86), new Vector2(92, 86), new Vector2(64, 16) }, C("#C9314E"));
                    p.Ellipse(64, 68, 31, 30, C("#E74364"));
                    p.Poly(new[] { new Vector2(36, 82), new Vector2(92, 82), new Vector2(64, 20) }, C("#E74364"));
                    for (int i = 0; i < 8; i++)
                    {
                        float x = 46 + (i % 3) * 18;
                        float y = 78 - (i / 3) * 18;
                        p.Circle(x, y, 2.5f, C("#FFE9A8"));
                    }
                    for (int i = 0; i < 5; i++)
                    {
                        float a = (90 + i * 72) * Mathf.Deg2Rad;
                        p.Line(new Vector2(64, 94), new Vector2(64 + Mathf.Cos(a) * 22, 94 + Mathf.Sin(a) * 14), 8, C("#5E9C35"));
                    }
                    break;
                case "pumpkin":
                    p.Ellipse(64, 55, 48, 38, C("#C9691A"));
                    p.Ellipse(64, 58, 43, 35, C("#F19827"));
                    p.Ellipse(40, 58, 17, 33, C("#E47E1B"));
                    p.Ellipse(88, 58, 17, 33, C("#E47E1B"));
                    p.Ellipse(64, 58, 15, 34, C("#FFB044"));
                    p.Rect(58, 88, 12, 18, C("#5E7F2C"));
                    p.Ellipse(52, 86, 9, 5, C("#6FA038"));
                    break;
                case "flour":
                    p.RoundRect(32, 20, 64, 78, 20, C("#D7B98B"));
                    p.Poly(new[] { new Vector2(36, 88), new Vector2(92, 88), new Vector2(80, 112), new Vector2(48, 112) }, C("#E6D3B2"));
                    p.Rect(44, 90, 40, 8, C("#B18855"));
                    p.Rect(44, 52, 40, 26, C("#C9A574"));
                    p.Star(64, 65, 13, 6, 5, C("#8E673D"));
                    p.Circle(54, 45, 3, C("#F7F1E5"));
                    p.Circle(66, 40, 2, C("#F7F1E5"));
                    p.Circle(71, 49, 3, C("#F7F1E5"));
                    break;
                case "bread":
                    p.Ellipse(64, 56, 48, 32, C("#A9682C"));
                    p.Ellipse(64, 60, 44, 28, C("#D9984C"));
                    for (int i = 0; i < 3; i++)
                        p.Line(new Vector2(40 + i * 20, 77), new Vector2(52 + i * 16, 43), 5, C("#F4D8A2"));
                    p.Ellipse(64, 30, 38, 7, new Color(0, 0, 0, .12f));
                    break;
                case "butter":
                    p.Poly(new[] { new Vector2(20, 38), new Vector2(64, 58), new Vector2(108, 38), new Vector2(64, 20) }, C("#E8B72F"));
                    p.Poly(new[] { new Vector2(20, 38), new Vector2(64, 58), new Vector2(64, 88), new Vector2(20, 68) }, C("#FFD45E"));
                    p.Poly(new[] { new Vector2(108, 38), new Vector2(64, 58), new Vector2(64, 88), new Vector2(108, 68) }, C("#F2C33D"));
                    p.Poly(new[] { new Vector2(20, 33), new Vector2(64, 53), new Vector2(64, 61), new Vector2(20, 41) }, C("#FFF2B8"));
                    p.Poly(new[] { new Vector2(20, 27), new Vector2(64, 47), new Vector2(64, 53), new Vector2(20, 33) }, C("#EAF4F6"));
                    break;
                case "cheese":
                    p.Poly(new[] { new Vector2(16, 30), new Vector2(112, 30), new Vector2(104, 82), new Vector2(28, 82) }, C("#D49C28"));
                    p.Poly(new[] { new Vector2(20, 35), new Vector2(108, 35), new Vector2(101, 77), new Vector2(31, 77) }, C("#F6C94C"));
                    p.Circle(50, 58, 9, C("#D8A32B"));
                    p.Circle(82, 48, 6, C("#D8A32B"));
                    p.Circle(73, 69, 5, C("#D8A32B"));
                    p.Poly(new[] { new Vector2(16, 30), new Vector2(112, 30), new Vector2(112, 38), new Vector2(16, 38) }, C("#B07D19"));
                    break;
                case "cookie":
                    p.Circle(64, 58, 44, C("#8A5728"));
                    p.Circle(64, 62, 41, C("#C7803F"));
                    for (int i = 0; i < 7; i++)
                    {
                        float a = i * 1.7f;
                        p.Circle(64 + Mathf.Cos(a) * 22, 62 + Mathf.Sin(a) * 22, 5, C("#5A3518"));
                    }
                    p.Circle(46, 86, 4, C("#E9B77A"));
                    break;
                case "lock":
                    p.Ring(64, 78, 30, 20, C("#7A5B2E"));
                    p.Rect(34, 74, 60, 10, C("#B58A3A"));
                    p.RoundRect(26, 20, 76, 62, 12, C("#A87B2E"));
                    p.RoundRect(31, 25, 66, 52, 9, C("#F4C24C"));
                    p.Circle(64, 54, 8, C("#6B4A15"));
                    p.Rect(60, 36, 8, 18, C("#6B4A15"));
                    break;
                case "clock":
                    p.Circle(64, 64, 50, C("#6B4A2A"));
                    p.Circle(64, 64, 44, C("#FFF4D4"));
                    p.Line(new Vector2(64, 64), new Vector2(64, 92), 6, C("#6B4A2A"));
                    p.Line(new Vector2(64, 64), new Vector2(86, 54), 6, C("#6B4A2A"));
                    p.Circle(64, 64, 7, C("#E9573F"));
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * Mathf.PI / 2;
                        p.Circle(64 + Mathf.Cos(a) * 34, 64 + Mathf.Sin(a) * 34, 3, C("#9A876A"));
                    }
                    break;
                case "plus":
                    p.RoundRect(50, 20, 28, 88, 12, C("#FFFFFF"));
                    p.RoundRect(20, 50, 88, 28, 12, C("#FFFFFF"));
                    break;
                case "minus":
                    p.RoundRect(20, 50, 88, 28, 12, C("#FFFFFF"));
                    break;
                case "close":
                    p.Line(new Vector2(30, 30), new Vector2(98, 98), 16, C("#FFFFFF"));
                    p.Line(new Vector2(98, 30), new Vector2(30, 98), 16, C("#FFFFFF"));
                    p.Line(new Vector2(34, 34), new Vector2(94, 94), 8, C("#FFFFFF"));
                    p.Line(new Vector2(94, 34), new Vector2(34, 94), 8, C("#FFFFFF"));
                    break;
                case "check":
                    p.Line(new Vector2(24, 62), new Vector2(54, 32), 14, C("#FFFFFF"));
                    p.Line(new Vector2(54, 32), new Vector2(108, 94), 14, C("#FFFFFF"));
                    break;
                case "leaf":
                    p.Poly(new[] { new Vector2(20, 36), new Vector2(58, 20), new Vector2(100, 40), new Vector2(106, 86), new Vector2(62, 106), new Vector2(28, 80) }, C("#5E9E34"));
                    p.Line(new Vector2(30, 90), new Vector2(94, 38), 5, C("#3F7424"));
                    break;
                case "flower":
                    for (int i = 0; i < 6; i++)
                    {
                        float a = i * Mathf.PI / 3;
                        p.Circle(64 + Mathf.Cos(a) * 28, 64 + Mathf.Sin(a) * 28, 22, C("#FF9EB5"));
                    }
                    p.Circle(64, 64, 20, C("#FFD34E"));
                    break;
                case "sparkle":
                    p.Poly(new[] { new Vector2(64, 118), new Vector2(76, 76), new Vector2(118, 64), new Vector2(76, 52), new Vector2(64, 10), new Vector2(52, 52), new Vector2(10, 64), new Vector2(52, 76) }, C("#FFE47A"));
                    p.Circle(64, 64, 10, Color.white);
                    break;
                case "sound":
                    p.Poly(new[] { new Vector2(22, 50), new Vector2(48, 50), new Vector2(76, 24), new Vector2(76, 104), new Vector2(48, 78), new Vector2(22, 78) }, C("#FFFFFF"));
                    p.Arc(new Vector2(78, 64), 26, 7, -55, 55, C("#FFFFFF"));
                    p.Arc(new Vector2(78, 64), 42, 7, -50, 50, C("#FFFFFF"));
                    break;
                case "reset":
                    p.Arc(new Vector2(64, 64), 38, 12, 30, 330, C("#FFFFFF"));
                    p.Poly(new[] { new Vector2(92, 88), new Vector2(114, 88), new Vector2(108, 62) }, C("#FFFFFF"));
                    break;
                case "home":
                    p.Poly(new[] { new Vector2(64, 112), new Vector2(120, 62), new Vector2(100, 62), new Vector2(100, 20), new Vector2(28, 20), new Vector2(28, 62), new Vector2(8, 62) }, C("#FFFFFF"));
                    break;
                case "info":
                    p.Circle(64, 64, 48, C("#FFFFFF"));
                    p.Circle(64, 64, 36, C("#6FAED9"));
                    p.Circle(64, 84, 6, Color.white);
                    p.RoundRect(59, 32, 10, 38, 5, Color.white);
                    break;
                case "trophy":
                    p.RoundRect(30, 56, 68, 44, 8, C("#D69B28"));
                    p.Arc(new Vector2(28, 76), 20, 6, -80, 100, C("#D69B28"));
                    p.Arc(new Vector2(100, 76), 20, 6, 80, 260, C("#D69B28"));
                    p.Rect(58, 30, 12, 30, C("#B47C1C"));
                    p.RoundRect(38, 16, 52, 16, 6, C("#B47C1C"));
                    p.Star(64, 78, 18, 8, 5, C("#FFE071"));
                    break;
                case "heart":
                    p.Circle(46, 66, 24, C("#E9573F"));
                    p.Circle(82, 66, 24, C("#E9573F"));
                    p.Poly(new[] { new Vector2(23, 66), new Vector2(105, 66), new Vector2(64, 18) }, C("#E9573F"));
                    p.Ellipse(44, 80, 8, 5, new Color(1, 1, 1, .28f));
                    break;
                case "water":
                    p.Poly(new[] { new Vector2(64, 112), new Vector2(104, 62), new Vector2(64, 18), new Vector2(24, 62) }, C("#7FDFFF"));
                    p.Ellipse(52, 74, 8, 14, new Color(1, 1, 1, .5f));
                    break;
                default:
                    p.Star(64, 64, 48, 22, 5, C("#FFD34E"));
                    break;
            }
        }

        static void DrawWheatIcon(Painter p)
        {
            p.Line(new Vector2(64, 8), new Vector2(64, 84), 7, C("#B98224"));
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 4; i++)
                {
                    float y = 46 + i * 16;
                    p.Ellipse(64 + side * 14, y, 10, 7, C("#F4C94B"));
                    p.Ellipse(64 + side * 7, y + 6, 7, 5, C("#FFE071"));
                }
            }
            p.Ellipse(64, 102, 10, 14, C("#F4C94B"));
            p.Ellipse(64, 84, 8, 10, C("#FFE071"));
            p.Ellipse(88, 102, 8, 12, C("#E8B43A"));
            p.Ellipse(40, 102, 8, 12, C("#E8B43A"));
            p.Line(new Vector2(64, 8), new Vector2(44, 26), 4, C("#8C6323"));
            p.Line(new Vector2(64, 8), new Vector2(84, 26), 4, C("#8C6323"));
        }
    }
}
