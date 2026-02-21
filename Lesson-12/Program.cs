using System.Linq;

var numbers = new List<int> { 1, 2, 3, 2, 5, 2 };

var numbersA = new List<int> { 1, 2, 3, 4, 5 };
var numbersB = new List<int> { 2, 3, 5 };

var letters = new List<string> { "A", "B", "C", "D" };

var values = new List<int> { 10, 20, 30, 40, 50 };

var mixedNumbers = new List<int> { 5, 1, 4, 2, 3 };

var clearList = new List<int> { 1, 2, 3 };

var minMaxList = new List<int> { 12, 3, 45, 7, 19 };

var conditionalList = new List<int> { 1, 2, 3, 4, 5, 6 };


var shuffleList = new List<int> { 1, 2, 3, 4, 5 };

// //Task1
// int Index = numbers.LastIndexOf(2);
// System.Console.WriteLine($"Last index of 2: {Index}");



// //Task2
// var containsAll = numbersB.All(numbersA.Contains);
// Console.WriteLine(containsAll);


// //Task3
// var rList = letters.AsEnumerable().Reverse();
// foreach (var letter in rList)
// {    
//     Console.Write($"\"{letter}\" ");
// }


// //Task4
// var CheckIfList = clearList.Any();
// if (CheckIfList)
//     Console.WriteLine( + clearList.Count == 0);

// clearList.Clear();

// Console.WriteLine(clearList.Count == 0);



// //Task5
// var Sublist = values.Skip(1).Take(3);
// Console.WriteLine($"[{string.Join(", ", Sublist)}]");


// //Task6
// mixedNumbers.Sort(); 
// Console.WriteLine("По возрастанию: [" + string.Join(", ", mixedNumbers) + "]");
// mixedNumbers.Reverse(); 
// Console.WriteLine("По убыванию:   [" + string.Join(", ", mixedNumbers) + "]");


// //Task7
// clearList = new List<int> { 1, 2, 3 };
// Console.WriteLine("До очистки: " + clearList.Count);
// clearList.Clear();
// Console.WriteLine("После очистки: " + clearList.Count);


// //Task8
// var minValue = minMaxList.Min();
// var maxValue = minMaxList.Max();
// Console.WriteLine($"Минимум: {minValue}");
// Console.WriteLine($"Максимум:  {maxValue}");


// //Task9
// var EvenNumbers = conditionalList.Where(f => f % 2 != 0).ToList();
// Console.WriteLine("[" + string.Join(", ",EvenNumbers)+ "]");


// //Task10
// var ShuffleList = shuffleList.OrderBy(x => Guid.NewGuid()).ToList();
// Console.WriteLine("[" + string.Join(", ", ShuffleList) + "]");