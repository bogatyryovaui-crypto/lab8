using System;
using lab8.Models;

namespace lab8.States
{
    public class ErrorState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine($"[State: Error] Печать документа '{document.Title}' невозможна из-за ошибки. Сначала сбросьте документ (Reset).");
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine($"[State: Error] Нельзя добавить '{document.Title}' в очередь из-за ошибки. Сначала сбросьте документ.");
        }

        public void CompletePrinting(Document document)
        {
            Console.WriteLine("[State: Error] Ошибка не устранена, завершение печати невозможно.");
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine("[State: Error] Документ уже в состоянии ошибки.");
        }

        public void Reset(Document document)
        {
            Console.WriteLine($"[State: Error -> New] Документ '{document.Title}' сброшен и готов к повторной печати.");
            document.SetState(new NewState());
        }
    }
}
