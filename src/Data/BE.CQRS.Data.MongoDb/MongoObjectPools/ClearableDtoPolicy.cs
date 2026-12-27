#nullable enable annotations
using System;
using Microsoft.Extensions.ObjectPool;

namespace BE.CQRS.Data.MongoDb.MongoObjectPools;

internal sealed class ClearableDtoPolicy<T> : IPooledObjectPolicy<T>
    where T : class, IRentable, new()
{
    private readonly Func<T> factory;

    public ClearableDtoPolicy() : this(static () => new T())
    {
    }

    public ClearableDtoPolicy(Func<T> objectFactory)
    {
        factory = objectFactory;
    }

    public T Create()
    {
        var result = factory();
        result.Clear();
        return result;
    }

    public bool Return(T? obj)
    {
        if (obj == null) return false;

        try
        {
            obj.Clear();
            return true;
        }
        catch
        {
            return false;
        }
    }
}