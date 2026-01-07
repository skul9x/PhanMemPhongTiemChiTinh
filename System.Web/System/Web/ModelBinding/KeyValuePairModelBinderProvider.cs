using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000672 RID: 1650
	public sealed class KeyValuePairModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06005070 RID: 20592 RVA: 0x0011584C File Offset: 0x00113A4C
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			string prefix = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, "key");
			string prefix2 = ModelBinderUtil.CreatePropertyModelName(bindingContext.ModelName, "value");
			if (bindingContext.UnvalidatedValueProvider.ContainsPrefix(prefix) && bindingContext.UnvalidatedValueProvider.ContainsPrefix(prefix2))
			{
				return ModelBinderUtil.GetPossibleBinderInstance(bindingContext.ModelType, typeof(KeyValuePair<, >), typeof(KeyValuePairModelBinder<, >));
			}
			return null;
		}
	}
}
