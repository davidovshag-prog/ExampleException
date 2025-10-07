using ExampleException;
using System.Text;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

try
{
    Console.WriteLine("Введіть назву файлу: ");
    Console.Write("->_");
    string fileName = Console.ReadLine();

    Reader reader = new Reader(fileName);
    reader.ReadFile();
}
catch (FileNotFoundException fnfex)
{
    Console.WriteLine("Файл не знайдено! {0}", fnfex.Message);
}
catch (UnauthorizedAccessException uex)
{
    Console.WriteLine("Файл неможна читати! {0}", uex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("У нас проблеми Хюстон {0}", ex.Message);
}


//try
//{
//Console.WriteLine("Скільки вам років?");
//Console.Write("->_");
//string text = Console.ReadLine();
//int age = int.Parse(text);
//    if (age <= 0)
//    {
//        throw new Exception("Ви ще не родилися :(. Як ви можете писати?");
//    }

//    Console.WriteLine($"Ваш вік {age}");
//}
//catch(FormatException fex)
//{
//    Console.WriteLine("Данні було введено не вірно! {0}", fex.Message);
//}
//catch(Exception ex)
//{
//    Console.WriteLine("У нас проблеми Хюстон {0}", ex.Message);
//}