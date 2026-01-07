using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000691 RID: 1681
	[AttributeUsage(AttributeTargets.Parameter, Inherited = false, AllowMultiple = false)]
	public sealed class ViewStateAttribute : ValueProviderSourceAttribute
	{
		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x0600511C RID: 20764 RVA: 0x00117436 File Offset: 0x00115636
		// (set) Token: 0x0600511D RID: 20765 RVA: 0x0011743E File Offset: 0x0011563E
		public string Key { get; private set; }

		// Token: 0x0600511E RID: 20766 RVA: 0x00117447 File Offset: 0x00115647
		public ViewStateAttribute() : this(null)
		{
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x00117450 File Offset: 0x00115650
		public ViewStateAttribute(string key)
		{
			this.Key = key;
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x0011745F File Offset: 0x0011565F
		public override IValueProvider GetValueProvider(ModelBindingExecutionContext modelBindingExecutionContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			return new ViewStateValueProvider(modelBindingExecutionContext);
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x00117475 File Offset: 0x00115675
		public override string GetModelName()
		{
			return this.Key;
		}
	}
}
