using System;

namespace Praktika_14_345
{
    internal class Person
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public int Age { get; set; }
        public int Weight { get; set; }

        public string FirstLetter
        {
            get
            {
                if (string.IsNullOrEmpty(LastName))
                    return "?";
                return LastName[0].ToString().ToUpper();
            }
        }

        public override string ToString()
        {
            return $"{LastName} {FirstName} {Patronymic}, {Age}, {Weight}";
        }
    }
}