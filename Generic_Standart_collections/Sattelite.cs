using System;
using System.Collections.Generic;
using System.Text;

namespace Generic_Standart_collections
{
    public class Sattelite : Space_object
    {
        public int radius;
        public int volume;
        public int surface_area;
        public int period_of_rotate;

        public override string ToString()
        {
            return $"Name: {name}\nRadius: {radius}\nWeight: {weight}\nVolume: {volume}\nSurface area: {surface_area}\nPeriod of rotate: {period_of_rotate}\n";
        }
    }
}
