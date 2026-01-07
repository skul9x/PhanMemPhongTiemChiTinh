using System;
using System.ComponentModel;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200000F RID: 15
	[AttributeUsage(AttributeTargets.All)]
	internal class ReportSourceSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000084 RID: 132 RVA: 0x000049B8 File Offset: 0x000039B8
		public ReportSourceSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000085 RID: 133 RVA: 0x000049CC File Offset: 0x000039CC
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = ReportSourceSys.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04000018 RID: 24
		private bool replaced = false;
	}
}
