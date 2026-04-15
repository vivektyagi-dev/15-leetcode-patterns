// Query 1 : How do you filter data using LINQ

using CodePractice;

var number = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

var evenNumbe = number.Where(x => x % 2 == 0).ToList();

foreach (var num in evenNumbe)
{
    Console.WriteLine(num);
}

// Query 2: How do you find the first element in a collection
var fruits = new List<string> { "Apple", "Banana", "Cherry" };
var firstFruit = fruits.First();

Console.WriteLine(firstFruit);

var emptyList = new List<string>();
var myFirst = emptyList.FirstOrDefault();
Console.WriteLine($"The first fruit in an empty list is: { myFirst?? "None"}");

// Query 3: How do you find the maximum or minimum value in a collection?
var grades = new List<int> { 85, 90, 78, 92, 88 };
var maxGrade = grades.Max();
var minGrade = grades.Min();
Console.WriteLine($"Max: {maxGrade} Min: {minGrade}");

//Query 4: How do you group data using LINQ?
var products = new List<Product>
{
    new Product{ Name="Laptop",Caregory="Electronics",Price=1200 },
    new Product{ Name="SmartPhone",Caregory="Electronics",Price=500 },
    new Product{ Name="Chair",Caregory="Furnicture",Price=200 }
};

var groupByProduct = products
    .GroupBy(p => p.Caregory)
    .Select(g => new
    {
        Category = g.Key,
        Product = g.OrderBy(p => p.Price)
    });

foreach (var group in groupByProduct)
{
    Console.WriteLine($"Category: {group.Category}");
    foreach (var product in group.Product)
    {
        Console.WriteLine($"-{product.Name}: ${product.Price}");
    }
}

//Question 5: How do you sort data in ascending or desending order?
var employees = new List<Employee>
{
    new Employee{ Name="John", Salary=5000},
     new Employee{ Name="Jane", Salary=7000},
      new Employee{ Name="Sam", Salary=6000}
};

var sortedEmployee = employees.OrderByDescending(p => p.Salary);
foreach (var employee in sortedEmployee)
{
    Console.WriteLine($"{employee.Name} - ${employee.Salary}");
}

// Query 6: How do you perform a join in LINQ?
var customers = new List<Customer>
{
    new Customer{ Id=1, Name="Alice"},
    new Customer{ Id=2, Name="Bob"}
};

var orders = new List<Order>
{
    new Order{ CustomerId=1, Amount=300},
    new Order{ CustomerId=2, Amount=500}
};

var customerOrders = customers.Join(orders,)


Console.ReadLine();
