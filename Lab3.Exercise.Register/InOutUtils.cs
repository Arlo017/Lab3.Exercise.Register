using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Lab3.Exercise.Register
{
    static class InOutUtils
    {

        public static DogsContainer readDogs(string fileName)
        {
            DogsContainer dogs = new DogsContainer();
            string[] Lines = File.ReadAllLines(fileName, Encoding.UTF8);
            foreach (string line in Lines)
            {
                string[] Values = line.Split(';');
                int id = int.Parse(Values[0]);
                string name = Values[1];
                string breed = Values[2];
                DateTime birthdate = DateTime.Parse(Values[3]);

                Gender gender;
                Enum.TryParse(Values[4], out gender);

                Dog dog = new Dog(id, name, breed, birthdate, gender, new DateTime(1));
                if (!dogs.contains(dog))
                {
                    dogs.Add(dog);
                }
            }
            return dogs;
        }
        public static void printDogs(string label, DogsContainer dogs)
        {
            Console.WriteLine(new string('-', 77));
            Console.WriteLine("| {0,-73} |", label);
            Console.WriteLine(new string('-', 77));
            Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-15:yy-MM-dd} | {4,-8} |",
             "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis");
            Console.WriteLine(new string('-', 77));
            for (int i = 0; i < dogs.count; i++)
            {
                Dog dog = dogs.Get(i);
                Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-15:yy-MM-dd} | {4,-8} |",
                dog.ID, dog.name, dog.breed, dog.BirthDate, dog.Gender);
            }
            Console.WriteLine(new string('-', 77));
        }
        public static List<Vaccination> ReadVaccinations(string fileName)
        {
            List<Vaccination> vaccinations = new List<Vaccination>();
            string[] lines = File.ReadAllLines(fileName);
            foreach (string line in lines)
            {
                string[] values = line.Split(';');
                int id = int.Parse(values[0]);
                DateTime VaccinationDate = DateTime.Parse(values[1]);

                Vaccination vaccination = new Vaccination(id, VaccinationDate);
                vaccinations.Add(vaccination);
            }
            return vaccinations;
        }
        /*
        public static void PrintDogsRegister(DogsRegister register, string header)
        {
            Console.WriteLine(header);
            Console.WriteLine(new string('-', 74));
            Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12} | {4,-8} |",
                "Reg.Nr.", "Vardas", "Veislė", "Gimimo data", "Lytis");
            Console.WriteLine(new string('-', 74));
            for (int i = 0; i < register.DogsCount(); i++)
            {
                Dog dog = register.ReturnByIndex(i);
                Console.WriteLine("| {0,8} | {1,-15} | {2,-15} | {3,-12:yyyy-MM-dd} | {4,-8} |",
                    dog.ID, dog.name, dog.breed, dog.BirthDate, dog.Gender);
            }

            Console.WriteLine(new string('-', 74));
        }
        */
    }

}
