namespace Zhuravskii_ISP_231_Lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Шаг 5
            //int[] numbers = [1, 2, 3, 5];
            //int[] numbers1 = new int[5] { 1, 2, 3, 4, 5 };
            //numbers[0] = 32;
            //Console.WriteLine(numbers[1]);
            //Console.WriteLine(numbers.Length);
            //foreach (var i in numbers)
            //{
            //    Console.WriteLine(i);
            //}
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    Console.WriteLine(numbers[i]);
            //}
            //dynamic[] student = [1, 2, 'v', 3, "Иван"];
            //object[] student2 = [1, 2, 'v', 3, "Игорь"];

            //Шаг 6
            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            //int result = 0;
            //int g = 0;
            //int g1 = 0;
            //foreach (int number in numbers)
            //{
            //    if (number > 0)
            //        result++;
            //}
            //Console.WriteLine($"Число элементов больше нуля: {result}");
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    if (numbers[i] > 0)
            //        g++;
            //}
            //Console.WriteLine(g);
            //while (g1 < numbers.Length)
            //{
            //    foreach (int i in numbers)
            //    {
            //        if (i > 0)
            //            g1++;
            //    }
            //    break;
            //}
            //Console.WriteLine(g1);

            //int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
            //int n = numbers.Length;
            //int k = n / 2;
            //int temp;
            //for (int i = 0; i < k; i++)
            //{
            //    temp = numbers[i];
            //    numbers[i] = numbers[n - i - 1];
            //    numbers[n - i - 1] = temp;
            //}
            //foreach (int i in numbers)
            //{
            //    Console.Write($"{i} \t");
            //}
            //int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
            //int temp1;
            //for (int i = 0; i < nums.Length - 1; i++)
            //{
            //    for (int j = i + 1; j < nums.Length; j++)
            //    {
            //        if (nums[i] > nums[j])
            //        {
            //            temp1 = nums[i];
            //            nums[i] = nums[j];
            //            nums[j] = temp1;
            //        }
            //    }
            //}
            //Console.WriteLine("Вывод отсортированного массива");
            //for (int i = 0; i < nums.Length; i++)
            //{
            //    Console.WriteLine(nums[i]);
            //}

            //Шаг 7
            //List<string> student = ["Иван", "Игорь"];

            //List<string> student = new List<string> { "Иван", "Игорь" };

            //List<string> student = ["Билли", "Игорь", "Степан"];
            //string firstStudent = student[0];
            //Console.WriteLine(firstStudent);
            //student[0] = "Богдан";
            //Console.WriteLine(student[0]);

            //List<string> student = ["Билли", "Игорь", "Степан"];
            //Console.WriteLine(student.Count);

            //List<string> student = ["Билли", "Игорь", "Степан"];
            //foreach (var person in student)
            //{
            //    Console.WriteLine(person);
            //}

            //List<string> student = ["Билли", "Игорь", "Степан"];
            //student.Add("Van");
            //student.AddRange(["Антон", "Денис"]);
            //student.Insert(1, "Кирилл");
            //student.InsertRange(1, ["Mike", "Kate"]);

            //student.Insert(7, "Михаил");
            //foreach (var person in student)
            //{
            //    Console.WriteLine(person);
            //}

            //var people = new List<string> () { "Eugene", "Mike", "Kate", "Tom" };
            //people.RemoveAt(1);
            //people.Remove("Tom");
            //people.RemoveRange(1, 2);
            //people.Clear();


            //САМОСТОЯТЕЛЬНЫЕ ЗАДАНИЯ
            //Задание 1
            //string[] cow1 = { "sword", "shield", "potion", "sword", "potion", "potion" };
            //foreach (var i in cow1)
            //{
            //    Console.Write(i + ' ');
            //}

            //Задание 2
            //int[] cow2 = { 10, 20, 15, 30, 25 };
            //int sum = 0;
            //foreach (var i in cow2)
            //{
            //    sum += i;
            //}
            //Console.WriteLine($"Общее количество очков: {sum}");

            //Задание 3
            //int[] cow3 = { 1, 3, 7, 2, 5 };
            //int max = 0;
            //foreach (var i in cow3)
            //{
            //    if (i >= max)
            //    {
            //        max = i;
            //    }
            //}
            //Console.WriteLine($"Максимальный элемент в массиве: {max}");

            //Задание 4
            //int[] cow4 = { 1, 2, 3, 4, 5, 6, 7 };
            //int chetnoe = 0;
            //int nechetoe = 0;
            //foreach (var i in cow4)
            //{
            //    if (i % 2 == 0)
            //    {
            //        chetnoe++;
            //    }
            //    else
            //    {
            //        nechetoe++;
            //    }
            //}
            //Console.WriteLine($"Количество четных чисел в массиве: {chetnoe}");
            //Console.WriteLine($"Количество нечетных чисел в массиве: {nechetoe}");

            //Задание 5
            //int[] cow5 = { 120, 95, 110, 105, 100 };
            //int min = cow5[0];
            //foreach (var i in cow5)
            //{
            //    if (i <= min)
            //    {
            //        min = i;
            //    }
            //}
            //Console.WriteLine($"Самое быстрое время: {min} секунд");

            //Задание 6
            //string[] cow6 = { "win", "loss", "win", "win", "loss" };
            //int win = 0;
            //int loss = 0;
            //foreach (var i in cow6)
            //{
            //    if (i.ToLower() == "win")
            //    {
            //        win++;
            //    }
            //    else
            //    {
            //        loss++;
            //    }
            //}
            //Console.WriteLine($"{win} победы и {loss} поражения");

            //Задание 7
            //int[] cow7 = { 15, 20, 25, 30, 10 };
            //int a = 0;
            //int b = 0;
            //foreach (var i in cow7)
            //{
            //    a += i;
            //    b++;
            //}
            //Console.WriteLine($"Среднее количество очков, набранных за игру: {a / b}");

            //Задание 8
            //List<string> potion = ["Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка"];
            //foreach (var i in potion)
            //{
            //    Console.Write($"{i} ");
            //}

            //for (int i = 0; i < potion.Count; i++)
            //{
            //    if (potion[i] == "Ласточка")
            //    {
            //        potion[i] = "Кошка";
            //    }
            //}
            //foreach (var i in potion)
            //{
            //    Console.Write($"{i} ");
            //}

            //Задание 9
            //List<string> les1 = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
            //List<string> les2 = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
            //for (int i = 0; i < les1.Count; i++)
            //{
            //    Console.WriteLine($"{les2[i]}: {les1[i]}");
            //}
        }
    }
}
