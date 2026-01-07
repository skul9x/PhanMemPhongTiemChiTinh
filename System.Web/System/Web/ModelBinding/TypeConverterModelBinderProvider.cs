using System;
using System.ComponentModel;

namespace System.Web.ModelBinding
{
	// Token: 0x0200068B RID: 1675
	public sealed class TypeConverterModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x0600510C RID: 20748 RVA: 0x0011726C File Offset: 0x0011546C
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.UnvalidatedValueProvider.GetValue(bindingContext.ModelName, !bindingContext.ValidateRequest) == null)
			{
				return null;
			}
			if (!TypeDescriptor.GetConverter(bindingContext.ModelType).CanConvertFrom(typeof(string)))
			{
				return null;
			}
			return new TypeConverterModelBinder();
		}
	}
}
