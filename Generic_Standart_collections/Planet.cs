using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Standart_collections
{
    public class Planet : Space_object
    {
        public int radius;
        public int volume;
        public int surface_area;
        public int distance_to_sun;

        public override string ToString()
        {
            return $"Name: {name}\nRadius: {radius}\nWeight: {weight}\nVolume: {volume}\nSurface area: {surface_area}\nDistance to sum: {distance_to_sun}\n";
        }
    }
}
