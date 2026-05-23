using System;
using System.Globalization;

namespace GeometryExample
{
    public class Cylinder
    {
        public double Radius { get; set; }
        public double Height { get; set; }
        public double BaseArea { get; private set; }
        public double LateralArea { get; private set; }
        public double TotalArea { get; private set; }
        public double Volume { get; private set; }

        public void Process()
        {
            BaseArea = Radius * Radius * Math.PI;
            LateralArea = 2 * Math.PI * Radius * Height;
            TotalArea = 2 * Math.PI * Radius * (Height + Radius);
            Volume = Math.PI * Radius * Radius * Height;
        }

        public string Result()
        {
            return string.Format(CultureInfo.InvariantCulture, "Base: {0:F2} | Lateral: {1:F2} | Total: {2:F2} | Volume: {3:F2}", BaseArea, LateralArea, TotalArea, Volume);
        }
    }
}
