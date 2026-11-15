using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using CatsDice.Core.Rules;
using CatsDice.Tools.Art;
using CatsDice.Tools.Art.Sprites;
using NUnit.Framework;
using UnityEngine;

namespace CatsDice.Tests.EditMode.Art
{
    /// <summary>The sprite set: valid, unique, sized per the style guide, complete for the content, and the theme uses only what exists.</summary>
    [TestFixture]
    public sealed class StandardSpritesTests
    {
        private const string ThemePath = "_Project/Presentation/UI/Theme.uss";
        private const string SpritesPath = "_Project/Content/Art/Sprites";
        private static readonly Regex s_reference = new Regex(@"Art/Sprites/([a-z0-9_]+)\.png", RegexOptions.Compiled);

        [Test]
        public void All_Names_AreUniqueAndSnakeCase()
        {
            List<string> names = StandardSprites.All.Select(sprite => sprite.Name).ToList();

            Assert.That(names, Is.Not.Empty);
            Assert.That(names, Is.Unique);
            Assert.That(names, Has.All.Matches<string>(name => Regex.IsMatch(name, "^[a-z][a-z0-9_]*$")));
        }

        [Test]
        public void All_Sizes_FollowTheStyleGuide()
        {
            Assert.That(Sprite("die_1").Width, Is.EqualTo(DiceSprites.Size));
            Assert.That(Sprite("die_6").Height, Is.EqualTo(DiceSprites.Size));
            Assert.That(Sprite("pounce_idle").Width, Is.EqualTo(CatSprites.PounceSize));
            Assert.That(Sprite("pounce_proud").Height, Is.EqualTo(CatSprites.PounceSize));
            Assert.That(Sprite("baron_asleep").Width, Is.EqualTo(CatSprites.BaronWidth));
            Assert.That(Sprite("baron_awake").Height, Is.EqualTo(CatSprites.BaronHeight));
            Assert.That(Sprite("panel").Border, Is.EqualTo(FrameSprites.Border));
            Assert.That(Sprite("button_primary").Width, Is.EqualTo(FrameSprites.Size));
            Assert.That(Sprite("wallpaper").Width, Is.EqualTo(TileSprites.Size));
            Assert.That(Sprite("baseboard").Height, Is.EqualTo(TileSprites.BaseboardHeight));
            Assert.That(Sprite("pad").Width, Is.EqualTo(IconSprites.SmallSize));
            Assert.That(Sprite("room_kitchen").Width, Is.EqualTo(IconSprites.RoomSize));
            Assert.That(Sprite("hazard_bath").Width, Is.EqualTo(IconSprites.HazardSize));
            Assert.That(StandardSprites.All.Where(sprite => sprite.Border == 0).Select(sprite => sprite.Name),
                Does.Not.Contain("card"), "frames carry a 9-slice border");
        }

        [Test]
        public void Faces_HaveTheirPipsWhereTheValueSays()
        {
            for (int face = DiceSprites.FirstFace; face <= DiceSprites.LastFace; face++)
            {
                PixelSprite sprite = DiceSprites.Face(face);
                IReadOnlyList<(int X, int Y)> pips = DiceSprites.PipCenters(face);

                Assert.That(pips.Count, Is.EqualTo(face));
                Assert.That(sprite.Name, Is.EqualTo($"die_{face}"));
                foreach ((int x, int y) in pips)
                {
                    Assert.That(sprite.At(x, y), Is.EqualTo(Palette.Outline), $"die_{face} should have a pip at {x},{y}");
                }
            }

            Assert.That(DiceSprites.Blank().At(15, 15), Is.EqualTo(Palette.Cream));
            Assert.That(DiceSprites.Face(1).At(0, 0), Is.EqualTo(Palette.Transparent), "the corners are rounded");
        }

        [Test]
        public void EveryRoomAndHazard_HasAnIcon()
        {
            foreach (RoomDefinition room in StandardRooms.All)
            {
                Assert.That(StandardSprites.Find(IconSprites.RoomPrefix + room.Id.Value), Is.Not.Null, $"room '{room.Id}' has no icon");
            }

            foreach (HazardId hazard in StandardHazards.LifeLossOrder)
            {
                Assert.That(StandardSprites.Find(IconSprites.HazardPrefix + hazard.Value), Is.Not.Null, $"hazard '{hazard}' has no icon");
            }
        }

        [Test]
        public void Theme_ReferencesOnlySpritesThatExist()
        {
            string theme = File.ReadAllText(Path.Combine(Application.dataPath, ThemePath));
            List<string> referenced = s_reference.Matches(theme).Cast<Match>().Select(match => match.Groups[1].Value).Distinct().ToList();

            Assert.That(referenced, Is.Not.Empty, "the theme should draw with the sprites");
            foreach (string name in referenced)
            {
                Assert.That(File.Exists(PngPath(name)), Is.True, $"Theme.uss references '{name}', which no PNG under {SpritesPath} provides");
            }

            for (int face = DiceSprites.FirstFace; face <= DiceSprites.LastFace; face++)
            {
                Assert.That(referenced, Does.Contain($"die_{face}"));
            }
        }

        [Test]
        public void Paint_PutsTheTopRowAtTheTopOfTheTexture()
        {
            var sprite = new PixelSprite("probe", new[] { "KW", ".P" });

            Texture2D texture = PixelPainter.Paint(sprite);
            try
            {
                Color32[] pixels = texture.GetPixels32();

                Assert.That(texture.filterMode, Is.EqualTo(FilterMode.Point));
                Assert.That(pixels[1 * 2 + 0], Is.EqualTo(Palette.Of(Palette.Outline)), "top-left");
                Assert.That(pixels[1 * 2 + 1], Is.EqualTo(Palette.Of(Palette.Cream)), "top-right");
                Assert.That(pixels[0 * 2 + 0].a, Is.EqualTo(0), "bottom-left is transparent");
                Assert.That(pixels[0 * 2 + 1], Is.EqualTo(Palette.Of(Palette.Pink)), "bottom-right");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void Png_LoadsBackAtTheSpriteSize()
        {
            byte[] png = PixelPainter.Png(DiceSprites.Face(6));

            var texture = new Texture2D(2, 2);
            try
            {
                Assert.That(texture.LoadImage(png), Is.True);
                Assert.That(texture.width, Is.EqualTo(DiceSprites.Size));
                Assert.That(texture.height, Is.EqualTo(DiceSprites.Size));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(texture);
            }
        }

        [Test]
        public void CommittedPngs_MatchTheirDefinitions()
        {
            foreach (PixelSprite sprite in StandardSprites.All)
            {
                string path = PngPath(sprite.Name);
                Assert.That(File.Exists(path), Is.True, $"'{sprite.Name}' has no PNG; run CatsDice > Art > Generate Pixel Art and commit it");
                var onDisk = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                Texture2D painted = PixelPainter.Paint(sprite);
                try
                {
                    Assert.That(onDisk.LoadImage(File.ReadAllBytes(path)), Is.True, sprite.Name);
                    Assert.That((onDisk.width, onDisk.height), Is.EqualTo((painted.width, painted.height)), sprite.Name);
                    Assert.That(onDisk.GetPixels32(), Is.EqualTo(painted.GetPixels32()),
                        $"'{sprite.Name}' on disk differs from its definition; rerun the generator and commit the PNG");
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(painted);
                    UnityEngine.Object.DestroyImmediate(onDisk);
                }
            }
        }

        [Test]
        public void PixelSprite_RaggedRows_Throw()
        {
            Assert.That(() => new PixelSprite("ragged", new[] { "KK", "K" }), Throws.ArgumentException.With.Message.Contains("row 1"));
        }

        [Test]
        public void PixelSprite_UnknownLetter_Throws()
        {
            Assert.That(() => new PixelSprite("odd", new[] { "K?" }), Throws.ArgumentException.With.Message.Contains("'?'"));
        }

        [Test]
        public void PixelSprite_BorderLeavingNothingToStretch_Throws()
        {
            Assert.That(() => new PixelSprite("thin", new[] { "KKKK", "KKKK", "KKKK", "KKKK" }, 2), Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        [Test]
        public void PixelSprite_BadName_Throws()
        {
            Assert.That(() => new PixelSprite("Die-1", new[] { "K" }), Throws.ArgumentException);
        }

        private static string PngPath(string name) => Path.Combine(Application.dataPath, SpritesPath, name + ".png");

        private static PixelSprite Sprite(string name)
        {
            PixelSprite? sprite = StandardSprites.Find(name);
            Assert.That(sprite, Is.Not.Null, $"no sprite named '{name}'");
            return sprite!;
        }
    }
}
