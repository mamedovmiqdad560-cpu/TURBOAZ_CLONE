using System;
using System.Collections.Generic;
using System.Text;

namespace TURBOAZ.MODELS
{
    public class Brand
    {
        public string name;
        public Model[] models;

        public Brand(string name, Model[] models)
        {
            this.name = name;
            this.models = models;
        }
    }

}
