

Console.WriteLine("Hallo in task tracker\n---------------------------- \n");
string[] Tasks = new string[100];
int Taskindex = 0;
bool flag = true;
Console.WriteLine("Enter your choice");
Console.WriteLine("1. Add Task");
Console.WriteLine("2. View Tasks");
Console.WriteLine("3. Mark Task as Complete");
Console.WriteLine("4. Remove Task");
Console.WriteLine("5. Exit");
while (flag)
{
    Console.Write("Enter num : ");
    int choice = int.Parse(Console.ReadLine());
    switch (choice)
    {
        case 1:
            AddTask();
            break;
        case 2:
            VeiwTask();
            break;
        case 3:
            CompletedTask();
            break;
        case 4:
            RemoveTask();
            break;
        case 5:
            flag = false;
            break;
        default:
            Console.WriteLine("Invalid choice");
            continue;
    }
}


 void AddTask ()
{
    Console.WriteLine("enter task title");
    string TaskTitle = Console.ReadLine();
    Tasks[Taskindex] = TaskTitle;
    Console.WriteLine("TaskAdded");
    Taskindex++;
}
 void RemoveTask()
{
    Console.WriteLine("enter number of task");
    int completeID = int.Parse(Console.ReadLine());
    Tasks[completeID] = string.Empty;
}
 void VeiwTask()
{
    for (int i = 0; i < Tasks.Length; i++)
    {
        if (Tasks[i] == null) continue;
        Console.WriteLine($"Task{i}: {Tasks[i]} ");
    }
}
 void CompletedTask()
{
    Console.WriteLine("enter number of task");
    int completeID = int.Parse(Console.ReadLine());
    string taskTitle = Tasks[completeID] + " Done";
    Tasks[completeID] = taskTitle;
}