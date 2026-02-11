using TURBOAZ.CONTROLLERS;
using TURBOAZ.MODELS;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CONTACTS.Controllers
{
    public class UserController
    {
        public User[] users;
        public Brand[] brands;
        public Model[] models;

        public UserController()
        {
            this.users = new User[1];
            this.brands = new Brand[0];
            this.models = new Model[0];
        }

        public User[] Getprofiles()
        {
            return this.users;
        }

        public void ShowAllprofiles()
        {
            if (this.users.Length == 1 && this.users[0] == null)
            {
                Console.WriteLine("There is no profile!");
            }
            else
            {
                foreach (User user in this.users)
                {
                    if (user == null)
                    {
                        continue;
                    }

                    Console.WriteLine(
                        $"Profile -> {Array.IndexOf(this.users, user) + 1}\n" +
                        $"Name: {user.nickname}\n" +
                        $"Password: {user.password}\n" +
                        $"====================");
                }
            }
        }

        public void AddUser(User user)
        {
            if (CheckProfileData(user.nickname, user.password) && CheckProfileUniqueness(user.nickname, user.password))
            {
                this.users[this.users.Length - 1] = user;

                Array.Resize(ref this.users, this.users.Length + 1);
            }
        }

        public void Addprofile(string nickname, string password, bool IsAdmin)
        {
            if (CheckProfileData(nickname, password) && CheckProfileUniqueness(nickname, password))
            {
                this.users[this.users.Length - 1] =
                            new User(nickname, password, IsAdmin);

                Array.Resize(ref this.users, this.users.Length + 1);
            }
        }

        public User GetProfile(string nickname, string password,bool IsAdmin)
        {
            foreach (User profile in this.users)
            {
                if (nickname.ToLower().Equals(profile.nickname.ToLower())
                    && password.Equals(profile.password))
                {
                    return profile;
                }
                else
                {
                    Console.WriteLine("Daxil olunan melumatlar uzre istifadeci tapilmadi!");
                }
            }

            return null;
        }
        public void AddBrand(string brandName)
        {


            foreach (Brand brand in brands)
            {
                if (brand.name.ToLower() == brandName.ToLower())
                {
                    Console.WriteLine("This brand already exists!");
                    return;
                }
            }
            Model[] emptyModels = new Model[0];
            Array.Resize(ref brands, brands.Length + 1);
            brands[brands.Length - 1] = new Brand(brandName,emptyModels);

            Console.WriteLine("Brand added successfully!");
        }
        public void AddModel(string brandName,string modelName, string engineName, int year)
        {

            Brand selectedBrand=null;

            foreach (Brand brand in brands)
            {
                if (brand.name.ToLower() == brandName.ToLower())
                {
                    selectedBrand = brand;
                    break;
                }

            }

            if (selectedBrand == null)
            {
                Console.WriteLine("Brand not found!");
                return;
            }


            foreach (Model model in selectedBrand.models)
            {
                if (model == null)
                    continue;


            }

            string engine = AddEngine(engineName);
            if (engine == null)
                return;

            Model newModel = new Model(modelName, engine, year);

            Model[] brandModels = selectedBrand.models;
            Array.Resize(ref brandModels, brandModels.Length + 1);
            brandModels[brandModels.Length - 1] = newModel;

            selectedBrand.models = brandModels; 

            Console.WriteLine("Model added successfully to brand!");
        }
        public string AddEngine(string engineName)
        {
            return engineName;
        }




        private bool CheckProfileData(string nickname, string password)
        {
            if (Regex.IsMatch(nickname, @"^[A-Za-z]{6,}$"))
            {
                if (Regex.IsMatch(password, @"^(?=.*[A-Z])(?=.*[a-z])(?=.*[^A-Za-z0-9]).{4,}$"))
                {
                    return true;
                }
                else
                {
                    Console.WriteLine("Daxil edilen sifre standartlara uygun deyil!");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Daxil edilen profil adi standartlara uygun deyil!");
                return false;
            }


        }
        private bool CheckProfileUniqueness(string nickname, string password)
        {
            foreach (User user in this.users)
            {
                if (user == null)
                    continue;

                if (user.nickname.ToLower() == nickname.ToLower())
                {
                    Console.WriteLine("Bu nickname artiq istifade olunur!");
                    return false;
                }

                if (user.password == password)
                {
                    Console.WriteLine("Bu sifre ile artiq bir profil movcuddur!");
                    return false;
                }
            }

            return true;
        }

    }
}

