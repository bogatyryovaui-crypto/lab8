using lab8.Mediator;

namespace lab8.Mediator
{
    public abstract class Colleague
    {
        public IMediator? Mediator;

        public void SetMediator(IMediator mediator)
        {
            Mediator = mediator;
        }
    }
}
