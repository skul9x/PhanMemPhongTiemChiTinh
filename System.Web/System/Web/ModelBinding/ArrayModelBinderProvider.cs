using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200062A RID: 1578
	public sealed class ArrayModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06004ECF RID: 20175 RVA: 0x001121A0 File Offset: 0x001103A0
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (!bindingContext.ModelMetadata.IsReadOnly && bindingContext.ModelType.IsArray && bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName))
			{
				Type elementType = bindingContext.ModelType.GetElementType();
				return (IModelBinder)Activator.CreateInstance(typeof(ArrayModelBinder<>).MakeGenericType(new Type[]
				{
					elementType
				}));
			}
			return null;
		}
	}
}
