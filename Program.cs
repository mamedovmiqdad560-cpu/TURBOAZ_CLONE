using CONTACTS.Controllers;
using TURBOAZ.CONTROLLERS;
using TURBOAZ.MODELS;
using System;

namespace TURBOAZ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserController userController = new UserController();
            AnnouncementController announcementController = new AnnouncementController();
            User currentUser = null;

            while (true)
            {
                if (currentUser == null)
                {
                    Console.WriteLine("\n--- Main Menu ---");
                    Console.WriteLine("1. Register");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("0. Exit");
                    Console.Write("Select: ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("Nickname: ");
                        string nickname = Console.ReadLine();
                        Console.Write("Password: ");
                        string password = Console.ReadLine();
                        Console.Write("Is Admin (true/false): ");
                        if (!bool.TryParse(Console.ReadLine(), out bool isAdmin))
                        {
                            Console.WriteLine("Invalid value!");
                            continue;
                        }
                        userController.Addprofile(nickname, password, isAdmin);
                    }
                    else if (choice == "2")
                    {
                        Console.Write("Nickname: ");
                        string nickname = Console.ReadLine();
                        Console.Write("Password: ");
                        string password = Console.ReadLine();
                        currentUser = userController.GetProfile(nickname, password, false);
                        if (currentUser != null)
                            Console.WriteLine($"Login successful! Welcome {currentUser.nickname}");
                    }
                    else if (choice == "0")
                        break;
                }
                else
                {
                    if (currentUser.IsAdmin)
                        AdminPanel(userController, announcementController,ref currentUser);
                    else
                        UserPanel(userController, announcementController,ref currentUser);
                }
            }
        }

        static void AdminPanel(UserController userController, AnnouncementController announcementController, ref User currentUser)
        {
            while (true)
            {
                Console.WriteLine("\n--- Admin Panel ---");
                Console.WriteLine("1. Add Brand");
                Console.WriteLine("2. Add Model");
                Console.WriteLine("3. Add Announcement");
                Console.WriteLine("4. Show My Announcements");
                Console.WriteLine("5. Update Announcement");
                Console.WriteLine("6. Delete Announcement");
                Console.WriteLine("7. Logout");
                Console.Write("Select: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Brand name: ");
                        userController.AddBrand(Console.ReadLine());
                        break;
                    case "2":
                        Console.Write("Brand name: ");
                        string bName = Console.ReadLine();
                        Console.Write("Model name: ");
                        string mName = Console.ReadLine();
                        Console.Write("Engine: ");
                        string eng = Console.ReadLine();
                        Console.Write("Year: ");
                        if (!int.TryParse(Console.ReadLine(), out int yr))
                        {
                            Console.WriteLine("Invalid year!");
                            break;
                        }
                        userController.AddModel(bName, mName, eng, yr);
                        break;
                    case "3":
                        Console.Write("Brand name: ");
                        string brandName = Console.ReadLine();
                        Console.Write("Model name: ");
                        string modelName = Console.ReadLine();
                        Console.Write("Engine: ");
                        string engine = Console.ReadLine();
                        Console.Write("Year: ");
                        if (!int.TryParse(Console.ReadLine(), out int year))
                        {
                            Console.WriteLine("Invalid year!");
                            break;
                        }
                        announcementController.AddAnnouncement(currentUser, brandName, modelName, engine, year, userController);
                        break;
                    case "4":
                        announcementController.ShowMyAnnouncements(currentUser);
                        break;
                    case "5":
                        Console.Write("Announcement index: ");
                        if (!int.TryParse(Console.ReadLine(), out int updIdx))
                        {
                            Console.WriteLine("Invalid index!");
                            break;
                        }
                        Console.Write("Brand name: ");
                        string upB = Console.ReadLine();
                        Console.Write("Model name: ");
                        string upM = Console.ReadLine();
                        Console.Write("Engine: ");
                        string upE = Console.ReadLine();
                        Console.Write("Year: ");
                        if (!int.TryParse(Console.ReadLine(), out int upY))
                        {
                            Console.WriteLine("Invalid year!");
                            break;
                        }
                        announcementController.UpdateAnnouncement(currentUser, updIdx, upB, upM, upE, upY, userController);
                        break;
                    case "6":
                        Console.Write("Announcement index: ");
                        if (!int.TryParse(Console.ReadLine(), out int delIdx))
                        {
                            Console.WriteLine("Invalid index!");
                            break;
                        }
                        announcementController.DeleteAnnouncement(currentUser, delIdx);
                        break;
                    case "7":
                        currentUser = null; 
                        Console.WriteLine("Logged out!");
                        return; 
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }


        static void UserPanel(UserController userController, AnnouncementController announcementController,ref  User currentUser)
        {
            while (true)
            {
                Console.WriteLine("\n--- User Panel ---");
                Console.WriteLine("1. Add Announcement");
                Console.WriteLine("2. Show My Announcements");
                Console.WriteLine("3. Logout");
                Console.Write("Select: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Brand name: ");
                        string brandName = Console.ReadLine();
                        Console.Write("Model name: ");
                        string modelName = Console.ReadLine();
                        Console.Write("Engine: ");
                        string engine = Console.ReadLine();
                        Console.Write("Year: ");
                        if (!int.TryParse(Console.ReadLine(), out int year))
                        {
                            Console.WriteLine("Invalid year!");
                            break;
                        }
                        announcementController.AddAnnouncement(currentUser, brandName, modelName, engine, year, userController);
                        break;
                    case "2":
                        announcementController.ShowMyAnnouncements(currentUser);
                        break;
                    case "3":
                        currentUser = null;
                        Console.WriteLine("Logged out!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

    }
}
