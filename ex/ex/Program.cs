using ex;

BankAccount hassan = new BankAccount();

try
{
    User uName = new User("","ewieu@gmail.com",19);
}catch(ArgumentException e) { Console.WriteLine(e.Message); }
try
{
    User uEmail = new User("Hassan", "ewieugmail.com", 19);
}
catch (Exception e) { Console.WriteLine(e.Message); }
try
{
    User uAge = new User("hassan", "ewieu@gmail.com", 12);
}
catch (ArgumentOutOfRangeException e) { Console.WriteLine(e.Message); }
