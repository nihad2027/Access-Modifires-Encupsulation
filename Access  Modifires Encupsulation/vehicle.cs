using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Access__Modifires_Encupsulation
{
    internal class Vehicle
    {
        private string _brand;
        
        public string Brand
        {
            get
            {
                return _brand;
            }
            set
            {
                if (value.Length >= 3)
                {
                    _brand = value;
                }
                else
                {
                    Console.WriteLine("Minimum 3 simvol olmalidir");
                }
            }
        }
            private string _model;

            public string Model
        {
            get
            {
                return _model;
            }
            set
            {
                if(value.Length >= 3)
                {
                    _model = value;
                }
                else
                {
                    Console.WriteLine( "Minimum 3 simvol olmalidir");
                }
            }
        }
        private int _year;

        public int Year
        {
            get
            {
                return _year;
            }
            set
            {
                if (value >= 1900)
                {
                    _year = value;
                }
                else
                {
                    Console.WriteLine("1900 boyuk olmamalidir ");
                }
            }
        }
        private int _MileageKm;

        public int MileageKm { get; set; }
        
        public bool IsRunning { get; set; }

        public Vehicle(string brand, string model , int year )
        {
            this.Brand = brand;
            this.Model = model;
            this.Year = year;
        }
        public void StartEngine() => IsRunning = true;
        public void StopEngine() => IsRunning = false;
       
        public void  Drive(int km)
        {
            if (IsRunning)
                MileageKm += km;
            Console.WriteLine("Muherrik islek deyil");
        }
        public void VehicleInfo()
        {
            Console.WriteLine($"Brand:{_brand} ,Model:{_model} , Year:{_year} ,Mileage :{_MileageKm} ,Running:{IsRunning} ");
        }
    }
}
