
#region Question1,2,3


//class Book
//{
//    //private string password = "secret";
//    internal int copiesInStock = 5;
//    public string Title;
//}

//class Program
//{
//    static void Main()
//    {

//        Book book = new Book();
//        Console.WriteLine(book.copiesInStock);
//        book.Title = "C# Basics";
//        Console.WriteLine(book.Title);
//    }
//}
//It compiles beause  internal means the field can be accessed from anywhere within the same project.
// This code will result in an error because the 'password' field in the 'Book' class is private and cannot be accessed from the 'Program' class. 
#endregion


#region Questions 4,5,6,7,8,9
//enum Genre
//{ 
//    Fiction, 
//    NonFiction, 
//    Science 
//}
//class Book
//{
//    public Genre Genre;
//}
//class Program
//{
//    static void Main()
//    {
//        Book book = new Book();

//        book.Genre = Genre.Science;
//        Console.WriteLine(book.Genre);

//        Console.WriteLine((int)Genre.Fiction);
//        Console.WriteLine((int)Genre.NonFiction);
//        Console.WriteLine((int)Genre.Science);


//        int genreNumber = 1;
//        Genre genre = (Genre)genreNumber;
//        Console.WriteLine(genre);

//        genre = Genre.Fiction;
//        string genreString = genre.ToString();
//        Console.WriteLine(genreString);

//        string genreText = "Science";
//        Genre genre2 = (Genre)Enum.Parse(typeof(Genre), genreText);
//        Console.WriteLine(genre2);

//        string genreText2 = "Mystery";
//        if (Enum.TryParse(genreText2, out Genre genre3))
//        {
//            Console.WriteLine(genre3);
//        }
//        else
//        {
//            Console.WriteLine("Unknown genre");
//        }
//    }
//} 
#endregion