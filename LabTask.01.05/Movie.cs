using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabTask._01._05
{
    internal class Movie
    {
        string _title;
        string _director;
        bool _isAvailable = true;
        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }
        public string Director
        {
            get { return _director; }
            set { _director = value; }
        }
        public bool isAvailable
        {
            get { return _isAvailable; }
            set { _isAvailable = value; }
        }

        //public Movie(string title, string director)
        //{
        //    title = _title;
        //    director = _director;
        //    isAvailable = _isAvailable;
        //}

        public void GetInfo()
        {
            string status;
            if (_isAvailable)
            {
                status = "Movcuddur";
            }
            else
            {
                status = "Movcud deyil";
            }
            Console.WriteLine($"Movie: {Title} , Direktor: {Director} , Available: {status}");
        }

    }
}
