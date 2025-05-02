using System;
using UnityEngine;

public class SystemEvents
{
    public event Action<bool> IsGameLoading;
    public void SetIsGameLoading(bool isLoading) => IsGameLoading?.Invoke(isLoading);
}
