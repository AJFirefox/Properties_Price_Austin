using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Properties_Price_Austin
{
    internal class Car
    {
        //model field
        private string model;

        //medel property with getter and setter
        public string Model
        {
            get { return model; } 
            set { model = value; }
        }

        //automatic property
        public string Make { get; set; }
        
    }
}
