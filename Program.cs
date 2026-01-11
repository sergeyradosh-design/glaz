// See https://aka.ms/new-console-template for more information


//1)

//using System;
//Console.WriteLine("Калькулятор систем числення");
//Console.WriteLine("1 - з десяткової в двійкову");
//Console.WriteLine("2 - з двійкової в десяткову");
//try
//{
//    int choice = int.Parse(Console.ReadLine());
//    if (choice == 1)
//    {
//        Console.Write("Введіть десяткове число: ");
//        int number = int.Parse(Console.ReadLine());

//        string result = Convert.ToString(number, 2);
//        Console.WriteLine($"Результат: {result}");
//    }
//    else if (choice == 2)
//    {
//        Console.Write("Введіть двійкове число: ");
//        string binary = Console.ReadLine();

//        int result = Convert.ToInt32(binary, 2);
//        Console.WriteLine($"Результат: {result}");
//    }
//    else
//    {
//        Console.WriteLine("Невірний вибір.");
//    }
//}
//catch (OverflowException)
//{
//    Console.WriteLine("Число виходить за межі типу int.");
//}
//catch (FormatException)
//{
//    Console.WriteLine("Неправильне введення.");
//}


//2)

//using System;
//Console.Write("Введіть цифру словами (0–9 англійською): ");
//string input = Console.ReadLine().ToLower();
//try
//{
//    int result = input switch
//    {
//        "zero" => 0,
//        "one" => 1,
//        "two" => 2,
//        "three" => 3,
//        "four" => 4,
//        "five" => 5,
//        "six" => 6,
//        "seven" => 7,
//        "eight" => 8,
//        "nine" => 9,
//        _ => throw new Exception("Невідоме слово")
//    };

//    Console.WriteLine($"Цифра: {result}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Помилка: {ex.Message}");
//}



