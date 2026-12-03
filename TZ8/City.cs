using System;
using System.Collections.Generic;
using System.Text;

namespace TZ8
{
    public class City
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; } 

        public City(string name, string description, string imagePath)
        {
            Name = name;
            Description = description;
            ImagePath = imagePath;
        }
    }
}
