
//List<int> ints = new List<int> { 18, 24, 55, 2, 6, 9, 22 };

//val Isgreater = (int x, int y) => x > y; //lambda expression
//val Isless = delegate (int x, int y) { return x < y; };// anonymous function

//var output = GetfilterValue(ints,10, Isless);

//List<int> GetfilterValue(List<int>? ints, int x, val opreation)
//{
//    List<int> result = new List<int>();
//    foreach (var item in ints) if (opreation(item, x)) result.Add(item);
//    return result;
//}

//static bool IsGrater(int x, int y) => x > y;//lambda expression
//static bool IsLess(int x, int y) => x < y;//lambda expression
//delegate bool val(int item, int con);


//var t = new trans(EnglichtoSP);
//string returnOFt = t.Invoke("hi");
//Console.WriteLine(returnOFt);


//static string EnglichtoFR(string input)
//{
//    return "bonjor";
//}
//static string EnglichtoSP(string input)
//{
//    return "Hola";
//}
//static string EnglichtoGE(string input)
//{
//    return "hallo";
//}
//delegate string trans(string input);


//var task1 = Task.Run(() => hello(10000, 1));
//var task2 = Task.Run(() => hello(5000, 2));
//var task3 = Task.Run(() => hello(2000, 3));

//for (int i = 0; i < 5; i++)
//{
//    await Task.Delay(500);
//    Console.WriteLine("main thread");
//}
//var tasks = await Task.WhenAll(task1, task2, task3);
//Console.WriteLine("All tasks completed");
//async Task<int> hello(int Delay, int Id)
//{
//    Console.WriteLine("task {0} started", Id);
//    await Task.Delay(Delay);
//    Console.WriteLine("task {0} completed", Id);
//    return Id;
//}


