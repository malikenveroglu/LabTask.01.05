    namespace LabTask._01._05
{
    internal class Program
    {
        static void Main()
        {
            Movie movie = new Movie
            {
                Title = "Deli Kur",
                Director = "Huseyn Seyidzadeh"
            };
            Movie movie1 = new Movie
            {
                Title = "Yuxu",
                Director = "Fikret Aliev"
            };
            Movie movie2 = new Movie
            {
                Title = "Babek",
                Director = "Eldar Quliyev"
            };

            MovieLibrary movielibrary = new MovieLibrary();
            movielibrary.Add(movie);
            movielibrary.Add(movie1);
            movielibrary.Add(movie2);
            movielibrary.ShowAll();
            Console.WriteLine("--------------------------------------------------------------------");
            movielibrary.WatchMovie("Yuxu");
            Console.WriteLine("--------------------------------------------------------------------");
            movielibrary.ReturnMovie("Babek");
            Console.WriteLine("--------------------------------------------------------------------");
            movielibrary.SearchByDirector("Malik Seferli");


        }
    }
}
