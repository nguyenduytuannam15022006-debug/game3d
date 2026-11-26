using UnityEngine;

namespace SunnyFarm
{
    public static partial class WorldArt
    {
        public static Sprite Tree(int variant)
        {
            string key = "tree_" + variant;
            return Art.Cached(key, () =>
            {
                var p = new Painter(380, 480);
                p.Ellipse(190, 34, 130, 26, A(Color.black, .16f));
                // trunk
                p.Poly(new[] { new Vector2(172, 30), new Vector2(210, 30), new Vector2(204, 190), new Vector2(178, 190) }, new Color(.45f, .28f, .13f));
                p.Poly(new[] { new Vector2(174, 30), new Vector2(190, 30), new Vector2(188, 190), new Vector2(178, 190) }, new Color(.58f, .37f, .18f));
                p.Line(new Vector2(188, 160), new Vector2(140, 230), 11, new Color(.45f, .28f, .13f));
                p.Line(new Vector2(195, 170), new Vector2(246, 242), 10, new Color(.45f, .28f, .13f));
                p.Line(new Vector2(187, 145), new Vector2(170, 250), 8, new Color(.45f, .28f, .13f));

                Color dark = variant == 2 ? new Color(.40f, .55f, .24f) : new Color(.24f, .50f, .17f);
                Color mid = variant == 2 ? new Color(.55f, .72f, .30f) : new Color(.36f, .65f, .22f);
                Color light = variant == 2 ? new Color(.75f, .84f, .44f) : new Color(.55f, .78f, .30f);
                Vector2[] blobs =
                {
                    new Vector2(190, 338),
                    new Vector2(108, 296),
                    new Vector2(272, 300),
                    new Vector2(142, 392),
                    new Vector2(244, 400),
                    new Vector2(190, 430)
                };
                foreach (var b in blobs)
                    p.Ellipse(b.x, b.y, b.x == 190 ? 126 : 90, b.y < 380 ? 84 : 68, dark);
                p.Ellipse(190, 336, 122, 100, mid);
                p.Ellipse(104, 294, 80, 70, mid);
                p.Ellipse(276, 300, 82, 70, mid);
                p.Ellipse(142, 394, 72, 56, mid);
                p.Ellipse(246, 402, 70, 56, mid);
                p.Ellipse(190, 432, 58, 42, mid);
                // highlights
                p.Ellipse(152, 360, 65, 44, A(light, .65f));
                p.Ellipse(246, 348, 52, 34, A(light, .45f));
                p.Ellipse(116, 312, 42, 28, A(light, .55f));
                p.Ellipse(194, 414, 42, 24, A(light, .40f));
                // leaf clusters
                for (int i = 0; i < 30; i++)
                {
                    float a = i * 2.13f;
                    float rx = 30 + (i * 23) % 82;
                    float ry = 14 + (i * 17) % 40;
                    p.Circle(190 + Mathf.Cos(a) * rx, 330 + Mathf.Sin(a) * ry, 2.2f, A(light, .65f));
                }
                if (variant == 0)
                {
                    Vector2[] apples = {
                        new Vector2(128, 342), new Vector2(165, 390), new Vector2(224, 362), new Vector2(262, 320),
                        new Vector2(148, 308), new Vector2(198, 312), new Vector2(244, 398), new Vector2(110, 360)
                    };
                    foreach (var a in apples)
                    {
                        p.Circle(a.x, a.y, 8.5f, new Color(.72f, .13f, .10f));
                        p.Circle(a.x, a.y + 1, 7.5f, new Color(.91f, .24f, .18f));
                        p.Circle(a.x - 2, a.y + 4, 2, A(Color.white, .5f));
                        p.Line(new Vector2(a.x, a.y + 7), new Vector2(a.x + 2, a.y + 12), 2, new Color(.40f, .27f, .11f));
                    }
                }
                else if (variant == 2)
                {
                    for (int i = 0; i < 14; i++)
                    {
                        float a = i * 2.31f;
                        float x = 190 + Mathf.Cos(a) * (35 + (i * 19) % 65);
                        float y = 335 + Mathf.Sin(a) * (18 + (i * 11) % 55);
                        p.Circle(x, y, 5, new Color(1f, .83f, .88f));
                        p.Circle(x, y, 2.2f, new Color(1f, .60f, .68f));
                    }
                }
                return p.ToSprite(280f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Bush(bool flowers)
        {
            string key = flowers ? "bush_flower" : "bush";
            return Art.Cached(key, () =>
            {
                var p = new Painter(240, 190);
                p.Ellipse(120, 28, 82, 16, A(Color.black, .14f));
                p.Ellipse(80, 86, 58, 48, new Color(.27f, .53f, .18f));
                p.Ellipse(160, 90, 56, 45, new Color(.27f, .53f, .18f));
                p.Ellipse(120, 112, 58, 52, new Color(.27f, .53f, .18f));
                p.Ellipse(80, 92, 52, 42, new Color(.38f, .66f, .24f));
                p.Ellipse(160, 96, 50, 40, new Color(.38f, .66f, .24f));
                p.Ellipse(120, 118, 52, 47, new Color(.47f, .73f, .28f));
                p.Ellipse(104, 128, 30, 24, A(new Color(.61f, .82f, .36f), .8f));
                if (flowers)
                {
                    Color[] cols = { new Color(1f, .92f, .57f), new Color(1f, .63f, .71f), new Color(1f, .98f, .87f) };
                    for (int i = 0; i < 12; i++)
                    {
                        float a = i * 2.3f;
                        float x = 120 + Mathf.Cos(a) * (18 + (i * 13) % 42);
                        float y = 100 + Mathf.Sin(a) * (10 + (i * 7) % 28);
                        p.Circle(x, y, 4.5f, cols[i % 3]);
                        p.Circle(x, y, 1.8f, new Color(.95f, .72f, .18f));
                    }
                }
                return p.ToSprite(240f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite FlowerBed()
        {
            return Art.Cached("flower_bed", () =>
            {
                var p = new Painter(280, 190);
                p.Ellipse(140, 24, 106, 15, A(Color.black, .14f));
                p.Poly(new[] { new Vector2(140, 120), new Vector2(252, 66), new Vector2(140, 16), new Vector2(28, 66) }, Hex("#7C5128"));
                p.Poly(new[] { new Vector2(140, 112), new Vector2(244, 66), new Vector2(140, 24), new Vector2(36, 66) }, Hex("#5D3C1B"));
                p.Poly(new[] { new Vector2(140, 108), new Vector2(238, 66), new Vector2(140, 28), new Vector2(42, 66) }, Hex("#6C9E3C"));
                p.Poly(new[] { new Vector2(140, 106), new Vector2(242, 66), new Vector2(242, 56), new Vector2(140, 96), new Vector2(38, 56), new Vector2(38, 66) }, Hex("#9E6B34"));
                Color[] cols = { new Color(1f, .63f, .71f), new Color(1f, .87f, .38f), new Color(.83f, .66f, 1f), new Color(1f, .98f, .86f) };
                for (int i = 0; i < 9; i++)
                {
                    float x = 74 + (i % 5) * 33;
                    float y = 50 + (i / 5) * 24 + (i % 2) * 4;
                    p.Line(new Vector2(x, y), new Vector2(x, y + 24), 3, new Color(.33f, .57f, .20f));
                    for (int k = 0; k < 5; k++)
                    {
                        float a = k * Mathf.PI * 0.4f;
                        p.Circle(x + Mathf.Cos(a) * 8, y + 28 + Mathf.Sin(a) * 8, 5, cols[i % 4]);
                    }
                    p.Circle(x, y + 28, 3.5f, new Color(.96f, .72f, .23f));
                }
                return p.ToSprite(230f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite HayBale()
        {
            return Art.Cached("hay", () =>
            {
                var p = new Painter(250, 200);
                p.Ellipse(125, 26, 86, 15, A(Color.black, .15f));
                p.RoundRect(44, 34, 112, 64, 30, Hex("#D09A36"));
                p.RoundRect(50, 40, 100, 52, 26, Hex("#F1C45C"));
                p.Rect(92, 40, 14, 52, Hex("#C98C2A"));
                p.Rect(46, 62, 108, 5, A(Hex("#A87322"), .4f));
                p.Rect(46, 84, 108, 5, A(Hex("#A87322"), .4f));
                p.RoundRect(106, 86, 100, 58, 26, Hex("#D09A36"));
                p.RoundRect(111, 91, 90, 47, 23, Hex("#F6CE69"));
                p.Rect(150, 91, 12, 47, Hex("#C98C2A"));
                p.Line(new Vector2(126, 158), new Vector2(132, 178), 3, Hex("#E0B24B"));
                p.Line(new Vector2(140, 156), new Vector2(134, 172), 3, Hex("#F6D77A"));
                return p.ToSprite(230f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Barrel()
        {
            return Art.Cached("barrel", () =>
            {
                var p = new Painter(180, 230);
                p.Ellipse(90, 24, 63, 13, A(Color.black, .16f));
                p.RoundRect(30, 24, 120, 168, 38, Hex("#6B4422"));
                p.RoundRect(36, 30, 108, 156, 34, Hex("#A86A33"));
                p.Rect(32, 58, 116, 16, Hex("#5D5A55"));
                p.Rect(32, 128, 116, 16, Hex("#5D5A55"));
                p.Rect(32, 64, 116, 4, Hex("#918C82"));
                p.Rect(32, 134, 116, 4, Hex("#918C82"));
                for (int i = 0; i < 4; i++) p.Line(new Vector2(52 + i * 24, 38), new Vector2(52 + i * 24, 178), 2, A(Hex("#7C4A22"), .5f));
                p.Ellipse(90, 188, 60, 17, Hex("#7A4A25"));
                p.Ellipse(90, 191, 54, 13, Hex("#D29B59"));
                p.Ellipse(90, 194, 48, 10, Hex("#8F5A2B"));
                p.Ellipse(70, 196, 10, 4, A(Color.white, .20f));
                return p.ToSprite(230f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Crate()
        {
            return Art.Cached("crate", () =>
            {
                var p = new Painter(210, 190);
                p.Ellipse(105, 24, 79, 14, A(Color.black, .14f));
                p.Poly(new[] { new Vector2(105, 120), new Vector2(192, 74), new Vector2(105, 28), new Vector2(18, 74) }, Hex("#6F4523"));
                p.Poly(new[] { new Vector2(105, 112), new Vector2(182, 74), new Vector2(105, 36), new Vector2(28, 74) }, Hex("#B97E3F"));
                p.Poly(new[] { new Vector2(105, 112), new Vector2(182, 74), new Vector2(182, 84), new Vector2(105, 122) }, Hex("#8C592C"));
                p.Poly(new[] { new Vector2(105, 122), new Vector2(182, 84), new Vector2(182, 74), new Vector2(105, 112) }, Hex("#6F4523"));
                p.Line(new Vector2(42, 74), new Vector2(105, 108), 4, Hex("#8C592C"));
                p.Line(new Vector2(168, 74), new Vector2(105, 108), 4, Hex("#8C592C"));
                // carrots peeking
                p.Poly(new[] { new Vector2(86, 103), new Vector2(98, 106), new Vector2(93, 134) }, new Color(.90f, .47f, .16f));
                Leaf(p, 93, 130, 16, 80, LeafLight, StemGreen);
                p.Circle(118, 102, 9, new Color(.95f, .71f, .19f));
                p.Circle(118, 101, 7, new Color(1f, .86f, .35f));
                p.Circle(130, 92, 8, new Color(.88f, .26f, .18f));
                return p.ToSprite(230f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Lamp()
        {
            return Art.Cached("lamp", () =>
            {
                var p = new Painter(170, 340);
                p.Ellipse(85, 24, 45, 11, A(Color.black, .16f));
                p.RoundRect(66, 22, 38, 28, 8, Hex("#3B4A3A"));
                p.Rect(76, 44, 18, 218, Hex("#42523F"));
                p.Rect(80, 48, 6, 210, Hex("#66745E"));
                p.RoundRect(54, 200, 62, 74, 20, Hex("#3A4638"));
                p.RoundRect(60, 206, 50, 60, 16, new Color(1f, .88f, .38f));
                p.Ellipse(85, 236, 17, 22, new Color(1f, .97f, .68f));
                p.Poly(new[] { new Vector2(48, 270), new Vector2(122, 270), new Vector2(85, 304) }, Hex("#3A4638"));
                p.Circle(85, 310, 5, Hex("#3A4638"));
                p.Line(new Vector2(44, 270), new Vector2(126, 270), 4, Hex("#2C382B"));
                return p.ToSprite(240f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Bench()
        {
            return Art.Cached("bench", () =>
            {
                var p = new Painter(300, 190);
                p.Ellipse(150, 22, 122, 15, A(Color.black, .14f));
                p.Rect(34, 66, 232, 20, Hex("#7B4A23"));
                p.Rect(34, 68, 232, 12, Hex("#C1884A"));
                for (int i = 0; i < 3; i++) p.Rect(44 + i * 74, 98, 56, 28, Hex("#9B6633"));
                p.Rect(34, 96, 232, 8, Hex("#6F4523"));
                p.Rect(50, 24, 15, 52, Hex("#6F4523"));
                p.Rect(235, 24, 15, 52, Hex("#6F4523"));
                p.Rect(196, 40, 18, 66, Hex("#6F4523"));
                return p.ToSprite(240f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Rock()
        {
            return Art.Cached("rock", () =>
            {
                var p = new Painter(200, 150);
                p.Ellipse(100, 22, 78, 13, A(Color.black, .14f));
                p.Poly(new[] { new Vector2(22, 44), new Vector2(46, 92), new Vector2(98, 128), new Vector2(158, 104), new Vector2(178, 58), new Vector2(132, 30), new Vector2(70, 26) }, Hex("#858B84"));
                p.Poly(new[] { new Vector2(38, 54), new Vector2(60, 98), new Vector2(100, 118), new Vector2(148, 96), new Vector2(160, 62), new Vector2(118, 44) }, Hex("#B1B7AC"));
                p.Poly(new[] { new Vector2(60, 98), new Vector2(100, 118), new Vector2(104, 74) }, Hex("#969D94"));
                p.Ellipse(86, 90, 24, 14, A(Hex("#D7DACD"), .55f));
                p.Circle(138, 78, 4, Hex("#9AA197"));
                return p.ToSprite(240f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Well()
        {
            return Art.Cached("well", () =>
            {
                var p = new Painter(320, 380);
                p.Ellipse(160, 30, 118, 20, A(Color.black, .15f));
                p.Ellipse(160, 84, 102, 34, Hex("#6C6B5D"));
                p.RoundRect(60, 64, 200, 66, 26, Hex("#8C8B7C"));
                p.Ellipse(160, 118, 100, 34, Hex("#B5B3A2"));
                p.Ellipse(160, 118, 78, 24, Hex("#31596B"));
                p.Ellipse(160, 114, 62, 17, Hex("#4C9CB4"));
                for (int i = 0; i < 7; i++)
                    p.Ellipse(92 + i * 23, 132 + (i % 2) * 6, 16, 9, i % 2 == 0 ? Hex("#A5A290") : Hex("#979583"));
                p.Rect(66, 126, 16, 146, Hex("#6F4523"));
                p.Rect(238, 126, 16, 146, Hex("#6F4523"));
                p.Poly(new[] { new Vector2(40, 274), new Vector2(280, 274), new Vector2(160, 344) }, Hex("#A94A36"));
                p.Poly(new[] { new Vector2(58, 278), new Vector2(262, 278), new Vector2(160, 332) }, Hex("#CB654B"));
                p.Line(new Vector2(52, 276), new Vector2(50, 300), 5, Hex("#7B3729"));
                p.Line(new Vector2(268, 276), new Vector2(270, 300), 5, Hex("#7B3729"));
                p.Rect(104, 202, 112, 10, Hex("#6F4523"));
                p.Circle(160, 208, 12, Hex("#C9B68F"));
                p.Line(new Vector2(160, 202), new Vector2(160, 168), 3, Hex("#7E6747"));
                p.RoundRect(146, 146, 28, 25, 8, Hex("#8A6B42"));
                return p.ToSprite(230f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Beehive()
        {
            return Art.Cached("beehive", () =>
            {
                var p = new Painter(180, 200);
                p.Ellipse(90, 22, 58, 11, A(Color.black, .14f));
                p.Rect(82, 22, 16, 40, Hex("#8A6238"));
                p.Ellipse(90, 68, 56, 38, Hex("#D9A538"));
                p.Ellipse(90, 88, 60, 36, Hex("#E8B647"));
                p.Ellipse(90, 108, 54, 31, Hex("#D9A538"));
                p.Ellipse(90, 126, 44, 24, Hex("#E8B647"));
                p.Ellipse(90, 140, 30, 16, Hex("#F0C75E"));
                for (int i = 0; i < 4; i++) p.Ellipse(90, 72 + i * 16, 50 - i * 4, 4, A(Hex("#B78426"), .4f));
                p.Circle(90, 64, 10, Hex("#6D4B22"));
                p.Ellipse(62, 100, 9, 5, A(Color.white, .25f));
                // bees
                p.Ellipse(136, 150, 6, 4, new Color(1f, .83f, .22f));
                p.Line(new Vector2(133, 150), new Vector2(139, 150), 1.5f, Hex("#4D3A20"));
                p.Ellipse(148, 132, 5, 3.5f, new Color(1f, .83f, .22f));
                p.Line(new Vector2(145, 132), new Vector2(151, 132), 1.5f, Hex("#4D3A20"));
                return p.ToSprite(250f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Scarecrow()
        {
            return Art.Cached("scarecrow", () =>
            {
                var p = new Painter(230, 360);
                p.Ellipse(115, 26, 70, 13, A(Color.black, .15f));
                p.Rect(110, 24, 11, 208, Hex("#6F4523"));
                p.Rect(42, 172, 148, 10, Hex("#6F4523"));
                // shirt
                p.Poly(new[] { new Vector2(88, 100), new Vector2(142, 100), new Vector2(154, 182), new Vector2(76, 182) }, Hex("#4C8FBD"));
                p.Poly(new[] { new Vector2(66, 164), new Vector2(88, 158), new Vector2(88, 184), new Vector2(58, 186) }, Hex("#4C8FBD"));
                p.Poly(new[] { new Vector2(142, 158), new Vector2(164, 164), new Vector2(172, 186), new Vector2(142, 184) }, Hex("#4C8FBD"));
                for (int i = 0; i < 4; i++) p.Line(new Vector2(72 + i * 8, 178), new Vector2(68 + i * 8, 195), 2, Hex("#E3BD55"));
                for (int i = 0; i < 4; i++) p.Line(new Vector2(150 + i * 8, 178), new Vector2(154 + i * 8, 195), 2, Hex("#E3BD55"));
                // head
                p.Circle(115, 220, 33, Hex("#D5A86A"));
                p.Circle(115, 222, 29, Hex("#EBC28A"));
                p.Circle(103, 228, 4, Hex("#3A2A20"));
                p.Circle(127, 228, 4, Hex("#3A2A20"));
                p.Line(new Vector2(104, 210), new Vector2(126, 210), 3, Hex("#7D5436"));
                // hat
                p.Ellipse(115, 252, 45, 10, Hex("#A87832"));
                p.Poly(new[] { new Vector2(88, 252), new Vector2(142, 252), new Vector2(134, 294), new Vector2(96, 294) }, Hex("#D3A24B"));
                p.Rect(94, 262, 42, 7, Hex("#A86A2E"));
                // patch
                p.Rect(117, 240, 10, 8, Hex("#82A947"));
                return p.ToSprite(240f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Butterfly(int variant)
        {
            return Art.Cached("butterfly_" + variant, () =>
            {
                var p = new Painter(100, 90);
                Color c1 = variant % 2 == 0 ? new Color(1f, .81f, .28f) : new Color(1f, .60f, .72f);
                Color c2 = variant % 2 == 0 ? new Color(1f, .62f, .20f) : new Color(.82f, .52f, .92f);
                p.Ellipse(36, 52, 22, 18, c1);
                p.Ellipse(64, 52, 22, 18, c1);
                p.Ellipse(38, 32, 17, 12, c2);
                p.Ellipse(62, 32, 17, 12, c2);
                p.Circle(32, 55, 7, c2);
                p.Circle(68, 55, 7, c2);
                p.Ellipse(50, 44, 4, 22, Hex("#4D3A20"));
                p.Line(new Vector2(48, 64), new Vector2(42, 78), 2, Hex("#4D3A20"));
                p.Line(new Vector2(52, 64), new Vector2(58, 78), 2, Hex("#4D3A20"));
                return p.ToSprite(300f, new Vector2(.5f, 0f));
            });
        }
    }
}
