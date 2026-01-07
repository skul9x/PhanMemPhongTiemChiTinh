using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200068A RID: 1674
	public sealed class TypeConverterModelBinder : IModelBinder
	{
		// Token: 0x06005109 RID: 20745 RVA: 0x00117184 File Offset: 0x00115384
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			ValueProviderResult value = bindingContext.UnvalidatedValueProvider.GetValue(bindingContext.ModelName, !bindingContext.ValidateRequest);
			if (value == null)
			{
				return false;
			}
			bindingContext.ModelState.SetModelValue(bindingContext.ModelName, value);
			object model;
			try
			{
				model = value.ConvertTo(bindingContext.ModelType);
			}
			catch (Exception ex)
			{
				if (TypeConverterModelBinder.IsFormatException(ex))
				{
					string text = ModelBinderErrorMessageProviders.TypeConversionErrorMessageProvider(modelBindingExecutionContext, bindingContext.ModelMetadata, value.AttemptedValue);
					if (text != null)
					{
						bindingContext.ModelState.AddModelError(bindingContext.ModelName, text);
					}
				}
				else
				{
					bindingContext.ModelState.AddModelError(bindingContext.ModelName, ex);
				}
				return false;
			}
			ModelBinderUtil.ReplaceEmptyStringWithNull(bindingContext.ModelMetadata, ref model);
			bindingContext.Model = model;
			return true;
		}

		// Token: 0x0600510A RID: 20746 RVA: 0x00117250 File Offset: 0x00115450
		private static bool IsFormatException(Exception ex)
		{
			while (ex != null)
			{
				if (ex is FormatException)
				{
					return true;
				}
				ex = ex.InnerException;
			}
			return false;
		}
	}
}
