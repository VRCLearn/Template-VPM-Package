// SPDX-License-Identifier: Apache-2.0
// Adapted from Google Material Color Utilities 0.4.0 (Copyright 2021 Google LLC).
// Reduced to the 2021 desktop button roles, with a chroma search for gamut limits.
// https://github.com/material-foundation/material-color-utilities
using System;
using static System.Math;

namespace VRCLearn.PackageMaker
{
    internal enum ButtonScheme { TonalSpot, Vibrant }

    internal sealed class ButtonPalette
    {
        internal readonly string Primary, OnPrimary, Container, OnContainer, Outline;

        internal ButtonPalette(string seed, ButtonScheme scheme, bool dark)
        {
            double Channel(int index)
            {
                double x = Convert.ToByte(seed.Substring(index, 2), 16) / 255.0;
                return 100 * (x <= 0.04045 ? x / 12.92 : Pow((x + 0.055) / 1.055, 2.4));
            }

            double hue = Hue(Channel(1), Channel(3), Channel(5));
            bool vibrant = scheme == ButtonScheme.Vibrant;
            double secondary = hue;
            if (vibrant)
            {
                int[] limits = { 41, 61, 101, 131, 181, 251, 301, 360 };
                int[] rotation = { 18, 15, 10, 12, 15, 18, 15, 12 };
                secondary += rotation[Array.FindIndex(limits, end => hue < end * PI / 180)] * PI / 180;
            }
            Primary = Color(hue, vibrant ? 200 : 36, dark ? 80 : 40);
            OnPrimary = dark ? Color(hue, vibrant ? 200 : 36, 20) : "#ffffff";
            Container = Color(secondary, vibrant ? 24 : 16, dark ? 30 : 90);
            OnContainer = Color(secondary, vibrant ? 24 : 16, dark ? 90 : 30);
            Outline = Color(hue, vibrant ? 12 : 8, dark ? 60 : 50);
        }

        // CAM16 under Material's default viewing conditions. RGB is linear on [0,100].
        private static double Hue(double r, double g, double b)
        {
            double Adapt(double v)
            {
                double x = Pow(v, 0.42);
                return 400 * x / (x + 27.13);
            }
            double l = Adapt(0.001200833568784504*r + 0.002389694492170889*g + 0.0002795742885861124*b);
            double m = Adapt(0.0005891086651375999*r + 0.0029785502573438758*g + 0.0003270666104008398*b);
            double s = Adapt(0.00010146692491640572*r + 0.0005364214359186694*g + 0.0032979401770712076*b);
            double angle = Atan2((l + m - 2*s) / 9, (11*l - 12*m + s) / 11);
            return angle < 0 ? angle + 2*PI : angle;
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

        private static string Color(double hue, double chroma, int tone)
        {
            double y = 100 * Pow((tone + 16) / 116.0, 3);
            double cos = Cos(hue), sin = Sin(hue);
            const double nbb = 1.0169191804458755;
            double eccentricity = (Cos(hue + 2) + 3.8) * 12500 / 13 * nbb;
            double factor = Pow(1.64 - Pow(0.29, 0.18418651851244416), -0.73);

            // Solve for CAM16 lightness at fixed luminance. For out-of-gamut
            // colors reduce chroma without changing hue or target luminance.
            string Solve(double c, bool boundary)
            {
                double j = Sqrt(y) * 0.11;
                for (int i = 0; i < (boundary ? 14 : 5); i++)
                {
                    double t = Pow(c * factor / Sqrt(j), 1 / 0.9);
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
                    if (double.IsNaN(actual) || double.IsInfinity(actual) || actual <= 0) return null;
                    if (Abs(actual - y) < (boundary ? 1e-9 : 0.002) || i == (boundary ? 13 : 4))
                    {
                        double limit = boundary ? 100 : 100.01;
                        if (Min(red, Min(green, blue)) < 0 || Max(red, Max(green, blue)) > limit) return null;
                        return "#" + Hex(red) + Hex(green) + Hex(blue);
                    }
                    j *= (1 + y / actual) / 2;
                }
                return null;
            }

            string result = Solve(chroma, false);
            if (result != null) return result;
            double low = 0, high = chroma;
            for (int i = 0; i < 30; i++)
            {
                double mid = (low + high) / 2;
                string candidate = Solve(mid, true);
                if (candidate == null) high = mid;
                else { low = mid; result = candidate; }
            }
            return result ?? throw new InvalidOperationException("Cannot calculate button color.");
        }
    }
}
