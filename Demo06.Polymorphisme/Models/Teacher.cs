using System;
using System.Collections.Generic;
using System.Text;

namespace Demo06.Polymorphisme.Models
{
    internal class Teacher : Person
    {
        public string Sector { get; set; }

        public override string ToString()
        {
            return base.ToString() + ", professeur de " + Sector;
        }
    }
}
