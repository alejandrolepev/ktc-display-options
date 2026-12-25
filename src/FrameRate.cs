using System;
using System.Collections.Generic;
using UnityEngine;

namespace KtcDisplayOptions
{
    public static class FrameRate
    {
        public const int Minimum = 60;
        public const int Unlimited = 0;

        private static readonly int[] Common = { 60, 75, 90, 120, 144, 165, 240 };

        public static List<int> Choices(int maximum)
        {
            List<int> choices = new List<int>();
            foreach (int rate in Common)
            {
                if (rate < maximum)
                {
                    choices.Add(rate);
                }
            }
            choices.Add(Mathf.Max(Minimum, maximum));
            return choices;
        }

        public static int Closest(int limit, int maximum)
        {
            if (limit == Unlimited)
            {
                return Mathf.Max(Minimum, maximum);
            }
            int closest = Minimum;
            foreach (int rate in Choices(maximum))
            {
                if (Mathf.Abs(rate - limit) < Mathf.Abs(closest - limit))
                {
                    closest = rate;
                }
            }
            return closest;
        }

        public static int Next(int limit, int direction, int maximum)
        {
            List<int> choices = Choices(maximum);
            int index = choices.IndexOf(Closest(limit, maximum)) + direction;
            return index >= choices.Count - 1 ? Unlimited : choices[Mathf.Max(0, index)];
        }

        public static int MonitorMaximum()
        {
            double maximum = Screen.currentResolution.refreshRateRatio.value;
            foreach (Resolution resolution in Screen.resolutions)
            {
                maximum = Math.Max(maximum, resolution.refreshRateRatio.value);
            }
            int mac = MacDisplay.Maximum();
            if (mac > 0)
            {
                maximum = mac;
            }
            return Mathf.Max(Minimum, Mathf.RoundToInt((float)maximum));
        }
    }
}
