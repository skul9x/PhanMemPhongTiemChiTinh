using System;
using System.ComponentModel;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000030 RID: 48
	[AttributeUsage(AttributeTargets.All)]
	internal class CRViewerSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060002BA RID: 698 RVA: 0x000112B0 File Offset: 0x000102B0
		public CRViewerSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002BB RID: 699 RVA: 0x000112C4 File Offset: 0x000102C4
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = CRViewerSys.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x040000E7 RID: 231
		private bool replaced = false;
	}
}
