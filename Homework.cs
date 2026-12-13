using System;

namespace Quiz
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("=== ДОБРО ПОЖАЛОВАТЬ В ВИКТОРИНУ ===");
            Console.WriteLine("Правила: отвечайте на вопросы, вводя номер варианта (от 1 до 4).");
            Console.WriteLine("Нажмите Enter, чтобы начать...");
            Console.ReadLine();

            string[] questions = {
                "Какой язык программирования мы изучаем?",
                "Сколько бит в одном байте?",
                "Столица Франции?",
                "Как называется главный метод в C#-программе?",
                "Что выведет Console.WriteLine(2 + 2)?"
            };

            string[,] options = {
                { "1) Python", "2) C#", "3) Java", "4) C++" },
                { "1) 4", "2) 8", "3) 16", "4) 32" },
                { "1) Берлин", "2) Рим", "3) Париж", "4) Мадрид" },
                { "1) Start", "2) Begin", "3) Main", "4) Run" },
                { "1) 4", "2) 22", "3) Ошибку", "4) 44" }
            };

            int[] correct = { 2, 2, 3, 3, 1 };

            int score = 0;
            int total = questions.Length;

            for (int i = 0; i < total; i++)
            {
                Console.Clear();
                Console.WriteLine("Вопрос " + (i + 1) + " из " + total + ":");
                Console.WriteLine(questions[i]);
                Console.WriteLine();

                for (int j = 0; j < 4; j++)
                {
                    Console.WriteLine(options[i, j]);
                }

                Console.WriteLine();
                int userAnswer = 0;
                bool isValid = false;

                do
                {
                    Console.Write("Ваш ответ (1-4): ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out userAnswer) && userAnswer >= 1 && userAnswer <= 4)
                    {
                        isValid = true;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка! Введите число от 1 до 4.");
                    }
                } while (!isValid);

                if (userAnswer == correct[i])
                {
                    Console.WriteLine("Верно!");
                    score++;
                }
                else
                {
                    string rightOptionText = options[i, correct[i] - 1];
                    Console.WriteLine("Неверно, правильный ответ: " + rightOptionText);
                }

                Console.WriteLine("Нажмите Enter для продолжения...");
                Console.ReadLine();
            }

            Console.Clear();
            double percent = (double)score / total * 100;
            string title = "";

            if (percent < 40)
            {
                title = "Новичок";
            }
            else if (percent < 70)
            {
                title = "Знаток";
            }
            else if (percent < 90)
            {
                title = "Мастер";
            }
            else
            {
                title = "Гений";
            }

            Console.WriteLine("=== ИТОГИ ВИКТОРИНЫ ===");
            Console.WriteLine("Правильных ответов: " + score + " из " + total);
            Console.WriteLine("Процент верных ответов: " + Math.Round(percent, 1) + "%");
            Console.WriteLine("Ваш титул: " + title);
            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}