using System.Collections;
using System.Collections.Generic;
using JeanKenChan.Core.Dialogue;
using UnityEngine;
using UnityEngine.UIElements;

namespace JeanKenChan.Game.Dialogue
{
    /// <summary>
    /// 立ち絵（2026-12-13。handoff 66）。1人のときも2〜3人並べるときも、立ち絵の入れ物（"portrait"）の中に1人ずつ絵を置く。
    /// - 並べる位置は、画面の幅を人数で等分したそれぞれの真ん中（1人 960、2人 480・1440、3人 320・960・1600）。大きさは1人のときと同じ
    /// - しゃべっていない人（<see cref="CastMember.IsDimmed"/>）は明るさ 70%。かさなったら、話している人を手前にする
    /// - 並びから外された人（<see cref="DialogueStage.CastLeaving"/>）は少しずつ薄くなって消え、残った人は新しい位置へなめらかに動く
    /// - 並びに新しく入った人は、その位置で少しずつ出てくる。並べていないときの話し手の入れかわりは、今までどおりすぐ替える
    /// </summary>
    public sealed partial class DialogueScreen
    {
        private const float DimTint = 0.7f;
        private const float LeaveSeconds = 0.5f;
        private const float AppearSeconds = 0.25f;
        private const float TintSeconds = 0.2f;
        private const float MoveSharpness = 10f;

        private sealed class Figure
        {
            public string Id;
            public VisualElement Element;
            public float X;
            public float TargetX;
            public float Opacity;
            public float TargetOpacity;
            public float Tint;
            public float TargetTint;
            public bool Leaving;
        }

        private readonly Dictionary<string, Figure> _figures = new Dictionary<string, Figure>();
        private Coroutine _figureRoutine;

        private void ShowPortrait()
        {
            var wanted = new List<(string Id, Texture2D Texture, bool Dimmed)>();
            if (_stage.HasCast)
            {
                foreach (var member in _stage.Cast)
                {
                    var texture = _art != null ? _art.Character(member.Id, member.Expression) : null;
                    if (texture != null)
                    {
                        wanted.Add((member.Id, texture, member.IsDimmed));
                    }
                }
            }
            else if (_stage.PortraitCharacterId != null)
            {
                var texture = _art != null ? _art.Character(_stage.PortraitCharacterId, _stage.PortraitExpression) : null;
                if (texture != null)
                {
                    wanted.Add((_stage.PortraitCharacterId, texture, false));
                }
            }

            var keep = new HashSet<string>();
            string front = null;
            for (var i = 0; i < wanted.Count; i++)
            {
                var (id, texture, dimmed) = wanted[i];
                var x = ScreenWidth * (2 * i + 1) / (2f * wanted.Count);
                keep.Add(id);
                if (!_figures.TryGetValue(id, out var figure))
                {
                    // 並びに新しく入った人は、その位置で少しずつ出す。1人ずつのときは今までどおりすぐ出す
                    figure = MakeFigure(id, x, _stage.HasCast ? 0f : 1f, dimmed ? DimTint : 1f);
                }

                figure.Leaving = false;
                figure.TargetX = x;
                figure.TargetOpacity = 1f;
                figure.TargetTint = dimmed ? DimTint : 1f;
                figure.Element.style.backgroundImage = new StyleBackground(texture);
                if (_stage.HasCast && !dimmed && id == _stage.SpeakerId)
                {
                    front = id;
                }
            }

            var leaving = new HashSet<string>(_stage.CastLeaving);
            foreach (var figure in new List<Figure>(_figures.Values))
            {
                if (keep.Contains(figure.Id))
                {
                    continue;
                }

                if (leaving.Contains(figure.Id) || figure.Leaving)
                {
                    // 立ち去る：その場で少しずつ薄くなって消える（いちばん奥へ）
                    figure.Leaving = true;
                    figure.TargetOpacity = 0f;
                    figure.Element.SendToBack();
                }
                else
                {
                    RemoveFigure(figure);
                }
            }

            if (front != null)
            {
                _figures[front].Element.BringToFront();
            }

            SetVisible(_portrait, _figures.Count > 0);
            if (_figureRoutine == null && NeedsAnimation())
            {
                _figureRoutine = StartCoroutine(AnimateFigures());
            }
        }

        private Figure MakeFigure(string id, float x, float opacity, float tint)
        {
            var element = new VisualElement { name = "figure-" + id, pickingMode = PickingMode.Ignore };
            element.AddToClassList("dlg-figure");
            _portrait.Add(element);
            var figure = new Figure
            {
                Id = id,
                Element = element,
                X = x,
                TargetX = x,
                Opacity = opacity,
                TargetOpacity = opacity,
                Tint = tint,
                TargetTint = tint,
            };
            _figures[id] = figure;
            Apply(figure);
            return figure;
        }

        private void RemoveFigure(Figure figure)
        {
            figure.Element.RemoveFromHierarchy();
            _figures.Remove(figure.Id);
        }

        /// <summary>立ち絵を全部すぐ消す（会話のはじめ・終わり）。</summary>
        private void ClearFigures()
        {
            foreach (var figure in new List<Figure>(_figures.Values))
            {
                RemoveFigure(figure);
            }

            if (_figureRoutine != null)
            {
                StopCoroutine(_figureRoutine);
                _figureRoutine = null;
            }
        }

        private bool NeedsAnimation()
        {
            foreach (var figure in _figures.Values)
            {
                if (!Mathf.Approximately(figure.X, figure.TargetX) || !Mathf.Approximately(figure.Opacity, figure.TargetOpacity) ||
                    !Mathf.Approximately(figure.Tint, figure.TargetTint))
                {
                    return true;
                }
            }

            return false;
        }

        private IEnumerator AnimateFigures()
        {
            while (NeedsAnimation())
            {
                var dt = Time.unscaledDeltaTime;
                foreach (var figure in new List<Figure>(_figures.Values))
                {
                    // 動き：はじめ速く、着く前にゆっくり
                    figure.X = Mathf.Abs(figure.TargetX - figure.X) < 0.5f
                        ? figure.TargetX
                        : Mathf.Lerp(figure.X, figure.TargetX, 1f - Mathf.Exp(-MoveSharpness * dt));
                    var fadeSpeed = figure.TargetOpacity < figure.Opacity ? 1f / LeaveSeconds : 1f / AppearSeconds;
                    figure.Opacity = Mathf.MoveTowards(figure.Opacity, figure.TargetOpacity, fadeSpeed * dt);
                    figure.Tint = Mathf.MoveTowards(figure.Tint, figure.TargetTint, (1f - DimTint) / TintSeconds * dt);
                    Apply(figure);
                    if (figure.Leaving && figure.Opacity <= 0f)
                    {
                        RemoveFigure(figure);
                    }
                }

                yield return null;
            }

            _figureRoutine = null;
            if (_figures.Count == 0)
            {
                SetVisible(_portrait, false);
            }
        }

        private static void Apply(Figure figure)
        {
            var style = figure.Element.style;
            style.left = figure.X;
            style.opacity = figure.Opacity;
            style.unityBackgroundImageTintColor = new Color(figure.Tint, figure.Tint, figure.Tint, 1f);
        }
    }
}
