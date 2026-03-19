using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Nop.Web.Framework.Mvc
{
    /// <summary>
    /// ASP.NET Core model binder for handling comma-separated values that should be bound to collections
    /// </summary>
    public class CommaSeparatedModelBinder : IModelBinder
    {
        private static readonly MethodInfo ToArrayMethod = typeof(Enumerable).GetMethod("ToArray");

        public async Task BindModelAsync(ModelBindingContext bindingContext)
        {
            // Try to bind CSV values
            var result = BindCsv(bindingContext.ModelType, bindingContext.FieldName, bindingContext);
            
            if (result != null)
            {
                bindingContext.Result = ModelBindingResult.Success(result);
            }
            else
            {
                // Fall back to default behavior
                bindingContext.Result = ModelBindingResult.Failed();
            }

            await Task.CompletedTask;
        }

        private object BindCsv(Type type, string name, ModelBindingContext bindingContext)
        {
            if (type.GetInterface(typeof(IEnumerable).Name) == null)
                return null;

            var valueProviderResult = bindingContext.ValueProvider.GetValue(name);

            if (valueProviderResult == ValueProviderResult.None)
                return null;

            var valueType = type.GetElementType() ?? type.GetGenericArguments().FirstOrDefault();

            if (valueType == null || valueType.GetInterface(typeof(IConvertible).Name) == null)
                return null;

            var list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(valueType));
            var csvValue = valueProviderResult.FirstValue;

            if (string.IsNullOrWhiteSpace(csvValue))
                return null;

            foreach (var splitValue in csvValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var trimmedValue = splitValue.Trim();
                if (!string.IsNullOrWhiteSpace(trimmedValue))
                {
                    try
                    {
                        list.Add(Convert.ChangeType(trimmedValue, valueType));
                    }
                    catch
                    {
                        // Skip values that cannot be converted
                    }
                }
            }

            if (list.Count == 0)
                return null;

            if (type.IsArray)
                return ToArrayMethod.MakeGenericMethod(valueType).Invoke(null, new object[] { list });

            return list;
        }
    }
}
