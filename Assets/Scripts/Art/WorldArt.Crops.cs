using UnityEngine;

namespace SunnyFarm
{
    public static partial class WorldArt
    {
        static readonly Color StemGreen = new Color(.27f, .52f, .18f, 1f);
        static readonly Color LeafGreen = new Color(.38f, .66f, .24f, 1f);
        static readonly Color LeafLight = new Color(.55f, .78f, .32f, 1f);

        static void PlantShadow(Painter p, float cx, float w)
        {
            p.Ellipse(cx, 22, w, 8, A(Color.black, .18f));
        }

        static void Leaf(Painter p, float x, float y, float len, float angle, Color c, Color vein)
        {
            p.Line(new Vector2(x, y), new Vector2(x + Mathf.Cos(angle * Mathf.Deg2Rad) * len, y + Mathf.Sin(angle * Mathf.Deg2Rad) * len), 2.2f, vein);
            p.RotatedEllipse(x + Mathf.Cos(angle * Mathf.Deg2Rad) * len * .55f, y + Mathf.Sin(angle * Mathf.Deg2Rad) * len * .55f, len * .52f, len * .20f, angle, c);
        }

        static void Stalk(Painter p, float x, float y, float h, float bend, float width, Color c)
        {
            p.Line(new Vector2(x, y), new Vector2(x + bend, y + h), width, c);
            p.Line(new Vector2(x + 1, y + 2), new Vector2(x + bend + 1, y + h), width * .35f, A(LeafLight, .55f));
        }

        static void WheatHead(Painter p, float x, float y, float angle, Color grain, Color light)
        {
            float a = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            Vector2 side = new Vector2(-dir.y, dir.x);
            for (int i = 0; i < 5; i++)
            {
                Vector2 c = new Vector2(x, y) + dir * (i * 9f);
                p.RotatedEllipse(c.x + side.x * 5, c.y + side.y * 5, 5, 3.2f, angle, grain);
                p.RotatedEllipse(c.x - side.x * 5, c.y - side.y * 5, 5, 3.2f, angle, grain);
                p.Circle(c.x + side.x * 6, c.y + side.y * 6, 1.2f, light);
            }
            p.Line(new Vector2(x, y - 4), new Vector2(x, y + 48), 1.4f, A(grain, .75f));
        }

        public static Sprite CropSprite(string cropId, int stage)
        {
            string key = "crop_" + cropId + "_" + stage;
            return Art.Cached(key, () =>
            {
                var p = new Painter(192, 256);
                switch (cropId)
                {
                    case "wheat": DrawWheat(p, stage); break;
                    case "corn": DrawCorn(p, stage); break;
                    case "carrot": DrawCarrot(p, stage); break;
                    case "tomato": DrawTomato(p, stage); break;
                    case "strawberry": DrawStrawberry(p, stage); break;
                    case "pumpkin": DrawPumpkin(p, stage); break;
                    default: DrawWheat(p, stage); break;
                }
                return p.ToSprite(320f, new Vector2(.5f, 0f));
            });
        }

        static void DrawWheat(Painter p, int stage)
        {
            PlantShadow(p, 96, 46);
            if (stage == 0)
            {
                for (int i = 0; i < 5; i++)
                {
                    float x = 72 + i * 12;
                    Stalk(p, x, 20, 34 + (i % 3) * 8, -5 + i * 2, 3, LeafGreen);
                    Leaf(p, x, 36, 17, 40 + i * 8, LeafLight, StemGreen);
                }
                return;
            }
            int count = stage == 1 ? 6 : 8;
            for (int i = 0; i < count; i++)
            {
                float x = 58 + i * 11;
                float h = stage == 1 ? 70 + (i % 3) * 12 : 112 + (i % 4) * 10;
                float bend = -8 + (i % 5) * 4;
                Color stalk = stage == 1 ? Color.Lerp(StemGreen, new Color(.55f, .66f, .24f), .35f) : new Color(.67f, .51f, .17f);
                Stalk(p, x, 20, h, bend, stage == 1 ? 3f : 3.6f, stalk);
                Leaf(p, x, 26, 22, 210 + i * 9, stage == 1 ? LeafGreen : new Color(.53f, .62f, .24f), StemGreen);
                if (stage == 1)
                    WheatHead(p, x + bend, 20 + h - 10, 78 - i * 4, new Color(.72f, .70f, .30f), new Color(.88f, .84f, .46f));
                else
                    WheatHead(p, x + bend, 20 + h - 8, 86 - i * 4, new Color(.90f, .69f, .22f), new Color(1f, .88f, .46f));
            }
        }

        static void DrawCorn(Painter p, int stage)
        {
            PlantShadow(p, 96, 44);
            if (stage == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = 78 + i * 12;
                    Stalk(p, x, 20, 28 + i % 2 * 7, -4 + i * 3, 3, LeafGreen);
                    Leaf(p, x, 36, 22, 30 + i * 20, LeafLight, StemGreen);
                }
                return;
            }
            int stalks = stage == 1 ? 2 : 3;
            for (int s = 0; s < stalks; s++)
            {
                float x = 66 + s * 30;
                float h = stage == 1 ? 100 : 145;
                float bend = -6 + s * 6;
                Stalk(p, x, 20, h, bend, 7, StemGreen);
                for (int i = 0; i < 5; i++)
                {
                    float y = 34 + i * (h / 6f);
                    float side = (i % 2 == 0) ? 1 : -1;
                    Leaf(p, x + bend * (y / h), y, 34 - i * 2, side > 0 ? 30 + i * 6 : 150 - i * 5, i % 2 == 0 ? LeafGreen : LeafLight, StemGreen);
                }
                if (stage == 2 && s < 2)
                {
                    float cx = x + bend + (s == 0 ? 14 : -12);
                    p.RotatedEllipse(cx, 100 + s * 8, 12, 24, s == 0 ? 18 : -18, new Color(.95f, .72f, .18f));
                    for (int k = 0; k < 4; k++)
                        p.Circle(cx - 3 + (k % 2) * 6, 82 + k * 9, 2, new Color(1f, .88f, .44f));
                    p.RotatedEllipse(cx - 7, 94 + s * 8, 16, 8, 75, LeafGreen);
                    p.RotatedEllipse(cx + 9, 104 + s * 8, 14, 7, 105, LeafLight);
                }
                if (stage == 1 && s == 0)
                {
                    p.RotatedEllipse(x + 9, 80, 7, 15, 20, new Color(.79f, .73f, .34f));
                }
            }
            if (stage == 2)
            {
                p.Line(new Vector2(96, 222), new Vector2(90, 244), 3, new Color(.76f, .58f, .21f));
                p.RotatedEllipse(88, 246, 4, 8, 20, new Color(.93f, .78f, .40f));
            }
        }

        static void DrawCarrot(Painter p, int stage)
        {
            PlantShadow(p, 96, 38);
            if (stage == 0)
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = 82 + i * 9;
                    p.Line(new Vector2(x, 22), new Vector2(x - 4 + i * 2, 42), 2, StemGreen);
                    Leaf(p, x, 38, 16, 55 + i * 18, LeafLight, StemGreen);
                }
                return;
            }
            if (stage == 1)
            {
                for (int i = 0; i < 6; i++)
                {
                    float x = 72 + i * 9;
                    p.Line(new Vector2(x, 22), new Vector2(x - 7 + i * 3, 62), 2.5f, StemGreen);
                    Leaf(p, x, 58, 26, 55 + i * 16, i % 2 == 0 ? LeafGreen : LeafLight, StemGreen);
                    Leaf(p, x, 45, 20, 120 + i * 10, LeafGreen, StemGreen);
                }
                return;
            }
            // carrot roots peeking from soil
            p.Ellipse(80, 31, 15, 11, new Color(.91f, .47f, .16f));
            p.Ellipse(105, 27, 13, 9, new Color(.96f, .55f, .20f));
            p.Ellipse(93, 22, 12, 7, new Color(.88f, .43f, .14f));
            for (int i = 0; i < 8; i++)
            {
                float x = 64 + i * 9;
                p.Line(new Vector2(x, 28), new Vector2(x - 10 + i * 2.5f, 82 + (i % 3) * 10), 2.5f, StemGreen);
                Leaf(p, x, 76 + (i % 2) * 8, 28, 50 + i * 19, i % 2 == 0 ? LeafGreen : LeafLight, StemGreen);
                Leaf(p, x - 2, 60, 20, 120 + i * 12, LeafGreen, StemGreen);
            }
            p.Line(new Vector2(80, 34), new Vector2(76, 46), 2, new Color(.74f, .31f, .10f));
            p.Line(new Vector2(108, 31), new Vector2(105, 43), 2, new Color(.74f, .31f, .10f));
        }

        static void DrawTomato(Painter p, int stage)
        {
            PlantShadow(p, 96, 42);
            p.Line(new Vector2(96, 22), new Vector2(94, 172), 4, new Color(.55f, .37f, .18f));
            if (stage == 0)
            {
                for (int i = 0; i < 4; i++)
                    Leaf(p, 94, 30, 24, 35 + i * 40, LeafGreen, StemGreen);
                return;
            }
            int leaves = stage == 1 ? 7 : 10;
            for (int i = 0; i < leaves; i++)
            {
                float y = 36 + i * 12;
                float side = i % 2 == 0 ? 1 : -1;
                Leaf(p, 94, y, 38 - i * 1.2f, side > 0 ? 20 + i * 5 : 160 - i * 4, i % 3 == 0 ? LeafLight : LeafGreen, StemGreen);
            }
            if (stage == 1)
            {
                for (int i = 0; i < 4; i++)
                    p.Circle(70 + i * 17, 100 + (i % 2) * 20, 5, new Color(.96f, .89f, .52f));
                return;
            }
            for (int i = 0; i < 6; i++)
            {
                float x = 62 + (i % 3) * 31;
                float y = 70 + (i / 3) * 44 + (i % 2) * 7;
                p.Circle(x, y, 14, new Color(.67f, .18f, .13f));
                p.Circle(x, y + 1, 12, new Color(.91f, .33f, .23f));
                p.Circle(x - 4, y + 5, 3, A(Color.white, .35f));
                p.Star(x, y + 10, 6, 2.5f, 5, new Color(.34f, .60f, .22f), 90);
            }
            p.Circle(132, 140, 9, new Color(.90f, .32f, .22f));
            p.Circle(62, 160, 8, new Color(.84f, .27f, .18f));
        }

        static void DrawStrawberry(Painter p, int stage)
        {
            PlantShadow(p, 96, 43);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 35 + 10;
                float x = 96 + Mathf.Cos(a * Mathf.Deg2Rad) * 18;
                float y = 30 + Mathf.Sin(a * Mathf.Deg2Rad) * 8;
                Leaf(p, x, y, stage == 0 ? 20 : 32, a, i % 2 == 0 ? LeafGreen : LeafLight, StemGreen);
            }
            if (stage == 0) return;
            if (stage == 1)
            {
                for (int i = 0; i < 5; i++)
                {
                    float x = 64 + i * 16;
                    float y = 58 + (i % 3) * 9;
                    p.Line(new Vector2(x, 28), new Vector2(x, y), 2, StemGreen);
                    for (int k = 0; k < 5; k++)
                    {
                        float a = (90 + k * 72) * Mathf.Deg2Rad;
                        p.Circle(x + Mathf.Cos(a) * 7, y + Mathf.Sin(a) * 7, 4.5f, Color.white);
                    }
                    p.Circle(x, y, 3.2f, new Color(1f, .86f, .34f));
                }
                return;
            }
            for (int i = 0; i < 7; i++)
            {
                float x = 60 + (i % 4) * 22 + (i / 4) * 8;
                float y = 44 + (i / 4) * 18 + (i % 3) * 7;
                p.Line(new Vector2(x, 28), new Vector2(x, y), 2, StemGreen);
                p.Poly(new[] { new Vector2(x - 10, y + 4), new Vector2(x + 10, y + 4), new Vector2(x, y - 17) }, new Color(.75f, .16f, .28f));
                p.Ellipse(x, y - 1, 9, 8, new Color(.91f, .26f, .38f));
                p.Poly(new[] { new Vector2(x - 9, y + 2), new Vector2(x + 9, y + 2), new Vector2(x, y - 16) }, new Color(.91f, .26f, .38f));
                for (int k = 0; k < 5; k++)
                    p.Circle(x - 5 + (k % 3) * 5, y + 1 - (k / 3) * 7, 1.2f, new Color(1f, .92f, .60f));
                p.Star(x, y + 6, 7, 3, 5, new Color(.31f, .56f, .20f), 90);
                p.Circle(x - 3, y + 2, 1.5f, A(Color.white, .5f));
            }
        }

        static void DrawPumpkin(Painter p, int stage)
        {
            PlantShadow(p, 96, 48);
            if (stage == 0)
            {
                for (int i = 0; i < 5; i++)
                    Leaf(p, 82 + i * 7, 25, 20, 30 + i * 40, i % 2 == 0 ? LeafGreen : LeafLight, StemGreen);
                return;
            }
            // vine
            p.Line(new Vector2(34, 24), new Vector2(60, 44), 4, StemGreen);
            p.Line(new Vector2(60, 44), new Vector2(132, 36), 4, StemGreen);
            p.Line(new Vector2(132, 36), new Vector2(154, 50), 4, StemGreen);
            for (int i = 0; i < 7; i++)
            {
                float x = 42 + i * 18;
                float y = 32 + (i % 3) * 10;
                Leaf(p, x, y, stage == 1 ? 28 : 34, 15 + i * 33, i % 2 == 0 ? LeafGreen : LeafLight, StemGreen);
            }
            if (stage == 1)
            {
                p.Circle(100, 56, 14, new Color(.36f, .58f, .20f));
                p.Circle(100, 58, 11, new Color(.52f, .72f, .26f));
                return;
            }
            // pumpkin
            p.Ellipse(96, 62, 46, 31, new Color(.74f, .35f, .08f));
            p.Ellipse(96, 66, 42, 27, new Color(.94f, .55f, .12f));
            p.Ellipse(73, 66, 13, 25, new Color(.87f, .45f, .08f));
            p.Ellipse(119, 66, 13, 25, new Color(.87f, .45f, .08f));
            p.Ellipse(96, 66, 11, 25, new Color(1f, .68f, .19f));
            p.Rect(91, 88, 10, 17, new Color(.35f, .52f, .19f));
            p.Ellipse(86, 86, 8, 4, new Color(.47f, .65f, .22f));
            p.Poly(new[] { new Vector2(91, 88), new Vector2(101, 88), new Vector2(96, 102) }, new Color(.43f, .58f, .20f));
            // curled tendril
            p.Arc(new Vector2(143, 58), 10, 3, 0, 270, new Color(.42f, .62f, .22f));
        }
    }
}
