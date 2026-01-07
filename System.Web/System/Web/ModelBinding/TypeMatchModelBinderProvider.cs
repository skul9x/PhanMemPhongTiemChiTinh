using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200068E RID: 1678
	[ModelBinderProviderOptions(FrontOfList = true)]
	public sealed class TypeMatchModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06005116 RID: 20758 RVA: 0x001173FD File Offset: 0x001155FD
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			if (TypeMatchModelBinder.GetCompatibleValueProviderResult(bindingContext) == null)
			{
				return null;
			}
			return new TypeMatchModelBinder();
		}
	}
}
