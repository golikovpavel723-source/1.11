////Console.Write("Введіть число від 1 до 100: ");
////int number = int.Parse(Console.ReadLine());

////if (number < 1 || number > 100)
////{
////    Console.WriteLine("Помилка! Число не в діапазоні від 1 до 100.");
////}
////else if (number % 3 == 0 && number % 5 == 0)
////{
////    Console.WriteLine("Fizz Buzz");
////}
////else if (number % 3 == 0)
////{
////    Console.WriteLine("Fizz");
////}
////else if (number % 5 == 0)
////{
////    Console.WriteLine("Buzz");
////}
////else
////{
////    Console.WriteLine(number);






//Console.Write("Введіть число: ");
//double value = double.Parse(Console.ReadLine());

//Console.Write("Введіть відсоток: ");
//double percent = double.Parse(Console.ReadLine());

//double result = value * percent / 100;
//Console.WriteLine("Результат: " + result);




//Console.Write("Введіть першу цифру: ");
//int d1 = int.Parse(Console.ReadLine());

//Console.Write("Введіть другу цифру: ");
//int d2 = int.Parse(Console.ReadLine());

//Console.Write("Введіть третю цифру: ");
//int d3 = int.Parse(Console.ReadLine());

//Console.Write("Введіть четверту цифру: ");
//int d4 = int.Parse(Console.ReadLine());

//int result = d1 * 1000 + d2 * 100 + d3 * 10 + d4;
//Console.WriteLine("Результат: " + result);







//Console.Write("Введіть шестизначне число: ");
//int number = int.Parse(Console.ReadLine());

//if (number < 100000 || number > 999999)
//{
//    Console.WriteLine("Помилка! Це не шестизначне число.");
//}
//else
//{
//    Console.Write("Введіть перший розряд (1-6): ");
//    int pos1 = int.Parse(Console.ReadLine());

//    Console.Write("Введіть другий розряд (1-6): ");
//    int pos2 = int.Parse(Console.ReadLine());

//    char[] digits = number.ToString().ToCharArray();

//    char temp = digits[pos1 - 1];
//    digits[pos1 - 1] = digits[pos2 - 1];
//    digits[pos2 - 1] = temp;

//    Console.WriteLine("Результат: " + new string(digits));
//}





//Console.Write("Введіть дату (наприклад, 22.12.2021): ");
//DateTime date = DateTime.Parse(Console.ReadLine());

//string season;
//if (date.Month == 12 || date.Month == 1 || date.Month == 2)
//    season = "Winter";
//else if (date.Month >= 3 && date.Month <= 5)
//    season = "Spring";
//else if (date.Month >= 6 && date.Month <= 8)
//    season = "Summer";
//else
//    season = "Autumn";

//Console.WriteLine(season + " " + date.DayOfWeek);






//Console.Write("Введіть температуру: ");
//double temp = double.Parse(Console.ReadLine());

//Console.WriteLine("1 - з Фаренгейта в Цельсій");
//Console.WriteLine("2 - з Цельсія в Фаренгейт");
//Console.Write("Ваш вибір: ");
//int choice = int.Parse(Console.ReadLine());

//if (choice == 1)
//{
//    double c = (temp - 32) * 5 / 9;
//    Console.WriteLine("Температура в Цельсіях: " + c);
//}
//else if (choice == 2)
//{
//    double f = temp * 9 / 5 + 32;
//    Console.WriteLine("Температура в Фаренгейтах: " + f);
//}
//else
//{
//    Console.WriteLine("Помилка вибору!");
//}




//Console.Write("Введіть перше число: ");
//int start = int.Parse(Console.ReadLine());

//Console.Write("Введіть друге число: ");
//int end = int.Parse(Console.ReadLine());

//if (start > end)
//{
//    int temp = start;
//    start = end;
//    end = temp;
//}

//Console.WriteLine("Парні числа в діапазоні:");
//for (int i = start; i <= end; i++)
//{
//    if (i % 2 == 0)
//    {
//        Console.Write(i + " ");
//    }
//}






//Console.Write("Введіть число: ");
//int number = int.Parse(Console.ReadLine());

//int count = number.ToString().Length;
//int temp = number;
//int sum = 0;

//while (temp > 0)
//{
//    int digit = temp % 10;
//    sum += (int)Math.Pow(digit, count);
//    temp /= 10;
//}

//if (sum == number)
//    Console.WriteLine("Це число Армстронга.");
//else
//    Console.WriteLine("Це НЕ число Армстронга.");








//Console.Write("Введіть число: ");
//int number = int.Parse(Console.ReadLine());

//int sum = 0;
//for (int i = 1; i < number; i++)
//{
//    if (number % i == 0)
//    {
//        sum += i;
//    }
//}

//if (sum == number && number > 0)
//    Console.WriteLine("Це досконале число.");
//else
//    //Console.WriteLine("Це НЕ досконале число.");