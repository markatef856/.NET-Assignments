using System;



#region Q1
//Q1: What is a generic class? Why use generics?
// A generic class is a class that can work with any data type. Generics allow you to define a class with placeholders for the data types it operates on, providing type safety and code reusability.

#endregion

#region Q2
//Q2: Write a generic class Container<T> with Add and Get methods.
//public class Container<T>
//{
//    public T[] items = new T[10];
//    public int count = 0;

//    public void Add(T item)
//    {
//        items[count] = item;
//        count++;
//    }

//    public T Get(int index)
//    {
//        return items[index];
//    }
//}

#endregion

#region Q3
//Q3:What are multiple type parameters?
// Multiple type parameters allow a generic class or method to accept more than one type argument. This enables the creation of classes or methods that can work with multiple types simultaneously, enhancing flexibility and reusability.

//Write Pair<TKey,TValue >.
//public class Pair<TKey, TValue>
//{
//    public TKey Key { get; set; }
//    public TValue Value { get; set; }
//    public Pair(TKey key, TValue value)
//    {
//        Key = key;
//        Value = value;
//    }
//} 
#endregion

#region Q4

//Q4: What is a generic method? 
// A generic method is a method that is defined with type parameters, allowing it to operate on different data types while maintaining type safety. It enables the creation of methods that can work with various types without the need for multiple overloads.

//Write Swap<T> method.
//void swap<T>(ref T a, ref T b)
//{
//    T temp = a;
//    a = b;
//    b = temp;
//} 
#endregion

#region Q5
//Q5: Write a generic method FindMax<T> that finds maximum value
//T FindMax<T>(T a, T b) where T : IComparable<T>
//{
//    if (a.CompareTo(b) > 0)
//    {
//        return a;
//    }
//    else
//    {
//        return b;
//    }
//} 
#endregion

#region Q6
//Q6: What is a generic interface?
// A generic interface is an interface that defines one or more type parameters, allowing it to be implemented by classes that can work with different data types. It provides a way to create flexible and reusable interfaces that can operate on various types while maintaining type safety.
// Write IRepository<T>
//public interface IRepository<T>
//{
//    void Add(T item);
//    T Get(int index);
//} 
#endregion

#region Q7

//Q7: What is the 'struct' constraint? 
// The 'struct' constraint in generics specifies that the type parameter must be a value type (struct). This ensures that the generic type can only be instantiated with value types, providing certain guarantees about memory allocation and performance.
//Write an example
// void PrintValue<T>(T value) where T : struct
//{
//    Console.WriteLine(value);
//}
//PrintValue<int>(10); //valid
//PrintValue<string>("Hello"); //invalid 
#endregion

#region Q8
//Q8: What is the 'class' constraint? Write an example.
// The 'class' constraint in generics specifies that the type parameter must be a reference type (class). This ensures that the generic type can only be instantiated with reference types, allowing for nullability and reference semantics.
//void PrintValue<T>(T value) where T : class
//{
//    Console.WriteLine(value);
//}
//PrintValue<int>(10); //invalid
//PrintValue<string>("Hello"); //valid  
#endregion

#region Q9
////Q9: What is the 'new()' constraint? Write an example.
//// The 'new()' constraint in generics specifies that the type parameter must have a public parameterless constructor. This allows for the creation of instances of the generic type within the generic class or method.
//static T CreateInstance<T>() where T : new()
//{
//    return new T();
//}
//CreateInstance<person>(); //valid
//CreateInstance<product>(); //invalid
//public class person
//{
//    public string Name { get; set; }
//    public person()
//    {
//        Name = "Default Name";
//    }
//}
//public class product
//{
//    public string ProductName { get; set; }
//    public product(string productName)
//    {
//        ProductName =  productName;
//    }
//} 
#endregion

#region Q10
//Q10: What is the interface constraint? Write an example
// The interface constraint in generics specifies that the type parameter must implement a specific interface. This allows for the use of methods and properties defined in that interface within the generic class or method.

//void PrintItem<T>(T item) where T : IPrintable
//{
//    item.Print();
//}
//PrintItem(new Document()); //valid
//PrintItem(new Photo()); //invalid
//public interface IPrintable
//{
//    void Print();
//}

//public class Document : IPrintable
//{
//    public void Print()
//    {
//        Console.WriteLine("Printing document...");
//    }
//}

//public class Photo
//{
//    public Photo()
//    {
//        Console.WriteLine("Photo created.");
//    }

//} 
#endregion

#region Q11
//Q11: What is the base class constraint? Write an example.
// The base class constraint in generics specifies that the type parameter must inherit from a specific base class. This allows for the use of methods and properties defined in that base class within the generic class or method.
//void feedAnimal<T>(T animal) where T : Animal
//{
//    animal.Eat();
//}
//feedAnimal(new Dog()); //valid
//feedAnimal(new Cat()); //invalid
//public class Animal
//{
//    public string Name { get; set; }

//    public void Eat()
//    {
//        Console.WriteLine($"{Name} is eating.");
//    }
//}

//public class Dog : Animal
//{
//    public void Bark()
//    {
//        Console.WriteLine("Woof!");
//    }
//}

//public class Cat
//{
//    public void Meow()
//    {
//        Console.WriteLine("Meow!");
//    }
//} 
#endregion

#region Q12
//Q12: How do you apply multiple constraints? Write an example.
// Multiple constraints can be applied to a generic type parameter by separating them with commas. 
// T CreateAndWork<T>() where T : Person, IWorkable, new()
//{
//    T item = new T(); 
//    item.Name = "Ali"; 
//    item.Work(); 
//    return item;

//}
//Employee emp = CreateAndWork<Employee>();
//public interface IWorkable
//{
//    void Work();
//}

//public class Person
//{
//    public string Name { get; set; } 
//}

//public class Employee : Person, IWorkable
//{


//    public void Work()
//    {
//        Console.WriteLine($"{Name} is working.");
//    }
//}
// T CreateAndWork<T>() where T : Person, IWorkable, new()
//{
//    T item = new T(); 
//    item.Name = "Ali"; 
//    item.Work(); 
//    return item;

//}
//Employee emp = CreateAndWork<Employee>();
//public interface IWorkable
//{
//    void Work();
//}

//public class Person
//{
//    public string Name { get; set; } 
//}

//public class Employee : Person, IWorkable
//{


//    public void Work()
//    {
//        Console.WriteLine($"{Name} is working.");
//    }
//} 
#endregion

#region Q13
//Q13: What does the 'default' keyword do in generics?
// The 'default' keyword in generics is used to obtain the default value of a type parameter. For reference types, it returns null, and for value types, it returns the default value (e.g., 0 for int, false for bool). 

#endregion

#region Q14
//Q14: Write a SafeList<T> that returns default when the index is invalid.
//public class SafeList<T>
//{
//    private List<T> items = new List<T>();

//    public void Add(T item)
//    {
//        items.Add(item);
//    }

//    public T Get(int index)
//    {
//        if (index < 0 || index >= items.Count)
//        {
//            return default;
//        }

//        return items[index];
//    }
//}

#endregion

#region Q15
//Q15: What is covariance? Explain the 'out' keyword.
// Covariance allows a method to return a more derived type than that specified by the generic type parameter. The 'out' keyword is used to declare a type parameter as covariant, meaning it can be used as a return type but not as a method argument.  
#endregion

#region Q16
//Q16: What is contravariance? Explain the 'in' keyword.
// Contravariance allows a method to accept parameters of a less derived type than that specified by the generic type parameter. The 'in' keyword is used to declare a type parameter as contravariant, meaning it can be used as a method argument but not as a return type. 
#endregion

#region Q17
//Q17: What is the difference between covariance and contravariance ?
// Covariance allows a method to return a more derived type than that specified by the generic type parameter, while contravariance allows a method to accept parameters of a less derived type than that specified by the generic type parameter. In summary, covariance is about return types, and contravariance is about input parameters.

#endregion

#region Q18

//Q18: How do static members work in generic types?
// Static members in generic types are shared across all instances of the same closed constructed type. Each unique combination of type parameters creates a separate static member for that specific type. This means that static members are not shared between different instantiations of the generic type with different type arguments.

#endregion


#region Q19
//Q19: How can you inherit from a generic class?
// You can inherit from a generic class by specifying the type parameters in the derived class. The derived class can either use the same type parameters or specify its own.

#endregion

#region Q20
//Q20: Complete Exercise - Create a generic Cache<TKey, TValue > with Add, Get, Remove, Contains, and expiration support.

//public class Cache<TKey, TValue>
//{
//    public TKey[] keys = new TKey[10];
//    public TValue[] values = new TValue[10];
//    public DateTime[] expirations = new DateTime[10];
//    public int count = 0;

//    public void Add(TKey key, TValue value, int seconds)
//    {
//        keys[count] = key;
//        values[count] = value;
//        expirations[count] = DateTime.Now.AddSeconds(seconds);
//        count++;
//    }

//    public bool Contains(TKey key)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            if (keys[i].Equals(key))
//            {
//                if (DateTime.Now >= expirations[i])
//                {
//                    Remove(key);
//                    return false;
//                }
//                return true;
//            }
//        }
//        return false;
//    }

//    public TValue Get(TKey key)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            if (keys[i].Equals(key))
//            {
//                if (DateTime.Now >= expirations[i])
//                {
//                    Remove(key);
//                    return default;
//                }
//                return values[i];
//            }
//        }
//        return default;
//    }

//    public void Remove(TKey key)
//    {
//        for (int i = 0; i < count; i++)
//        {
//            if (keys[i].Equals(key))
//            {
//                // Shift remaining items left to fill the gap
//                for (int j = i; j < count - 1; j++)
//                {
//                    keys[j] = keys[j + 1];
//                    values[j] = values[j + 1];
//                    expirations[j] = expirations[j + 1];
//                }
//                count--;
//                return;
//            }
//        }
//    }
//}
//internal class Program
//{
//    static void Main(string[] args)
//    {
//        Cache<string, int> cache = new Cache<string, int>();


//        cache.Add("user1", 100, 2);

//        Console.WriteLine(cache.Contains("user1"));
//        Console.WriteLine(cache.Get("user1"));    

//        // Wait 3 seconds
//        System.Threading.Thread.Sleep(3000);

//        Console.WriteLine(cache.Contains("user1")); 
//        Console.WriteLine(cache.Get("user1"));     

//        // Manual remove
//        cache.Add("user2", 200, 60);
//        cache.Remove("user2");
//        Console.WriteLine(cache.Contains("user2")); 
//    }
//} 
#endregion