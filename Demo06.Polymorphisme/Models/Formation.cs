using System;
using System.Collections.Generic;
using System.Text;

namespace Demo06.Polymorphisme.Models
{
    internal class Formation
    {
        public string Name { get; set; }
        public string Code { get; set; }

        public List<Student> Students { get; set; } = [];
        public Teacher MainTeacher { get; set; }
    }
}
