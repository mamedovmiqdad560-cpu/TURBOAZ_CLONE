using System;
using System.Collections.Generic;
using System.Text;

namespace TURBOAZ.MODELS
{
    public class Model
    {
        public string name;
        public string engine;
        public int year;

        public Model(string name, string engine, int year)
        {
            this.name = name;
            this.engine = engine;
            this.year = year;
        }
    }

}
