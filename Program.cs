// // // // // // // Задание 1
// // // // // // Console.Write("введите строку: ");
// // // // // // string s1 = Console.ReadLine();
// // // // // // string lower1 = s1.ToLower();
// // // // // // int countA = 0;
// // // // // // for (int i = 0; i < lower1.Length; i++)
// // // // // // {
// // // // // //     if (lower1[i] == 'а')
// // // // // //     {
// // // // // //         countA++;
// // // // // //     }
// // // // // // }
// // // // // // Console.WriteLine($"буква 'а' встречается: {countA}");
// // // // // // Задание 2
// // // // // Console.Write("имя файла: ");
// // // // // string fileName = Console.ReadLine();
// // // // // if (fileName.EndsWith(".cs"))
// // // // // {
// // // // //     Console.WriteLine("это файл C#");
// // // // // }
// // // // // else if (fileName.EndsWith(".png") || fileName.EndsWith(".jpg"))
// // // // // {
// // // // //     Console.WriteLine("это картинка");
// // // // // }
// // // // // else
// // // // // {
// // // // //     Console.WriteLine("чото непонятное.");
// // // // // }
// // // // // if (fileName.StartsWith("Lab"))
// // // // // {
// // // // //     Console.WriteLine("это лаба");
// // // // // }
// // // // // if (fileName.Contains("test"))
// // // // // {
// // // // //     Console.WriteLine("тестовый файл");
// // // // // }
// // // // // Задание 3
// // // // Console.Write("введите фразу: ");
// // // // string phrase = Console.ReadLine();

// // // // Console.WriteLine(phrase.ToUpper());
// // // // Console.WriteLine(phrase.Replace(" ", "_"));

// // // // if (phrase.ToLower().Contains("стоп"))
// // // // {
// // // //     Console.WriteLine("стоп-слово найдено!!!");
// // // // }
// // // // Задание 4
// // // Console.Write("введите дату (ГГГГ-ММ-ДД): ");
// // // string date = Console.ReadLine();
// // // string year = date.Substring(0, 4);
// // // string month = date.Substring(5, 2);
// // // string day = date.Substring(8, 2);
// // // Console.WriteLine($"{day}.{month}.{year}");
// // // Console.Write("введите телефон (11 цифр): ");
// // // string phone = Console.ReadLine();
// // // string part1 = phone.Substring(1, 3);
// // // string part2 = phone.Substring(4, 3);
// // // string part3 = phone.Substring(7, 2);
// // // string part4 = phone.Substring(9, 2);
// // // Console.WriteLine($"+7 ({part1}) {part2}-{part3}-{part4}");
// // // Задание 5
// // Console.Write("введите строку: ");
// // string text5 = Console.ReadLine();
// // string vowels = "аеёиоуыэюя";
// // string lower5 = text5.ToLower();
// // int spacesCount = 0;
// // int vowelsCount = 0;
// // for (int i = 0; i < text5.Length; i++)
// // {
// //     if (text5[i] == ' ')
// //     {
// //         spacesCount++;
// //     }
// //     if (vowels.Contains(lower5[i]))
// //     {
// //         vowelsCount++;
// //     }
// // }
// // Console.WriteLine($"колво символов: {text5.Length}");
// // Console.WriteLine($"колво пробелов: {spacesCount}");
// // Console.WriteLine($"колво гласных букв: {vowelsCount}");
// // Задание 6
// Console.Write("Введите слово: ");
// string word6 = Console.ReadLine();
// string reversed = "";
// for (int i = word6.Length - 1; i >= 0; i--)
// {
//     reversed += word6[i];
// }
// Console.WriteLine($"задом наперёд: {reversed}");
// if (word6.ToLower() == reversed.ToLower())
// {
//     Console.WriteLine("слово палиндром");
// }
// else
// {
//     Console.WriteLine("слово не палиндром");
// }
// Итоговая задача: Проверка email
Console.Write("введите email: ");
string email = Console.ReadLine();
bool isValid = true;
string reason = "";
if (email.Length < 5)
{
    isValid = false;
    reason = "длина меньше 5 символов";
}
int atCount = 0;
for (int i = 0; i < email.Length; i++)
{
    if (email[i] == '@')
    {
        atCount++;
    }
}
if (isValid && atCount != 1)
{
    isValid = false;
    reason = "должен быть ровно один символ @";
}
if (isValid && (email.StartsWith("@") || email.EndsWith("@")))
{
    isValid = false;
    reason = "адрес не должен начинаться или заканчиваться на @";
}
if (isValid && email.Contains(" "))
{
    isValid = false;
    reason = "в адресе не должно быть пробелов";
}
string lowerEmail = email.ToLower();
if (isValid && !(lowerEmail.EndsWith(".ru") || lowerEmail.EndsWith(".com")))
{
    isValid = false;
    reason = "адрес должен заканчиваться на .ru или .com";
}
if (isValid)
{
    Console.WriteLine("адрес корректен");
    Console.WriteLine(lowerEmail);
}
else
{
    Console.WriteLine($"адрес некорректен ({reason})");
}