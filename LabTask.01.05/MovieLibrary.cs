using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabTask._01._05
{
    internal class MovieLibrary
    {
        string _name;
        Movie[] _movies = new Movie[0];

        public void Add(Movie movie)
        {
            Array.Resize(ref _movies, _movies.Length+1);
            _movies[_movies.Length-1] = movie;
        }
        public void Remove (Movie movie)
        {
            Movie[] newMovies = new Movie[_movies.Length-1];
            var index = 0;
            foreach (var i in _movies)
            {
                newMovies[index++] = i;
                _movies = newMovies;
            }
        }
        public void ShowAll()
        {
            foreach (var movie in _movies)
            {
                movie.GetInfo();
            }
        }
        public void WatchMovie(string title)
        {
            foreach(var movie in _movies)
            {
                if (movie.Title == title && movie.isAvailable)
                {
                    movie.isAvailable = false;
                    Console.WriteLine("Film izlendi");
                    return;
                }
            }
        }
        public void ReturnMovie(string title)
        {
            foreach (var movie in _movies)
            {
                if (movie.Title == title && movie.isAvailable==false)
                {
                    movie.isAvailable=true;
                    Console.WriteLine("Film yeniden basa qaytarildi");
                    return;
                }
                else
                {
                    Console.WriteLine("Bu film hele izlenmeyib");
                    return;
                }
            }
        }
        public void SearchByDirector(string name)
        {
            foreach (var movie in _movies)
            {
                if (movie.Director == name)
                {
                    movie.GetInfo();
                }
                else
                {
                    Console.WriteLine("Bu rejissorun burda filmi yoxdur");
                    return;
                }
            }
        }
    }
}
