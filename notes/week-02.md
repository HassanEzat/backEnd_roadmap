"# Week 1"



form:



"DAY "

text

"DAY "

==================

"DAY 1"

&#x20;where condtion for filtring the data in the list or data source

ex | var selectfromMethod = Empreposit.employees.Where(e => e.Age > 40 \&\& e.Salary > 100000).Select(e => e);

"DAY 1"

==================

"DAY 2"

&#x20;ordering items on a condition to sort or to edit data grouping is a way to categorize different types of classes  

&#x20; ex (orderby) | var orderbymethod = Empreposit.employees.OrderBy(e => e.Age).ThenByDescending(e => e.Name); //ordering

&#x20;ex (groupby) | var groupbymethod = Empreposit.employees.GroupBy(e => new { e.Age, e.Name });

//all,any is an method check the value all is this and any is any value is this

bool anyMethod = Empreposit.employees.Any(e => e.Age > 50);//value is boolen



bool allmethod = Empreposit.employees.All(e => e.Age >= 0);



"DAY 2"

==================

"DAY 3"

&#x20;delegate 
	able to function be params to another function but in same signature 

&#x20;func 
	delegate for prams and return

&#x20;action 
	del for void function put take +16 prams else

&#x20;Predicate
	del for void function input one parameter

generic delegate 

&#x09;as delegate for signature generic type of prams and return 

"DAY 3"

==================

"DAY 4"

&#x20;README.md (قسم الأسبوع 2)

&#x20;├─ الهدف     طريقة تقسيم المكتبة باستخدام الأدوات المتاحة في consepts

&#x20;├─ الـ concepts      Func / Action / Predicate، LINQ، events، deferred,delegate

&#x20;├─ إزاي تشغّله       dotnet run

&#x20;└─ الهيكل            Models / Data / Services

"DAY 4"

==================

"DAY 5"



"DAY 5"

==================

"DAY 6"



"DAY 6"

