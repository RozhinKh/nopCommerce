using System;
using System.Collections;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// Provider for CommaSeparatedModelBinder
    /// </summary>
    public class CommaSeparatedModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder GetBinder(ModelBinderProviderContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            var modelType = context.Metadata.ModelType;

            // Apply CommaSeparatedModelBinder to IEnumerable types
            if (modelType.IsArray || (modelType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(modelType)))
            {
                return new CommaSeparatedModelBinder();
            }

            return null;
        }
    }
}
