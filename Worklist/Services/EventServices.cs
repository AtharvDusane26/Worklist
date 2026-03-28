namespace Worklist.Services
{
    public delegate Task AsyncEventHandler(object? sender, object args);

    public sealed class EventServices
    {
        private static EventServices _instance = null;
        private EventServices() { }
        public static EventServices Instance
        {
            get
            {
                if(_instance == null)
                {
                    _instance = new EventServices();
                }
                return _instance;
            }
        }
        private AsyncEventHandler _onImportCompletd;
        public event AsyncEventHandler OnImportCompleted
        {
            add
            {
                _onImportCompletd += value;
            }
            remove
            {
                _onImportCompletd -= value;
            }
        }
        public async Task ImportCompleted(object? sender, object args)
        {
            await _onImportCompletd?.Invoke(sender, args);
        }
    }
}
