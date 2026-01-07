using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066E RID: 1646
	public abstract class ValueProviderSourceAttribute : Attribute, IValueProviderSource, IModelNameProvider
	{
		// Token: 0x06005057 RID: 20567
		public abstract IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext);

		// Token: 0x06005058 RID: 20568 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual string GetModelName()
		{
			return null;
		}
	}
}
