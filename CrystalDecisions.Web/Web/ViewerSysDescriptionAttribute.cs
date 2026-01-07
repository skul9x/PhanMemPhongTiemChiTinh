using System;
using System.ComponentModel;

namespace CrystalDecisions.Web
{
	// Token: 0x0200001E RID: 30
	[AttributeUsage(AttributeTargets.All)]
	internal class ViewerSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000248 RID: 584 RVA: 0x0000F678 File Offset: 0x0000E678
		public ViewerSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000F68C File Offset: 0x0000E68C
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = ViewerSys.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x0400014D RID: 333
		private bool replaced = false;
	}
}
