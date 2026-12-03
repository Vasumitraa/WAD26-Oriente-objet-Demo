using System;
using System.Collections.Generic;
using System.Text;

namespace Demo06.Polymorphisme.Models
{
    internal class Responsable : Person
    {
        public string Role { get; set; }
        public List<Formation> Formations { get; set; } = [];

        public override string ToString()
        {
            return base.ToString() + $", responsable de {Formations.Count} formations";
        }
    }
}
