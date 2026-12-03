using UnityEngine;

namespace Brasswind.Editor
{
    internal static partial class PrototypeArt
    {
        private static Color32[] DrawIndustrialLandscape(int stage, int width, int height)
        {
            var city = new Pixels(1536, 432, 2);
            AddDistrict(city, stage);
            CityHorizon(city, stage);
            var architecture = city.Resolve();
            var middle = new Pixels(1536, 432, 2);
            if (stage == 0) RailBridge(middle);
            else if (stage == 1) CargoHarbor(middle);
            else FurnaceHall(middle);
            var yard = middle.Resolve();

            var zenith = Hex(stage == 0 ? 0x294760 : stage == 1 ? 0x132c4b : 0x292334);
            var sky = Hex(stage == 0 ? 0x83b2bd : stage == 1 ? 0x447181 : 0x755e6e);
            var horizon = Hex(stage == 0 ? 0xe9b48b : stage == 1 ? 0x9b959c : 0xdb9271);
            var cloud = Hex(stage == 0 ? 0xe7c3a3 : stage == 1 ? 0x69849a : 0xa67c74);
            var hill = Hex(stage == 0 ? 0x729098 : stage == 1 ? 0x465e74 : 0x786774);
            var land = Hex(stage == 0 ? 0x426374 : stage == 1 ? 0x2e4658 : 0x504550);
            var water = Hex(stage == 0 ? 0x587f8b : stage == 1 ? 0x285565 : 0x755148);
            var glint = Hex(stage == 0 ? 0xffc891 : stage == 1 ? 0xf5ba81 : 0xffa35d);
            var result = new Color32[width * height];
            for (var x = 0; x < width; x++)
            {
                var u = x / (width - 1f);
                var a = u * Mathf.PI * 2f;
                var seed = 18f + stage * 7.3f;
                var ridge = PeriodicNoise(u, seed, 5.6f);
                var crags = PeriodicNoise(u, seed + 4.1f, 23f);
                var mainRidge = .295f + ridge * .135f + crags * .043f;
                var nearRidge = .236f + PeriodicNoise(u, seed + 7.6f, 8.3f) * .078f;
                var sourceX = Mathf.RoundToInt(u * 1535f);
                var sunU = stage == 0 ? .69f : stage == 1 ? .39f : .77f;
                var distanceX = Mathf.Min(Mathf.Abs(u - sunU), 1f - Mathf.Abs(u - sunU));
                for (var y = 0; y < height; y++)
                {
                    var v = y / (height - 1f);
                    var clouds = PeriodicNoise(u, seed + v * 7.6f, 5.1f);
                    var detail = PeriodicNoise(u, seed + 37f + v * 19f, 12.7f);
                    var fine = PeriodicNoise(u, seed + 19f + v * 31f, 20f);
                    var high = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.41f, 1f, v));
                    var c = Color32.Lerp(Color32.Lerp(horizon, sky, Mathf.InverseLerp(.25f, .68f, v)), zenith, high);
                    var shape = clouds * .64f + detail * .26f + fine * .10f;
                    var cloudBase = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.43f, .64f, shape));
                    var cloudTop = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.52f, .76f, shape));
                    c = Color32.Lerp(c, hill, cloudBase * (stage == 2 ? .21f : .16f));
                    c = Color32.Lerp(c, cloud, cloudTop * (stage == 2 ? .28f : .68f) * (.72f + .28f * high));
                    var glowY = v - (stage == 2 ? .23f : .40f);
                    var glow = Mathf.Exp(-distanceX*distanceX*63f - glowY*glowY*42f);
                    c = Color32.Lerp(c, glint, glow * (stage == 1 ? .14f : .37f));
                    if (stage != 2 && v < mainRidge)
                        c = Color32.Lerp(hill, horizon, .18f + clouds*.22f);
                    if (stage != 2 && v < nearRidge)
                        c = Color32.Lerp(land, hill, .13f + fine*.26f);
                    if (v < .20f)
                    {
                        var ripple = Mathf.Sin(v*560f + 5f*Mathf.Sin(4*a) + fine*12f);
                        c = Color32.Lerp(water, hill, .12f + .24f*v/.2f);
                        c = Color32.Lerp(c, glint, glow * Mathf.Clamp01(ripple*.7f+.12f) * .48f);
                    }
                    var sourceY = Mathf.RoundToInt(v*431f);
                    var skyline = architecture[sourceY * 1536 + sourceX];
                    if ((stage == 2 || sourceY >= 81) && skyline.a > 0)
                        c = Color32.Lerp(c, skyline, .72f * skyline.a / 255f);
                    if (stage != 2 && sourceY < 81)
                    {
                        var ripple = Mathf.Sin(y * .62f + 4f * Mathf.Sin(a * 3f) + fine * 9f);
                        var shift = Mathf.RoundToInt(ripple * (1f + (81f - sourceY) * .18f));
                        var mirrorX = (sourceX + shift + 1536) % 1536;
                        var reflection = architecture[(162 - sourceY) * 1536 + mirrorX];
                        var strength = (.09f + .16f * sourceY / 81f) * (.56f + .44f * Mathf.Abs(ripple));
                        c = Color32.Lerp(c, reflection, strength * reflection.a / 255f);
                    }
                    if (stage == 2)
                    {
                        var heat = Mathf.Exp(-Mathf.Pow((sourceX - 500f) / 117f, 2f))
                            + .75f * Mathf.Exp(-Mathf.Pow((sourceX - 1146f) / 93f, 2f));
                        var heightFade = Mathf.Exp(-Mathf.Pow((sourceY - 101f) / 63f, 2f));
                        c = Color32.Lerp(c, glint, heat * heightFade * (.28f + .2f * clouds));
                    }
                    var fixture = yard[sourceY * 1536 + sourceX];
                    if (fixture.a > 0)
                    {
                        var metal = Color32.Lerp(fixture, land, stage == 2 ? .13f : .21f);
                        var sheen = Mathf.Max(0, fine-.58f) * .33f;
                        metal = Color32.Lerp(metal, glint, sheen);
                        c = Color32.Lerp(c, metal, fixture.a / 255f);
                    }
                    c.a = 255;
                    result[y*width+x] = c;
                }
            }
            // 하늘과 저층 건물의 작은 이음새를 주변 4% 안에서만 부드럽게 붙인다.
            var blend = width / 24;
            for (var y = 0; y < height; y++)
            for (var x = 0; x < blend; x++)
            {
                var l = y*width+x; var r = (y+1)*width-1-x;
                var mean = Color32.Lerp(result[l], result[r], .5f);
                var t = 1f - Mathf.SmoothStep(0,1,x/(blend-1f));
                result[l] = Color32.Lerp(result[l], mean, t);
                result[r] = Color32.Lerp(result[r], mean, t);
            }
            return result;
        }

        private static void AddDistrict(Pixels p, int stage)
        {
            var face = Hex(stage == 0 ? 0x546e7b : stage == 1 ? 0x364d60 : 0x524751);
            var side = Hex(stage == 0 ? 0x758995 : stage == 1 ? 0x53697c : 0x705a60);
            var edge = Hex(stage == 0 ? 0xaeb0a5 : stage == 1 ? 0x83999d : 0xa88070);
            var lamp = Hex(stage == 0 ? 0xe4bc90 : stage == 1 ? 0xe7b683 : 0xf5a46e);
            var rng = new System.Random(917+stage*73);
            for (var x = 0; x < 1536; x += rng.Next(19,34))
            {
                var h = rng.Next(83,146);
                var w = rng.Next(12,28);
                var lean = rng.Next(3,9);
                p.Rect(x, 77, w, h-77, face);
                p.Poly(side, x+w,77, x+w+lean,80, x+w+lean,h+4, x+w,h);
                p.Poly(edge, x,h, x+w,h, x+w+lean,h+4, x+lean,h+4);
                for (var y = 82; y < h-2; y += 6)
                for (var col = 3; col < w-2; col += 5)
                {
                    var r = rng.Next(12);
                    if (r <= 4) p.Rect(x+col,y,2,2,r == 0 ? lamp : side);
                }
            }
        }

        private static float PeriodicNoise(float x, float y, float frequency)
        {
            // 직선으로 흐르는 기상대를 타일 양끝에서만 이어 붙여 대각선 고리 모양을 피한다.
            var t = Mathf.SmoothStep(0f, 1f, x);
            return Mathf.Lerp(Mathf.PerlinNoise(31f + x * frequency, y),
                Mathf.PerlinNoise(31f + (x - 1f) * frequency, y), t);
        }
    }
}
