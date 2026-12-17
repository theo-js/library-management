using System.Reflection;
using MediatR;

namespace Library.Application.Behaviors;

public class TrimStringsBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken
    )
    {
        var properties = typeof(TRequest).GetProperties(
            BindingFlags.Public | BindingFlags.Instance
        );

        foreach (var property in properties)
        {
            if (property.PropertyType != typeof(string) || !property.CanRead || !property.CanWrite)
                continue;

            var value = (string?)property.GetValue(request);

            if (value is not null)
                property.SetValue(request, value.Trim());
        }

        return await next(cancellationToken);
    }
}
