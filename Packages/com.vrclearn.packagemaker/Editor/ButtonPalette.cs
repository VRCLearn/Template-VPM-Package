// SPDX-License-Identifier: Apache-2.0
// Adapted from Google Material Color Utilities 0.4.0 (Copyright 2021 Google LLC).
// Reduced to the 2021 button roles, with RGB boundary bisection.
// https://github.com/material-foundation/material-color-utilities
using System;
using static System.Math;

namespace VRCLearn.PackageMaker
{
    internal enum ButtonScheme { TonalSpot, Vibrant, Fidelity, Monochrome, Neutral, Expressive, Content, Rainbow, FruitSalad }

    internal sealed class ButtonPalette
    {
        internal readonly string Primary, OnPrimary, Container, OnContainer, Outline;

        internal static string Variant(ButtonScheme scheme)
        {
            if (!Enum.IsDefined(typeof(ButtonScheme), scheme))
                throw new ArgumentOutOfRangeException(nameof(scheme));
            switch (scheme)
            {
                case ButtonScheme.TonalSpot: return "tonal-spot";
                case ButtonScheme.FruitSalad: return "fruit-salad";
                default: return scheme.ToString().ToLowerInvariant();
            }
        }

        internal ButtonPalette(string seed, ButtonScheme scheme, bool dark)
        {
            var (hue, chroma, tone) = Measure(seed);
            double primaryHue = hue, secondaryHue = hue, outlineHue = hue;
            double primary, secondary, outline;
            double primaryTone = dark ? 80 : 40, inkTone = dark ? 20 : 100;
            double containerTone = dark ? 30 : 90, labelTone = dark ? 90 : 30;
            switch (scheme)
            {
                case ButtonScheme.TonalSpot:
                    primary = 36; secondary = 16; outline = 8;
                    break;
                case ButtonScheme.Vibrant:
                    primary = 200; secondary = 24; outline = 12;
                    secondaryHue = Rotate(hue, new[] { 41, 61, 101, 131, 181, 251, 301, 360 },
                        new[] { 18, 15, 10, 12, 15, 18, 15, 12 });
                    break;
                case ButtonScheme.Expressive:
                    primary = 40; secondary = 24; outline = 12;
                    primaryHue += 240 * PI / 180;
                    outlineHue += 15 * PI / 180;
                    secondaryHue = Rotate(hue, new[] { 21, 51, 121, 151, 191, 271, 321, 360 },
                        new[] { 45, 95, 45, 20, 45, 90, 45, 45 });
                    break;
                case ButtonScheme.FruitSalad:
                    primary = 48; secondary = 36; outline = 16;
                    primaryHue = secondaryHue = hue - 50 * PI / 180;
                    break;
                case ButtonScheme.Rainbow:
                    primary = 48; secondary = 16; outline = 0;
                    break;
                case ButtonScheme.Neutral:
                    primary = 12; secondary = 8; outline = 2;
                    break;
                case ButtonScheme.Monochrome:
                    primary = secondary = outline = 0;
                    primaryTone = dark ? 100 : 0;
                    inkTone = dark ? 10 : 90;
                    containerTone = dark ? 30 : 85;
                    labelTone = dark ? 90 : 10;
                    break;
                case ButtonScheme.Content:
                case ButtonScheme.Fidelity:
                    // These variants differ in tertiary roles, unused by the buttons.
                    primary = chroma;
                    secondary = Max(chroma - 32, chroma * 0.5);
                    outline = chroma / 8 + 4;
                    primaryTone = dark ? Max(80, AdjustBackground(tone, true) + 10) : Min(40, AdjustBackground(tone, false) - 10);
                    containerTone = FindContainerTone(hue, secondary, dark);
                    labelTone = ForegroundTone(containerTone);
                    containerTone = AdjustBackground(containerTone, dark);
                    if (Contrast(containerTone, labelTone) < 4.5)
                        labelTone = ForegroundTone(containerTone);
                    break;
                default: throw new ArgumentOutOfRangeException(nameof(scheme));
            }
            Primary = Color(primaryHue, primary, primaryTone);
            OnPrimary = Color(primaryHue, primary, inkTone);
            Container = Color(secondaryHue, secondary, containerTone);
            OnContainer = Color(secondaryHue, secondary, labelTone);
            Outline = Color(outlineHue, outline, dark ? 60 : 50);
        }

        private static double Rotate(double hue, int[] limits, int[] rotation)
        {
            int index = Array.FindIndex(limits, end => hue < end * PI / 180);
            return hue + rotation[index] * PI / 180;
        }

        private static double Luminance(double tone) =>
            tone > 8 ? 100 * Pow((tone + 16) / 116, 3) : tone * 2700 / 24389;

        private static double Tone(double y) =>
            y > 21600.0 / 24389 ? 116 * Pow(y / 100, 1.0 / 3) - 16 : y * 24389 / 2700;

        private static double Contrast(double a, double b) =>
            (Luminance(Max(a, b)) + 5) / (Luminance(Min(a, b)) + 5);

        private static double ForegroundTone(double background)
        {
            double y = Luminance(background) + 5;
            double light = Min(100, Tone(y * 4.5 - 5) + 0.4);
            double dark = Max(0, Tone(y / 4.5 - 5) - 0.4);
            double preferred = background < 59.5 ? light : dark;
            if (Contrast(preferred, background) >= 4.5) return preferred;
            return Contrast(light, background) > Contrast(dark, background) ? light : dark;
        }

        private static double AdjustBackground(double tone, bool dark)
        {
            tone = dark ? Min(90, tone) : Max(10, tone);
            return tone >= 50 && tone < 60 ? (dark ? 60 : 49) : tone;
        }

        private static int FindContainerTone(double hue, double chroma, bool dark)
        {
            int tone = dark ? 30 : 90;
            double peak = Measure(Color(hue, chroma, tone)).chroma;
            double closest = peak;
            while (closest < chroma && tone > 0 && tone < 100)
            {
                tone += dark ? 1 : -1;
                double next = Measure(Color(hue, chroma, tone)).chroma;
                if (next < peak || Abs(next - chroma) < 0.4) break;
                if (Abs(next - chroma) < Abs(closest - chroma)) closest = next;
                peak = next;
            }
            return tone;
        }

        private static (double hue, double chroma, double tone) Measure(string seed)
        {
            double Channel(int index)
            {
                double x = Convert.ToByte(seed.Substring(index, 2), 16) / 255.0;
                return 100 * (x <= 0.04045 ? x / 12.92 : Pow((x + 0.055) / 1.055, 2.4));
            }
            return Measure(Channel(1), Channel(3), Channel(5));
        }

        private static (double hue, double chroma, double tone) Measure(double r, double g, double b)
        {
            double Adapt(double v)
            {
                double x = Pow(v, 0.42);
                return 400 * x / (x + 27.13);
            }
            double l = Adapt(0.001200833568784504*r + 0.002389694492170889*g + 0.0002795742885861124*b);
            double m = Adapt(0.0005891086651375999*r + 0.0029785502573438758*g + 0.0003270666104008398*b);
            double s = Adapt(0.00010146692491640572*r + 0.0005364214359186694*g + 0.0032979401770712076*b);
            double a = (11*l - 12*m + s) / 11;
            double opponent = (l + m - 2*s) / 9;
            double angle = Atan2(opponent, a);
            if (angle < 0) angle += 2*PI;
            double j = Pow((2*l + m + 0.05*s) * 1.0169191804458755 / 29.980997194447333,
                0.69 * 1.909169568483652);
            double t = (Cos(angle + 2) + 3.8) * 12500 / 13 * 1.0169191804458755 *
                Sqrt(a*a + opponent*opponent) / (l + m + 1.05*s + 0.305);
            double chroma = Pow(t, 0.9) * Pow(1.64 - Pow(0.29, 0.18418651851244416), 0.73) * Sqrt(j);
            return (angle, chroma, Tone(0.2126*r + 0.7152*g + 0.0722*b));
        }

        private static double Invert(double x)
        {
            if (Abs(x) >= 400) return double.NaN;
            return Sign(x) * Pow(27.13 * Abs(x) / (400 - Abs(x)), 1 / 0.42);
        }

        private static string Hex(double channel)
        {
            double v = channel / 100;
            double encoded = v <= 0.0031308 ? 12.92*v : 1.055*Pow(v, 1/2.4) - 0.055;
            return ((int)Floor(255 * encoded + 0.5)).ToString("x2");
        }

        private static string Color(double hue, double chroma, double tone)
        {
            double y = Luminance(tone);
            if (chroma < 0.0001 || tone < 0.0001 || tone > 99.9999)
                return "#" + Hex(y) + Hex(y) + Hex(y);
            double cos = Cos(hue), sin = Sin(hue);
            const double nbb = 1.0169191804458755;
            double eccentricity = (Cos(hue + 2) + 3.8) * 12500 / 13 * nbb;
            double factor = Pow(1.64 - Pow(0.29, 0.18418651851244416), -0.73);

            // Solve for CAM16 lightness at fixed luminance.
            double j = Sqrt(y) * 0.11;
            for (int i = 0; i < 5; i++)
            {
                double t = Pow(chroma * factor / Sqrt(j), 1 / 0.9);
                double p = 29.980997194447333 * Pow(j, 1 / (0.69 * 1.909169568483652)) / nbb;
                double radius = 23*(p + 0.305)*t / (23*eccentricity + t*(11*cos + 108*sin));
                double a = radius*cos, b = radius*sin;
                double l = Invert((460*p + 451*a + 288*b) / 1403);
                double m = Invert((460*p - 891*a - 261*b) / 1403);
                double s = Invert((460*p - 220*a - 6300*b) / 1403);
                double red = 1373.2198709594231*l - 1100.4251190754821*m - 7.278681089101213*s;
                double green = -271.815969077903*l + 559.6580465940733*m - 32.46047482791194*s;
                double blue = 1.9622899599665666*l - 57.173814538844006*m + 308.7233197812385*s;
                double actual = 0.2126*red + 0.7152*green + 0.0722*blue;
                if (double.IsNaN(actual) || double.IsInfinity(actual) || actual <= 0) break;
                if (Abs(actual - y) < 0.002 || i == 4)
                {
                    double limit = 100.01;
                    if (Min(red, Min(green, blue)) < 0 || Max(red, Max(green, blue)) > limit) break;
                    return "#" + Hex(red) + Hex(green) + Hex(blue);
                }
                j *= (1 + y / actual) / 2;
            }
            return Boundary(hue, y);
        }

        // Intersect the constant-luminance plane with the 12 RGB cube edges.
        // Narrow the hue interval on the resulting polygon, including near white
        // where even a zero-chroma CAM16 solution can fall outside sRGB.
        private static string Boundary(double hue, double y)
        {
            double[] weights = { 0.2126, 0.7152, 0.0722 };
            double[] left = null, right = null;
            double start = 0, end = 0;
            double Angle(double[] point) => Measure(point[0], point[1], point[2]).hue;
            bool Before(double x, double limit) =>
                (x - start + 4*PI) % (2*PI) < (limit - start + 4*PI) % (2*PI);

            for (int n = 0; n < 12; n++)
            {
                int axis = n / 4, a = (axis + 1) % 3, b = (axis + 2) % 3;
                var vertex = new double[3];
                vertex[a] = (n >> 1 & 1) * 100;
                vertex[b] = (n & 1) * 100;
                vertex[axis] = (y - vertex[a]*weights[a] - vertex[b]*weights[b]) / weights[axis];
                if (vertex[axis] < 0 || vertex[axis] > 100) continue;
                double angle = Angle(vertex);
                if (left == null)
                {
                    left = right = vertex;
                    start = end = angle;
                    continue;
                }
                if (left != right && !Before(angle, end)) continue;
                if (Before(hue, angle)) { right = vertex; end = angle; }
                else { left = vertex; start = angle; }
            }
            var mid = new double[3];
            for (int i = 0; i < 32; i++)
            {
                for (int axis = 0; axis < 3; axis++) mid[axis] = (left[axis] + right[axis]) / 2;
                double angle = Angle(mid);
                if (Before(hue, angle)) Array.Copy(mid, right, 3);
                else { Array.Copy(mid, left, 3); start = angle; }
            }
            return "#" + Hex(mid[0]) + Hex(mid[1]) + Hex(mid[2]);
        }
    }
}
