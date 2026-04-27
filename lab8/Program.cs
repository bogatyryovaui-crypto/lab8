using System;
using lab8.Colleagues;
using lab8.Mediator;
using lab8.Models;

namespace lab8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ОЧЕРЕДЬЮ ПЕЧАТИ ===\n");

            var printer = new Printer();
            var queue = new PrintQueue();
            var logger = new Logger();
            var dispatcher = new Dispatcher();

            var mediator = new PrintSystemMediator(printer, queue, logger, dispatcher);

            var doc1 = new Document("Отчёт по продажам Q1.pdf");
            var doc2 = new Document("Техническая спецификация.docx");
            var doc3 = new Document("Презентация для клиента.pptx");

            dispatcher.AddDocumentToQueue(doc1);
            dispatcher.AddDocumentToQueue(doc2);
            dispatcher.AddDocumentToQueue(doc3);

            Console.WriteLine("\n" + new string('-', 60));

            // СЦЕНАРИЙ 1: Успешная печать
            Console.WriteLine("\n--- СЦЕНАРИЙ 1: Успешная печать ---");
            printer.SimulateFailure = false;
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n" + new string('-', 60));

            // СЦЕНАРИЙ 2: Ошибка принтера и восстановление
            Console.WriteLine("\n--- СЦЕНАРИЙ 2: Ошибка принтера и восстановление ---");
            Console.WriteLine("\n[Демонстрация] Настраиваем принтер на ошибку при следующей печати...");
            printer.SimulateFailure = true;
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n[Демонстрация] Сбрасываем документ после ошибки...");
            doc2.Reset();

            Console.WriteLine("\n[Демонстрация] Повторно добавляем документ в очередь...");
            dispatcher.AddDocumentToQueue(doc2);

            Console.WriteLine("\n[Демонстрация] Повторно запускаем печать (уже без ошибки)...");
            printer.SimulateFailure = false;
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n" + new string('-', 60));

            // СЦЕНАРИЙ 3: Проверка финального состояния
            Console.WriteLine("\n--- СЦЕНАРИЙ 3: Проверка финального состояния ---");
            dispatcher.CommandProcessQueue();

            Console.WriteLine("\n[Демонстрация] Пытаемся напечатать уже напечатанный документ...");
            doc1.Print();

            Console.WriteLine("\n" + new string('-', 60));

            Console.WriteLine("\n--- ИТОГОВОЕ СОСТОЯНИЕ СИСТЕМЫ ---");
            Console.WriteLine($"Документ '{doc1.Title}': {doc1.State.GetType().Name}");
            Console.WriteLine($"Документ '{doc2.Title}': {doc2.State.GetType().Name}");
            Console.WriteLine($"Документ '{doc3.Title}': {doc3.State.GetType().Name}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

