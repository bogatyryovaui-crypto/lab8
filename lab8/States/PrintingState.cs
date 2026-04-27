using lab8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8.States
{
    public class PrintingState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine($"[State: Printing] Документ '{document.Title}' уже печатается.");
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine($"[State: Printing] Нельзя добавить '{document.Title}' в очередь - документ уже печатается.");
        }

        public void CompletePrinting(Document document)
        {
            Console.WriteLine($"[State: Printing -> Done] Документ '{document.Title}' успешно напечатан.");
            document.SetState(new DoneState());
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine($"[State: Printing -> Error] При печати документа '{document.Title}' произошла ошибка.");
            document.SetState(new ErrorState());
        }

        public void Reset(Document document)
        {
            Console.WriteLine("[State: Printing] Нельзя сбросить документ во время печати.");
        }
    }
}
