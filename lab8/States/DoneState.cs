using lab8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8.States
{
    public class DoneState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine($"[State: Done] Документ '{document.Title}' уже напечатан. Повторная печать невозможна.");
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine($"[State: Done] Нельзя добавить '{document.Title}' в очередь - документ уже напечатан.");
        }

        public void CompletePrinting(Document document)
        {
            Console.WriteLine("[State: Done] Документ уже завершён.");
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine("[State: Done] Ошибка невозможна - документ уже напечатан.");
        }

        public void Reset(Document document)
        {
            Console.WriteLine($"[State: Done] Документ '{document.Title}' завершён. Сброс невозможен.");
        }
    }
}
