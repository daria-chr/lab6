//try
//{
//    int x = int.Parse(Console.ReadLine());
//    int y = Convert.ToInt32(Console.ReadLine());
//    int res = x / y;
//    Console.WriteLine($"Ресультат {res}");
//}
//catch(DivideByZeroException ex)
//{

//    Console.WriteLine($"Ошибка {ex.Message}");
//} catch(FormatException ex)
//{
//    Console.WriteLine($"Ошибка {ex.Message}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine($"Ошибка {ex.Message}");
//}
//finally
//{
//    Console.WriteLine("Продолжение");
//}
//Console.WriteLine("Конец программы");



//try
//{
//    Console.WriteLine("Ваедите первое число ");
//    double number1 = double.Parse(Console.ReadLine());
//    Console.WriteLine("Введите второе число ");
//    double number2 = double.Parse(Console.ReadLine());
//    Console.WriteLine("Введите операцию ");
//    string? operation = Console.ReadLine();
//    double result = 0;
//    switch (operation)
//    {
//        case "+":
//            result = number1 + number2;
//            break;
//        case "-":
//            result = number1 - number2;
//            break;
//        case "*":
//            result = number2 * number1;
//            break;
//        case "/":
//            if (number2==0)
//                throw new DivideByZeroException("Делить на 0 нельзя");
//            result = number1 / number2;
//            break;
//        default:
//            Console.WriteLine("Неизвестная операция");
//            break;
//    }

//}
//catch (FormatException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (DivideByZeroException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
//finally
//{
//    Console.WriteLine("Работа окончена");
//}

//int number = 12;
//Console.WriteLine(number.ToString());
//Console.WriteLine(number.GetType());
//bool test = true;
//Console.WriteLine(test.ToString());
//DateTime now= DateTime.Now;
//Console.WriteLine(now.ToString());
//object me = new();
//Console.WriteLine(me.ToString());


//int age = int.Parse("12");
//Console.WriteLine(age);
//DateTime brithday = DateTime.Parse("30 May");
//Console.WriteLine($"{brithday:D}");

//string input = Console.ReadLine();
//if (int.TryParse(input, out int result))
//{
//    Console.WriteLine(result);
//}
//else
//{
//    Console.WriteLine("Некорректный результат");
//}


//checked
//{
//    byte number = byte.MaxValue - 1;
//    Console.WriteLine(number);
//    number++;
//    Console.WriteLine(number);
//    number++;
//    Console.WriteLine(number);
//}

//double Add(double a, double b)
//{
//    return a * b;
//}
//double a = 4.5;
//double b = 2.5;
//Console.WriteLine(Add(a,b));

//Console.WriteLine("Введите сумму ");
//string? amount=Console.ReadLine();
//try
//{
//    decimal amountvalue = decimal.Parse(amount);
//} catch(FormatException) when (amount.Contains("$"))
//{
//    Console.WriteLine("В суммах нельзя использовать знак доллара");
//} catch (FormatException)
//{
//    Console.WriteLine("Суммы должны содержать только цифры");
//}

