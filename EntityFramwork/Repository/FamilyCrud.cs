using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace BinarryAss.EntityFramwork.Repository
{
    public class FamilyCrud : IFamily
    {
        //we use update for editing
        //'range" deals with collections
        // remove is for deleate 

        //after every CRUDE operation i have to call context.savechanges() to save the changes to the db 
        // make research on postman, how to use it and everything associated with it, download postman. 
        // read on the command line to create web api using dotnet 

        /* --------------------------------------------------AddFamily-----------------------------------------------------*/
        //AddOperation
        public Family AddFamily()
        {
            var family = new Family(); // create a new family object to be saved
            string? name;
            int age;
            while (true)
            {
                Console.WriteLine("Enter name:");
                name = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(name) || name.Length < 3 || !name.All(char.IsLetter))
                {
                    Console.WriteLine("Invalid name! Name must be at least 3 characters long and contain only letters.");
                    continue;
                }
                family.Name = name;
                break;
            }

            while (true)
            {
                Console.WriteLine("Enter age:");
                if (!int.TryParse(Console.ReadLine(), out age) || age < 0 || age > 100)
                {
                    Console.WriteLine("Invalid age! Age must be a number between 0 and 100, and cannot be letter.");
                    continue;
                }
                family.age = age;
                break;
            }



            try
            {
                using (var context = new FamilyDbContext())
                {
                    context.Families.Add(family);
                    context.SaveChanges();
                }
                Console.WriteLine(family.ToString());
                return family;
            }
            catch (Exception ex)
            {
                return new Family { Name = ex.Message };
            }
        }

        /* --------------------------------------------------DeleteFamilyById-----------------------------------------------------*/
        public string DeleteFamilyById()
        {
            int id;
            while (true)
            {
                Console.WriteLine("Enter id:");
                if (!int.TryParse(Console.ReadLine(), out id) || id < 0)
                {
                    Console.WriteLine("Invalid id! Id can only be number.");
                }
                else
                {
                    break;
                }
            }

            try
            {
                using (var context = new FamilyDbContext())
                {
                    var itemId = context.Families.Find(id);
                    if (itemId != null)
                    {
                        string? name = itemId.Name;
                        int? age = itemId.age;

                        context.Families.Remove(itemId);
                        context.SaveChanges();
                        Console.WriteLine($"Family with id:{id}, Name:{name}, and Age: {age}  has been deleted successfully.");
                    }
                }
            }
            catch (Exception ex)
            {
                return $"DeleteFamilyById Error: {ex.Message}"; ;
            }
            return $"Family with id:{id} does not exist.";
        }

        /* --------------------------------------------------UpdateFamily-----------------------------------------------------*/
        public Family UpdateFamily()
        {
            int id;
            int ageValue = 0;
            string? newName;
            string? ageInput;
            bool updateAge = false;

            while (true)
            {
                Console.WriteLine("Enter id:");
                if (!int.TryParse(Console.ReadLine(), out id) || id > 0)
                {
                    Console.WriteLine("Invalid id! Id can only be number.");
                }
                else
                {
                    break;
                }
            }

            // Asking user to enter the new value for name or leave it empty if they want to retain the old name

            Console.WriteLine("Enter new name (or press Enter to keep the old name):");
            newName = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(newName))
            {
                while (newName.Length < 3 || !newName.All(char.IsLetter))
                {
                    Console.WriteLine("Invalid name! It must be at least 3 letters long and contain only letters. Try again:"); newName = Console.ReadLine();
                    newName = Console.ReadLine();
                }
            }
            else
            {
                newName = null;
            }

            // Asking user to enter the new value for age or leave it empty if they want to retain the old age
            Console.WriteLine("Enter new age (or press Enter to keep the old age):");
            ageInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(ageInput))
            {

                while (!int.TryParse(ageInput, out ageValue) || ageValue < 0 || ageValue > 100)
                {
                    Console.WriteLine("Invalid age! Age must be a number between 0 and 100. Try again:");
                    ageInput = Console.ReadLine();
                }
                updateAge = true;

            }

            try
            {
                using (var context = new FamilyDbContext())
                {
                    var familyToUpdate = context.Families.Find(id);
                    if (familyToUpdate != null)
                    {
                        if (!string.IsNullOrWhiteSpace(newName))
                        {
                            familyToUpdate.Name = newName;
                        }
                        else
                        {
                            familyToUpdate.Name = familyToUpdate.Name;
                        }


                        if (updateAge)
                        {
                            familyToUpdate.age = ageValue;
                        }
                        else
                        {
                            familyToUpdate.age = familyToUpdate.age;
                        }

                        context.SaveChanges();
                        Console.WriteLine("Family updated successfully:");
                        Console.WriteLine(familyToUpdate.ToString());
                        return familyToUpdate;
                    }
                    else
                    {
                        Console.WriteLine($"Family with id:{id} does not exist.");

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UpdateFamily Error: {ex.Message}");

            }
            return new Family { Name = "Error" };

        }

        public List<Family> GetAllFamilies()
        {

            try
            {
                using (var context = new FamilyDbContext())
                {
                    var families = context.Families.ToList();
                    if (families != null && families.Count > 0)
                    {
                        foreach (var family in families)
                        {
                            Console.WriteLine(family.ToString());
                        }
                        return families;
                    }
                    else
                    {
                        Console.WriteLine("No families found.");
                        return new List<Family>();
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"GetAllFamilies Error: {ex.Message}");
            }
            return new List<Family>();

        }

        public Family GetFamilyById()
        {
            int id;

            while (true)
            {
                Console.WriteLine("Enter id:");
                if (!int.TryParse(Console.ReadLine(), out id) || id < 0)
                {
                    Console.WriteLine("Invalid id! Id can only be number.");
                }
                else
                {
                    break;
                }
            }

            try
            {
                using (var context = new FamilyDbContext())
                {
                    var family = context.Families.Find(id);
                    if (family != null)
                    {
                        Console.WriteLine(family.ToString());
                        return family;
                    }
                    else
                    {
                        Console.WriteLine($"Family with id:{id} does not exist.");
                        return new Family { Name = "Error" };
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"GetFamilyById Error: {ex.Message}");
            }
            return new Family { Name = "Error" };
        }


    }
}