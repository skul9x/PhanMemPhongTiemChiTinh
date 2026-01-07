using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000630 RID: 1584
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class BindRequiredAttribute : BindingBehaviorAttribute
	{
		// Token: 0x06004EDC RID: 20188 RVA: 0x00112314 File Offset: 0x00110514
		public BindRequiredAttribute() : base(BindingBehavior.Required)
		{
		}
	}
}
