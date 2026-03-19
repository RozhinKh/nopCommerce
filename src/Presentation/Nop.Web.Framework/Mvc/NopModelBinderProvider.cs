using System;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// Provider for NopModelBinder - applies to BaseNopModel and derived classes
    /// </summary>
    public class NopModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            // Apply NopModelBinder to BaseNopModel and its derived classes
            if (typeof(BaseNopModel).IsAssignableFrom(context.Metadata.ModelType))
            {
                return new NopModelBinder();
            }

            return null;
        }
    }
}
