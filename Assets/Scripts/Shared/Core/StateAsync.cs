using System.Threading.Tasks;

namespace Game.Core
{
    public abstract class StateAsync
    {
        public abstract Task Initialize();
        public abstract Task Dispose();
    }
}
