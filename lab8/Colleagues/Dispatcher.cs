using System;
using System.Xml.Linq;
using lab8.Mediator;
using lab8.Models;

namespace lab8.Colleagues
{
    public class Dispatcher : Colleague
    {
        public void AddDocumentToQueue(Document document)
        {
            Console.WriteLine($"\n[Диспетчер] Добавление документа '{document.Title}'");
            document.AddToQueue();
        }

        public void CommandProcessQueue()
        {
            Console.WriteLine("\n[Диспетчер] Запуск обработки очереди...");
            Mediator?.Notify(this, "ProcessQueue");
        }
    }
}
