using System;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Nop.Core.Infrastructure;

namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// ASP.NET Core action filter for FluentValidation integration
    /// Validates models using FluentValidation and adds validation errors to ModelState
    /// </summary>
    public class FluentValidationFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get all action parameters that are models (not primitive types)
            var modelParameters = context.ActionArguments
                .Where(kvp => kvp.Value != null && IsModelType(kvp.Value.GetType()))
                .ToList();

            foreach (var parameter in modelParameters)
            {
                var model = parameter.Value;
                var modelType = model.GetType();

                // Try to get a validator for this model
                var validatorType = typeof(IValidator<>).MakeGenericType(modelType);
                IValidator validator = null;

                try
                {
                    // Try to resolve from DI container
                    var engine = EngineContext.Current;
                    if (engine != null)
                    {
                        validator = engine.Resolve(validatorType) as IValidator;
                    }
                }
                catch
                {
                    // If resolution fails, try to get from NopValidatorFactory
                    try
                    {
                        var factory = new NopValidatorFactory();
                        validator = factory.GetValidator(modelType);
                    }
                    catch
                    {
                        // No validator found, continue
                    }
                }

                // If we found a validator, validate the model
                if (validator != null)
                {
                    var validationContext = new FluentValidation.ValidationContext<object>(model);
                    var validationResult = await validator.ValidateAsync(validationContext);

                    if (!validationResult.IsValid)
                    {
                        // Add validation errors to ModelState
                        foreach (var error in validationResult.Errors)
                        {
                            var key = string.IsNullOrEmpty(error.PropertyName) ? parameter.Key : error.PropertyName;
                            context.ModelState.AddModelError(key, error.ErrorMessage);
                        }
                    }
                }
            }

            await next();
        }

        /// <summary>
        /// Determines if a type is a model type (not a primitive, string, or primitive collection)
        /// </summary>
        private static bool IsModelType(Type type)
        {
            if (type == null)
                return false;

            // Exclude primitive types
            if (type.IsPrimitive || type == typeof(string) || type == typeof(decimal) || type == typeof(DateTime))
                return false;

            // Exclude nullable primitives
            var nullableType = Nullable.GetUnderlyingType(type);
            if (nullableType != null && (nullableType.IsPrimitive || nullableType == typeof(decimal) || nullableType == typeof(DateTime)))
                return false;

            // Check for built-in types that shouldn't be validated
            if (type.Namespace != null && type.Namespace.StartsWith("System"))
                return false;

            return true;
        }
    }
}
