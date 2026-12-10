using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using IdentityBraces.Core;

namespace IdentityBraces.Adornments.Scenes
{
    /// <summary>
    /// Two braces on the same line lob snowballs at each other over the code between them.
    /// </summary>
    /// <remarks>
    /// <para>
    /// One throw each way, and each lands with a splat. The left brace always throws first,
    /// so the scene reads the way the line does.
    /// </para>
    /// <para>
    /// The snowballs are white with a blue-grey rim. Plain white would be invisible on a
    /// light theme, and a snowball fight nobody can see is just two braces sitting still.
    /// </para>
    /// </remarks>
    internal sealed class SnowballFightScene : IScene
    {
        /// <summary>Closer than this and the arc is too short to read as a throw.</summary>
        private const int MinSeparation = 3;

        /// <summary>Further than this and both ends cannot be taken in together.</summary>
        private const int MaxSeparation = 30;

        private const double Seconds = 2.8;

        private static readonly Color Snow = Color.FromRgb(0xF4, 0xF8, 0xFC);
        private static readonly Color Rim = Color.FromRgb(0x9D, 0xB4, 0xC8);

        public string TraitId
        {
            get { return TraitIds.SnowballFight; }
        }

        public string SubjectTraitId
        {
            get { return null; }
        }

        public TimeSpan Duration
        {
            get { return TimeSpan.FromSeconds(Seconds); }
        }

        /// <summary>
        /// Casts two braces on one line, far enough apart for an arc. <c>cast[0]</c> is the
        /// one on the left, which throws first.
        /// </summary>
        public bool TryCast(IList<SceneActor> actors, IList<SceneActor> subjects, List<SceneActor> cast)
        {
            for (int i = 0; i < actors.Count; i++)
            {
                for (int j = i + 1; j < actors.Count; j++)
                {
                    if (actors[i].LineStart != actors[j].LineStart)
                    {
                        continue;
                    }

                    int separation = Math.Abs(actors[i].Column - actors[j].Column);
                    if (separation < MinSeparation || separation > MaxSeparation)
                    {
                        continue;
                    }

                    bool firstIsLeft = actors[i].Column < actors[j].Column;
                    cast.Add(firstIsLeft ? actors[i] : actors[j]);
                    cast.Add(firstIsLeft ? actors[j] : actors[i]);
                    return true;
                }
            }

            return false;
        }

        public void Play(SceneStage stage, IList<SceneActor> cast)
        {
            Throw(stage, cast[0], cast[1], 0.06);
            Throw(stage, cast[1], cast[0], 0.52);
        }

        /// <summary>One snowball, from one brace's hand to the other's face, then a splat.</summary>
        private static void Throw(SceneStage stage, SceneActor from, SceneActor to, double start)
        {
            double land = start + 0.30;
            double size = Math.Max(2.5, from.CellWidth * 0.45);
            double reach = to.CellCenterX - from.CellCenterX;
            double peak = Math.Min(from.TextHeight, Math.Abs(reach) * 0.3) + (from.TextHeight * 0.2);

            var ball = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = Frozen(Snow),
                Stroke = Frozen(Rim),
                StrokeThickness = Math.Max(0.8, size * 0.14),
                Opacity = 0,
            };

            stage.Add(ball, from.CellCenterX - (size / 2.0), from.TextTop + (from.TextHeight * 0.25));

            var move = new TranslateTransform();
            ball.RenderTransform = move;

            var period = new Duration(TimeSpan.FromSeconds(Seconds));

            var across = new DoubleAnimationUsingKeyFrames { Duration = period };
            across.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
            across.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(start)));
            across.KeyFrames.Add(new LinearDoubleKeyFrame(reach, KeyTime.FromPercent(land)));

            var arc = new DoubleAnimationUsingKeyFrames { Duration = period };
            arc.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
            arc.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(start)));
            arc.KeyFrames.Add(new EasingDoubleKeyFrame(-peak, KeyTime.FromPercent((start + land) / 2.0))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
            });
            arc.KeyFrames.Add(new EasingDoubleKeyFrame(0, KeyTime.FromPercent(land))
            {
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn },
            });

            var visible = new DoubleAnimationUsingKeyFrames { Duration = period };
            visible.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromPercent(0)));
            visible.KeyFrames.Add(new DiscreteDoubleKeyFrame(1, KeyTime.FromPercent(start)));
            visible.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromPercent(land)));

            stage.Animate(move, TranslateTransform.XProperty, across);
            stage.Animate(move, TranslateTransform.YProperty, arc);
            stage.Animate(ball, UIElement.OpacityProperty, visible);

            Splat(stage, to, land);
        }

        /// <summary>Four flecks bursting outward from where the snowball hit, and melting.</summary>
        private static void Splat(SceneStage stage, SceneActor at, double when)
        {
            var period = new Duration(TimeSpan.FromSeconds(Seconds));
            double size = Math.Max(1.5, at.CellWidth * 0.24);
            double spread = at.CellWidth * 0.8;
            double end = Math.Min(1.0, when + 0.14);

            for (int i = 0; i < 4; i++)
            {
                double angle = (-Math.PI / 2) + ((i - 1.5) * 0.9);

                var fleck = new Ellipse
                {
                    Width = size,
                    Height = size,
                    Fill = Frozen(Snow),
                    Stroke = Frozen(Rim),
                    StrokeThickness = 0.6,
                    Opacity = 0,
                };

                stage.Add(fleck, at.CellCenterX - (size / 2.0), at.TextTop + (at.TextHeight * 0.3));

                var move = new TranslateTransform();
                fleck.RenderTransform = move;

                var dx = new DoubleAnimationUsingKeyFrames { Duration = period };
                dx.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
                dx.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(when)));
                dx.KeyFrames.Add(new EasingDoubleKeyFrame(Math.Cos(angle) * spread, KeyTime.FromPercent(end))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
                });

                var dy = new DoubleAnimationUsingKeyFrames { Duration = period };
                dy.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(0)));
                dy.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(when)));
                dy.KeyFrames.Add(new EasingDoubleKeyFrame(Math.Sin(angle) * spread, KeyTime.FromPercent(end))
                {
                    EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut },
                });

                var fade = new DoubleAnimationUsingKeyFrames { Duration = period };
                fade.KeyFrames.Add(new DiscreteDoubleKeyFrame(0, KeyTime.FromPercent(0)));
                fade.KeyFrames.Add(new DiscreteDoubleKeyFrame(0.95, KeyTime.FromPercent(when)));
                fade.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromPercent(end)));

                stage.Animate(move, TranslateTransform.XProperty, dx);
                stage.Animate(move, TranslateTransform.YProperty, dy);
                stage.Animate(fleck, UIElement.OpacityProperty, fade);
            }
        }

        private static SolidColorBrush Frozen(Color color)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            return brush;
        }
    }
}
