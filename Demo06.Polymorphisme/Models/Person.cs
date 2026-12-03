using System;
using System.Collections.Generic;
using System.Text;

namespace Demo06.Polymorphisme.Models
{
    internal class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }

        private DateTime _birthdate;
        public DateTime BirthDate {
            get
            {
                return _birthdate;
            }
            set
            {
                if(value > DateTime.Today.AddYears(-12))
                {
                    throw new ArgumentException("Date de naissance invalide", nameof(BirthDate));
                }
                // field = value;
                _birthdate = value;
            } 
        }
        public int Age
        {
            get{
                int age = DateTime.Today.Year - BirthDate.Year;

                DateTime temp = new DateTime(DateTime.Now.Year, BirthDate.Month, BirthDate.Day);
                if (DateTime.Today < temp)
                {
                    age--;
                }

                return age;
            }
        }

        public override string ToString()
        {
            return $"{FullName} {Age} ans";
        }
    }
}
