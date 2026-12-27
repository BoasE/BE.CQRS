using System;
using System.Collections.Generic;
using System.Reflection;
using Unity.Resolution;

namespace BE.CQRS.Di.Unity;

public class OrderedParametersOverride(params object[] parameterValues)
    : ResolverOverride(null), IEquatable<ParameterInfo>, IResolve
{
    private readonly Queue<object> values = new(parameterValues);

    public bool Equals(ParameterInfo parameter) =>
        values.TryPeek(out var value) && (value == null || parameter.ParameterType.IsInstanceOfType(value));

    public object Resolve<TContext>(ref TContext context) where TContext : IResolveContext => values.Dequeue();
}