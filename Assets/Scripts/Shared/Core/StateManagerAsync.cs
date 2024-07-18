using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Injection;

namespace Game.Core
{
    public class StateManagerAsync<T>
        where T : StateAsync
    {
        public bool IsEnableLog { private get; set; }

        protected readonly OneListener<T> _onChangeState = new OneListener<T>();
        public event Action<T> CHANGE_STATE
        {
            add { _onChangeState.Add(value); }
            remove { _onChangeState.Remove(value); }
        }

        [Inject]
        protected Injector _injector;

        private readonly Dictionary<Type, T> _statesMap;
        protected T _state;

        public T Current => _state;

        public StateManagerAsync()
        {
            _statesMap = new Dictionary<Type, T>(10);
            _state = null;
            IsEnableLog = true;
        }

        public async Task DisposeAsync()
        {
            if (null != _state)
            {
                await _state.Dispose();
            }

            _state = null;
            _statesMap.Clear();
        }

        public async Task SwitchToStateAsync(T value)
        {
            if (null != _state)
            {
                await _state.Dispose();
            }

            _state = value;

            if (IsEnableLog)
            {
                Logger.LogInfo("Change state " + _state);
            }

            _injector.Inject(value);

            await _state.Initialize();

            _onChangeState.Invoke(_state);
        }

        public async Task SwitchToStateAsync<T1>()
        {
            await SwitchToStateAsync(typeof(T1));
        }

        public async Task SwitchToStateAsync(Type type)
        {
            if (!_statesMap.ContainsKey(type))
            {
                _statesMap[type] = (T)Activator.CreateInstance(type);
            }

            await SwitchToStateAsync(_statesMap[type]);
        }
    }
}
