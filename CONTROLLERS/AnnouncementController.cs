using CONTACTS.Controllers;
using System;
using TURBOAZ.MODELS;

namespace TURBOAZ.CONTROLLERS
{
    public class AnnouncementController
    {
        public Announcement[] announcements;

        public AnnouncementController()
        {
            this.announcements = new Announcement[0];
        }

        public void AddAnnouncement(User owner, string brandName, string modelName, string engine, int year, UserController userController)
        {
            Brand brand = null;
            foreach (Brand b in userController.brands)
            {
                if (b.name.ToLower() == brandName.ToLower())
                {
                    brand = b;
                    break;
                }
            }
            if (brand == null)
            {
                Console.WriteLine("Brand not found!");
                return;
            }

            Model model = null;
            foreach (Model m in brand.models)
            {
                if (m.name.ToLower() == modelName.ToLower())
                {
                    model = m;
                    break;
                }
            }
            if (model == null)
            {
                Console.WriteLine("Model not found!");
                return;
            }

            if (string.IsNullOrWhiteSpace(engine))
            {
                Console.WriteLine("Engine cannot be empty!");
                return;
            }

            if (year <= 0)
            {
                Console.WriteLine("Invalid year!");
                return;
            }

            Announcement announcement = new Announcement(owner, brand, model, engine, year);
            Array.Resize(ref announcements, announcements.Length + 1);
            announcements[announcements.Length - 1] = announcement;

            Console.WriteLine("Announcement added successfully!");
        }

        public void UpdateAnnouncement(User owner, int index, string brandName, string modelName, string engine, int year, UserController userController)
        {
            int currentIndex = -1;

            for (int i = 0; i < announcements.Length; i++)
            {
                if (announcements[i].owner == owner)
                    currentIndex++;

                if (currentIndex == index)
                {
                    Brand brand = null;
                    foreach (Brand b in userController.brands)
                    {
                        if (b.name.ToLower() == brandName.ToLower())
                        {
                            brand = b;
                            break;
                        }
                    }
                    if (brand == null)
                    {
                        Console.WriteLine("Brand not found!");
                        return;
                    }

                    Model model = null;
                    foreach (Model m in brand.models)
                    {
                        if (m.name.ToLower() == modelName.ToLower())
                        {
                            model = m;
                            break;
                        }
                    }
                    if (model == null)
                    {
                        Console.WriteLine("Model not found!");
                        return;
                    }

                    announcements[i].brand = brand;
                    announcements[i].model = model;
                    announcements[i].model.engine = engine;
                    announcements[i].model.year = year;

                    Console.WriteLine("Announcement updated successfully!");
                    return;
                }
            }

            Console.WriteLine("Announcement not found!");
        }
        public void DeleteAnnouncement(User owner, int index)
        {
            int currentIndex = -1;

            for (int i = 0; i < announcements.Length; i++)
            {
                if (announcements[i].owner == owner)
                    currentIndex++;

                if (currentIndex == index)
                {
                    for (int j = i; j < announcements.Length - 1; j++)
                        announcements[j] = announcements[j + 1];

                    Array.Resize(ref announcements, announcements.Length - 1);
                    Console.WriteLine("Announcement deleted successfully!");
                    return;
                }
            }

            Console.WriteLine("Announcement not found!");
        }



        public void ShowMyAnnouncements(User owner)
        {
            bool found = false;
            int idx = 0;
            for (int i = 0; i < announcements.Length; i++)
            {
                if (announcements[i].owner == owner)
                {
                    Console.WriteLine($"Index: {idx}");
                    PrintAnnouncement(announcements[i]);
                    idx++;
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("You have no announcements!");
        }

        public void ShowMyAnnouncementsByBrand(User owner, string brandName)
        {
            foreach (Announcement announcement in announcements)
            {
                if (announcement.owner == owner &&
                    announcement.brand.name.ToLower() == brandName.ToLower())
                {
                    PrintAnnouncement(announcement);
                }
            }
        }

        public void ShowMyAnnouncementsByModel(User owner, string modelName)
        {
            foreach (Announcement announcement in announcements)
            {
                if (announcement.owner == owner &&
                    announcement.model.name.ToLower() == modelName.ToLower())
                {
                    PrintAnnouncement(announcement);
                }
            }
        }

        public void ShowMyAnnouncementsByEngine(User owner, string engine)
        {
            foreach (Announcement announcement in announcements)
            {
                if (announcement.owner == owner &&
                    announcement.model.engine.ToLower() == engine.ToLower())
                {
                    PrintAnnouncement(announcement);
                }
            }
        }

        public void ShowMyAnnouncementsByYear(User owner, int year)
        {
            foreach (Announcement announcement in announcements)
            {
                if (announcement.owner == owner &&
                    announcement.model.year == year)
                {
                    PrintAnnouncement(announcement);
                }
            }
        }

        private void PrintAnnouncement(Announcement announcement)
        {
            Console.WriteLine(
                $"Brand: {announcement.brand.name}\n" +
                $"Model: {announcement.model.name}\n" +
                $"Engine: {announcement.model.engine}\n" +
                $"Year: {announcement.model.year}\n" +
                $"====================");
        }
    }
}
