using System;
using UnityEngine;

namespace SunnyFarm
{
    /// <summary>Procedural farm grounds, fields and simple scenery.</summary>
    public static partial class WorldArt
    {
        public static readonly Color Ink = new Color(.29f, .18f, .08f, 1f);
        public static readonly Color Cream = new Color(1f, .95f, .81f, 1f);
        public static readonly Color Wood = new Color(.62f, .37f, .17f, 1f);
        public static readonly Color WoodDark = new Color(.37f, .22f, .10f, 1f);
        public static readonly Color WhiteWood = new Color(1f, .98f, .90f, 1f);

        static Color Hex(string s) { return GameDB.Hex(s); }
        static Color A(Color c, float a) { c.a = a; return c; }

        static int Px(float wx, int W) { return Mathf.RoundToInt((wx / 16f + .5f) * W); }
        static int Py(float wy, int H) { return Mathf.RoundToInt(wy / 8f * H); }

        static float SdRoundRect(float x, float y, float cx, float cy, float hx, float hy, float r)
        {
            float dx = Mathf.Abs(x - cx) - (hx - r);
            float dy = Mathf.Abs(y - cy) - (hy - r);
            float ox = Mathf.Max(dx, 0f), oy = Mathf.Max(dy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
        }

        static float SegmentDistance(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float len = ab.sqrMagnitude;
            if (len < 0.0001f) return Vector2.Distance(p, a);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / len);
            return Vector2.Distance(p, a + ab * t);
        }

        static float PathDistance(float x, float y, Vector2[][] paths)
        {
            float best = 999f;
            for (int i = 0; i < paths.Length; i++)
            {
                for (int j = 0; j + 1 < paths[i].Length; j++)
                {
                    float d = SegmentDistance(new Vector2(x, y), paths[i][j], paths[i][j + 1]);
                    if (d < best) best = d;
                }
            }
            return best;
        }

        static float Hash(int x, int y, int seed)
        {
            int h = x * 374761393 + y * 668265263 + seed * 69069;
            h = (h ^ (h >> 13)) * 1274126177;
            h = h ^ (h >> 16);
            return (h & 0x7fffffff) / (float)0x7fffffff;
        }

        public static Sprite BaseIsland()
        {
            return Art.Cached("base_island", () =>
            {
                const int W = 2048, H = 1024;
                var p = new Painter(W, H);
                Vector2[][] paths =
                {
                    new[] { new Vector2(.9f, 4.55f), new Vector2(.55f, 3.55f), new Vector2(.05f, 2.65f), new Vector2(-.55f, 1.75f), new Vector2(-.95f, 1.18f) },
                    new[] { new Vector2(.9f, 4.45f), new Vector2(2.3f, 4.15f), new Vector2(3.7f, 3.82f) },
                    new[] { new Vector2(.05f, 2.65f), new Vector2(-1.15f, 2.82f), new Vector2(-2.7f, 3.0f) },
                    new[] { new Vector2(.55f, 3.35f), new Vector2(1.1f, 2.9f) },
                    new[] { new Vector2(.05f, 2.65f), new Vector2(1.6f, 2.5f), new Vector2(3.1f, 2.55f) },
                    new[] { new Vector2(-.95f, 1.18f), new Vector2(-3.2f, 1.35f), new Vector2(-4.6f, 1.6f) }
                };
                Color waterDeep = Hex("#2E8DB4");
                Color waterShallow = Hex("#63C7E0");
                Color grassA = Hex("#7FC94E");
                Color grassB = Hex("#5FAE37");
                Color grassC = Hex("#8FD65B");
                Color pathEdge = Hex("#B9905D");
                Color pathFill = Hex("#E1C084");
                Color plazaEdge = Hex("#A99A7B");
                Color plazaFill = Hex("#D5C8A6");

                for (int y = 0; y < H; y++)
                {
                    float wy = (y + .5f) / H * 8f;
                    for (int x = 0; x < W; x++)
                    {
                        float wx = (x + .5f) / W * 16f - 8f;
                        float noise = (Mathf.PerlinNoise(wx * .48f + 3.1f, wy * .48f + 1.7f) - .5f) * .52f;
                        float sdf = SdRoundRect(wx, wy, 0f, 3.9f, 7.4f, 3.35f, 1.65f) + noise * .42f;
                        bool land = sdf < 0f;

                        if (!land)
                        {
                            float depth = Mathf.Clamp01((wy - .4f) / 7.6f);
                            Color wc = Color.Lerp(waterDeep, waterShallow, depth * .6f + .15f);
                            float wave = Mathf.Sin(wx * 2.4f + wy * 5.1f + Mathf.PerlinNoise(wx * .35f, wy * .35f) * 4f);
                            if (wave > .62f) wc = Color.Lerp(wc, Hex("#B5EDF6"), .30f);
                            if (wave < -.78f) wc = Color.Lerp(wc, Hex("#1F708F"), .25f);
                            if (sdf > -.02f && sdf < .28f)
                                wc = Color.Lerp(wc, new Color(1, 1, 1, .78f), Mathf.Clamp01(1f - Mathf.Abs(sdf - .12f) * 6f) * .7f);
                            p.Set(x, y, wc);
                            continue;
                        }

                        // Grass with soft patches and fine grain.
                        float n1 = Mathf.PerlinNoise(wx * .62f + 10f, wy * .62f + 2f);
                        float n2 = Mathf.PerlinNoise(wx * .19f + 5f, wy * .19f + 8f);
                        Color g = Color.Lerp(grassB, grassA, n1);
                        if (n2 > .60f) g = Color.Lerp(g, grassC, (n2 - .6f) * 1.5f);
                        if (n2 < .36f) g = Color.Lerp(g, grassB, .35f);
                        float speck = Hash(x, y, 7);
                        if (speck > .955f) g = Color.Lerp(g, Hex("#B4E277"), .5f);
                        else if (speck < .035f) g = Color.Lerp(g, Hex("#4B982F"), .35f);

                        // Outer grassy rim.
                        if (sdf > -.16f) g = Color.Lerp(g, Hex("#4C902C"), Mathf.Clamp01((-sdf) / .16f) * .55f);

                        // Plaza in front of the farmhouse.
                        float ex = (wx - .9f) / 2.15f;
                        float ey = (wy - 4.55f) / 1.36f;
                        float plaza = Mathf.Sqrt(ex * ex + ey * ey);
                        if (plaza < 1f)
                        {
                            int tile = Mathf.FloorToInt(wx * 3.2f + wy * 4.1f) + Mathf.FloorToInt(wy * 3.4f - wx * 2.2f);
                            g = (tile & 1) == 0 ? plazaFill : Color.Lerp(plazaFill, plazaEdge, .18f);
                            if (plaza > .88f) g = plazaEdge;
                            if (Hash(x, y, 13) > .96f) g = Color.Lerp(g, plazaEdge, .4f);
                        }

                        // Paths.
                        float pd = PathDistance(wx, wy, paths);
                        if (pd < .60f)
                        {
                            if (pd > .46f) g = Color.Lerp(g, pathEdge, .85f);
                            else
                            {
                                g = pathFill;
                                float pn = Hash(x, y, 3);
                                if (pn > .965f) g = Color.Lerp(g, pathEdge, .8f);
                                else if (pn > .90f) g = Color.Lerp(g, Hex("#F2DDA9"), .55f);
                                if (pd > .40f) g = Color.Lerp(g, pathEdge, .25f);
                            }
                        }

                        p.Set(x, y, g);
                    }
                }

                // Flower and grass clusters.
                var rng = new System.Random(9917);
                Color[] petals = { Hex("#FFF7DA"), Hex("#FFD9E2"), Hex("#FFE477"), Hex("#D7C4FF") };
                for (int i = 0; i < 620; i++)
                {
                    float wx = Mathf.Lerp(-7.2f, 7.2f, (float)rng.NextDouble());
                    float wy = Mathf.Lerp(.55f, 7.25f, (float)rng.NextDouble());
                    if (SdRoundRect(wx, wy, 0f, 3.9f, 7.4f, 3.35f, 1.65f) > -.35f) continue;
                    if (PathDistance(wx, wy, paths) < .7f) continue;
                    int px = Px(wx, W), py = Py(wy, H);
                    int count = 1 + (i % 3);
                    for (int k = 0; k < count; k++)
                    {
                        int fx = px + (int)((rng.NextDouble() - .5) * 16);
                        int fy = py + (int)((rng.NextDouble() - .5) * 12);
                        p.Circle(fx, fy, 2.4f, A(Hex("#4D8C2C"), .75f));
                        p.Circle(fx, fy + 1, 2f, petals[(i + k) % petals.Length]);
                        p.Circle(fx, fy + 1, .9f, Hex("#F4B73D"));
                    }
                }
                for (int i = 0; i < 220; i++)
                {
                    float wx = Mathf.Lerp(-7f, 7f, (float)rng.NextDouble());
                    float wy = Mathf.Lerp(.7f, 7.1f, (float)rng.NextDouble());
                    if (SdRoundRect(wx, wy, 0f, 3.9f, 7.4f, 3.35f, 1.65f) > -.5f) continue;
                    if (PathDistance(wx, wy, paths) < .7f) continue;
                    int px = Px(wx, W), py = Py(wy, H);
                    p.Line(new Vector2(px - 4, py), new Vector2(px - 1, py + 8), 1.5f, A(Hex("#4C8D2A"), .7f));
                    p.Line(new Vector2(px, py), new Vector2(px + 3, py + 9), 1.5f, A(Hex("#5FAE37"), .7f));
                }
                return p.ToSprite(128f, new Vector2(.5f, .5f));
            });
        }

        public static Sprite Field()
        {
            return Art.Cached("field", () =>
            {
                var p = new Painter(256, 160);
                p.Ellipse(128, 46, 112, 19, A(Color.black, .17f));
                // front side of the wooden frame
                p.Poly(new[]
                {
                    new Vector2(10, 86), new Vector2(128, 150), new Vector2(246, 86),
                    new Vector2(246, 73), new Vector2(128, 137), new Vector2(10, 73)
                }, Hex("#6E4524"));
                // wooden border
                p.Poly(new[] { new Vector2(128, 152), new Vector2(246, 87), new Vector2(128, 22), new Vector2(10, 87) }, Hex("#9B6633"));
                p.Poly(new[] { new Vector2(128, 144), new Vector2(234, 87), new Vector2(128, 30), new Vector2(22, 87) }, Hex("#C68A4A"));
                // soil
                p.Poly(new[] { new Vector2(128, 136), new Vector2(224, 87), new Vector2(128, 38), new Vector2(32, 87) }, Hex("#8A5C37"));
                p.Poly(new[] { new Vector2(128, 130), new Vector2(216, 87), new Vector2(128, 44), new Vector2(40, 87) }, Hex("#A06B40"));
                // furrows
                for (int i = 0; i < 5; i++)
                {
                    float t = .08f + i * .17f;
                    Vector2 a = Vector2.Lerp(new Vector2(40, 87), new Vector2(128, 44), t);
                    Vector2 b = Vector2.Lerp(new Vector2(216, 87), new Vector2(128, 130), t);
                    p.Line(a, b, 4.5f, A(Hex("#744928"), .55f));
                }
                // wooden corner posts
                Vector2[] corners = { new Vector2(128, 145), new Vector2(233, 87), new Vector2(128, 29), new Vector2(23, 87) };
                foreach (var c in corners)
                {
                    p.Circle(c.x, c.y + 2, 7, Hex("#6E4524"));
                    p.Circle(c.x, c.y + 4, 5, Hex("#CA9050"));
                }
                // a couple of pebbles / sprouts at edges
                p.Circle(70, 100, 2, Hex("#CBB18B"));
                p.Circle(183, 76, 2, Hex("#CBB18B"));
                p.Line(new Vector2(180, 64), new Vector2(184, 72), 1.5f, Hex("#6E9E3C"));
                return p.ToSprite(256f, new Vector2(.5f, .5f));
            });
        }

        public static Sprite LockedField()
        {
            return Art.Cached("field_locked", () =>
            {
                var p = new Painter(256, 160);
                p.Ellipse(128, 60, 100, 17, A(Color.black, .13f));
                p.Poly(new[] { new Vector2(128, 132), new Vector2(232, 79), new Vector2(128, 26), new Vector2(24, 79) }, Hex("#86C94F"));
                p.Poly(new[] { new Vector2(128, 124), new Vector2(216, 79), new Vector2(128, 34), new Vector2(40, 79) }, Hex("#9DD966"));
                for (int i = 0; i < 14; i++)
                {
                    float a = i * 2.13f;
                    float r = 24 + (i * 17) % 52;
                    p.Circle(128 + Mathf.Cos(a) * r, 79 + Mathf.Sin(a) * r * .5f, 2.2f, i % 3 == 0 ? Hex("#FFF3B0") : Hex("#78B842"));
                }
                // for-sale sign
                p.Rect(121, 54, 10, 48, Hex("#7E5127"));
                p.RoundRect(78, 74, 100, 50, 8, Hex("#8A572A"));
                p.RoundRect(84, 80, 88, 38, 5, Hex("#FBE9C1"));
                p.Circle(118, 99, 13, Hex("#E3A62E"));
                p.Circle(118, 100, 10, Hex("#FFD45E"));
                p.Rect(128, 95, 12, 5, Hex("#B77A1E"));
                p.Rect(132, 90, 5, 15, Hex("#B77A1E"));
                p.Rect(142, 95, 16, 5, Hex("#B77A1E"));
                return p.ToSprite(256f, new Vector2(.5f, .5f));
            });
        }

        public static Sprite Fence()
        {
            return Art.Cached("fence", () =>
            {
                var p = new Painter(300, 180);
                p.Ellipse(150, 28, 138, 16, A(Color.black, .16f));
                for (int i = 0; i < 3; i++)
                {
                    float x = 28 + i * 122;
                    p.RoundRect(x - 8, 18, 17, 124, 7, Hex("#B9A277"));
                    p.RoundRect(x - 6, 22, 12, 116, 5, WhiteWood);
                    p.Poly(new[] { new Vector2(x - 6, 138), new Vector2(x, 158), new Vector2(x + 6, 138) }, WhiteWood);
                    p.Circle(x, 148, 3, Hex("#E9D7B6"));
                }
                p.Line(new Vector2(20, 62), new Vector2(282, 62), 10, Hex("#B9A277"));
                p.Line(new Vector2(20, 65), new Vector2(282, 65), 8, WhiteWood);
                p.Line(new Vector2(20, 108), new Vector2(282, 108), 10, Hex("#B9A277"));
                p.Line(new Vector2(20, 111), new Vector2(282, 111), 8, WhiteWood);
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Pond()
        {
            return Art.Cached("pond", () =>
            {
                var p = new Painter(520, 340);
                p.Ellipse(260, 120, 240, 100, A(Color.black, .15f));
                p.Ellipse(260, 152, 232, 110, Hex("#477B39"));
                p.Ellipse(260, 160, 218, 100, Hex("#2C88A8"));
                p.Ellipse(260, 165, 208, 92, Hex("#49B6D2"));
                p.Ellipse(260, 173, 192, 82, Hex("#71D2E5"));
                // ripples
                for (int i = 0; i < 4; i++)
                    p.Arc(new Vector2(240 + i * 12, 165 + i * 6), 50 + i * 28, 3, 15, 160, A(Color.white, .32f));
                // lily pads
                p.Ellipse(150, 165, 28, 15, Hex("#4C9E3A"));
                p.Ellipse(151, 169, 23, 11, Hex("#6ABC4B"));
                p.Poly(new[] { new Vector2(150, 166), new Vector2(169, 176), new Vector2(157, 169) }, Hex("#71D2E5"));
                p.Ellipse(360, 200, 20, 11, Hex("#4C9E3A"));
                p.Circle(361, 204, 5, Hex("#FFB9C8"));
                p.Ellipse(392, 148, 16, 9, Hex("#4C9E3A"));
                // stones
                for (int i = 0; i < 11; i++)
                {
                    float a = i * .7f;
                    float x = 260 + Mathf.Cos(a) * (190 + i % 4 * 12);
                    float y = 160 + Mathf.Sin(a) * (88 + i % 3 * 7);
                    p.Ellipse(x, y, 12 + i % 4 * 3, 7 + i % 2 * 2, i % 2 == 0 ? Hex("#B9B7A6") : Hex("#9A9A8A"));
                }
                // reeds
                for (int i = 0; i < 6; i++)
                {
                    float x = 92 + i * 13;
                    p.Line(new Vector2(x, 150), new Vector2(x - 4 + i % 3 * 4, 232 + i * 7), 4, Hex("#4E8C36"));
                    if (i % 2 == 0) p.RoundRect(x - 8, 228 + i * 7, 13, 24, 6, Hex("#7B5833"));
                }
                return p.ToSprite(200f, new Vector2(.5f, .5f));
            });
        }

        public static Sprite Board()
        {
            return Art.Cached("board", () =>
            {
                var p = new Painter(280, 340);
                p.Ellipse(140, 28, 108, 19, A(Color.black, .16f));
                p.Rect(48, 20, 15, 175, Hex("#6F4523"));
                p.Rect(217, 20, 15, 175, Hex("#6F4523"));
                p.RoundRect(36, 155, 208, 145, 12, Hex("#70431E"));
                p.RoundRect(28, 161, 224, 137, 12, Hex("#B97A38"));
                p.RoundRect(40, 172, 200, 115, 8, Hex("#F7E8C0"));
                p.Rect(58, 248, 92, 6, Hex("#9A6B36"));
                p.Rect(58, 230, 140, 6, Hex("#9A6B36"));
                p.Rect(58, 212, 118, 6, Hex("#9A6B36"));
                p.Circle(198, 245, 10, Hex("#E9573F"));
                p.RoundRect(195, 242, 6, 14, 3, Hex("#FFF3D8"));
                p.Circle(198, 262, 3, Hex("#FFF3D8"));
                p.Line(new Vector2(140, 300), new Vector2(140, 326), 4, Hex("#6F4523"));
                p.Circle(140, 328, 6, Hex("#FFD45E"));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite SaleSign()
        {
            return Art.Cached("sale_sign", () =>
            {
                var p = new Painter(240, 290);
                p.Ellipse(120, 24, 88, 14, A(Color.black, .16f));
                p.Rect(113, 20, 14, 130, Hex("#7E5127"));
                p.RoundRect(52, 130, 136, 86, 10, Hex("#7E5127"));
                p.RoundRect(58, 138, 124, 70, 7, Hex("#FBE9C1"));
                // coin
                p.Circle(98, 172, 23, Hex("#D79724"));
                p.Circle(98, 175, 19, Hex("#FFD45E"));
                p.Star(98, 176, 10, 4, 5, Hex("#B77A1E"));
                // plus
                p.RoundRect(130, 169, 34, 11, 5, Hex("#D79724"));
                p.RoundRect(141, 158, 11, 34, 5, Hex("#D79724"));
                p.Circle(120, 249, 7, Hex("#86C94F"));
                p.Circle(148, 236, 4, Hex("#E9573F"));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite SheepPen()
        {
            return Art.Cached("sheep_pen", () =>
            {
                var p = new Painter(520, 260);
                p.Ellipse(260, 72, 218, 42, A(Color.black, .12f));
                p.Poly(new[] { new Vector2(260, 190), new Vector2(486, 112), new Vector2(260, 34), new Vector2(34, 112) }, Hex("#C6AE7B"));
                p.Poly(new[] { new Vector2(260, 180), new Vector2(468, 112), new Vector2(260, 44), new Vector2(52, 112) }, Hex("#DCC493"));
                for (int i = 0; i < 22; i++)
                {
                    float a = i * 1.71f;
                    p.Circle(260 + Mathf.Cos(a) * (60 + i * 9), 112 + Mathf.Sin(a) * (20 + i * 3), 2.2f, Hex("#B6A06F"));
                }
                // hay pile
                p.Ellipse(360, 100, 28, 11, Hex("#D7A94C"));
                p.Ellipse(360, 106, 24, 9, Hex("#F0C767"));
                return p.ToSprite(220f, new Vector2(.5f, .5f));
            });
        }

        public static Sprite FrontFence(float widthUnits)
        {
            string key = "front_fence_" + widthUnits.ToString("0.0");
            return Art.Cached(key, () =>
            {
                int W = Mathf.RoundToInt(widthUnits * 190f);
                int H = 190;
                var p = new Painter(W, H);
                int count = Mathf.Max(3, Mathf.RoundToInt(widthUnits / .42f));
                for (int i = 0; i < count; i++)
                {
                    float x = 18 + i * (W - 36f) / (count - 1);
                    p.RoundRect(x - 7, 16, 14, 110, 6, Hex("#B9A277"));
                    p.RoundRect(x - 5, 20, 10, 101, 4, WhiteWood);
                    p.Poly(new[] { new Vector2(x - 5, 117), new Vector2(x, 136), new Vector2(x + 5, 117) }, WhiteWood);
                }
                p.Line(new Vector2(16, 58), new Vector2(W - 16, 58), 9, Hex("#B9A277"));
                p.Line(new Vector2(16, 61), new Vector2(W - 16, 61), 7, WhiteWood);
                p.Line(new Vector2(16, 96), new Vector2(W - 16, 96), 9, Hex("#B9A277"));
                p.Line(new Vector2(16, 99), new Vector2(W - 16, 99), 7, WhiteWood);
                return p.ToSprite(190f, new Vector2(.5f, 0f));
            });
        }
    }
}
