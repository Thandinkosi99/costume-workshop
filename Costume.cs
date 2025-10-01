using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Costume_Workshop.Models
{
    public enum Bear
    {
        BirthdayBear,
        TattyBear,
        WinniePooh
    }
    public class Costume
    {
        //-input properties
        public Bear BearType { get; set; }
        public string Material { get; set; }    
        public string gender { get; set; }

        //-output properties
        public double bearCost { get; set; }
        public double materialCost { get; set; }
        public double disc { get; set; }
        public double total { get; set; }

        //-methods
        public double calcBasic()
        {
            double b = 0.0;
            if (BearType == Bear.BirthdayBear)
            {
                b = 180;
            }
            else if(BearType == Bear.TattyBear)
            {
                b = 140;
            }
            else if (BearType == Bear.WinniePooh)
            {
                b = 200;
            }
            return b;
        }

        public double calcMaterial()
        {
            double d = 0.0;
            if (BearType == Bear.BirthdayBear)
            {
                if(Material == "Cotton")
                {
                    d = 50 * 5;
                }
                else if (Material == "Nylon")
                {
                    d = 25 * 5;
                }
                else if (Material == "Silk")
                {
                    d = 100 * 5;
                }
            }
            else if (BearType == Bear.TattyBear)
            {
                if (Material == "Cotton")
                {
                    d = 50 * 4;
                }
                else if (Material == "Nylon")
                {
                    d = 25 * 4;
                }
                else if (Material == "Silk")
                {
                    d = 100 * 4;
                }
            }
            else if (BearType == Bear.WinniePooh)
            {
                if (Material == "Cotton")
                {
                    d = 50 * 7;
                }
                else if (Material == "Nylon")
                {
                    d = 25 * 7;
                }
                else if (Material == "Silk")
                {
                    d = 100 * 7;
                }
            }
            return d;
        }
         public double calcDisc()
        {
            double d = 0;
            double a = calcBasic() + calcMaterial();
            if (gender == "Male")
            {
                d = (10 / 100.0) * (a);
            }
            else if (gender == "Female")
            {
                d = (15 / 100.0) * (a);
            }
            return d;
        }

        public double calcTotal()
        {
            return ((calcBasic() + calcMaterial()) - calcDisc());
        }



         
    }
}