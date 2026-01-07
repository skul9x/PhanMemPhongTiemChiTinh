using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200062F RID: 1583
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class BindNeverAttribute : BindingBehaviorAttribute
	{
		// Token: 0x06004EDB RID: 20187 RVA: 0x0011230B File Offset: 0x0011050B
		public BindNeverAttribute() : base(BindingBehavior.Never)
		{
		}
	}
}
