using lab8.Mediator;
using lab8.States;

namespace lab8.Models
{
    public class Document : Colleague  // Colleague из пространства PrinterSystem.Mediator
    {
        public string Title { get; }
        public IDocumentState State { get; private set; }

        public Document(string title)
        {
            Title = title;
            State = new NewState();
        }

        public void SetState(IDocumentState state) => State = state;

        public void Print() => State.Print(this);
        public void AddToQueue() => State.AddToQueue(this);
        public void CompletePrint() => State.CompletePrinting(this);
        public void FailPrinting() => State.FailPrinting(this);
        public void Reset() => State.Reset(this);
    }
}
