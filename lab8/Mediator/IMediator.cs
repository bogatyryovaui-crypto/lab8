using lab8.Models;

namespace lab8.Mediator
{
    public interface IMediator
    {
        void Notify(Colleague sender, string ev, Document? document = null);
    }
}
