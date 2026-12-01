using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;

namespace Brasswind.Tests
{
    internal static class ReviewWindow
    {
        public static IEnumerator Fit()
        {
            if (Application.isEditor) yield break;
            var requested = (Environment.GetEnvironmentVariable("BRASSWIND_QA_SIZE") ?? "1280x720").Split('x');
            var width = int.Parse(requested[0]);
            var height = int.Parse(requested[1]);
            Screen.SetResolution(width, height, FullScreenMode.Windowed);
            for (var frame = 0; frame < 60 && (Screen.width != width || Screen.height != height); frame++)
                yield return null;
            Assert.That(Screen.width, Is.EqualTo(width));
            Assert.That(Screen.height, Is.EqualTo(height));
        }
    }
}
