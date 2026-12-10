using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using IdentityBraces.Core;

namespace IdentityBraces.Adornments.Scenes
{
    /// <summary>
    /// A sleigh pulled by two braces sets off along the empty end of a line, and takes off.
    /// </summary>
    /// <remarks>
    /// <para>
    /// The team are likenesses of the brace that carries the trait — in its colour, with
    /// antlers — so it reads as that brace's sleigh rather than as a sticker that happened to
    /// appear beside it. They are drawn as <c>}</c> whatever the brace is, because the point
    /// of a closer faces the way they are going.
    /// </para>
    /// <para>
    /// It runs along the line first and only then climbs. Rising from the first frame, it
    /// reads as something floating away; on the flat and then up, it reads as a take-off.
    /// </para>
    /// </remarks>
    internal sealed class SleighRideScene : IScene
    {
        /// <summary>Empty columns needed to the right: the sleigh and team are four cells long.</summary>
        private const int RequiredRoom = 10;

        private const double Seconds = 3.2;

        private static readonly Color SleighRed = Color.FromRgb(0xC8, 0x28, 0x2E);
        private static readonly Color Gold = Color.FromRgb(0xE8, 0xC4, 0x5A);
        private static readonly Color Present = Color.FromRgb(0x2F, 0x8F, 0x4E);
        private static readonly Color Rein = Color.FromRgb(0x6B, 0x4A, 0x2B);
        private static readonly Color Antler = Color.FromRgb(0xA0, 0x70, 0x3C);

        public string TraitId
        {
            get { return TraitIds.SleighRide; }
        }

        public string SubjectTraitId
        {
            get { return null; }
        }

        public TimeSpan Duration
        {
            get { return TimeSpan.FromSeconds(Seconds); }
        }

        public bool TryCast(IList<SceneActor> actors, IList<SceneActor> subjects, List<SceneActor> cast)
        {
            for (int i = 0; i < actors.Count; i++)
            {
                if (actors[i].RoomRight >= RequiredRoom)
                {
                    cast.Add(actors[i]);
                    return true;
                }
            }

            return false;
        }

        public void Play(SceneStage stage, IList<SceneActor> cast)
        {
            SceneActor owner = cast[0];
            double w = owner.CellWidth;
            double h = owner.TextHeight;

            var group = new Canvas
            {
                Width = w * 4.2,
                Height = h,
                Opacity = 0,
                IsHitTestVisible = false,
            };

            // The sleigh: a high seat back, a low body, a present on board, a curled runner.
            Place(group, Box(SleighRed, w * 0.35, h * 0.50), 0, h * 0.12);
            Place(group, Box(SleighRed, w * 1.40, h * 0.25), 0, h * 0.40);
            Place(group, Box(Present, w * 0.42, h * 0.20), w * 0.55, h * 0.20);
            Place(group, Box(Gold, w * 0.08, h * 0.20), w * 0.72, h * 0.20);

            double thin = Math.Max(1.0, h * 0.06);
            group.Children.Add(Line(Gold, thin, new Point(-w * 0.1, h * 0.78), new Point(w * 1.5, h * 0.78), new Point(w * 1.7, h * 0.58)));
            group.Children.Add(Line(Rein, Math.Max(0.8, h * 0.04), new Point(w * 1.4, h * 0.44), new Point(w * 2.0, h * 0.50)));

            // The team.
            for (int i = 0; i < 2; i++)
            {
                double x = w * (2.0 + (i * 1.1));

                TextBlock deer = stage.GlyphOf('}', owner.Color);
                deer.IsHitTestVisible = false;
                Place(group, deer, x, 0);

                double cx = x + (w * 0.45);
                double stroke = Math.Max(1.0, h * 0.05);
                group.Children.Add(Line(Antler, stroke, new Point(cx, h * 0.18), new Point(cx - (w * 0.10), -h * 0.12)));
                group.Children.Add(Line(Antler, stroke, new Point(cx - (w * 0.06), -h * 0.02), new Point(cx + (w * 0.18), -h * 0.10)));
            }

            stage.Add(group, owner.CellLeft + (w * 1.3), owner.TextTop);

            var move = new TranslateTransform();
            group.RenderTransform = move;

            var period = new Duration(TimeSpan.FromSeconds(Seconds));
            double travel = Math.Max(4, owner.RoomRight - 4) * w;

            var along = new DoubleAnimationUsingKeyFrames { Duration = period };
            along.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
            along.KeyFrames.Add(new EasingDoubleKeyFrame(travel, KeyTime.FromPercent(1))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn },
            });

            var up = new DoubleAnimationUsingKeyFrames { Duration = period };
            up.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
            up.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0.35)));
            up.KeyFrames.Add(new EasingDoubleKeyFrame(-h * 1.4, KeyTime.FromPercent(1))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn },
            });

            var fade = new DoubleAnimationUsingKeyFrames { Duration = period };
            fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
            fade.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromPercent(0.10)));
            fade.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromPercent(0.75)));
            fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(1)));

            stage.Animate(move, TranslateTransform.XProperty, along);
            stage.Animate(move, TranslateTransform.YProperty, up);
            stage.Animate(group, UIElement.OpacityProperty, fade);
        }

        private static Rectangle Box(Color color, double width, double height)
        {
            return new Rectangle
            {
                Width = width,
                Height = height,
                Fill = Frozen(color),
                RadiusX = Math.Min(width, height) * 0.2,
                RadiusY = Math.Min(width, height) * 0.2,
                IsHitTestVisible = false,
            };
        }

        private static Polyline Line(Color color, double thickness, params Point[] points)
        {
            return new Polyline
            {
                Points = new PointCollection(points),
                Stroke = Frozen(color),
                StrokeThickness = thickness,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                IsHitTestVisible = false,
            };
        }

        private static void Place(Canvas group, UIElement element, double left, double top)
        {
            Canvas.SetLeft(element, left);
            Canvas.SetTop(element, top);
            group.Children.Add(element);
        }

        private static SolidColorBrush Frozen(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
