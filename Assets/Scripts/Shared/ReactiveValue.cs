using System;

public class ReactiveValue<T>
    where T : struct, IEquatable<T>
{
    public event Action<T> OnChanged;

    private T _currentState;

    private T _previousState;

    public ReactiveValue(T value)
    {
        _previousState = value;
        _currentState = value;
    }

    public void Sync()
    {
        OnChanged?.Invoke(_currentState);
    }

    public T Value
    {
        get => _currentState;
        set
        {
            if (value.Equals(_currentState))
            {
                return;
            }

            _previousState = _currentState;
            _currentState = value;

            OnChanged?.Invoke(_currentState);
        }
    }

    public T PreviousValue => _previousState;

    public void SetValueWithoutNotify(T value)
    {
        _previousState = _currentState;
        _currentState = value;
    }
}
