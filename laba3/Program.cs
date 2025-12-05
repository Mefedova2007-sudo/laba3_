//for (int i =1; i < 10; i++)
//{
//    Console.WriteLine(i);
//}

//int i = 1;
//for (; ; )
//{
//    Console.WriteLine($"i = {i}");
//    i++;
//}

//for (int i = 1, j = 1; i < 10; i++, j++ )
//    Console.WriteLine($"{i * j}");

//int sum = 0;
//for (int i = 1; i <= 10; i++)
//{
//    sum += i;
//}
//Console.WriteLine($"Сумма: {sum}");


//int i = 10;
//do
//{
//    Console.WriteLine(i);
//    i--;
//}
//while (i > 0);

//int i = 10;
//while (i > 0)
//{
//    Console.WriteLine(i);
//    i--;
//}


//foreach (char i in "Hello world")
//{
//    Console.WriteLine(i);
//}

//for (int i = 0; i < 9; i++)
//{
//    if (i == 5)
//        break;
//    Console.WriteLine(i);
//}

//for (int i = 1; i < 10; i++)
//{
//    for (int j = 1; j < 10; j++)
//    {
//        Console.WriteLine($"{i * j} \t");
//    }
//    Console.WriteLine();
//}

//string? input;
//Console.WriteLine("Добро пожаловать в Эхо-чат! Напиши что-нибудь (или 'выход' для завершения):");
//while (true)
//{
//    Console.WriteLine("> ");
//    input = Console.ReadLine();
//    if(input == null)
//        continue;
//    if (input.ToLower() == "выход")
//    {
//        Console.WriteLine("До встречи!");
//        break;
//    }
//    Console.WriteLine($"Вы сказали: {input}");
//}

//using System;
//DayOfWeek today = DayOfWeek.Friday;
//Console.WriteLine(today);
//TaskPriority priority = TaskPriority.High;
//Console.WriteLine((int)priority);
//DayOfWeek day = DayOfWeek.Saturday;
//switch (day)
//{
//    case DayOfWeek.Saturday:
//    case DayOfWeek.Sunday:
//        Console.WriteLine("Выходной!");
//        break;
//    default:
//        Console.WriteLine("Будний день.");
//        break;
//}
//enum DayOfWeek
//{
//    Monday,
//    Tuesday,
//    Wednesday,
//    Thursday,
//    Friday,
//    Saturday,
//    Sunday
//}
//enum TaskPriority
//{
//    Low = 1,
//    Medium = 2,
//    High = 3
//}

//var times = Enum.GetValues(typeof(TimeOfDay));
//var heroes = Enum.GetValues(typeof(Hero));
//for (int i = 0; i < times.Length; i++)
//{
//    TimeOfDay time = (TimeOfDay)times.GetValue(i);
//    Console.WriteLine($"\nВремя сейчас: {time}");

//    for (int j = 0; j < heroes.Length; j++)
//    {
//        Hero h = (Hero)heroes.GetValue(j);
//        Console.WriteLine($"{h} - ");
//        switch (time)
//        {
//            case TimeOfDay.Утро:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "делает зарядку с мечом",
//                    Hero.маг => "заваривает зелья",
//                    Hero.вор => "крадется по базару",
//                    _ => "ничего не делает"
//                });
//                break;
//            case TimeOfDay.День:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "Тренируется на арене",
//                    Hero.маг => "изучает древние книги",
//                    Hero.вор => "прячется  в тенях",
//                    _ => ""
//                });
//                break;
//            case TimeOfDay.Вечер:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "ест мясо у костра",
//                    Hero.маг => "создает магический щит",
//                    Hero.вор => "планирует налет",
//                    _ => ""
//                });
//                break;
//            case TimeOfDay.Ночь:
//                Console.WriteLine(h switch
//                {
//                    Hero.воин => "спит в палатке",
//                    Hero.маг => "медитирует под луной",
//                    Hero.вор => "лезет в чужой дом",
//                    _ => ""
//                });
//                break;
//        }
//    }
//}
//enum Hero { воин, маг, вор}
//enum TimeOfDay { Утро, День, Вечер, Ночь}


//Самостоятельные задания

//Задание 1
//TrafficLight NextAfterGreen = TrafficLight.Red;
//Console.WriteLine(NextAfterGreen);
//enum TrafficLight
//{
//    Red,
//    Yellow,
//    Green
//}

//задание 2
//OrderStatus status = OrderStatus.New;
//if (status == OrderStatus.New || status == OrderStatus.Processing)
//    Console.WriteLine("Можно отменить");
//else
//    Console.WriteLine("Нельзя отменить");
//enum OrderStatus 
//{ 
//    New,
//    Processing,
//    Shipped,
//    Delivered
//}


//задание 3
//for (int i = 10; i >= 1; i--)
//{
//    Console.WriteLine(i);
//}


//задание 4
//for (int i = 1; i <= 10; i++)
//{
//    Console.WriteLine($"5 × {i} = {5 * i}");
//}

//задание 5
//for (int i = 0; i < 10; i++)
//{
//    Console.WriteLine("Запомни: всего одна ошибка и ты ошибся.");
//}

//задание 6
//int n = int.Parse(Console.ReadLine());
//for (int i = 0; i <= n; i++)
//{
//    Console.WriteLine($"Квадрат числа {i} равен {i * i}");
//}

//задание 7
//string text = Console.ReadLine();
//int count = int.Parse(Console.ReadLine());
//for (int i = 0; i < count; i++)
//{
//    Console.WriteLine(text);
//}

//задание 8
//int count = 0;
//for (int i = 0; i < 10; i++)
//{
//    int number = int.Parse(Console.ReadLine());
//    if (number % 2 == 0)
//        count++;
//}
//if (count == 10)
//    Console.WriteLine("YES");
//else
//    Console.WriteLine("NO");


//задание 9
//Console.WriteLine("Добро пожаловать на стрельбище!");
//Console.WriteLine("Введите \"Стоп\", чтобы завершить стрельбу.");
//for (int shots = 1; ; shots++)
//{
//    Console.Write("Нажмите Enter для выстрела: ");
//    string input = Console.ReadLine();

//    if (input == "Стоп")
//        break;

//    Console.WriteLine("Выстрел совершен");
//    Console.WriteLine($"\nСтрельба завершена.");
//    Console.WriteLine($"Израсходовано боезапасов: {shots}");
//}