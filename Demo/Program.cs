using System.Collections;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region HashTable
            //Hashtable PhoneNote = new Hashtable( new StringEqualityComaprer())
            //{
            //    //{ "Mona", 111 },
            //    //{ "Salma", 222 },
            //    //{ "Amr", 333 }
            //    ["Mona"] = 111,
            //    ["Salma"] = 222,
            //    ["Amr"] = 333
            //};
            ////PhoneNote.Add("Amr", 444);// Unsafe

            ////if(!PhoneNote.ContainsKey("Amr")) // PhoneNote.Add("Amr", 444);

            //PhoneNote.Add("Mona", 555);

            //Console.WriteLine(PhoneNote ["Mona"]);

            //PhoneNote ["Amr"] = 555;



            // PhoneNote.Add("Mona", 111);
            // PhoneNote.Add("Salma", 222);
            // PhoneNote.Add("Amr", 333);

            //foreach (DictionaryEntry item in PhoneNote)
            //    // Console.WriteLine($"Person Name = {item.Key}, Number = {item.Value}");
            //    Console.WriteLine(item);

            //foreach (string name in PhoneNote.Keys)
            //    Console.WriteLine(name);
            //foreach (int Values in PhoneNote.Values)
            //    Console.WriteLine($"Person Name = {Values}");


            #endregion

            #region Dictionary<TKey, TValue>

            #region Ex01
            //Dictionary<string, int> PhoneNotes = new Dictionary<string, int>()
            //{
            //    { "Mona", 111 },
            //    { "Salma", 222 },
            //    { "Amr", 333 }

            //};
            //KeyValuePair<string, int>[] array =
            //{
            //    new ("mona" ,123),
            //      new ("Ali" ,456)
            //};
            //PhoneNotes = new Dictionary<string, int>(array, new StringEqualityComaprer());
            ////PhoneNotes.Add("mona", 789);


            ////PhoneNotes["Amr"] = 444;
            ////PhoneNotes["sama"] = 1000;

            ////foreach (string name in PhoneNotes.Keys)
            ////    Console.WriteLine(name);

            ////foreach (int phone in PhoneNotes.Values)
            ////    Console.WriteLine(phone);

            ////foreach (KeyValuePair<string,int> Phone in PhoneNotes)
            ////    Console.WriteLine(Phone);
            ////Console.WriteLine(PhoneNotes["sama"]);
            ////bool flag = PhoneNotes.TryGetValue("sama" ,out int Number);
            ////Console.WriteLine(flag);
            ////Console.WriteLine(Number);
            ////if (PhoneNotes.ContainsKey("sama"))
            ////    Console.WriteLine(PhoneNotes["sama"]);

            #endregion

            #region ex02
            //Employee employee01= new Employee(10, "Omer", 10000);
            //Employee employee02 = new Employee(20, "Salma", 5000);
            //Employee employee03 = new Employee(30, "Ali", 8000);
            //Dictionary<Employee, string> Employees = new(new EmployeeIdEqualityComaprer())
            //{
            //    [employee01] = "1st",
            //    [employee02] = "2st",
            //    [employee03] = "3st"

            //};
            //Employee employee04 = new Employee(30, "Osama", 3000);

            //Employees[employee04] = "4st";

            //foreach (var emp in Employees)
            //    Console.WriteLine($"Employee Info : {emp.Key} , Rank : {emp.Value}");

            #endregion

            #endregion

            #region SortedDictionary<TKey, TValue>

            #region EX01
            //SortedDictionary<string,int> PhoneNotes = new SortedDictionary<string, int>(new StringCopmarer())
            //{
            //    ["Salma"] = 111,
            //    ["Omar"] = 222,
            //    ["Rawan"] = 333,
            //    ["Yasmin"] = 444,
            //    ["Ali"] = 555
            //};
            //foreach (var item in PhoneNotes)
            //    Console.WriteLine(item);
            #endregion

            #region EX02
            //Employee employee01 = new Employee(10, "Omer", 10000);
            //Employee employee02 = new Employee(20, "Salma", 5000);
            //Employee employee03 = new Employee(30, "Ali", 8000);
            //SortedDictionary<Employee, string> Employees = new( new EmployeeNameComaprer())
            //{
            //    [employee01] = "1st",
            //    [employee02] = "2st",
            //    [employee03] = "3st"

            //};


            //foreach (var emp in Employees)
            //    Console.WriteLine($"Employee Info : {emp.Key} , Rank : {emp.Value}");

            #endregion

            #endregion

            #region SortedList
            // SortedList<string, int> PhoneNotes = new SortedList<string, int>()
            // {
            //     ["Salma"] = 111,
            //     ["Omar"] = 222,
            //     ["Rawan"] = 333,
            //     ["Yasmin"] = 444,
            //     ["Ali"] = 555
            // };
            // //for (int i = 0; i < PhoneNotes.Count; i++)
            // //    Console.WriteLine($"Key = {PhoneNotes.Keys[i]}, Value = {PhoneNotes.Values[i]}");

            //int Numder = PhoneNotes.GetValueAtIndex(1);
            // Console.WriteLine(Numder);
            // string Name = PhoneNotes.GetKeyAtIndex(1);
            // Console.WriteLine(Name);
            // foreach (var Phone in PhoneNotes)
            //     Console.WriteLine(Phone);
            #endregion

            #region Hashset<T>
            #region ex1

            //HashSet<string> Names = new HashSet<string>(new StringEqualityComaprer());
            //Names.Add("Ahmed");
            //Names.Add("Omar");
            //Names.Add("Yasmin");
            //Names.Add("ahmed");
            ////Names.Add("Yasmin");
            //foreach (var name in Names)
            //    Console.WriteLine(name);
            #endregion

            #region EX02

            //HashSet<Employee> Employees = new(new EmployeeIdEqualityComaprer())
            // {
            //     new Employee(10, "Omer", 10000),
            //     new Employee(20, "Mona", 5000),
            //     new Employee(10, "Omer", 10000),
            //     new Employee(30, "Amr", 5000),
            //     new Employee(10, "Omer", 10000),
            //     new Employee(20, "Mona", 8000),
            // };
            // foreach (var emp in Employees)
            //     Console.WriteLine(emp);


            #endregion

            #region EX03
            //HashSet<Car> cars = new HashSet<Car>();
            //cars.Add(new Car(10,"BMW",290));
            //cars.Add(new Car(20, "Audi", 150));
            //cars.Add(new Car(30, "BYD", 300));
            //cars.Add(new Car(10, "BMW", 290));
            //cars.Add(new Car(30, "BYD", 300));

            //foreach (Car car in cars)
            //    Console.WriteLine(car);

            //Car[] cars1 =
            //{
            //   new Car(10,"BMW",290),
            //   new Car(20, "Audi", 150),
            //   new Car(30, "BYD", 300),
            //   new Car(10, "BMW", 290),
            //   new Car(30, "BYD", 300)

            //};

            //HashSet<Car> cars2 = new HashSet<Car>(cars1, new CarEqualityComaprer());
            //foreach (Car car in cars2)
            //    Console.WriteLine(car);
            #endregion
            #endregion

            #region Sortedset<T>
            //SortedSet<int> Numbers = new SortedSet<int>(new IntComparer()) { 4, 5, 6, 9, 3, 2, 1, 8, 7, 10 };
            ////List<int> RNumbers =   Numbers.Reverse().ToList();
            //int Max = Numbers.Max();
            //int Min = Numbers.Min();
            //Console.WriteLine(Max);
            //foreach (int i in Numbers)
            //    Console.WriteLine(i);
            #endregion
        }
    }
}
