using System;
using System.Collections.Generic;

public static class ServiceLocator
{
    private static Dictionary<Type, object> _services = new();

    public static void Register<T>(T service) where T : class
    {
        if (!_services.ContainsKey(typeof(T)))
        {
            _services[typeof(T)] = service;
        }
    }

    public static T Get<T>() where T : class
    {
        return (T) _services[typeof(T)];
    }
}
