using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200062E RID: 1582
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public class BindingBehaviorAttribute : Attribute
	{
		// Token: 0x06004ED6 RID: 20182 RVA: 0x001122D8 File Offset: 0x001104D8
		public BindingBehaviorAttribute(BindingBehavior behavior)
		{
			this.Behavior = behavior;
		}

		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x06004ED7 RID: 20183 RVA: 0x001122E7 File Offset: 0x001104E7
		// (set) Token: 0x06004ED8 RID: 20184 RVA: 0x001122EF File Offset: 0x001104EF
		public BindingBehavior Behavior { get; private set; }

		// Token: 0x170016CE RID: 5838
		// (get) Token: 0x06004ED9 RID: 20185 RVA: 0x001122F8 File Offset: 0x001104F8
		public override object TypeId
		{
			get
			{
				return BindingBehaviorAttribute._typeId;
			}
		}

		// Token: 0x04002A53 RID: 10835
		private static readonly object _typeId = new object();
	}
}
