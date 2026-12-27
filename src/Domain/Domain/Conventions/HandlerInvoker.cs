using System;
using System.Reflection;
using System.Threading.Tasks;

namespace BE.CQRS.Domain.Conventions;

internal readonly struct HandlerInvoker
{
    private readonly MethodInvoker invoker;
    private readonly bool awaitable;

    internal HandlerInvoker(MethodInfo method, bool awaitable)
    {
        invoker = MethodInvoker.Create(method);
        this.awaitable = awaitable;
    }

    internal Task InvokeAsync(object instance, object message)
    {
        var result = invoker.Invoke(instance, message);
        if (!awaitable)
            return Task.CompletedTask;

        return result as Task ?? throw new InvalidOperationException("The handler did not return a Task.");
    }
}