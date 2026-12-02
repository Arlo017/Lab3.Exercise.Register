using System;

namespace Lab3.Exercise.Register
{
    class Vaccination
    {
        public int DogID { get; set; }
        public DateTime Date { get; set; }

        public Vaccination(int DogID, DateTime Date)
        {
            this.DogID = DogID;
            this.Date = Date;
        }
        public static bool operator <(Vaccination vaccination, DateTime date)
        {
            return vaccination.Date.CompareTo(date) < 0;
        }
        public static bool operator >(Vaccination vaccination, DateTime date)
        {
            return vaccination.Date.CompareTo(date) > 0;
        }
    }
}
