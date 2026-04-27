using lab8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab8.States
{
    public class NewState : IDocumentState
    {
        public void Print(Document document)
        {
            Console.WriteLine("[State: New] Нельзя печатать напрямую. Сначала добавьте документ в очередь.");
        }

        public void AddToQueue(Document document)
        {
            Console.WriteLine($"[State: New] Документ '{document.Title}' добавлен в очередь.");
            document.Mediator?.Notify(document, "AddToQueue", document);
        }

        public void CompletePrinting(Document document)
        {
            Console.WriteLine("[State: New] Документ ещё не печатался.");
        }

        public void FailPrinting(Document document)
        {
            Console.WriteLine("[State: New] Ошибок не было, документ только создан.");
        }

        public void Reset(Document document)
        {
            Console.WriteLine("[State: New] Документ уже в состоянии New.");
        }
    }
}
