using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000680 RID: 1664
	public sealed class MutableObjectModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x060050DA RID: 20698 RVA: 0x00116C64 File Offset: 0x00114E64
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (!bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return null;
			}
			if (bindingContext.ModelType == typeof(ComplexModel))
			{
				return null;
			}
			return new MutableObjectModelBinder();
		}
	}
}
