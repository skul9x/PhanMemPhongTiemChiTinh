using System;
using System.ComponentModel;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x02000005 RID: 5
	[AttributeUsage(AttributeTargets.All)]
	internal class VSShellSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x0600000D RID: 13 RVA: 0x0000253C File Offset: 0x0000153C
		public VSShellSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002550 File Offset: 0x00001550
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = VSShellSys.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04000009 RID: 9
		private bool replaced = false;
	}
}
