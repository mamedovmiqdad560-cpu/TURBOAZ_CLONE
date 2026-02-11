using System;
using System.Collections.Generic;
using System.Text;

namespace TURBOAZ.MODELS
{
    public class Announcement
    {
        public User owner;
       public Brand brand;
       public Model model;
        public string name;
        public int year;
        
        public Announcement(User owner,Brand brand, Model model,string name,int year )
        {
            this.owner = owner;
            this.brand = brand;
            this.model = model;
            this.name = name;
            this.year = year;
        }
    }

}
