using System;
using UnityEngine;

public class SystemEvents
{
    public event Action<bool> IsGameLoading;
    public void SetIsGameLoading(bool isLoading) => IsGameLoading?.Invoke(isLoading);

    public event Action RemoveInputFieldText;
    public void SetRemoveInputFieldText() => RemoveInputFieldText?.Invoke();
}
