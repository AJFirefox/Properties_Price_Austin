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
        // Model field
        private string model;

        // Model property with getter and setter
        public string Model
        {
            get { return model; } 
            set { model = value; }
        }

        // Automatic property
        public string Make { get; set; }
        
    }
}
