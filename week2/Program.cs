using System.Net;

using week2;
using static System.Console;
List <Employee> employees = new List<Employee>() {
    new Employee("Alice Brown", 44, 94000),
new Employee("Alice Martinez", 48, 99000),
new Employee("Alice Smith", 25, 126000),
new Employee("Alice Taylor", 28, 47000),
new Employee("Bob Brown", 47, 133000),
new Employee("Bob Moore", 43, 142000),
new Employee("Bob Thomas", 28, 71000),
new Employee("Carol Garcia", 34, 64000),
new Employee("Carol Johnson", 56, 97000),
new Employee("Carol Martinez", 30, 94000),
new Employee("Carol Robinson", 33, 75000),
new Employee("Carol Thompson", 51, 71000),
new Employee("Carol White", 26, 96000),
new Employee("David Harris", 57, 52000),
new Employee("David Jackson", 25, 123000),
new Employee("David Martinez", 56, 147000),
new Employee("David Moore", 22, 51000),
new Employee("David White", 37, 61000),
new Employee("David Williams", 48, 102000),
new Employee("Emma Davis", 52, 67000),
new Employee("Emma Garcia", 47, 47000),
new Employee("Emma Jackson", 32, 88000),
new Employee("Emma Miller", 22, 89000),
new Employee("Emma Wilson", 38, 140000),
new Employee("Frank Harris", 51, 76000),
new Employee("Frank Jackson", 49, 129000),
new Employee("Frank Martin", 57, 124000),
new Employee("Frank Martinez", 53, 59000),
new Employee("Frank Taylor", 34, 77000),
new Employee("Grace Brown", 35, 47000),
new Employee("Grace Martinez", 59, 134000),
new Employee("Grace Moore", 56, 47000),
new Employee("Grace Robinson", 42, 47000),
new Employee("Grace Smith", 25, 114000),
new Employee("Henry Brown", 52, 104000),
new Employee("Henry Davis", 55, 60000),
new Employee("Henry Johnson", 25, 105000),
new Employee("Henry Martinez", 27, 148000),
new Employee("Henry Robinson", 33, 48000),
new Employee("Henry Smith", 60, 48000),
new Employee("Henry Taylor", 37, 91000),
new Employee("Henry Williams", 29, 112000),
new Employee("Isabella Davis", 37, 114000),
new Employee("Isabella Johnson", 60, 45000),
new Employee("Isabella Martinez", 27, 93000),
new Employee("Isabella Moore", 59, 112000),
new Employee("Isabella Smith", 55, 80000),
new Employee("Isabella Williams", 38, 66000),
new Employee("Jack Clark", 42, 70000),
new Employee("Jack Garcia", 38, 90000),
new Employee("Jack Harris", 30, 125000),
new Employee("Jack Moore", 41, 98000),
new Employee("Jack Smith", 42, 136000),
new Employee("Jack White", 26, 41000),
new Employee("Karen Brown", 51, 119000),
new Employee("Karen Johnson", 58, 52000),
new Employee("Karen Taylor", 26, 108000),
new Employee("Karen White", 35, 104000),
new Employee("Karen Williams", 38, 56000),
new Employee("Karen Wilson", 44, 48000),
new Employee("Liam Clark", 37, 87000),
new Employee("Liam Martin", 40, 60000),
new Employee("Liam Moore", 50, 146000),
new Employee("Liam Robinson", 56, 130000),
new Employee("Liam Wilson", 41, 118000),
new Employee("Mia Clark", 55, 41000),
new Employee("Mia Taylor", 57, 78000),
new Employee("Noah Clark", 28, 57000),
new Employee("Noah Johnson", 38, 54000),
new Employee("Noah Moore", 28, 135000),
new Employee("Noah Wilson", 57, 59000),
new Employee("Olivia Davis", 39, 76000),
new Employee("Olivia Garcia", 60, 66000),
new Employee("Olivia Jackson", 43, 66000),
new Employee("Olivia Martinez", 38, 104000),
new Employee("Olivia Robinson", 53, 72000),
new Employee("Paul Harris", 25, 51000),
new Employee("Paul Martinez", 49, 146000),
new Employee("Paul Moore", 39, 45000),
new Employee("Paul Smith", 22, 82000),
new Employee("Paul White", 30, 121000),
new Employee("Paul Williams", 38, 60000),
new Employee("Paul Wilson", 50, 110000),
new Employee("Quinn Brown", 49, 111000),
new Employee("Quinn Clark", 22, 54000),
new Employee("Quinn Martin", 26, 128000),
new Employee("Quinn Miller", 31, 109000),
new Employee("Quinn Williams", 24, 146000),
new Employee("Rachel Davis", 45, 114000),
new Employee("Rachel Moore", 57, 58000),
new Employee("Rachel Taylor", 49, 56000),
new Employee("Rachel Wilson", 24, 79000),
new Employee("Samuel Harris", 45, 141000),
new Employee("Samuel Martinez", 24, 85000),
new Employee("Samuel Robinson", 35, 127000),
new Employee("Samuel Smith", 37, 125000),
new Employee("Samuel White", 28, 85000),
new Employee("Tina Miller", 57, 92000),
new Employee("Tina Thomas", 31, 70000),
new Employee("Tina Wilson", 32, 142000)
};

#region DAY1
// LINQ Query where and select
var selectfromQuery = from e in employees
             where e.Age > 40 && e.Salary > 100000
             select e;

var selectfromMethod = employees.Where(e => e.Age > 40 && e.Salary > 100000)
                       .Select(e => e);
#endregion
#region DAY2
//order by and orderby descending
//Thenby and Thenby descending
var ordebyQuery = from e in employees
             orderby e.Age descending, e.Salary
                  select e;
var orderbymethod  = employees.OrderBy(e => e.Age).ThenByDescending(e=>e.Name);

//group by
var groupbyQuery = from e in employees
                   group e by new {e.Age,e.Name};
var groupbyQuery2 = from e in employees
                   group e by new { e.Age, e.Name } into g
                   select new {g.Key, Employees = g ,count = g.Count()};
var groupbymethod = employees
    .GroupBy(e => new { e.Age , e.Name});
var groupbymethod2 = employees
    .GroupBy(e => new { e.Age, e.Name })
    .Select(g => new { g.Key, Employees = g, Count = g.Count() });
var groupbymethod3 = employees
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
var groubbyrange = employees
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
bool anyMethod = employees.Any(e => e.Age > 50);//value is boolen

bool allmethod = employees.All(e => e.Age >= 0);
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
m1("Alice");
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
public delegate void WatchVid(string vidTitle); //delegate
delegate void Methodonedel<T>(T tr); //genaric delegate
delegate bool EmployeeFilter(Employee e);