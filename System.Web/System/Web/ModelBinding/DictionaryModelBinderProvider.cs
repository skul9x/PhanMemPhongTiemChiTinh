using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063B RID: 1595
	public sealed class DictionaryModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06004F12 RID: 20242 RVA: 0x00112BAC File Offset: 0x00110DAC
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				return CollectionModelBinderUtil.GetGenericBinder(typeof(IDictionary<, >), typeof(Dictionary<, >), typeof(DictionaryModelBinder<, >), bindingContext.ModelMetadata);
			}
			return null;
		}
	}
}
