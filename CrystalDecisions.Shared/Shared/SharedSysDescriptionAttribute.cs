using System;
using System.ComponentModel;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200017A RID: 378
	[AttributeUsage(AttributeTargets.All)]
	internal class SharedSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000662 RID: 1634 RVA: 0x00018E6C File Offset: 0x00017E6C
		public SharedSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00018E80 File Offset: 0x00017E80
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = SharedSys.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04000F0E RID: 3854
		private bool replaced = false;
	}
}
