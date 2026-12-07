//task 1
// int[] recordBooks = { 1042, 1058, 1071, 1093, 1105 };
// int target = 1000;
// bool found = false;

// foreach (int number in recordBooks) {
//     if (number == target) {
//         found = true;
//         break;
//     }
// }

// Console.WriteLine(found ? "Студент найден" : "Студент не найден");

//task 2
// int variant = 17;
// bool isPrime = true;

// if (variant <= 1) {
//     isPrime = false;
// } else {
//     for (int divisor = 2; divisor < variant; divisor++) {
//         if (variant % divisor == 0) {
//             isPrime = false;
//             break;
//         }
//     }
// }

// if (variant == 1) {
//     Console.WriteLine("Число не является ни простым, ни составным");
// } 
// else {
//     Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");
// }

//task 3
// int[] pointsPerLab = { 8, -1, 10, 9, -1, 7 };
// int sum = 0;
// int count = 0;

// foreach (int points in pointsPerLab) {
//     if (points < 0) {
//         continue;
//     }

//     sum += points;
//     count++;
// }

// Console.WriteLine($"Сумма баллов за сданные работы: {sum}");
// Console.WriteLine($"Количество сданных работ: {count}");

//task 4
// int[] groupIds = { 101, 104, 107, 104, 110 };
// bool hasDuplicates = false;

// for (int i = 0; i < groupIds.Length; i++) {
//     for (int j = i + 1; j < groupIds.Length; j++) {
//         if (groupIds[i] == groupIds[j]) {
//             hasDuplicates = true;
//             Console.WriteLine($"Повторяющийся номер: {groupIds[i]}");
//             Console.WriteLine($"Индексы: {i} и {j}");
//             break;
//         }
//     }

//     if (hasDuplicates) {
//         break;
//     }
// }

// if (!hasDuplicates) {
//     Console.WriteLine("Все номера уникальны");
// }

//task 5
// int days = 5;
// int lessonsPerDay = 6;
// bool found = false;

// for (int day = 1; day <= days && !found; day++) {
//     for (int lesson = 1; lesson <= lessonsPerDay; lesson++) {
//         bool isFree = (day == 3 && lesson == 4);

//         if (isFree) {
//             Console.WriteLine($"Свободный слот: день {day}, урок {lesson}");
//             found = true;
//             break;
//         }
//     }
// }

// if (!found) {
//     Console.WriteLine("Свободных слотов нет");
// }

//Individual var 3
// int[] numbers = { 5, 6, 8, 9, 10, 12, 14 };
// int sum = 0;

// foreach (int number in numbers) {
//     if (number % 3 == 0) {
//         continue;
//     }

//     sum += number;
// }

// Console.WriteLine($"Сумма: {sum}");

//Individual var 6
int[] numbers = { 2, 4, 4, 7, 9 };
bool sorted = true;

for (int i = 0; i < numbers.Length - 1; i++) {
    if (numbers[i] > numbers[i + 1]) {
        sorted = false;
        break;
    }
}

if (sorted) {
    Console.WriteLine("Массив отсортирован по возрастанию");
} else {
    Console.WriteLine("Массив не отсортирован по возрастанию");
}