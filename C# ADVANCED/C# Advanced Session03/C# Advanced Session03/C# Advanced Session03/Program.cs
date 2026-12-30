using System.Drawing;
#region excercise1
//List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
//foreach (var grade in grades)
//    Console.WriteLine($"Grade[{grades.IndexOf(grade)}]: {grade}");
//Console.WriteLine($"Count: {grades.Count}");
//Console.WriteLine($"First: {grades.First()}");
//Console.WriteLine($"Last: {grades.Last()}");
//grades.Sort();
//foreach (var grade in grades)
//    Console.WriteLine($"Grade[{grades.IndexOf(grade)}]: {grade}");
//int result = grades.Find(x => x > 90);
//Console.WriteLine($"First grade above 90: {result}");

//List<int> failedGrades = grades.FindAll(x => x < 75);

//Console.WriteLine("Failed Grades:");
//foreach (var grade in failedGrades)
//    Console.WriteLine($"Grade[{failedGrades.IndexOf(grade)}]: {grade}");
//grades.RemoveAll(x => x < 75);
//Console.WriteLine($"Contains 100: {grades.Any(x => x == 100)}");
//List<string> gradeStrings = new List<string>();

//foreach (var grade in grades)
//{
//    gradeStrings.Add("Grade: " + Convert.ToString(grade));
//} 
#endregion

#region excercise2
//Dictionary<int, string> leaderboard = new Dictionary<int, string>();
//leaderboard.Add(500, "Ahmed");
//leaderboard.Add(200, "Sara");
//leaderboard.Add(800, "Ali");
//leaderboard.Add(350, "Mona");

//foreach (var entry in leaderboard.OrderBy(x => x.Key))
//{
//    Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
//}
//Console.WriteLine("\n\n");

//var firstKey = leaderboard.OrderBy(x => x.Key).First();
//Console.WriteLine($"First key: {firstKey.Key}, Value: {firstKey.Value}");
//Console.WriteLine("\n\n");
//foreach (var entry in leaderboard)
//{
//    if (entry.Key ==500)
//    {
//        Console.WriteLine($"Score 500 exists for  Player: {entry.Value}");
//    }
//}
//Console.WriteLine("\n\n");
//if (leaderboard.TryGetValue(999, out var playerName))
//{
//    Console.WriteLine($"Score 999 exists for Player: {playerName}");
//}
//else
//{
//    Console.WriteLine("Score 999 does not exist in the leaderboard.");
//}
//Console.WriteLine("\n\n");
//leaderboard.Remove(200);
//Console.WriteLine("Score 200 removed from the leaderboard.\n\n\nleaderboard:");
//foreach (var entry in leaderboard)
//{
//    Console.WriteLine($"Score: {entry.Key}, Player: {entry.Value}");
//} 
#endregion

#region excercise3

//Dictionary<string, string> contacts = new Dictionary<string, string>();
//contacts.Add("Mark", "01205879216");
//contacts.Add("John", "01205123216");
//contacts.Add("Ahmed", "01205875314");
//contacts.Add("Hussien", "01201259216");
//contacts["Sara"] = "01012345678";

//try
//{
//    contacts.Add("Mark", "01200000000");
//}
//catch (ArgumentException ex)
//{
//    Console.WriteLine($"Error: {ex.Message}");
//}
//bool added = contacts.TryAdd("Mark", "01200000000");
//Console.WriteLine($"TryAdd succeeded: {added}");

//bool contactExists = contacts.TryGetValue("Ali", out string phoneNumber);
//if (contactExists)
//{
//    Console.WriteLine($"Phone number for Ali: {phoneNumber}");
//}
//else
//{
//    Console.WriteLine("Contact for Ali Not Found.");
//}
////Print all Keys on one line, then all Values on another line
//Console.WriteLine("Keys:");
//foreach (var key in contacts.Keys)
//{
//    Console.Write($"{key} ");
//}
//Console.WriteLine("\nValues:");
//foreach (var value in contacts.Values)
//{
//    Console.Write($"{value} ");
//} 
#endregion

#region excercise4
//HashSet<string> emails = new HashSet<string>(
//    StringComparer.OrdinalIgnoreCase
//);
//emails.Add("ahmed@test.com");
//emails.Add("AHMED@test.com");
//emails.Add("sara@test.com");
//emails.Add("Sara@Test.Com");
//Console.WriteLine($"Count: {emails.Count}"); // Output: Count: 2, because HashSet ignores duplicates (case-insensitive)


//HashSet<int> setA = new HashSet<int>()
//{
//    1, 2, 3, 4, 5
//};

//HashSet<int> setB = new HashSet<int>()
//{
//    4, 5, 6, 7, 8
//};
////setA.UnionWith(setB); // setA now contains {1, 2, 3, 4, 5, 6, 7, 8}
////foreach (var item in setA)
////{
////    Console.WriteLine(item);
////}
////setA.IntersectWith(setB); // setA now contains {4, 5}
////foreach (var item in setA)
////{
////    Console.WriteLine(item);
////}
////setA.ExceptWith(setB); // setA now contains {1, 2, 3}
////foreach (var item in setA)
////{
////    Console.WriteLine(item);
////}
//Console.WriteLine($"IsSubsetOf: {setA.IsSubsetOf(setB)}"); // Returns false, because setA is not a subset of setB
#endregion

#region excercise5
//Queue<string> documents = new Queue<string>();
//documents.Enqueue("Report.pdf");
//documents.Enqueue("Invoice.pdf");
//documents.Enqueue("Letter.docx");
//documents.Enqueue("Resume.pdf");
//documents.Enqueue("Photo.jpg");
//foreach (var doc in documents)
//{
//    Console.WriteLine(doc);
//}
//Console.WriteLine($"Documents count: {documents.Count}");
//string firstDocument = documents.Peek();
//Console.WriteLine($"First document: {firstDocument}");
//while(documents.Count > 0)
//{
//    Console.WriteLine($"printing: [{documents.Dequeue()}]");
//}
//documents.Dequeue(); // This will throw an InvalidOperationException because the queue is empty 
#endregion

#region excercise6
//Stack<string> URLs = new Stack<string>();
//URLs.Push("google.com"); 
//URLs.Push("github.com");
//URLs.Push("stackoverflow.com");
//URLs.Push("youtube.com");
//URLs.Push("claude.ai");

//Console.WriteLine(URLs.Peek());
//Console.WriteLine(URLs.Pop());
//Console.WriteLine(URLs.Pop());
//Console.WriteLine(URLs.Pop());
//Console.WriteLine(URLs.Peek());
//URLs.Pop();
//URLs.Pop();//now the stack is empty
//bool success = URLs.TryPop(out string lastURL);
//if(!success)
//{
//    Console.WriteLine("No URL found");
//}
//else
//{
//    Console.WriteLine($"Last URL: {lastURL}");
//} 
#endregion

