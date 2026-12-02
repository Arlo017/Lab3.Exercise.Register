using System;
using System.Collections.Generic;

namespace Lab3.Exercise.Register
{
    class DogsRegister
    {
        private DogsContainer AllDogs;

        public DogsRegister()
        {
            AllDogs = new DogsContainer();
        }
        public DogsRegister(DogsContainer dogs)
        {
            AllDogs = new DogsContainer();

            for (int i = 0; i < dogs.count; i++)
            {
                this.AllDogs.Add(dogs.Get(i));
            }
        }
        public void Add(Dog dog)
        {
            AllDogs.Add(dog);
        }
        public Dog ReturnByIndex(int dog)
        {
            Dog dogs = this.AllDogs.Get(dog);
            return dogs;
        }
        public int CountByGender(Gender gender)
        {
            int count = 0;
            for (int i = 0; i < AllDogs.count; i++)
            {
                Dog dog = AllDogs.Get(i);
                if (dog.Gender.Equals(gender))
                {
                    count++;
                }
            }
            return count;
        }
        public DogsContainer FilterByBreed(string breed)
        {
            DogsContainer filtered = new DogsContainer();
            for (int i = 0; i < this.AllDogs.count; i++)
            {
                Dog dog = this.AllDogs.Get(i);
                if (dog.breed.Equals(breed))
                {
                    filtered.Add(dog);
                }
            }
            return filtered;
        }
        public Dog FindOldestDog()
        {
            return this.FindOldestDog(this.AllDogs);
        }
        public Dog FindOldestDog(string breed)
        {
            DogsContainer filtered = FilterByBreed(breed);
            return this.FindOldestDog(filtered);
        }
        private Dog FindOldestDog(DogsContainer dogs)
        {
            Dog oldest = dogs.Get(0);
            for (int i = 1; i < dogs.count; i++)
            {
                Dog dog = dogs.Get(i);
                if (DateTime.Compare(oldest.BirthDate, dog.BirthDate) > 0)
                {
                    oldest = dog;
                }
            }
            return oldest;
        }
        private Dog FindDogByID(int ID)
        {
            for (int i = 0; i < AllDogs.count; i++)
            {
                Dog dog = AllDogs.Get(i);
                if (dog.ID == ID)
                {
                    return dog;
                }
            }
            return null;
        }
        public void UpdateVaccinationsInfo(List<Vaccination> vaccinations)
        {
            foreach (Vaccination vacc in vaccinations)
            {
                Dog dog = this.FindDogByID(vacc.DogID);
                if (dog != null && vacc > dog.LastVaccinationDate)
                {
                    dog.LastVaccinationDate = vacc.Date;
                }
            }
        }
        public DogsContainer FilterByVaccinationExpired()
        {
            DogsContainer Filtter = new DogsContainer();
            for (int i = 0; i < this.AllDogs.count; i++)
            {
                Dog dog = AllDogs.Get(i);
                if (dog.RequiresVaccination)
                {
                    Filtter.Add(dog);
                }
            }
            return Filtter;
        }
        public bool Contains(Dog dog)
        {
            return AllDogs.contains(dog);
        }
    }
}
