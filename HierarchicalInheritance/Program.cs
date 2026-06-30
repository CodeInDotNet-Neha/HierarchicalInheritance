using System.ComponentModel.DataAnnotations;

Console.WriteLine("Hierarchical Inheritance");

// Reusability 
// one parent - multiple child classes  and All child can access a parent properties 

#region
Permanent permanent = new Permanent(12,"PermenentEmployee", 26, "permentemp@gmail.com",DateTime.Now, 9000000);
Contractual contractual = new Contractual(12,"PermenentEmployee", 26, "permentemp@gmail.com",DateTime.Now, 5000, 45);
Console.WriteLine("Permanent  -------------------------------------");
permanent.DisplayInfo();
Console.WriteLine("");
Console.WriteLine("Contractual  -------------------------------------");
contractual.DisplayInfo();

#endregion

//Parent class
class Employee
{

    #region properties
    public int Id { get; set; }
    public string Name { get; set; }    
    public int Age { get; set; }
    public string Email { get; set; }
    public DateTime DateOfJoining { get; set; }
    #endregion


    #region constructor 
    public Employee()
    {
            
    }
    public Employee(int id, string name, int age, string email, DateTime dateOfjoining)
    {
        Id = id;
        Name = name;
        Age = age;
        Email = email;
        DateOfJoining = dateOfjoining;
        
    }
    #endregion


    #region methods 
    public virtual void DisplayInfo()
    {
        Console.WriteLine("Empployee Id = "+ Id); 
        Console.WriteLine("Empployee Name = "+ Name); 
        Console.WriteLine("Empployee Age = "+ Age); 
        Console.WriteLine("Empployee Email = "+ Email); 
        Console.WriteLine("Empployee DateOfJoining = "+ DateOfJoining); 
    }
    #endregion
}

//Child 1
class Permanent : Employee
{

    #region properties
    public double AnualSalary { get; set;  }
    #endregion


    #region constructors
    public Permanent()
    {
        
    }
    public Permanent(int id, string name, int age, string email,DateTime dateOfJoining, double anualSalary) : base(id, name, age, email, dateOfJoining)
    {
        AnualSalary = anualSalary;
    }
    #endregion


    #region methods
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Anual Salary = " + AnualSalary);
    }
    #endregion
}


// Child 2
class Contractual : Employee
{

    #region properties
    public decimal HourlyRate { get; set;  }
    public int HourlyWorked { get; set; }
    #endregion


    #region constructors
    public Contractual()
    {
        
    }
    public Contractual(int id, string name, int age, string email, DateTime dateOfJoining, decimal hourlyRate, int hourlyWorked) : base(id, name, age, email, dateOfJoining)
    {
        HourlyRate = hourlyRate;
        HourlyWorked = hourlyWorked;    
    }
    #endregion


    #region methods
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine("Hourly Rate = "+ HourlyRate);
        Console.WriteLine("Hourly Worked = "+ HourlyWorked);
        Console.WriteLine("Salary Calculated = "+ (HourlyWorked* HourlyRate));
    }

    #endregion
}

