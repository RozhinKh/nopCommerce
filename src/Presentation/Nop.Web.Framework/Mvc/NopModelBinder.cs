using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// ASP.NET Core model binder for BaseNopModel with string trimming support
    /// </summary>
    public class NopModelBinder : IModelBinder
    {
        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            if (bindingContext == null)
                throw new ArgumentNullException(nameof(bindingContext));

            // Get the default complex type binder to do the actual binding
            var modelType = bindingContext.ModelType;
            var binder = bindingContext.ActionContext.HttpContext.RequestServices
                .GetService(typeof(IModelBinderFactory)) as IModelBinderFactory;

            if (binder != null)
            {
                // Delegate to the default complex type binder
                var complexBinder = binder.CreateBinder(new ModelBinderProviderContext(
                    bindingContext.ModelMetadataProvider,
                    new List<IModelBinderProvider>(),
                    modelType));

                if (complexBinder != null && complexBinder != this)
                {
                    await complexBinder.BindModelAsync(bindingContext);
                }
            }

            // Post-process: call BaseNopModel.BindModel if applicable
            if (bindingContext.Result.IsModelSet && bindingContext.Model is BaseNopModel baseNopModel)
            {
                baseNopModel.BindModel(bindingContext);
            }

            // Trim string properties
            if (bindingContext.Result.IsModelSet && bindingContext.Model != null)
            {
                TrimStringProperties(bindingContext.Model);
            }
        }

        /// <summary>
        /// Trims whitespace from string properties, respecting [NoTrim] attributes
        /// </summary>
        private static void TrimStringProperties(object model)
        {
            if (model == null)
                return;

            try
            {
                var properties = model.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);

                foreach (var property in properties)
                {
                    if (property.PropertyType != typeof(string) || !property.CanWrite || !property.CanRead)
                        continue;

                    // Check if property has [NoTrim] attribute
                    if (property.GetCustomAttribute<NoTrimAttribute>() != null)
                        continue;

                    try
                    {
                        var value = property.GetValue(model) as string;
                        if (value != null && value.Length > 0)
                        {
                            property.SetValue(model, value.Trim());
                        }
                    }
                    catch
                    {
                        // Silently ignore errors when setting properties
                    }
                }
            }
            catch
            {
                // Silently ignore errors during trimming
            }
        }
    }
}
