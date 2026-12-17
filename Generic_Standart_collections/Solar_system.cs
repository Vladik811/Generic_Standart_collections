using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Generic_Standart_collections
{


    public class Solar_system
    {
        List<Space_object> spaceObjects = new List<Space_object>
        {
            // Planets

            new Planet()
            {
                name = "Mercury",
                radius = 2439,
                weight = 330110000,
                volume = 6083000,
                surface_area = 74800000,
                distance_to_sun = 57909050
            },

            new Planet()
            {
                name = "Venus",
                radius = 6051,
                weight = 486750000,
                volume = 9284000,
                surface_area = 460200000,
                distance_to_sun = 108208000
            },

            new Planet()
            {
                name = "Earth",
                radius = 6371,
                weight = 597220000,
                volume = 1083210,
                surface_area = 510100000,
                distance_to_sun = 149598023
            },

            new Planet()
            {
                name = "Mars",
                radius = 3389,
                weight = 641710000,
                volume = 163180,
                surface_area = 144800000,
                distance_to_sun = 227939200
            },

            new Planet()
            {
                name = "Jupiter",
                radius = 69911,
                weight = 1898200000,
                volume = 14313000,
                surface_area = 614200,
                distance_to_sun = 7785700
            },

            new Planet()
            {
                name = "Saturn",
                radius = 58232,
                weight = 568340000,
                volume = 827130000,
                surface_area = 42700000,
                distance_to_sun = 1433530000
            },

            new Planet()
            {
                name = "Uranus",
                radius = 25362,
                weight = 868100000,
                volume = 68330000,
                surface_area = 811560,
                distance_to_sun = 28724600
            },

            new Planet()
            {
                name = "Neptune",
                radius = 24622,
                weight = 1024130000,
                volume = 625400000,
                surface_area = 761800000,
                distance_to_sun = 449506000
            },

            // Satellites

            new Sattelite()
            {
                name = "Moon",
                radius = 1737,
                weight = 734200000,
                volume = 21958000,
                surface_area = 37930000,
                period_of_rotate = 27
            },

            new Sattelite()
            {
                name = "Phobos",
                radius = 11,
                weight = 106600000,
                volume = 5783,
                surface_area = 1548,
                period_of_rotate = 0
            },

            new Sattelite()
            {
                name = "Ganymede",
                radius = 2634,
                weight = 1481900000,
                volume = 76600000,
                surface_area = 87200000,
                period_of_rotate = 7
            },

            new Sattelite()
            {
                name = "Titan",
                radius = 2574,
                weight = 1345200000,
                volume = 716000000,
                surface_area = 83300000,
                period_of_rotate = 16
            },

            new Sattelite()
            {
                name = "Titania",
                radius = 788,
                weight = 352700000,
                volume = 2065000000,
                surface_area = 7820000,
                period_of_rotate = 9
            },

            new Sattelite()
            {
                name = "Triton",
                radius = 1353,
                weight = 2140000000,
                volume = 1040000000,
                surface_area = 23000000,
                period_of_rotate = 6
            }
        };

        public void Print()
        {
            for (int i = 0; i < spaceObjects.Count(); i++)
            {
                Console.WriteLine(spaceObjects[i].ToString());
            } 
        }

        public void PrintAsked()
        {
            Console.WriteLine("Enter name: ");
            string name = Console.ReadLine();

            for (int i = 0; i < spaceObjects.Count(); i++)
            {
                if (name == spaceObjects[i].name)
                {
                    Console.WriteLine(spaceObjects[i]);
                }
            }
        }

        public void PrintByWeight()
        {
            Console.WriteLine("By weight: ");
            Space_object space_Object = null;
            int weight = 0;
            for (int i = 0; i < spaceObjects.Count(); i++)
            {
                if (weight < spaceObjects[i].weight)
                {
                    weight = spaceObjects[i].weight;
                    space_Object = spaceObjects[i];
                }

            }
            Console.WriteLine(space_Object);
        }
    }


}