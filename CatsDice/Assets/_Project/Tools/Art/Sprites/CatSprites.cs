using System;
using System.Collections.Generic;

namespace CatsDice.Tools.Art.Sprites
{
    /// <summary>
    /// The two cats. Sir Pounce sits facing the player in four poses that follow the bark mood; the Baron lies on his
    /// armchair, asleep until he speaks. Both are built from the same shapes so a pose is a parameter, not a redraw.
    /// </summary>
    internal static class CatSprites
    {
        #region Constants

        /// <summary>Sir Pounce, pixels across and down.</summary>
        public const int PounceSize = 48;

        /// <summary>The Baron, pixels across.</summary>
        public const int BaronWidth = 56;

        /// <summary>The Baron, pixels down.</summary>
        public const int BaronHeight = 32;

        /// <summary>The sprite name prefix of Sir Pounce's poses.</summary>
        public const string PouncePrefix = "pounce_";

        /// <summary>The sprite name prefix of the Baron's states.</summary>
        public const string BaronPrefix = "baron_";

        private const int PounceCenter = 22;
        private const int LeftEye = 17;
        private const int RightEye = 27;
        private const int EyeRow = 14;

        #endregion

        #region Fields

        private static readonly (int X, int Y)[] s_pounceTail = { (32, 41), (37, 40), (41, 37), (43, 33), (43, 29), (41, 25) };
        private static readonly (int X, int Y)[] s_baronTail = { (48, 22), (52, 26), (49, 30), (43, 30), (37, 30) };

        private static readonly IReadOnlyDictionary<string, Pose> s_poses = new Dictionary<string, Pose>
        {
            ["idle"] = Pose.Idle,
            ["happy"] = Pose.Happy,
            ["grumpy"] = Pose.Grumpy,
            ["proud"] = Pose.Proud,
        };

        #endregion

        #region Properties

        /// <summary>Sir Pounce's four poses, then the Baron asleep and awake.</summary>
        public static IEnumerable<PixelSprite> All
        {
            get
            {
                foreach (KeyValuePair<string, Pose> pose in s_poses)
                {
                    yield return Pounce(PouncePrefix + pose.Key, pose.Value);
                }

                yield return Baron(BaronPrefix + "asleep", false);
                yield return Baron(BaronPrefix + "awake", true);
            }
        }

        #endregion

        #region Private Methods

        private static PixelSprite Pounce(string name, Pose pose)
        {
            var c = new PixelCanvas(PounceSize, PounceSize);
            c.Stroke(s_pounceTail, 3, Palette.Outline);
            c.Stroke(s_pounceTail, 2, Palette.Fur);
            c.Disc(41, 25, 2, Palette.FurShade);
            c.Disc(43, 33, 1, Palette.FurShade);
            c.Blob(PounceCenter, 36, 12, 9, Palette.Outline, Palette.Fur);
            c.Ellipse(PounceCenter, 39, 7, 6, Palette.Belly);
            c.Triangle((31, 27), (39, 28), (34, 34), Palette.Outline);
            c.Triangle((32, 28), (37, 28), (34, 32), Palette.Carpet);
            bool flat = pose == Pose.Grumpy;
            PounceEarsOutline(c, flat);
            c.Blob(PounceCenter, 15, 12, 10, Palette.Outline, Palette.Fur);
            PounceEarsInner(c, flat);
            c.Rect(19, 6, 1, 4, Palette.FurShade);
            c.Rect(PounceCenter, 5, 1, 5, Palette.FurShade);
            c.Rect(25, 6, 1, 4, Palette.FurShade);
            c.Rect(13, 32, 2, 1, Palette.FurShade);
            c.Rect(13, 35, 2, 1, Palette.FurShade);
            c.Rect(30, 32, 2, 1, Palette.FurShade);
            c.Rect(30, 35, 2, 1, Palette.FurShade);
            PounceFace(c, pose);
            c.Rect(13, 25, 19, 3, Palette.Carpet);
            c.Rect(13, 27, 19, 1, Palette.CarpetShade);
            c.Disc(31, 27, 2, Palette.Carpet);
            c[31, 27] = Palette.CarpetShade;
            c.Blob(16, 43, 5, 2, Palette.Outline, Palette.Fur);
            c.Blob(28, 43, 5, 2, Palette.Outline, Palette.Fur);
            c.Rect(15, 44, 1, 2, Palette.Outline);
            c.Rect(18, 44, 1, 2, Palette.Outline);
            c.Rect(27, 44, 1, 2, Palette.Outline);
            c.Rect(30, 44, 1, 2, Palette.Outline);
            if (pose == Pose.Proud)
            {
                Crown(c);
            }

            return new PixelSprite(name, c.Rows());
        }

        private static void PounceEarsOutline(PixelCanvas c, bool flat)
        {
            if (flat)
            {
                c.Triangle((7, 12), (19, 6), (2, 4), Palette.Outline);
                c.Triangle((37, 12), (25, 6), (42, 4), Palette.Outline);
                return;
            }

            c.Triangle((8, 11), (19, 5), (10, -2), Palette.Outline);
            c.Triangle((36, 11), (25, 5), (34, -2), Palette.Outline);
        }

        private static void PounceEarsInner(PixelCanvas c, bool flat)
        {
            if (flat)
            {
                c.Triangle((10, 11), (18, 8), (5, 5), Palette.Fur);
                c.Triangle((34, 11), (26, 8), (39, 5), Palette.Fur);
                c.Triangle((11, 10), (15, 8), (7, 6), Palette.Pink);
                c.Triangle((33, 10), (29, 8), (37, 6), Palette.Pink);
                return;
            }

            c.Triangle((10, 10), (18, 7), (11, 0), Palette.Fur);
            c.Triangle((34, 10), (26, 7), (33, 0), Palette.Fur);
            c.Triangle((12, 8), (16, 7), (12, 3), Palette.Pink);
            c.Triangle((32, 8), (28, 7), (32, 3), Palette.Pink);
        }

        private static void PounceFace(PixelCanvas c, Pose pose)
        {
            c.Ellipse(PounceCenter, 20, 5, 3, Palette.Belly);
            c.Rect(21, 19, 3, 2, Palette.Pink);
            c[PounceCenter, 21] = Palette.PinkShade;
            c.Line(5, 17, 9, 18, Palette.Outline);
            c.Line(5, 21, 9, 20, Palette.Outline);
            c.Line(35, 18, 39, 17, Palette.Outline);
            c.Line(35, 20, 39, 21, Palette.Outline);
            switch (pose)
            {
                case Pose.Happy:
                    HappyEyes(c, LeftEye);
                    HappyEyes(c, RightEye);
                    Mouth(c, (18, 22), (19, 23), (20, 24), (21, 24), (22, 24), (23, 24), (24, 24), (25, 23), (26, 22));
                    c.Rect(12, 19, 2, 1, Palette.Pink);
                    c.Rect(31, 19, 2, 1, Palette.Pink);
                    break;
                case Pose.Grumpy:
                    OpenEyes(c, LeftEye);
                    OpenEyes(c, RightEye);
                    c.Line(14, 11, 19, 13, Palette.Outline);
                    c.Line(30, 11, 25, 13, Palette.Outline);
                    Mouth(c, (19, 24), (20, 23), (21, 23), (22, 23), (23, 23), (24, 23), (25, 24));
                    break;
                case Pose.Proud:
                    c.Rect(LeftEye - 2, EyeRow, 5, 1, Palette.Outline);
                    c.Rect(RightEye - 2, EyeRow, 5, 1, Palette.Outline);
                    Mouth(c, (20, 22), (21, 23), (22, 22), (23, 23), (24, 22));
                    break;
                default:
                    OpenEyes(c, LeftEye);
                    OpenEyes(c, RightEye);
                    Mouth(c, (20, 22), (21, 23), (22, 22), (23, 23), (24, 22));
                    break;
            }
        }

        private static void OpenEyes(PixelCanvas c, int cx)
        {
            c.Ellipse(cx, EyeRow, 2, 2, Palette.Mint);
            c.Ellipse(cx, EyeRow, 1, 1, Palette.Outline);
            c[cx - 1, EyeRow - 1] = Palette.Cream;
        }

        private static void HappyEyes(PixelCanvas c, int cx)
        {
            c[cx - 2, EyeRow + 1] = Palette.Outline;
            c[cx - 1, EyeRow] = Palette.Outline;
            c[cx, EyeRow] = Palette.Outline;
            c[cx + 1, EyeRow] = Palette.Outline;
            c[cx + 2, EyeRow + 1] = Palette.Outline;
        }

        private static void Mouth(PixelCanvas c, params (int X, int Y)[] pixels)
        {
            foreach ((int x, int y) in pixels)
            {
                c[x, y] = Palette.Outline;
            }
        }

        private static void Crown(PixelCanvas c)
        {
            c.Rect(17, 2, 11, 4, Palette.Yellow);
            c.Rect(17, 5, 11, 1, Palette.YellowShade);
            c.Rect(17, 0, 2, 2, Palette.Yellow);
            c.Rect(PounceCenter, 0, 1, 2, Palette.Yellow);
            c.Rect(26, 0, 2, 2, Palette.Yellow);
            c[PounceCenter, 3] = Palette.Pink;
        }

        private static PixelSprite Baron(string name, bool awake)
        {
            var c = new PixelCanvas(BaronWidth, BaronHeight);
            c.Stroke(s_baronTail, 2, Palette.Outline);
            c.Stroke(s_baronTail, 1, Palette.Slate);
            c.Disc(37, 30, 1, Palette.SlateShade);
            c.Blob(32, 21, 20, 9, Palette.Outline, Palette.Slate);
            c.Ellipse(30, 25, 12, 4, Palette.SlateLight);
            c.Rect(27, 12, 1, 4, Palette.SlateShade);
            c.Rect(33, 12, 1, 4, Palette.SlateShade);
            c.Rect(39, 13, 1, 4, Palette.SlateShade);
            c.Rect(45, 15, 1, 3, Palette.SlateShade);
            c.Blob(24, 29, 5, 2, Palette.Outline, Palette.Slate);
            c.Rect(23, 30, 1, 2, Palette.Outline);
            c.Rect(26, 30, 1, 2, Palette.Outline);
            c.Triangle((7, 10), (15, 6), (6, 0), Palette.Outline);
            c.Triangle((17, 6), (25, 10), (26, 0), Palette.Outline);
            c.Blob(16, 15, 10, 8, Palette.Outline, Palette.Slate);
            c.Triangle((9, 10), (14, 8), (7, 2), Palette.Slate);
            c.Triangle((18, 8), (23, 10), (25, 2), Palette.Slate);
            c.Rect(9, 6, 1, 2, Palette.Pink);
            c[10, 7] = Palette.Pink;
            c.Rect(23, 6, 1, 2, Palette.Pink);
            c[22, 7] = Palette.Pink;
            c.Rect(14, 18, 3, 2, Palette.Pink);
            Mouth(c, (13, 21), (14, 22), (15, 21), (16, 22), (17, 21));
            c.Line(1, 16, 4, 17, Palette.Outline);
            c.Line(1, 20, 4, 19, Palette.Outline);
            c.Line(28, 17, 31, 16, Palette.Outline);
            c.Line(28, 19, 31, 20, Palette.Outline);
            if (awake)
            {
                BaronEye(c, 11);
                BaronEye(c, 20);
            }
            else
            {
                c.Rect(9, 16, 4, 1, Palette.Outline);
                c.Rect(18, 16, 4, 1, Palette.Outline);
            }

            c.Rect(9, 23, 14, 2, Palette.Carpet);
            c.Rect(16, 25, 1, 2, Palette.Yellow);
            return new PixelSprite(name, c.Rows());
        }

        private static void BaronEye(PixelCanvas c, int cx)
        {
            c.Ellipse(cx, 15, 2, 1, Palette.Yellow);
            c[cx, 15] = Palette.Outline;
            c.Rect(cx - 2, 14, 5, 1, Palette.Outline);
        }

        #endregion

        #region Nested Types

        /// <summary>How Sir Pounce holds his face and ears.</summary>
        private enum Pose
        {
            /// <summary>Eyes open, a small smile.</summary>
            Idle,

            /// <summary>Eyes squeezed shut, a wide smile, blush.</summary>
            Happy,

            /// <summary>Ears flat, brows down, a frown.</summary>
            Grumpy,

            /// <summary>Eyes closed in contentment, the paper crown on.</summary>
            Proud,
        }

        #endregion
    }
}
