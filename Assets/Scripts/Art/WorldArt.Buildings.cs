using UnityEngine;

namespace SunnyFarm
{
    public static partial class WorldArt
    {
        static void Shadow(Painter p, float cx, float cy, float rx, float ry, float alpha = .18f)
        {
            p.Ellipse(cx, cy, rx, ry, A(Color.black, alpha));
        }

        static void OutlinedRound(Painter p, float x, float y, float w, float h, float r, Color fill, float outline = 4f)
        {
            var dark = Color.Lerp(fill, Ink, .55f);
            p.RoundRect(x - outline, y - outline, w + outline * 2, h + outline * 2, r + outline, dark);
            p.RoundRect(x, y, w, h, r, fill);
        }

        static void Window(Painter p, float x, float y, float w, float h, bool flower = false)
        {
            p.RoundRect(x - 5, y - 5, w + 10, h + 10, 6, Cream);
            p.RoundRect(x, y, w, h, 4, new Color(.53f, .82f, .93f));
            p.Rect(x + w * .46f, y, w * .08f, h, Cream);
            p.Rect(x, y + h * .46f, w, h * .08f, Cream);
            p.Poly(new[] { new Vector2(x, y + h * .62f), new Vector2(x + w * .55f, y + h), new Vector2(x, y + h) }, A(Color.white, .30f));
            if (flower)
            {
                p.RoundRect(x - 8, y - 16, w + 16, 14, 4, Hex("#9B5B31"));
                p.Circle(x + 4, y - 8, 5, Hex("#E9573F"));
                p.Circle(x + 18, y - 10, 5, Hex("#FFD45E"));
                p.Circle(x + 32, y - 7, 5, Hex("#FF91A8"));
                p.Circle(x + 44, y - 10, 4, Hex("#E9573F"));
            }
        }

        public static Sprite Barn()
        {
            return Art.Cached("barn", () =>
            {
                var p = new Painter(560, 570);
                Shadow(p, 280, 62, 236, 48);
                // main wall
                OutlinedRound(p, 76, 120, 408, 252, 18, new Color(.78f, .27f, .19f), 5);
                p.Rect(76, 120, 32, 252, new Color(.64f, .20f, .14f));
                p.Rect(76, 120, 408, 14, Cream);
                for (int i = 0; i < 6; i++)
                    p.Rect(116, 160 + i * 34, 360, 4, A(new Color(.55f, .16f, .11f), .5f));
                // roof
                var roof = new[]
                {
                    new Vector2(40, 346), new Vector2(108, 462), new Vector2(280, 520),
                    new Vector2(452, 462), new Vector2(520, 346), new Vector2(486, 326),
                    new Vector2(280, 478), new Vector2(74, 326)
                };
                p.Poly(roof, new Color(.52f, .16f, .13f));
                var roofFace = new[]
                {
                    new Vector2(64, 342), new Vector2(126, 442), new Vector2(280, 493),
                    new Vector2(434, 442), new Vector2(496, 342), new Vector2(280, 454)
                };
                p.Poly(roofFace, new Color(.70f, .23f, .17f));
                var roofLight = new[]
                {
                    new Vector2(126, 442), new Vector2(280, 493), new Vector2(434, 442), new Vector2(280, 454)
                };
                p.Poly(roofLight, new Color(.79f, .28f, .20f));
                for (int i = 0; i < 5; i++)
                {
                    float y = 370 + i * 20;
                    p.Line(new Vector2(88 + i * 16, y), new Vector2(472 - i * 16, y), 3, A(new Color(.42f, .12f, .10f), .35f));
                }
                p.Line(new Vector2(64, 342), new Vector2(126, 442), 6, Cream);
                p.Line(new Vector2(126, 442), new Vector2(280, 493), 6, Cream);
                p.Line(new Vector2(280, 493), new Vector2(434, 442), 6, Cream);
                p.Line(new Vector2(434, 442), new Vector2(496, 342), 6, Cream);
                // hayloft door
                OutlinedRound(p, 220, 306, 120, 112, 8, new Color(.44f, .27f, .13f), 3);
                p.Rect(226, 312, 108, 100, new Color(.56f, .36f, .18f));
                p.Line(new Vector2(226, 312), new Vector2(334, 412), 5, Cream);
                p.Line(new Vector2(334, 312), new Vector2(226, 412), 5, Cream);
                p.Circle(280, 418, 10, Hex("#7C4A23"));
                p.Line(new Vector2(280, 418), new Vector2(280, 455), 3, Hex("#7C4A23"));
                p.Circle(280, 458, 6, Cream);
                // main door
                p.RoundRect(198, 110, 164, 186, 12, Cream);
                p.RoundRect(208, 120, 144, 166, 8, new Color(.45f, .27f, .13f));
                p.Rect(218, 130, 124, 146, new Color(.60f, .38f, .19f));
                p.Line(new Vector2(218, 130), new Vector2(342, 276), 7, Cream);
                p.Line(new Vector2(342, 130), new Vector2(218, 276), 7, Cream);
                p.Line(new Vector2(280, 130), new Vector2(280, 276), 5, Cream);
                p.Rect(214, 128, 132, 8, new Color(.34f, .20f, .10f));
                p.Circle(244, 156, 4, Hex("#E3C27C"));
                p.Circle(316, 156, 4, Hex("#E3C27C"));
                // windows
                Window(p, 118, 236, 58, 70);
                Window(p, 386, 236, 58, 70);
                // star
                p.Star(280, 358, 20, 9, 5, Cream);
                // hay bale and bucket
                p.RoundRect(420, 112, 90, 54, 26, Hex("#D49A38"));
                p.RoundRect(426, 118, 78, 42, 21, Hex("#F0C25A"));
                p.Rect(430, 134, 70, 5, A(Hex("#A87322"), .5f));
                p.Rect(430, 148, 70, 5, A(Hex("#A87322"), .5f));
                p.RoundRect(88, 112, 38, 42, 6, Hex("#7C9299"));
                p.Rect(88, 144, 38, 6, Hex("#5D6E74"));
                p.Arc(new Vector2(107, 150), 16, 3, 0, 180, Hex("#5D6E74"));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite House()
        {
            return Art.Cached("house", () =>
            {
                var p = new Painter(660, 620);
                Shadow(p, 330, 68, 282, 52);
                // porch deck
                p.RoundRect(82, 98, 496, 64, 12, new Color(.64f, .41f, .20f));
                p.RoundRect(94, 106, 472, 46, 8, new Color(.78f, .54f, .30f));
                for (int i = 0; i < 9; i++) p.Rect(110 + i * 51, 106, 3, 46, A(new Color(.53f, .32f, .15f), .5f));
                p.RoundRect(268, 70, 124, 38, 8, new Color(.55f, .35f, .17f));
                p.RoundRect(278, 78, 104, 24, 6, new Color(.74f, .50f, .27f));
                // walls
                OutlinedRound(p, 118, 150, 424, 246, 14, new Color(1f, .91f, .72f), 5);
                p.Rect(118, 150, 424, 14, new Color(.80f, .65f, .43f));
                p.Rect(118, 150, 28, 246, new Color(.93f, .82f, .61f));
                // roof
                var roof = new[]
                {
                    new Vector2(70, 384), new Vector2(330, 522), new Vector2(590, 384),
                    new Vector2(552, 354), new Vector2(330, 466), new Vector2(108, 354)
                };
                p.Poly(roof, new Color(.55f, .18f, .13f));
                var face = new[]
                {
                    new Vector2(108, 382), new Vector2(330, 493), new Vector2(552, 382),
                    new Vector2(330, 458)
                };
                p.Poly(face, new Color(.74f, .25f, .18f));
                for (int i = 1; i < 6; i++)
                {
                    float t = i / 6f;
                    p.Line(Vector2.Lerp(new Vector2(118, 386), new Vector2(330, 488), t),
                        Vector2.Lerp(new Vector2(542, 386), new Vector2(330, 488), t), 2.5f, A(new Color(.48f, .13f, .10f), .3f));
                }
                p.Line(new Vector2(108, 382), new Vector2(330, 493), 7, Cream);
                p.Line(new Vector2(330, 493), new Vector2(552, 382), 7, Cream);
                // chimney
                p.RoundRect(430, 430, 58, 102, 6, new Color(.55f, .27f, .18f));
                p.RoundRect(424, 426, 70, 18, 5, new Color(.42f, .20f, .13f));
                for (int i = 0; i < 5; i++) p.Rect(434, 448 + i * 17, 50, 3, A(Cream, .2f));
                // attic window
                p.Circle(330, 408, 28, Cream);
                p.Circle(330, 408, 22, new Color(.47f, .78f, .92f));
                p.Line(new Vector2(330, 386), new Vector2(330, 430), 4, Cream);
                p.Line(new Vector2(308, 408), new Vector2(352, 408), 4, Cream);
                // windows and door
                Window(p, 172, 218, 72, 82, true);
                Window(p, 416, 218, 72, 82, true);
                p.RoundRect(280, 154, 96, 166, 10, new Color(.44f, .27f, .13f));
                p.RoundRect(288, 162, 80, 158, 8, new Color(.58f, .37f, .18f));
                p.RoundRect(300, 226, 56, 66, 8, new Color(.52f, .81f, .92f));
                p.Line(new Vector2(328, 226), new Vector2(328, 292), 4, Cream);
                p.Line(new Vector2(300, 258), new Vector2(356, 258), 4, Cream);
                p.Circle(348, 198, 4, Hex("#E8C071"));
                // porch posts
                p.RoundRect(104, 156, 20, 208, 7, Cream);
                p.RoundRect(536, 156, 20, 208, 7, Cream);
                p.RoundRect(96, 344, 36, 20, 6, Cream);
                p.RoundRect(528, 344, 36, 20, 6, Cream);
                p.Line(new Vector2(104, 200), new Vector2(556, 200), 5, A(Cream, .85f));
                for (int i = 0; i < 7; i++) p.Rect(136 + i * 60, 166, 8, 34, Cream);
                // flower pots
                p.RoundRect(148, 304, 30, 32, 5, new Color(.72f, .39f, .20f));
                p.Circle(158, 338, 9, Hex("#E9573F"));
                p.Circle(168, 340, 8, Hex("#FFD45E"));
                p.RoundRect(472, 300, 30, 34, 5, new Color(.72f, .39f, .20f));
                p.Circle(482, 336, 9, Hex("#FF91A8"));
                p.Circle(492, 338, 8, Hex("#FFF1D0"));
                // door light
                p.RoundRect(250, 296, 18, 30, 5, new Color(1f, .89f, .48f));
                p.Circle(259, 311, 5, new Color(1f, .98f, .78f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite WindmillTower()
        {
            return Art.Cached("windmill_tower", () =>
            {
                var p = new Painter(500, 700);
                Shadow(p, 250, 58, 190, 42);
                // stone base
                p.Poly(new[] { new Vector2(142, 40), new Vector2(358, 40), new Vector2(326, 490), new Vector2(174, 490) }, new Color(.48f, .33f, .19f));
                p.Poly(new[] { new Vector2(152, 50), new Vector2(250, 50), new Vector2(238, 480), new Vector2(180, 480) }, new Color(.74f, .59f, .39f));
                p.Poly(new[] { new Vector2(250, 50), new Vector2(348, 50), new Vector2(322, 480), new Vector2(238, 480) }, new Color(.64f, .49f, .31f));
                // stone lines
                for (int i = 0; i < 7; i++)
                    p.Line(new Vector2(162 + i * 8, 100 + i * 54), new Vector2(336 - i * 8, 100 + i * 54), 3, A(new Color(.44f, .30f, .18f), .35f));
                p.Line(new Vector2(183, 80), new Vector2(316, 80), 3, A(new Color(.44f, .30f, .18f), .35f));
                // door
                p.RoundRect(212, 44, 76, 112, 34, new Color(.37f, .23f, .11f));
                p.RoundRect(221, 50, 58, 100, 28, new Color(.54f, .34f, .16f));
                p.Line(new Vector2(250, 52), new Vector2(250, 148), 4, A(Cream, .6f));
                p.Circle(252, 90, 4, Hex("#E8C071"));
                // windows
                Window(p, 224, 248, 52, 60);
                Window(p, 224, 368, 46, 52);
                // balcony
                p.RoundRect(154, 474, 192, 18, 6, new Color(.49f, .30f, .14f));
                p.RoundRect(146, 488, 208, 12, 5, new Color(.65f, .42f, .20f));
                for (int i = 0; i < 8; i++) p.Rect(160 + i * 26, 448, 5, 30, new Color(.49f, .30f, .14f));
                p.Line(new Vector2(154, 466), new Vector2(346, 466), 4, new Color(.49f, .30f, .14f));
                // roof
                p.Poly(new[] { new Vector2(154, 490), new Vector2(346, 490), new Vector2(250, 620) }, new Color(.45f, .15f, .11f));
                p.Poly(new[] { new Vector2(164, 492), new Vector2(250, 598), new Vector2(250, 492) }, new Color(.72f, .23f, .17f));
                p.Poly(new[] { new Vector2(250, 598), new Vector2(336, 492), new Vector2(250, 492) }, new Color(.60f, .19f, .14f));
                p.Rect(240, 600, 20, 44, Hex("#5F4326"));
                p.Circle(250, 648, 10, Hex("#8A6B42"));
                // small flag
                p.Line(new Vector2(250, 646), new Vector2(250, 685), 3, Hex("#6F4523"));
                p.Poly(new[] { new Vector2(252, 680), new Vector2(292, 670), new Vector2(252, 660) }, new Color(.95f, .34f, .25f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite WindmillBlades()
        {
            return Art.Cached("windmill_blades", () =>
            {
                var p = new Painter(520, 520);
                for (int i = 0; i < 4; i++)
                {
                    float a = i * 90f + 45f;
                    float rad = a * Mathf.Deg2Rad;
                    Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                    Vector2 side = new Vector2(-dir.y, dir.x);
                    Vector2 c = new Vector2(260, 260);
                    Vector2 end = c + dir * 235;
                    p.Line(c, end, 13, new Color(.42f, .25f, .11f));
                    p.Line(c, end, 7, new Color(.74f, .52f, .26f));
                    // sail lattice
                    Vector2 a1 = c + dir * 62 + side * 26;
                    Vector2 a2 = c + dir * 210 + side * 26;
                    Vector2 b1 = c + dir * 62 - side * 26;
                    Vector2 b2 = c + dir * 210 - side * 26;
                    p.Poly(new[] { a1, a2, b2, b1 }, new Color(1f, .96f, .82f, .92f));
                    for (int k = 0; k < 4; k++)
                    {
                        Vector2 p1 = c + dir * (78 + k * 40) + side * 25;
                        Vector2 p2 = c + dir * (78 + k * 40) - side * 25;
                        p.Line(p1, p2, 4, new Color(.58f, .39f, .19f));
                    }
                    p.Line(a1, b2, 3, new Color(.58f, .39f, .19f));
                    p.Line(b1, a2, 3, new Color(.58f, .39f, .19f));
                    p.Line(c + dir * 64 + side * 27, c + dir * 207 + side * 27, 5, new Color(.50f, .32f, .14f));
                    p.Line(c + dir * 64 - side * 27, c + dir * 207 - side * 27, 5, new Color(.50f, .32f, .14f));
                }
                p.Circle(260, 260, 36, new Color(.35f, .20f, .09f));
                p.Circle(260, 260, 28, new Color(.80f, .57f, .28f));
                p.Circle(260, 260, 13, new Color(.43f, .26f, .11f));
                p.Circle(257, 264, 5, new Color(.94f, .78f, .49f));
                return p.ToSprite(220f, new Vector2(.5f, .5f));
            });
        }

        public static Sprite Silo()
        {
            return Art.Cached("silo", () =>
            {
                var p = new Painter(320, 640);
                Shadow(p, 160, 50, 120, 28);
                p.RoundRect(56, 44, 208, 490, 95, new Color(.50f, .60f, .64f));
                p.RoundRect(66, 52, 136, 474, 82, new Color(.76f, .83f, .84f));
                p.RoundRect(202, 52, 52, 474, 26, new Color(.63f, .71f, .74f));
                for (int i = 0; i < 7; i++)
                    p.Rect(58, 96 + i * 60, 204, 9, new Color(.47f, .57f, .60f));
                for (int i = 0; i < 7; i++)
                    p.Rect(58, 101 + i * 60, 204, 3, A(new Color(.88f, .93f, .92f), .5f));
                p.Ellipse(160, 540, 104, 42, new Color(.38f, .48f, .51f));
                p.Ellipse(160, 550, 104, 40, new Color(.70f, .78f, .78f));
                p.Ellipse(160, 558, 86, 28, new Color(.86f, .91f, .90f));
                p.Circle(160, 584, 22, new Color(.55f, .65f, .67f));
                p.Circle(160, 588, 14, new Color(.81f, .88f, .88f));
                // door
                p.RoundRect(126, 44, 68, 106, 10, new Color(.37f, .28f, .18f));
                p.RoundRect(134, 52, 52, 92, 7, new Color(.56f, .42f, .25f));
                p.Line(new Vector2(160, 54), new Vector2(160, 142), 4, new Color(.83f, .69f, .47f));
                p.Rect(136, 142, 48, 6, new Color(.83f, .69f, .47f));
                // ladder
                p.Line(new Vector2(256, 92), new Vector2(256, 516), 5, new Color(.35f, .29f, .20f));
                p.Line(new Vector2(284, 92), new Vector2(284, 516), 5, new Color(.35f, .29f, .20f));
                for (int i = 0; i < 12; i++) p.Line(new Vector2(256, 120 + i * 32), new Vector2(284, 120 + i * 32), 3, new Color(.35f, .29f, .20f));
                // chute
                p.Poly(new[] { new Vector2(56, 300), new Vector2(20, 320), new Vector2(20, 350), new Vector2(56, 340) }, new Color(.55f, .63f, .64f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }
    }
}
