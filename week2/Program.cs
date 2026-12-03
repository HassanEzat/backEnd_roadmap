using System.Net;

using week2;
using week2.models;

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
var orderbymethod  = Empreposit.employees.OrderBy(e => e.Age).ThenByDescending(e=>e.Name);

//group by
var groupbyQuery = from e in Empreposit.employees
                   group e by new {e.Age,e.Name};
var groupbyQuery2 = from e in Empreposit.employees
                   group e by new { e.Age, e.Name } into g
                   select new {g.Key, Employees = g ,count = g.Count()};
var groupbymethod = Empreposit.employees
    .GroupBy(e => new { e.Age , e.Name});
var groupbymethod2 = Empreposit.employees
    .GroupBy(e => new { e.Age, e.Name })
    .Select(g => new { g.Key, Employees = g, Count = g.Count() });
var groupbymethod3 = Empreposit.employees
    .GroupBy(e => e.Age,(key,g) => new 
    { key = key , Employees = g, Count = g.Count() });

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
        key = key ,
        employees = g,
        Count = g.Count()
    });

//foreach (var group in groubbyrange)
//{
//    WriteLine($"Count: {group.Count}");
//    Console.WriteLine($"Salary Range: {group.key}");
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
//Console.WriteLine(allmethod);

#endregion
#region DAY3
bool filter(Employee e) {return e.Age > 40;}; //method syntax  base method
EmployeeFilter filterAnonymous = delegate (Employee e) { return e.Age > 40; };//anonymous expression c# 2 2005
EmployeeFilter filterLAMDA = (Employee e) => e.Age > 40;//lambda expression c# 3 2008

//delegate
//delegate bool EmployeeFilter(Employee e);
//reference type in bottom of your body
//int d = 4; ++++this err for top-level statement++++
void dis(EmployeeFilter filter) {
    Console.WriteLine(filter(new Employee("hassan",20,20000)));
}
bool ex(Employee e) => e.Age < 40; //lambda expression with method syntax
//dis(ex);// can delegate bass method as parameter
//dis(filter);
//multicast delegate
Methodonedel<string> m1 = (string name) => Console.WriteLine($"hello {name} m1");//genaric delegte object                                                                         //m1("Alice");//wey 2 to run method
m1 += (string name) => Console.WriteLine($"hello {name} m2"); //delegate multicast
m1 += (string name) => Console.WriteLine($"hello {name} m3");
//Console.WriteLine(m1("Alice"));
//m1("Alice");
//var invList = m1.GetInvocationList();
//Console.WriteLine(m1.Method); // las method casted
//Console.WriteLine(m1.Target); //parent of method target
//static string Methodone(string name) => $"hello {name} m1";
//static string MethodTwo(string name) => $"hello {name} m2";
//static string MethodThree(string name) => $"hello {name} m3";

//genaric delegate 
//delegate void methodonedel<T>(T tr);

// func,action,predicate
Func<int, int, int> add = (x, y) => x + y; //func delegate
Action<string> print = (message) => Console.WriteLine(message); //action delegate
Predicate<Employee> isAdult = (e) => e.Age >= 18; //predicate delegate

#endregion
#region project
try { new Book("", "Martin", 400, 5, DateTime.Now); }
catch (ArgumentException e) { Console.WriteLine(e.Message); }

try { new Book("Clean Code", "Martin", 0, 5, DateTime.Now); }
catch (ArgumentException e) { Console.WriteLine(e.Message); }

try { new Book("Clean Code", "Martin", 400, -1, DateTime.Now); }
catch (ArgumentException e) { Console.WriteLine(e.Message); }
#endregion
delegate void Methodonedel<T>(T tr); //genaric delegate
delegate bool EmployeeFilter(Employee e);