using System;
using System.Collections.Generic;
using System.Text;

namespace week2;

 class Employee 
{
    public int Id { get;  set; }
    public string Name { get; internal set; }
    public int Age { get; }
    public decimal Salary { get; }
    public Employee(string name, int age, decimal salary)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        this.Name = name;
        if (age < 0)
            throw new ArgumentOutOfRangeException(nameof(age));
        this.Age = age;
        if (salary < 0)
            throw new ArgumentOutOfRangeException(nameof(salary));
        this.Salary = salary;
    }
}
