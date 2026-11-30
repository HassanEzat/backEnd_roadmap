using System;
using System.Collections.Generic;
using System.Text;

namespace ex;

internal class User
{
    public string Name { get; }
    public string Email { get;}
    public int Age { get; }

    public User(string name, string email, int age)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name,"cant name be empty");
        if (!email.Contains("@")) throw new Exception("email not Contain \'@\' ");
        if (age < 18) throw new ArgumentOutOfRangeException();
        Name = name;
        Email = email;
        Age = age;
    }
}
