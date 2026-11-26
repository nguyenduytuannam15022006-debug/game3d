using UnityEngine;

namespace SunnyFarm
{
    public static partial class WorldArt
    {
        public static Sprite Chicken(int variant)
        {
            string key = "chicken_" + variant;
            return Art.Cached(key, () =>
            {
                var p = new Painter(260, 300);
                Color body = variant % 3 == 1 ? new Color(.92f, .82f, .64f) : new Color(.99f, .97f, .90f);
                Color shade = variant % 3 == 1 ? new Color(.81f, .69f, .50f) : new Color(.88f, .85f, .76f);
                Shadow(p, 130, 24, 72, 14, .16f);
                // tail
                p.Poly(new[] { new Vector2(86, 136), new Vector2(34, 184), new Vector2(52, 126), new Vector2(28, 152), new Vector2(70, 106) }, shade);
                // legs
                p.Line(new Vector2(114, 48), new Vector2(110, 14), 5, new Color(.88f, .59f, .16f));
                p.Line(new Vector2(154, 48), new Vector2(160, 14), 5, new Color(.88f, .59f, .16f));
                p.Line(new Vector2(110, 14), new Vector2(96, 8), 4, new Color(.88f, .59f, .16f));
                p.Line(new Vector2(110, 14), new Vector2(124, 6), 4, new Color(.88f, .59f, .16f));
                p.Line(new Vector2(160, 14), new Vector2(146, 8), 4, new Color(.88f, .59f, .16f));
                p.Line(new Vector2(160, 14), new Vector2(174, 6), 4, new Color(.88f, .59f, .16f));
                // body
                p.Ellipse(126, 102, 76, 60, shade);
                p.Ellipse(122, 108, 70, 55, body);
                p.Ellipse(94, 126, 40, 32, A(Color.white, .75f));
                p.Ellipse(140, 104, 42, 30, shade);
                p.Ellipse(138, 108, 36, 25, A(body, .9f));
                p.Line(new Vector2(120, 150), new Vector2(142, 166), 2, A(shade, .8f));
                p.Line(new Vector2(126, 160), new Vector2(150, 176), 2, A(shade, .8f));
                // head
                p.Circle(184, 176, 38, shade);
                p.Circle(182, 180, 34, body);
                p.Circle(199, 190, 4, new Color(.20f, .16f, .12f));
                p.Circle(200, 191, 1.5f, Color.white);
                // comb
                p.Circle(170, 208, 12, new Color(.87f, .25f, .18f));
                p.Circle(186, 216, 13, new Color(.93f, .32f, .22f));
                p.Circle(200, 210, 10, new Color(.87f, .25f, .18f));
                // beak
                p.Poly(new[] { new Vector2(212, 174), new Vector2(242, 166), new Vector2(214, 156) }, new Color(.95f, .68f, .17f));
                p.Line(new Vector2(214, 164), new Vector2(234, 166), 2, new Color(.79f, .51f, .11f));
                // wattle
                p.Circle(214, 147, 8, new Color(.88f, .27f, .19f));
                p.Circle(206, 143, 6, new Color(.80f, .22f, .16f));
                // wing
                p.Ellipse(112, 108, 34, 27, new Color(.96f, .91f, .80f));
                p.Line(new Vector2(90, 104), new Vector2(126, 98), 2, A(shade, .7f));
                p.Line(new Vector2(96, 116), new Vector2(130, 112), 2, A(shade, .7f));
                // small highlights
                p.Ellipse(164, 128, 18, 12, A(Color.white, .35f));
                return p.ToSprite(320f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Cow(int variant)
        {
            string key = "cow_" + variant;
            return Art.Cached(key, () =>
            {
                var p = new Painter(400, 330);
                Color body = variant == 1 ? new Color(.75f, .52f, .31f) : new Color(.99f, .98f, .93f);
                Color shade = variant == 1 ? new Color(.64f, .43f, .25f) : new Color(.86f, .83f, .74f);
                Color spot = variant == 1 ? new Color(.41f, .28f, .16f) : new Color(.23f, .20f, .18f);
                Shadow(p, 210, 24, 150, 20, .16f);
                // legs
                p.RoundRect(110, 24, 26, 86, 10, shade);
                p.RoundRect(206, 24, 26, 86, 10, shade);
                p.RoundRect(284, 24, 26, 86, 10, shade);
                p.RoundRect(344, 24, 26, 78, 10, shade);
                p.Rect(108, 24, 30, 12, new Color(.30f, .26f, .22f));
                p.Rect(204, 24, 30, 12, new Color(.30f, .26f, .22f));
                p.Rect(282, 24, 30, 12, new Color(.30f, .26f, .22f));
                p.Rect(342, 24, 30, 12, new Color(.30f, .26f, .22f));
                // body
                p.Ellipse(226, 148, 140, 88, shade);
                p.Ellipse(222, 154, 134, 82, body);
                // spots
                p.Ellipse(168, 176, 44, 36, spot);
                p.Ellipse(254, 132, 36, 28, spot);
                p.Ellipse(296, 178, 30, 34, spot);
                p.Ellipse(140, 124, 24, 18, spot);
                // belly
                p.Ellipse(226, 102, 102, 35, A(shade, .45f));
                // head
                p.Ellipse(344, 194, 60, 56, shade);
                p.Ellipse(342, 198, 55, 51, body);
                p.Ellipse(366, 214, 30, 22, new Color(.93f, .71f, .64f));
                p.Ellipse(408, 180, 22, 18, shade);
                p.Ellipse(396, 176, 15, 12, body);
                p.Circle(318, 198, 5, new Color(.20f, .17f, .14f));
                p.Circle(319, 199, 2, Color.white);
                p.Circle(398, 218, 3, new Color(.74f, .49f, .45f));
                // horns
                p.Arc(new Vector2(320, 240), 22, 7, 20, 160, new Color(.88f, .78f, .55f));
                p.Arc(new Vector2(392, 238), 22, 7, 20, 160, new Color(.88f, .78f, .55f));
                // ears
                p.RotatedEllipse(306, 224, 23, 11, 20, shade);
                p.RotatedEllipse(400, 226, 23, 11, -20, shade);
                // tuft
                p.Poly(new[] { new Vector2(330, 246), new Vector2(340, 266), new Vector2(354, 252), new Vector2(362, 270), new Vector2(368, 244) }, new Color(.55f, .37f, .20f));
                // udder
                p.Ellipse(238, 100, 36, 22, new Color(.93f, .70f, .66f));
                p.Circle(224, 92, 6, new Color(.82f, .56f, .54f));
                p.Circle(244, 90, 6, new Color(.82f, .56f, .54f));
                // bell
                p.Line(new Vector2(368, 176), new Vector2(368, 156), 3, new Color(.59f, .40f, .15f));
                p.RoundRect(358, 130, 22, 28, 8, new Color(.88f, .63f, .17f));
                p.Circle(369, 141, 4, new Color(.54f, .36f, .10f));
                // tail
                p.Line(new Vector2(88, 174), new Vector2(54, 144), 8, shade);
                p.Line(new Vector2(54, 144), new Vector2(50, 104), 7, spot);
                p.Circle(50, 99, 8, spot);
                // highlights
                p.Ellipse(200, 186, 30, 14, A(Color.white, .18f));
                return p.ToSprite(300f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Sheep(int variant)
        {
            string key = "sheep_" + variant;
            return Art.Cached(key, () =>
            {
                var p = new Painter(340, 290);
                Shadow(p, 175, 20, 112, 16, .15f);
                p.RoundRect(118, 22, 22, 60, 8, new Color(.25f, .22f, .19f));
                p.RoundRect(212, 22, 22, 60, 8, new Color(.25f, .22f, .19f));
                p.Rect(116, 22, 26, 10, new Color(.20f, .18f, .15f));
                p.Rect(210, 22, 26, 10, new Color(.20f, .18f, .15f));
                // wool cluster
                Color wool = variant == 1 ? new Color(1f, .96f, .87f) : new Color(.94f, .91f, .82f);
                Color woolShade = variant == 1 ? new Color(.86f, .81f, .70f) : new Color(.82f, .79f, .70f);
                p.Ellipse(164, 128, 88, 68, woolShade);
                p.Ellipse(108, 126, 42, 42, woolShade);
                p.Ellipse(218, 128, 46, 42, woolShade);
                p.Ellipse(158, 154, 88, 58, wool);
                p.Circle(118, 160, 36, wool);
                p.Circle(150, 178, 36, wool);
                p.Circle(190, 168, 34, wool);
                p.Circle(208, 138, 32, wool);
                p.Circle(132, 128, 30, wool);
                p.Ellipse(162, 182, 52, 24, wool);
                // head
                p.Ellipse(260, 150, 34, 34, new Color(.25f, .22f, .19f));
                p.Ellipse(262, 154, 28, 28, new Color(.33f, .29f, .25f));
                p.Ellipse(270, 144, 17, 12, new Color(.45f, .40f, .35f));
                p.Circle(252, 160, 4, new Color(.09f, .08f, .07f));
                p.Circle(270, 160, 4, new Color(.09f, .08f, .07f));
                p.Circle(253, 161, 1.5f, Color.white);
                p.Circle(271, 161, 1.5f, Color.white);
                p.RotatedEllipse(232, 156, 18, 9, 15, new Color(.25f, .22f, .19f));
                p.RotatedEllipse(288, 158, 18, 9, -15, new Color(.25f, .22f, .19f));
                // flower
                p.Circle(124, 182, 7, new Color(1f, .82f, .86f));
                p.Circle(124, 182, 3, new Color(.95f, .72f, .20f));
                return p.ToSprite(300f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Farmer()
        {
            return Art.Cached("farmer", () =>
            {
                var p = new Painter(300, 400);
                Shadow(p, 150, 22, 78, 14, .18f);
                // boots
                p.RoundRect(108, 22, 38, 44, 12, new Color(.35f, .23f, .13f));
                p.RoundRect(156, 22, 38, 44, 12, new Color(.35f, .23f, .13f));
                p.Rect(104, 22, 46, 10, new Color(.22f, .15f, .09f));
                p.Rect(152, 22, 46, 10, new Color(.22f, .15f, .09f));
                // overalls
                p.RoundRect(102, 56, 98, 148, 30, new Color(.29f, .44f, .65f));
                p.Rect(102, 170, 98, 34, new Color(.25f, .38f, .58f));
                // shirt
                p.RoundRect(96, 160, 110, 96, 28, new Color(.93f, .76f, .46f));
                p.Rect(96, 166, 110, 24, new Color(.86f, .69f, .40f));
                // straps
                p.Rect(112, 220, 16, 74, new Color(.26f, .40f, .60f));
                p.Rect(174, 220, 16, 74, new Color(.26f, .40f, .60f));
                p.Circle(120, 254, 4, new Color(.88f, .69f, .22f));
                p.Circle(182, 254, 4, new Color(.88f, .69f, .22f));
                // arms
                p.RoundRect(64, 166, 36, 104, 18, new Color(.93f, .76f, .46f));
                p.RoundRect(202, 166, 36, 104, 18, new Color(.93f, .76f, .46f));
                p.Circle(82, 166, 19, new Color(.94f, .72f, .53f));
                p.Circle(220, 166, 19, new Color(.94f, .72f, .53f));
                // head
                p.Circle(152, 304, 53, new Color(.76f, .52f, .33f));
                p.Circle(152, 308, 48, new Color(.96f, .75f, .55f));
                // ears
                p.Circle(106, 308, 11, new Color(.94f, .70f, .50f));
                p.Circle(198, 308, 11, new Color(.94f, .70f, .50f));
                // eyes and smile
                p.Circle(134, 314, 5, new Color(.22f, .17f, .12f));
                p.Circle(170, 314, 5, new Color(.22f, .17f, .12f));
                p.Circle(135, 315, 2, Color.white);
                p.Circle(171, 315, 2, Color.white);
                p.Circle(124, 296, 7, A(new Color(.92f, .38f, .34f), .35f));
                p.Circle(180, 296, 7, A(new Color(.92f, .38f, .34f), .35f));
                p.Arc(new Vector2(152, 286), 16, 4, 200, 340, new Color(.55f, .28f, .21f));
                // straw hat
                p.Ellipse(152, 350, 76, 18, new Color(.83f, .63f, .24f));
                p.Ellipse(152, 358, 62, 14, new Color(.96f, .80f, .38f));
                p.RoundRect(116, 352, 72, 36, 20, new Color(.94f, .76f, .33f));
                p.Rect(116, 366, 72, 9, new Color(.78f, .23f, .18f));
                // neckerchief
                p.Poly(new[] { new Vector2(126, 252), new Vector2(178, 252), new Vector2(152, 224) }, new Color(.80f, .27f, .20f));
                // pitchfork
                p.Line(new Vector2(246, 60), new Vector2(246, 286), 6, new Color(.55f, .37f, .18f));
                for (int i = -1; i <= 1; i++) p.Line(new Vector2(246 + i * 12, 286), new Vector2(246 + i * 16, 332), 4, new Color(.62f, .65f, .64f));
                p.Line(new Vector2(230, 288), new Vector2(262, 288), 5, new Color(.62f, .65f, .64f));
                return p.ToSprite(300f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Dog()
        {
            return Art.Cached("dog", () =>
            {
                var p = new Painter(260, 230);
                Shadow(p, 130, 22, 82, 14, .15f);
                p.Ellipse(132, 90, 62, 50, new Color(.72f, .47f, .25f));
                p.Ellipse(126, 98, 52, 42, new Color(.90f, .64f, .36f));
                p.Circle(182, 128, 36, new Color(.72f, .47f, .25f));
                p.Circle(180, 132, 32, new Color(.90f, .64f, .36f));
                p.Ellipse(206, 116, 17, 10, new Color(.83f, .56f, .31f));
                p.Circle(208, 120, 7, new Color(.27f, .20f, .16f));
                p.Circle(176, 140, 4, new Color(.20f, .15f, .11f));
                p.Circle(177, 141, 1.5f, Color.white);
                p.Line(new Vector2(190, 142), new Vector2(196, 152), 2, new Color(.28f, .20f, .15f));
                p.RotatedEllipse(154, 112, 20, 30, 25, new Color(.66f, .41f, .22f));
                p.RoundRect(104, 24, 20, 52, 7, new Color(.72f, .47f, .25f));
                p.RoundRect(150, 24, 20, 52, 7, new Color(.72f, .47f, .25f));
                p.Line(new Vector2(78, 90), new Vector2(48, 128), 7, new Color(.72f, .47f, .25f));
                // tongue
                p.RoundRect(188, 146, 12, 20, 5, new Color(.91f, .47f, .46f));
                // collar
                p.Line(new Vector2(156, 156), new Vector2(198, 152), 8, new Color(.84f, .25f, .20f));
                p.Circle(176, 152, 7, new Color(.96f, .75f, .24f));
                p.Circle(176, 152, 3, new Color(.70f, .48f, .10f));
                return p.ToSprite(300f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Cat()
        {
            return Art.Cached("cat", () =>
            {
                var p = new Painter(240, 180);
                Shadow(p, 120, 18, 80, 12, .14f);
                p.Ellipse(108, 66, 64, 38, new Color(.87f, .53f, .24f));
                p.Ellipse(110, 70, 55, 30, new Color(.95f, .65f, .32f));
                p.Circle(164, 84, 31, new Color(.87f, .53f, .24f));
                p.Circle(166, 86, 28, new Color(.96f, .69f, .37f));
                p.Poly(new[] { new Vector2(146, 104), new Vector2(148, 128), new Vector2(164, 108) }, new Color(.87f, .53f, .24f));
                p.Poly(new[] { new Vector2(182, 104), new Vector2(184, 128), new Vector2(168, 108) }, new Color(.87f, .53f, .24f));
                p.Circle(156, 92, 3, new Color(.23f, .17f, .12f));
                p.Circle(176, 92, 3, new Color(.23f, .17f, .12f));
                p.Circle(166, 78, 3, new Color(.88f, .40f, .40f));
                p.Line(new Vector2(70, 56), new Vector2(56, 34), 7, new Color(.87f, .53f, .24f));
                p.Line(new Vector2(56, 34), new Vector2(66, 22), 6, new Color(.87f, .53f, .24f));
                p.Line(new Vector2(38, 64), new Vector2(18, 62), 2, new Color(.80f, .68f, .53f));
                p.Line(new Vector2(38, 58), new Vector2(16, 52), 2, new Color(.80f, .68f, .53f));
                return p.ToSprite(300f, new Vector2(.5f, 0f));
            });
        }
    }
}
