using System.Net;

using week2;
using week2.data;
using week2.models;
using week2.service;

using static System.Console;


#region DAY1
// LINQ Query where and select
var selectfromQuery = from e in Empreposit.employees
                      where e.Age > 40 && e.Salary > 100000
                      select e;

var selectfromMethod = Empreposit.employees.Where(e => e.Age > 40 && e.Salary > 100000)
                       .Select(e => e);
#endregion
#region DAY2
//order by and orderby descending
//Thenby and Thenby descending
var ordebyQuery = from e in Empreposit.employees
                  orderby e.Age descending, e.Salary
                  select e;
var orderbymethod = Empreposit.employees.OrderBy(e => e.Age).ThenByDescending(e => e.Name);

//group by
var groupbyQuery = from e in Empreposit.employees
                   group e by new { e.Age, e.Name };
var groupbyQuery2 = from e in Empreposit.employees
                    group e by new { e.Age, e.Name } into g
                    select new { g.Key, Employees = g, count = g.Count() };
var groupbymethod = Empreposit.employees
    .GroupBy(e => new { e.Age, e.Name });
var groupbymethod2 = Empreposit.employees
    .GroupBy(e => new { e.Age, e.Name })
    .Select(g => new { g.Key, Employees = g, Count = g.Count() });
var groupbymethod3 = Empreposit.employees
    .GroupBy(e => e.Age, (key, g) => new
    { key = key, Employees = g, Count = g.Count() });

//foreach (var group in groupbyQuery)
//{
//    WriteLine($"Age: {group.Key}");
//    WriteLine($"Count: {group.Count()}");
//    foreach (var employee in group)
//    {
//        WriteLine($"Name: {employee.Name}, Salary: {employee.Salary}");
//    }
//}

//Example
var groubbyrange = Empreposit.employees
    .GroupBy(e => salaryRange(e),
    (key, g) => new
    {
        key = key,
        employees = g,
        Count = g.Count()
    });

//foreach (var group in groubbyrange)
//{
//    WriteLine($"Count: {group.Count}");
//    WriteLine($"Salary Range: {group.key}");
//    foreach (var employee in group.employees)
//    {
//        WriteLine($"Name: {employee.Name}, Salary: {employee.Salary}");
//    }
//}
string salaryRange(Employee e) // just example for vid 
{
    var range = Math.Abs(e.Salary / 1000000) * 1000000;
    return $"from {range} to {range + 999999}";
}
//all,any
bool anyMethod = Empreposit.employees.Any(e => e.Age > 50);//value is boolen

bool allmethod = Empreposit.employees.All(e => e.Age >= 0);
//WriteLine(allmethod);

#endregion
#region DAY3
bool filter(Employee e) { return e.Age > 40; }
; //method syntax  base method
EmployeeFilter filterAnonymous = delegate (Employee e) { return e.Age > 40; };//anonymous expression c# 2 2005
EmployeeFilter filterLAMDA = (Employee e) => e.Age > 40;//lambda expression c# 3 2008

//delegate
//delegate bool EmployeeFilter(Employee e);
//reference type in bottom of your body
//int d = 4; ++++this err for top-level statement++++
void dis(EmployeeFilter filter)
{
    WriteLine(filter(new Employee("hassan", 20, 20000)));
}
bool ex(Employee e) => e.Age < 40; //lambda expression with method syntax
//dis(ex);// can delegate bass method as parameter
//dis(filter);
//multicast delegate
Methodonedel<string> m1 = (string name) => WriteLine($"hello {name} m1");//genaric delegte object                                                                         //m1("Alice");//wey 2 to run method
m1 += (string name) => WriteLine($"hello {name} m2"); //delegate multicast
m1 += (string name) => WriteLine($"hello {name} m3");
//WriteLine(m1("Alice"));
//m1("Alice");
//var invList = m1.GetInvocationList();
//WriteLine(m1.Method); // las method casted
//WriteLine(m1.Target); //parent of method target
//static string Methodone(string name) => $"hello {name} m1";
//static string MethodTwo(string name) => $"hello {name} m2";
//static string MethodThree(string name) => $"hello {name} m3";

//genaric delegate 
//delegate void methodonedel<T>(T tr);

// func,action,predicate
Func<int, int, int> add = (x, y) => x + y; //func delegate
Action<string> print = (message) => WriteLine(message); //action delegate
Predicate<Employee> isAdult = (e) => e.Age >= 18; //predicate delegate

#endregion
#region project

var repo = new Repo<LibraryItem>();
var items = new LibraryItem[]
{
    new Book("Clean Code", "Robert Martin", 464, 0, new DateTime(2008, 8, 1)),
    new Book("Clean Architecture", "Robert Martin", 432, 0, new DateTime(2017, 9, 12)),
    new Book("Refactoring", "Martin Fowler", 448, 3, new DateTime(1999, 7, 8)),
    new Book("The Pragmatic Programmer", "Andrew Hunt", 352, 2, new DateTime(1999, 10, 20)),
    new Book("Design Patterns", "Erich Gamma", 395, 4, new DateTime(1994, 10, 21)),
    new Book("Code Complete", "Steve McConnell", 960, 1, new DateTime(2004, 6, 9)),
    new Book("Domain-Driven Design", "Eric Evans", 560, 0, new DateTime(2003, 8, 30)),
    new Book("C# in Depth", "Jon Skeet", 528, 6, new DateTime(2019, 3, 23)),
    new Book("CLR via C#", "Jeffrey Richter", 896, 2, new DateTime(2012, 11, 15)),
    new Book("Effective C#", "Bill Wagner", 320, 3, new DateTime(2016, 12, 5)),
    new Book("Intro to Algorithms", "Thomas Cormen", 1312, 1, new DateTime(2009, 7, 31)),
    new Book("Grokking Algorithms", "Aditya Bhargava", 256, 7, new DateTime(2016, 5, 12)),
    new Book("Tiny Book", "Ali Hassan", 90, 4, new DateTime(2021, 1, 10)),
    new Magazine("Wired", "Conde Nast", 80, 3, new DateTime(2024, 3, 1), 12),
    new Magazine("Wired", "Conde Nast", 84, 2, new DateTime(2024, 4, 1), 13),
    new Magazine("National Geographic", "NG Society", 120, 0, new DateTime(2024, 5, 1), 5),
    new Magazine("MIT Tech Review", "MIT", 96, 4, new DateTime(2023, 11, 1), 40),
    new Magazine("Programming Weekly", "Dev Press", 60, 8, new DateTime(2024, 6, 1), 22),
};
foreach (var item in items)
    repo.Add(item);
#region test
var service = new LibraryService<LibraryItem>(repo);
//service test
//void Check(string name, bool condition, string res) =>
//    WriteLine($"{(condition ? "PASS" : "FAIL")}: {name}  {res}");

//// ---------- الخطوة 4 الأولى ----------
//Check("SearchByTitle wired = 2", service.SearchByTitle("wired").Count() == 2 , service.SearchByTitle("wired").Count().ToString());
//Check("SearchByTitle WIRED = 2", service.SearchByTitle("WIRED").Count() == 2 , service.SearchByTitle("WIRED").Count().ToString());
//Check("SearchByTitle c# = 3", service.SearchByTitle("c#").Count() == 3 , service.SearchByTitle("c#").Count().ToString());
//Check("SearchByTitle zzz = 0", !service.SearchByTitle("zzz").Any(), "0");
//Check("GetAvailable = 15", service.GetAvailable().Count() == 15, service.GetAvailable().Count().ToString());

//// ---------- GetSortedByTitle ----------
//var sorted = service.GetSortedByTitle().ToList();
//Check("Sorted: 18 items", sorted.Count == 18 , sorted.Count.ToString());
//Check("Sorted: last is Wired", sorted[^1].Title == "Wired", sorted[^1].Title);
//Check("Sorted: last is Issue 13", sorted[^1] is Magazine { Issue: 13 }, "Issue 13");
//Check("Sorted: before last is Issue 12", sorted[^2] is Magazine { Issue: 12 }, "Issue 12");

//// ---------- CountByType (لو بترجّع Dictionary<string,int>) ----------
//var byType = service.CountByType();
//Check("CountByType: Book = 13", byType["Book"] == 13, byType["Book"].ToString());
//Check("CountByType: Magazine = 5", byType["Magazine"] == 5, byType["Magazine"].ToString());
//Check("CountByType: 2 types only", byType.Count == 2, byType.Count.ToString());
//Check("CountByType: sum = 18", byType.Values.Sum() == 18, byType.Values.Sum().ToString());

//// ---------- GetStats (غيّر أسماء الـ properties لو مختلفة عندك) ----------
//var stats = service.GetStats();
//Check("Stats: count = 18", stats.count == 18, stats.count.ToString());
//Check("Stats: totalStock = 55", stats.totalStock == 55, stats.totalStock.ToString());
//Check("Stats: Avpagesbook ~ 539.46", Math.Abs(stats.Average - 539.46) < 0.01, stats.Average.ToString("F2"));
//Check("Stats: maxpages = 1312", stats.maxpages == 1312, stats.maxpages.ToString());

//// ---------- Any / All ----------
//Check("HasOutOfStock = true", service.HasOutOfStock(), service.HasOutOfStock().ToString());
//Check("AreAllInStock = false", !service.AreAllInStock(), service.AreAllInStock().ToString());
//Console.WriteLine(service.Search(i => i.Stock < 3).Count());
//Console.WriteLine(service.Search(i => i.Pages > 500).Count()); 
//var service2 = new LibraryService<LibraryItem>(repo, msg => Console.WriteLine($"[LOG] {msg}"));
//var stockAv = service2.Search(i => i.Stock < 3).ToList();
//foreach (var item in stockAv)
//{
//    item.PrintInfo();
//}
//var outOfStockCount = service2.GetItemsMatching(i => i.Stock == 0).Count;   // المتوقع 3
//var magazineCount = service2.GetItemsMatching(i => i is Magazine).Count;  // المتوقع 5
//Console.WriteLine(outOfStockCount);
//Console.WriteLine(magazineCount);
//var args2 = new ItemEventArgs(items[0]);
//Console.WriteLine(args2 .Item.Title);
// q بيتنفذ كل مرة، لأن ...
//var q = repo.GetByFilter(i => i.Stock > 2);    // دلوقتي 10

//repo.Add(new Book("New 1", "A", 100, 10, DateTime.Now));
//Console.WriteLine(q.Count());                  //11

//var snapshot = repo.GetByFilter(i => i.Stock > 2).ToList();

//repo.Add(new Book("New 2", "A", 100, 10, DateTime.Now));
//Console.WriteLine(snapshot.Count);             // 11
//Console.WriteLine(q.Count());                  // 12
#endregion

#region menu
Console.WriteLine("Library Menu:");
Console.WriteLine("   1. Search By Title");
Console.WriteLine("   2. Reports");
Console.WriteLine("   3. Borrow Item");
Console.WriteLine("   0. Exit");
while (true)
{

    Console.Write("Enter your choice: ");
    int choise = Convert.ToInt32(Console.ReadLine());

    switch (choise)
    {
        case 1:
            Console.Write("Enter title to search: ");
            string title = Console.ReadLine() ?? "";
            var books = service.SearchByTitle(title);
            foreach (var item in books) item.PrintInfo();
            break;
        case 2:
            var stats = service.GetStats();
            var count = service.CountByType();
            foreach (var item in count) Console.WriteLine($"Type: {item.Key}, Count: {item.Value}");
            Console.WriteLine($"state of library \n  count: {stats.count}\n  total stock: {stats.totalStock}\n  Average pages: {stats.Average:0.00}\n  MaxPages: {stats.maxpages}");
            break;
        case 3:
            Console.Write("Enter item id to borrow: ");
            try
            {
                int id = Convert.ToInt32(Console.ReadLine());
                service.Borrow(id);
                Console.WriteLine($"Item with id {id} borrowed successfully.");
            }
            catch (Exception e)
            {

                Console.WriteLine($"{e.GetType().Name}: {e.Message}");
                continue;
            }

            break;
        case 4:

            Console.Write("Enter item id to return: ");
            try
            {
                int returnId = Convert.ToInt32(Console.ReadLine());
                service.Return(returnId);
                Console.WriteLine($"Item with id {returnId} returned successfully.");
            }
            catch (Exception e)
            {

                Console.WriteLine($"{e.GetType().Name}: {e.Message}");
                continue;
            }
            break;
        case 0:
            Environment.Exit(0);
            break;
        default:
            Console.WriteLine("Invalid choice.");
            continue;
    }
}
#endregion

#endregion
delegate void Methodonedel<T>(T tr); //genaric delegate
delegate bool EmployeeFilter(Employee e);