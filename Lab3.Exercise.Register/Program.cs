using System;
using System.Collections.Generic;

namespace Lab3.Exercise.Register
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DogsContainer AllDogs = InOutUtils.readDogs(@"Dogs.csv");
            DogsContainer originalDogs = new DogsContainer(AllDogs);
            AllDogs.sort();
            InOutUtils.printDogs("Sukurti sunys", AllDogs);
            Console.WriteLine();
            InOutUtils.printDogs("Pradiniai sunys", originalDogs);
            Console.WriteLine();
            DogsRegister register = new DogsRegister(AllDogs);
            List<Vaccination> vaccinations = InOutUtils.ReadVaccinations(@"Vaccinations.csv");
            register.UpdateVaccinationsInfo(vaccinations);
            DogsContainer requiresVaccination = register.FilterByVaccinationExpired();
            InOutUtils.printDogs("Reikia skiepyti (Visos veisles)", requiresVaccination);
            Console.WriteLine();
            Console.WriteLine("Kokios veislės šunis atrinkti?");
            string selectedBreed = Console.ReadLine();
            DogsContainer Filtered = register.FilterByBreed(selectedBreed);
            InOutUtils.printDogs("Reikia skiepyti(" + selectedBreed + ")",
                requiresVaccination.Intersect(Filtered));
        }
    }
}
