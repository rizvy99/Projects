using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ShopSphereAPI.Mappings;

public class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var method = context.MethodInfo;
        var controller = method.DeclaringType;
        var allowsAnonymous = method.IsDefined(typeof(AllowAnonymousAttribute), inherit: true)
            || controller?.IsDefined(typeof(AllowAnonymousAttribute), inherit: true) == true;
        if (allowsAnonymous) return;
        var requiresAuthorization = method.IsDefined(typeof(AuthorizeAttribute), inherit: true)
            || controller?.IsDefined(typeof(AuthorizeAttribute), inherit: true) == true;
        if (!requiresAuthorization) return;
        var securityRequirement = new OpenApiSecurityRequirement();
        var bearerScheme = new OpenApiSecuritySchemeReference("Bearer", context.Document);
        securityRequirement.Add(bearerScheme, new List<string>());
        operation.Security = new List<OpenApiSecurityRequirement> { securityRequirement };
    }
}



