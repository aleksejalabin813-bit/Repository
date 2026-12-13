using System;

namespace Hangman
{
    class Program
    {
        static void Main(string[] args)
        {
            string[] words = {
                "ПРОГРАММА",
                "МАССИВ",
                "КОМПЬЮТЕР",
                "АЛГОРИТМ",
                "ПЕРЕМЕННАЯ",
                "КОНСОЛЬ",
                "КЛАВИАТУРА",
                "МОНИТОР",
                "СТРОКА",
                "ЦИКЛ"
            };

            string[] gallows = {
                "  +---+\n  |   |\n      |\n      |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n      |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n  |   |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|   |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n      |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n /    |\n      |\n=========",
                "  +---+\n  |   |\n  O   |\n /|\\  |\n / \\  |\n      |\n========="
            };

            Random rnd = new Random();
            string secretWord = words[rnd.Next(words.Length)].ToUpper();

            char[] guessedWord = new char[secretWord.Length];
            for (int i = 0; i < guessedWord.Length; i++)
            {
                guessedWord[i] = '_';
            }

            int errors = 0;
            int maxErrors = 6;
            string usedLetters = "";
            string message = "";

            while (errors < maxErrors && new string(guessedWord).Contains('_'))
            {
                Console.Clear();
                Console.WriteLine("=== ИГРА «ВИСЕЛИЦА» ===");
                Console.WriteLine(gallows[errors]);
                Console.WriteLine();

                Console.Write("Слово: ");
                for (int i = 0; i < guessedWord.Length; i++)
                {
                    Console.Write(guessedWord[i] + " ");
                }
                Console.WriteLine("\n");

                Console.WriteLine("Использованные буквы: " + usedLetters);
                Console.WriteLine("Осталось попыток: " + (maxErrors - errors));

                if (message != "")
                {
                    Console.WriteLine("\n" + message);
                    message = "";
                }

                Console.Write("\nВведите русскую букву: ");
                string input = Console.ReadLine();

                if (string.IsNullOrEmpty(input) || input.Length != 1)
                {
                    message = "Ошибка! Нужно ввести ровно одну букву.";
                    continue;
                }

                char letter = char.ToUpper(input[0]);

                bool isRussian = (letter >= 'А' && letter <= 'Я') || letter == 'Ё';
                if (!isRussian)
                {
                    message = "Ошибка! Введите именно русскую букву.";
                    continue;
                }

                if (usedLetters.Contains(letter))
                {
                    message = "Эта буква уже была!";
                    continue;
                }

                usedLetters += letter + " ";

                if (secretWord.Contains(letter))
                {
                    for (int i = 0; i < secretWord.Length; i++)
                    {
                        if (secretWord[i] == letter)
                        {
                            guessedWord[i] = letter;
                        }
                    }
                    message = "Есть такая буква!";
                }
                else
                {
                    errors++;
                    message = "Такой буквы нет!";
                }
            }

            Console.Clear();
            Console.WriteLine("=== ИГРА «ВИСЕЛИЦА» ===");
            Console.WriteLine(gallows[errors]);
            Console.WriteLine();

            if (errors == maxErrors)
            {
                Console.WriteLine("Проигрыш! Попытки закончились.");
            }
            else
            {
                Console.WriteLine("Победа! Вы отгадали слово.");
            }

            Console.WriteLine("Загаданное слово: " + secretWord);
            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}