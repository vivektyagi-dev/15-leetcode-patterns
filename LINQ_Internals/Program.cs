//Console.WriteLine("Hello, World!");
//var items = new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
//var evenItems = items.Where(x => x % 2 == 0);
//foreach (var item in evenItems)
//{ 
//    Console.WriteLine(item);
//} 

Console.WriteLine("First vs FirstOrDefault vs Single vs SingleOrDefault");
List<int> numbers = [1, 2, 3, 4, 5, 6, 7, 8];
var first = numbers.First(n => n > 5);
Console.WriteLine(first);