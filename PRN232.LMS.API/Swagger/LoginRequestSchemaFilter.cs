using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using PRN232.LMS.API.Requests;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PRN232.LMS.API.Swagger
{
    public class LoginRequestSchemaFilter : ISchemaFilter
    {
        public void Apply(OpenApiSchema schema, SchemaFilterContext context)
        {
            if (context.Type != typeof(LoginRequest))
            {
                return;
            }

            if (schema.Properties.TryGetValue("username", out var username))
            {
                username.Example = new OpenApiString("admin");
                username.Default = new OpenApiString("admin");
            }

            if (schema.Properties.TryGetValue("password", out var password))
            {
                password.Example = new OpenApiString("Admin@123");
                password.Default = new OpenApiString("Admin@123");
            }
        }
    }
}
