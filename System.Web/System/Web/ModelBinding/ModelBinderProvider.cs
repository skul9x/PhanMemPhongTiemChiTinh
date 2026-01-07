using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000677 RID: 1655
	public abstract class ModelBinderProvider
	{
		// Token: 0x06005086 RID: 20614
		public abstract IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext);
	}
}
