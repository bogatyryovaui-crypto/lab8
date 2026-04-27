using System;
using lab8.Colleagues;
using System.Xml.Linq;
using lab8.Models;
using lab8.States;

namespace lab8.Mediator
{
    public class PrintSystemMediator : IMediator
    {
        private readonly Printer _printer;
        private readonly PrintQueue _queue;
        private readonly Logger _logger;
        private readonly Dispatcher _dispatcher;

        public PrintSystemMediator(Printer printer, PrintQueue queue, Logger logger, Dispatcher dispatcher)
        {
            _printer = printer;
            _queue = queue;
            _logger = logger;
            _dispatcher = dispatcher;

            _printer.SetMediator(this);
            _queue.SetMediator(this);
            _logger.SetMediator(this);
            _dispatcher.SetMediator(this);
        }

        public void Notify(Colleague sender, string ev, Document? document = null)
        {
            switch (ev)
            {
                case "AddToQueue":
                    _queue.EnqueueItem(document!);
                    break;

                case "Enqueued":
                    _logger.WriteMessage($"Документ '{document!.Title}' помещён в очередь.");
                    break;

                case "RequestPrint":
                    if (document!.State is NewState)
                    {
                        document.SetState(new PrintingState());
                        _logger.WriteMessage($"Документ '{document.Title}' переведён в состояние Printing.");
                    }
                    _printer.StartPrint(document);
                    break;

                case "ProcessQueue":
                    if (_queue.IsEmpty)
                    {
                        _logger.WriteMessage("Очередь пуста.");
                        return;
                    }
                    var nextDoc = _queue.DequeueItem();
                    nextDoc.SetMediator(this);
                    _logger.WriteMessage($"Начинаем печать документа '{nextDoc.Title}' из очереди.");
                    nextDoc.Print();
                    break;

                case "PrintSuccess":
                    document!.CompletePrint();
                    _logger.WriteMessage($"УСПЕШНО напечатан документ '{document.Title}'.");
                    break;

                case "PrintFailed":
                    document!.FailPrinting();
                    _logger.WriteMessage($"ОШИБКА печати документа '{document.Title}'.");
                    break;
            }
        }
    }
}
