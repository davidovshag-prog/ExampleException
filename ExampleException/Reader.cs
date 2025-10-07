namespace ExampleException
{
    public class Reader
    {
        private string _fileName;

        public Reader(string fileName)
        {
            _fileName = fileName;
        }

        public void ReadFile()
        {
            // Перевірка чи існує файл
            if (!File.Exists(_fileName))
            {
                throw new FileNotFoundException("Файл не знайшовся", _fileName);
            }

            try
            {
                // Перевірка чи можна відкрити файл для читання
                using (FileStream fs = File.Open(_fileName, FileMode.Open, FileAccess.Read))
                {

                }

            }
            // Якщо немає доступу до файлу
            catch (UnauthorizedAccessException uex)
            {
                throw new UnauthorizedAccessException("Файл неможна читати!", uex);
            }

            string[] lines = File.ReadAllLines(_fileName);

            if (lines.Length > 100)
            {
                throw new Exception("У файлі більше 100 рядків!");
            }
            Console.WriteLine("Вміст файлу: ");
            foreach (var line in lines)
            {
                Console.WriteLine(line);
            }
        }
    }
}
