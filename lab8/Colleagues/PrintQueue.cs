using System.Collections.Generic;
using lab8.Mediator;
using lab8.Models;

namespace lab8.Colleagues
{
    public class PrintQueue : Colleague
    {
        private readonly Queue<Document> _queue = new Queue<Document>();

        public void EnqueueItem(Document document)
        {
            _queue.Enqueue(document);
            Mediator?.Notify(this, "Enqueued", document);
        }

        public Document DequeueItem()
        {
            return _queue.Dequeue();
        }

        public bool IsEmpty => _queue.Count == 0;
    }
}
