using System;
using System.ComponentModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200006D RID: 109
	[AttributeUsage(AttributeTargets.All)]
	internal class CREngineResDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x0600041B RID: 1051 RVA: 0x000127A0 File Offset: 0x000117A0
		public CREngineResDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x000127B4 File Offset: 0x000117B4
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = CREngineRes.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04000104 RID: 260
		private bool replaced = false;
	}
}
