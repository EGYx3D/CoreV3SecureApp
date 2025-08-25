namespace CoreV3SecureApp.Services.Mediator
{
    public interface IMediator
    {
        void Notify(string sender, string ev);
    }
}
