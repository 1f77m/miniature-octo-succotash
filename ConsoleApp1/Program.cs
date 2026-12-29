//Створіть додаток, який відображає кількість парних, непарних, унікальних елементів масиву.
//int[] nums = new int[20];
//Random random = new Random();
//for (int i = 0; i < nums.Length; i++)
//{
//    nums[i] = random.Next(1, 101);
//    Console.Write($"{nums[i]} ");
//}
//Console.WriteLine();

//int evenCount = 0;
//int oddCount = 0;
//int uniqueCount = 0;
//foreach (int num in nums)
//{
//    if (num % 2 == 0)
//        evenCount++;
//    else
//        oddCount++;
//}

//for (int i = 0; i < nums.Length; i++)
//{
//    bool isUnique = true;
//    for (int j = 0; j < nums.Length; j++)
//    {
//        if(i != j && nums[i] == nums[j])
//        {
//            isUnique = false;
//            break;
//        }
//    }
//    if (isUnique)
//        uniqueCount++;
//}
//Console.WriteLine($"Even: {evenCount}");
//Console.WriteLine($"Odd: {oddCount}");
//Console.WriteLine($"Unique: {uniqueCount}");

//Створіть додаток, який відображає кількість значень у масиві, менших за заданий користувачем параметр.
//Наприклад, кількість значень менших, ніж 7 (7 введено користувачем з клавіатури).
//int N = Convert.ToInt32(Console.ReadLine());
//int[] nums = new int[20];
//Random random = new Random();
//for (int i = 0; i < nums.Length; i++)
//{
//    nums[i] = random.Next(1, 101);
//    Console.Write($"{nums[i]} ");
//}
//Console.WriteLine();

//int count = 0;
//foreach (int num in nums)
//    if (num < N)
//        count++;
//Console.WriteLine($"Number of elements less than {N}: {count}");

//Користувач вводить із клавіатури три числа. Необхідно підрахувати скільки разів послідовність із цих
//трьох чисел зустрічається в масиві.
//int num1 = 1;
//int num2 = 2;
//int num3 = 3;
//int[] nums = new int[10000];
//Random random = new Random();
//for (int i = 0; i < nums.Length; i++)
//    nums[i] = random.Next(1, 11);

//int count = 0;
//for (int i = 0; i < nums.Length; i++)
//    if(num1 == nums[i] && num2 == nums[i + 1] && num3 == nums[i + 2])
//        count++;
//Console.WriteLine($"Сколько раз последовательность встречалась в массиве: {count}");

//Дано 2 масиви розмірності M і N відповідно.
//Необхідно переписати до третього масиву загальні елементи перших двох масивів без повторень.
//int[] M = { 1, 2, 3, 4, 5 };
//int[] N = { 4, 5, 6, 7 };
//int size = M.Length < N.Length ? M.Length : N.Length;
////int size2 = Math.Min(M.Length, N.Length);
//int[] result = new int[size];
//int count = 0;
//for (int i = 0; i < M.Length; i++)
//{
//    bool isCommon = false;
//    for (int j = 0; j < N.Length; j++)
//    {
//        if (M[i] == N[j])
//        {
//            isCommon = true;
//            break;
//        }
//    }
//    if (isCommon)
//    {
//        bool isAdded = false;
//        for (int k = 0; k < count; k++)
//        {
//            if (M[i] == result[k])
//            {
//                isAdded = true;
//                break;
//            }
//        }
//        if (!isAdded)
//        {
//            result[count] = M[i];
//            count++;
//        }
//    }
//}
//int[] final = new int[count];
//for (int i = 0; i < count; i++)
//{
//    final[i] = result[i];
//    Console.Write($"{final[i]} ");
//}

//Розробіть додаток, який знаходитиме мінімальне та максимальне значення у двовимірному масиві.

//Користувач вводить речення з клавіатури. Вам необхідно підрахувати кількість слів у ньому.
//string source = "Користувач вводить речення з клавіатури. Вам необхідно підрахувати кількість слів у ньому.";
////string[] words = source.Split(' ');
////Console.WriteLine(words.Length);
//Console.WriteLine(source.Split(' ').Length);

//Користувач вводить речення з клавіатури. Вам необхідно перевернути кожне слово речення
//і відобразити результат на екран. Наприклад:
//    користувач ввів: "sun cat dogs dogs cup tea".
//    після перевороту: "nus tac sgod puc aet".
//string source = "sun cat dogs dogs cup tea";
//string[] words = source.Split(' ');
//for (int i = 0; i < words.Length; i++)
//{
//    char[] letters = words[i].ToCharArray();
//    Array.Reverse(letters);
//    words[i] = new string(letters);
//}
//string result = string.Join(' ', words);
//Console.WriteLine(result);

//Користувач вводить із клавіатури речення. Додаток має порахувати кількість голосних літер у реченні.
//string source = "sun cat dogs dogs cup tea";
//int count = 0;
//foreach (var letter in source)
//{
//    char temp = char.ToLower(letter);
//    if (letter == 'a' || letter == 'i' || letter == 'e' || letter == 'y' || letter == 'o' || letter == 'u')
//        count++;
//}
//Console.WriteLine(count);

//Створіть додаток для підрахунку кількості входжень підрядка в рядок.
//Користувач вводить вихідний рядок і слово для пошуку. Додаток відображає результат пошуку. Наприклад:
//    користувач ввів: "Why she had to go. I don't know, she wouldn't say".
//    підрядок для пошуку: she.
//    результат пошуку: 2.
string source = "Why she had to go. I don't know, she wouldn't say";
string search = Convert.ToString(Console.ReadLine());
int count = source.ToLower().Split(search.ToLower()).Length - 1;
Console.WriteLine(count);