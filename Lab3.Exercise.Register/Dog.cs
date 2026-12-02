using System;

namespace Lab3.Exercise.Register
{
    class Dog
    {
        public int ID { get; set; }
        public string name { get; set; }
        public string breed { get; set; }
        public DateTime BirthDate { get; set; }
        public Gender Gender { get; set; }
        public DateTime LastVaccinationDate { get; set; }

        public Dog(int id, string name, string breed, DateTime BirthDate, Gender gender, DateTime LastVaccinationDate)
        {
            this.ID = id;
            this.name = name;
            this.breed = breed;
            this.BirthDate = BirthDate;
            this.Gender = gender;
            this.LastVaccinationDate = LastVaccinationDate;
        }
        public int Age
        {
            get
            {
                DateTime today = DateTime.Today;
                int age = today.Year - this.BirthDate.Year;
                if (this.BirthDate.Date > today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
        }
        private const int VaccinationDuration = 1;
        public bool RequiresVaccination
        {
            get
            {
                if (LastVaccinationDate.Equals(DateTime.MinValue))
                {
                    return true;
                }
                return LastVaccinationDate.AddYears(VaccinationDuration)
                .CompareTo(DateTime.Now) < 0;
            }
        }
        public override bool Equals(object other)
        {
            return this.ID == ((Dog)other).ID;
        }
        public override int GetHashCode()
        {
            return this.ID.GetHashCode();
        }
        public int CompareTo(Dog other)
        {
            int result = this.Gender.CompareTo(other.Gender);
            if (result != 0)
            {
                return result;
            }
            return this.breed.CompareTo(other.breed);
        }
    }
}
