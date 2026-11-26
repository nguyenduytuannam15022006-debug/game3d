using UnityEngine;

namespace SunnyFarm
{
    public static partial class WorldArt
    {
        public static Sprite Coop()
        {
            return Art.Cached("coop", () =>
            {
                var p = new Painter(460, 380);
                Shadow(p, 230, 50, 180, 34);
                // back fence
                for (int i = 0; i < 4; i++)
                {
                    float x = 72 + i * 108;
                    p.RoundRect(x - 5, 60, 10, 100, 4, new Color(.80f, .72f, .56f));
                    p.RoundRect(x - 3, 63, 6, 93, 3, WhiteWood);
                }
                p.Line(new Vector2(62, 96), new Vector2(402, 96), 7, WhiteWood);
                // body
                OutlinedRound(p, 132, 80, 242, 170, 12, new Color(.75f, .38f, .20f), 4);
                p.Rect(132, 80, 22, 170, new Color(.63f, .30f, .16f));
                for (int i = 0; i < 5; i++) p.Rect(158, 108 + i * 28, 208, 3, A(new Color(.50f, .24f, .12f), .45f));
                p.Rect(132, 80, 242, 12, Cream);
                // roof
                p.Poly(new[] { new Vector2(104, 240), new Vector2(230, 320), new Vector2(402, 240), new Vector2(366, 222), new Vector2(230, 286), new Vector2(142, 222) }, new Color(.48f, .24f, .13f));
                p.Poly(new[] { new Vector2(122, 236), new Vector2(230, 298), new Vector2(382, 236), new Vector2(230, 272) }, new Color(.68f, .33f, .17f));
                p.Line(new Vector2(122, 236), new Vector2(230, 298), 5, Cream);
                p.Line(new Vector2(230, 298), new Vector2(382, 236), 5, Cream);
                // round door
                p.Circle(230, 164, 54, Cream);
                p.Circle(230, 164, 48, new Color(.46f, .28f, .13f));
                p.Rect(184, 80, 92, 84, new Color(.46f, .28f, .13f));
                for (int i = 0; i < 4; i++) p.Line(new Vector2(196 + i * 22, 88), new Vector2(196 + i * 22, 170), 2, A(Cream, .25f));
                p.Circle(230, 160, 9, Cream);
                // ramp
                p.Poly(new[] { new Vector2(186, 80), new Vector2(274, 80), new Vector2(300, 34), new Vector2(160, 34) }, new Color(.64f, .41f, .20f));
                for (int i = 0; i < 4; i++) p.Line(new Vector2(174 + i * 4, 44 + i * 10), new Vector2(290 - i * 4, 44 + i * 10), 2, new Color(.46f, .28f, .13f));
                // window
                p.RoundRect(302, 164, 44, 48, 6, Cream);
                p.RoundRect(306, 168, 36, 40, 4, new Color(.52f, .82f, .93f));
                // sign with egg
                p.Rect(80, 130, 8, 88, new Color(.47f, .29f, .14f));
                p.RoundRect(44, 164, 82, 58, 8, new Color(.52f, .30f, .14f));
                p.RoundRect(49, 169, 72, 48, 5, new Color(.98f, .88f, .67f));
                p.Ellipse(85, 192, 14, 18, new Color(.99f, .96f, .86f));
                p.Circle(81, 198, 3, A(Color.white, .8f));
                // hay
                p.RoundRect(350, 82, 66, 46, 22, new Color(.82f, .58f, .22f));
                p.RoundRect(355, 88, 56, 34, 17, new Color(.96f, .76f, .37f));
                p.Rect(360, 100, 46, 3, A(new Color(.65f, .43f, .13f), .5f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Bakery()
        {
            return Art.Cached("bakery", () =>
            {
                var p = new Painter(510, 500);
                Shadow(p, 255, 50, 200, 38);
                OutlinedRound(p, 78, 86, 340, 240, 14, new Color(.98f, .84f, .65f), 5);
                p.Rect(78, 86, 26, 240, new Color(.90f, .74f, .54f));
                p.Rect(78, 86, 340, 12, new Color(.72f, .54f, .34f));
                // roof
                p.Poly(new[] { new Vector2(44, 312), new Vector2(250, 430), new Vector2(466, 312), new Vector2(428, 290), new Vector2(250, 382), new Vector2(82, 290) }, new Color(.46f, .22f, .12f));
                p.Poly(new[] { new Vector2(84, 308), new Vector2(250, 392), new Vector2(426, 308), new Vector2(250, 366) }, new Color(.66f, .32f, .17f));
                p.Line(new Vector2(84, 308), new Vector2(250, 392), 5, Cream);
                p.Line(new Vector2(250, 392), new Vector2(426, 308), 5, Cream);
                // chimney
                p.RoundRect(374, 352, 58, 102, 6, new Color(.62f, .32f, .20f));
                p.RoundRect(368, 348, 70, 18, 5, new Color(.45f, .21f, .12f));
                for (int i = 0; i < 4; i++) p.Rect(380, 370 + i * 18, 46, 3, A(Cream, .2f));
                // awning
                p.Rect(108, 222, 280, 10, new Color(.38f, .20f, .10f));
                p.Poly(new[] { new Vector2(98, 222), new Vector2(398, 222), new Vector2(380, 276), new Vector2(116, 276) }, new Color(.85f, .30f, .21f));
                for (int i = 0; i < 4; i++)
                    p.Poly(new[] { new Vector2(118 + i * 70, 222), new Vector2(144 + i * 70, 222), new Vector2(136 + i * 70, 276), new Vector2(110 + i * 70, 276) }, Cream);
                for (int i = 0; i < 8; i++)
                {
                    float x = 100 + i * 38;
                    p.Circle(x, 220, 14, i % 2 == 0 ? Cream : new Color(.85f, .30f, .21f));
                    p.Rect(x - 14, 220, 28, 16, i % 2 == 0 ? Cream : new Color(.85f, .30f, .21f));
                }
                // windows
                Window(p, 106, 142, 52, 58);
                Window(p, 334, 142, 52, 58);
                // door
                p.RoundRect(216, 86, 90, 136, 8, new Color(.45f, .27f, .13f));
                p.RoundRect(224, 94, 74, 128, 6, new Color(.61f, .39f, .20f));
                p.RoundRect(242, 136, 38, 48, 6, new Color(.52f, .81f, .92f));
                p.Circle(282, 160, 4, Hex("#E8C071"));
                // bread sign
                p.Rect(64, 272, 8, 72, new Color(.45f, .27f, .13f));
                p.RoundRect(28, 294, 86, 58, 8, new Color(.48f, .25f, .12f));
                p.RoundRect(33, 299, 76, 48, 5, new Color(1f, .93f, .75f));
                p.Ellipse(71, 321, 27, 15, new Color(.63f, .37f, .16f));
                p.Ellipse(71, 324, 24, 12, new Color(.91f, .64f, .30f));
                p.Line(new Vector2(56, 331), new Vector2(63, 315), 3, new Color(1f, .88f, .63f));
                p.Line(new Vector2(69, 332), new Vector2(76, 316), 3, new Color(1f, .88f, .63f));
                // barrels
                p.RoundRect(416, 86, 66, 88, 22, new Color(.45f, .27f, .13f));
                p.RoundRect(421, 92, 56, 76, 18, new Color(.68f, .43f, .21f));
                p.Rect(418, 112, 62, 8, new Color(.46f, .46f, .43f));
                p.Rect(418, 142, 62, 8, new Color(.46f, .46f, .43f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Dairy()
        {
            return Art.Cached("dairy", () =>
            {
                var p = new Painter(500, 470);
                Shadow(p, 250, 48, 195, 36);
                OutlinedRound(p, 82, 84, 330, 224, 14, new Color(.94f, .97f, .96f), 5);
                p.Rect(82, 84, 26, 224, new Color(.83f, .89f, .89f));
                p.Rect(82, 84, 330, 12, new Color(.55f, .67f, .71f));
                for (int i = 0; i < 4; i++) p.Rect(122 + i * 72, 120, 5, 168, A(new Color(.58f, .74f, .80f), .35f));
                // roof
                p.Poly(new[] { new Vector2(44, 292), new Vector2(250, 414), new Vector2(456, 292), new Vector2(418, 270), new Vector2(250, 364), new Vector2(82, 270) }, new Color(.33f, .53f, .62f));
                p.Poly(new[] { new Vector2(84, 288), new Vector2(250, 374), new Vector2(416, 288), new Vector2(250, 348) }, new Color(.55f, .76f, .83f));
                p.Line(new Vector2(84, 288), new Vector2(250, 374), 5, Cream);
                p.Line(new Vector2(250, 374), new Vector2(416, 288), 5, Cream);
                // milk can
                p.RoundRect(318, 84, 86, 140, 18, new Color(.74f, .84f, .86f));
                p.RoundRect(326, 92, 70, 122, 14, new Color(.88f, .94f, .95f));
                p.Rect(318, 164, 86, 18, new Color(.45f, .67f, .76f));
                p.RoundRect(340, 220, 42, 26, 8, new Color(.68f, .78f, .80f));
                p.Circle(361, 250, 12, new Color(.55f, .66f, .69f));
                p.Rect(316, 94, 90, 10, new Color(.55f, .67f, .70f));
                p.Ellipse(347, 132, 8, 14, A(Color.white, .5f));
                // awning over window
                p.Rect(100, 218, 190, 8, new Color(.38f, .20f, .10f));
                p.Poly(new[] { new Vector2(92, 218), new Vector2(298, 218), new Vector2(282, 262), new Vector2(108, 262) }, new Color(.35f, .66f, .76f));
                for (int i = 0; i < 4; i++)
                    p.Poly(new[] { new Vector2(110 + i * 46, 218), new Vector2(132 + i * 46, 218), new Vector2(126 + i * 46, 262), new Vector2(104 + i * 46, 262) }, Cream);
                for (int i = 0; i < 6; i++) p.Circle(102 + i * 36, 216, 11, i % 2 == 0 ? Cream : new Color(.35f, .66f, .76f));
                Window(p, 112, 138, 52, 56);
                Window(p, 206, 138, 52, 56);
                // door
                p.RoundRect(178, 84, 72, 76, 8, new Color(.39f, .55f, .60f));
                p.RoundRect(184, 90, 60, 64, 6, new Color(.63f, .78f, .81f));
                p.Circle(232, 120, 4, Cream);
                // sign butter
                p.Rect(54, 258, 8, 72, new Color(.45f, .27f, .13f));
                p.RoundRect(20, 280, 78, 54, 8, new Color(.35f, .50f, .58f));
                p.RoundRect(25, 285, 68, 44, 5, new Color(1f, .95f, .79f));
                p.Poly(new[] { new Vector2(40, 298), new Vector2(61, 309), new Vector2(81, 298), new Vector2(61, 289) }, new Color(.97f, .80f, .28f));
                p.Poly(new[] { new Vector2(40, 298), new Vector2(61, 309), new Vector2(61, 326), new Vector2(40, 315) }, new Color(1f, .88f, .43f));
                p.Poly(new[] { new Vector2(81, 298), new Vector2(61, 309), new Vector2(61, 326), new Vector2(81, 315) }, new Color(.88f, .69f, .20f));
                // bucket
                p.RoundRect(96, 86, 58, 46, 8, new Color(.55f, .67f, .70f));
                p.RoundRect(100, 92, 50, 34, 6, new Color(.78f, .88f, .90f));
                p.Arc(new Vector2(125, 132), 25, 4, 0, 180, new Color(.45f, .54f, .56f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Stall()
        {
            return Art.Cached("stall", () =>
            {
                var p = new Painter(520, 440);
                Shadow(p, 260, 46, 212, 38);
                // counter
                p.RoundRect(84, 78, 352, 128, 12, new Color(.53f, .33f, .15f));
                p.RoundRect(94, 98, 332, 88, 8, new Color(.76f, .51f, .26f));
                for (int i = 0; i < 7; i++) p.Rect(100 + i * 47, 98, 3, 88, A(new Color(.47f, .28f, .12f), .45f));
                p.Rect(74, 176, 372, 18, new Color(.84f, .61f, .34f));
                p.Rect(74, 176, 372, 5, new Color(.98f, .82f, .54f));
                // posts
                p.RoundRect(76, 80, 20, 322, 7, new Color(.45f, .27f, .13f));
                p.RoundRect(424, 80, 20, 322, 7, new Color(.45f, .27f, .13f));
                // awning
                p.Poly(new[] { new Vector2(40, 344), new Vector2(480, 344), new Vector2(430, 416), new Vector2(90, 416) }, new Color(.80f, .26f, .19f));
                for (int i = 0; i < 5; i++)
                    p.Poly(new[] { new Vector2(82 + i * 80, 344), new Vector2(122 + i * 80, 344), new Vector2(104 + i * 80, 416), new Vector2(64 + i * 80, 416) }, Cream);
                for (int i = 0; i < 7; i++)
                {
                    float x = 56 + i * 68;
                    p.Circle(x, 342, 22, i % 2 == 0 ? Cream : new Color(.80f, .26f, .19f));
                    p.Rect(x - 22, 342, 44, 12, i % 2 == 0 ? Cream : new Color(.80f, .26f, .19f));
                }
                p.Rect(44, 414, 432, 8, new Color(.42f, .20f, .10f));
                // goods on counter
                p.RoundRect(116, 196, 76, 50, 8, new Color(.48f, .28f, .13f));
                p.RoundRect(146, 198, 68, 46, 8, new Color(.48f, .28f, .13f));
                p.Circle(142, 214, 16, new Color(.92f, .32f, .22f));
                p.Circle(174, 208, 15, new Color(.95f, .72f, .25f));
                p.Circle(204, 216, 13, new Color(.58f, .79f, .31f));
                // crate left
                p.Poly(new[] { new Vector2(70, 120), new Vector2(134, 86), new Vector2(198, 120), new Vector2(134, 154) }, new Color(.55f, .34f, .16f));
                p.Poly(new[] { new Vector2(80, 120), new Vector2(134, 92), new Vector2(188, 120), new Vector2(134, 148) }, new Color(.73f, .48f, .24f));
                // jars / bottles
                p.RoundRect(300, 190, 36, 62, 8, new Color(.82f, .56f, .29f));
                p.RoundRect(306, 198, 24, 40, 5, new Color(1f, .92f, .64f));
                p.Circle(318, 238, 6, Hex("#E8A63D"));
                p.RoundRect(346, 184, 26, 68, 8, new Color(.79f, .47f, .24f));
                p.Rect(350, 212, 18, 28, Cream);
                p.Circle(359, 226, 4, Hex("#E9573F"));
                p.RoundRect(384, 196, 34, 52, 8, new Color(.85f, .60f, .32f));
                // hanging sign
                p.Rect(186, 290, 6, 54, new Color(.45f, .27f, .13f));
                p.RoundRect(150, 246, 146, 54, 8, new Color(.45f, .27f, .13f));
                p.RoundRect(155, 251, 136, 44, 5, new Color(1f, .93f, .72f));
                p.Circle(185, 273, 16, new Color(.93f, .69f, .22f));
                p.Star(185, 274, 8, 3.5f, 5, new Color(.69f, .44f, .11f));
                p.Rect(208, 266, 56, 5, new Color(.67f, .46f, .22f));
                p.Rect(208, 280, 38, 5, new Color(.67f, .46f, .22f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite Truck()
        {
            return Art.Cached("truck", () =>
            {
                var p = new Painter(580, 360);
                Shadow(p, 290, 40, 242, 28);
                // flatbed and cargo
                p.RoundRect(56, 116, 300, 84, 8, new Color(.31f, .57f, .64f));
                p.RoundRect(66, 124, 280, 66, 5, new Color(.47f, .73f, .77f));
                p.RoundRect(86, 176, 74, 62, 8, new Color(.53f, .32f, .15f));
                p.RoundRect(92, 182, 62, 50, 5, new Color(.78f, .52f, .26f));
                p.RoundRect(166, 170, 66, 70, 8, new Color(.53f, .32f, .15f));
                p.RoundRect(172, 176, 54, 58, 5, new Color(.86f, .60f, .31f));
                p.Circle(194, 210, 17, new Color(.93f, .72f, .25f));
                p.Circle(218, 204, 14, new Color(.89f, .29f, .20f));
                // cab
                p.RoundRect(346, 92, 170, 146, 20, new Color(.20f, .46f, .59f));
                p.RoundRect(354, 100, 154, 130, 16, new Color(.32f, .65f, .77f));
                p.Poly(new[] { new Vector2(362, 218), new Vector2(460, 218), new Vector2(496, 172), new Vector2(362, 172) }, new Color(.70f, .90f, .93f));
                p.Line(new Vector2(456, 218), new Vector2(456, 172), 5, new Color(.20f, .46f, .59f));
                p.RoundRect(360, 100, 154, 52, 12, new Color(.91f, .56f, .20f));
                p.Rect(354, 120, 154, 8, new Color(.16f, .35f, .44f));
                // sign on cargo
                p.RoundRect(230, 188, 66, 50, 6, Cream);
                p.Rect(238, 220, 50, 5, new Color(.65f, .45f, .23f));
                p.Rect(238, 207, 34, 5, new Color(.65f, .45f, .23f));
                p.Circle(274, 197, 6, new Color(.87f, .29f, .20f));
                // wheels
                p.Circle(142, 104, 40, new Color(.22f, .18f, .14f));
                p.Circle(142, 104, 23, new Color(.55f, .52f, .46f));
                p.Circle(142, 104, 10, new Color(.30f, .27f, .23f));
                p.Circle(452, 104, 40, new Color(.22f, .18f, .14f));
                p.Circle(452, 104, 23, new Color(.55f, .52f, .46f));
                p.Circle(452, 104, 10, new Color(.30f, .27f, .23f));
                p.Circle(548, 158, 15, new Color(1f, .93f, .60f));
                p.RoundRect(534, 146, 28, 12, 4, new Color(.25f, .38f, .40f));
                // little flag on top
                p.Line(new Vector2(396, 238), new Vector2(396, 302), 4, new Color(.30f, .30f, .28f));
                p.Poly(new[] { new Vector2(398, 300), new Vector2(456, 286), new Vector2(398, 270) }, new Color(.92f, .32f, .23f));
                return p.ToSprite(220f, new Vector2(.5f, 0f));
            });
        }

        public static Sprite PenGround()
        {
            return Art.Cached("pen_ground", () =>
            {
                var p = new Painter(700, 380);
                p.Ellipse(350, 96, 286, 70, A(Color.black, .10f));
                p.Poly(new[] { new Vector2(350, 300), new Vector2(676, 190), new Vector2(350, 80), new Vector2(24, 190) }, new Color(.48f, .39f, .23f));
                p.Poly(new[] { new Vector2(350, 288), new Vector2(656, 190), new Vector2(350, 92), new Vector2(44, 190) }, new Color(.64f, .52f, .31f));
                for (int i = 0; i < 22; i++)
                {
                    float a = i * 1.7f;
                    p.Circle(350 + Mathf.Cos(a) * (40 + i * 11), 190 + Mathf.Sin(a) * (20 + i * 5), 2.2f, new Color(.50f, .40f, .24f));
                }
                // back fence
                for (int i = 0; i < 11; i++)
                {
                    float x = 48 + i * 60;
                    p.RoundRect(x - 5, 236, 10, 78, 4, new Color(.80f, .72f, .56f));
                    p.RoundRect(x - 3, 239, 6, 71, 3, WhiteWood);
                }
                p.Line(new Vector2(36, 262), new Vector2(664, 262), 8, WhiteWood);
                p.Line(new Vector2(36, 294), new Vector2(664, 294), 8, WhiteWood);
                // trough & hay
                p.RoundRect(246, 116, 118, 46, 10, new Color(.47f, .28f, .13f));
                p.RoundRect(252, 122, 106, 34, 7, new Color(.59f, .38f, .18f));
                p.Rect(258, 132, 94, 4, A(new Color(.32f, .19f, .09f), .4f));
                p.RoundRect(470, 104, 76, 48, 8, new Color(.79f, .54f, .22f));
                p.RoundRect(476, 110, 64, 36, 6, new Color(.96f, .76f, .37f));
                p.Rect(480, 122, 56, 3, A(new Color(.65f, .43f, .13f), .5f));
                p.Circle(156, 160, 14, new Color(.53f, .72f, .31f));
                p.Circle(146, 154, 9, new Color(.70f, .85f, .42f));
                p.Circle(166, 154, 8, new Color(.61f, .79f, .34f));
                return p.ToSprite(220f, new Vector2(.5f, .5f));
            });
        }

        public static Sprite ChickenYard()
        {
            return Art.Cached("chicken_yard", () =>
            {
                var p = new Painter(520, 280);
                p.Ellipse(260, 78, 208, 48, A(Color.black, .09f));
                p.Poly(new[] { new Vector2(260, 220), new Vector2(492, 140), new Vector2(260, 60), new Vector2(28, 140) }, new Color(.45f, .55f, .25f));
                p.Poly(new[] { new Vector2(260, 210), new Vector2(474, 140), new Vector2(260, 70), new Vector2(46, 140) }, new Color(.60f, .70f, .30f));
                for (int i = 0; i < 24; i++)
                {
                    float a = i * 1.63f;
                    float x = 260 + Mathf.Cos(a) * (40 + i * 8);
                    float y = 140 + Mathf.Sin(a) * (14 + i * 4);
                    p.Circle(x, y, 2.2f, i % 3 == 0 ? new Color(.92f, .83f, .47f) : new Color(.72f, .81f, .41f));
                }
                for (int i = 0; i < 9; i++)
                {
                    float x = 58 + i * 52;
                    p.RoundRect(x - 4, 164, 9, 64, 4, WhiteWood);
                    p.Poly(new[] { new Vector2(x - 4, 228), new Vector2(x, 242), new Vector2(x + 4, 228) }, WhiteWood);
                }
                p.Line(new Vector2(46, 185), new Vector2(474, 185), 7, WhiteWood);
                p.Line(new Vector2(46, 210), new Vector2(474, 210), 7, WhiteWood);
                return p.ToSprite(220f, new Vector2(.5f, .5f));
            });
        }
    }
}
