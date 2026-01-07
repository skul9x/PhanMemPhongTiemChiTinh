using System;
using System.ComponentModel;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000032 RID: 50
	[AttributeUsage(AttributeTargets.All)]
	public class ViewerSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060002D8 RID: 728 RVA: 0x00011B58 File Offset: 0x00010B58
		public ViewerSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x00011B6C File Offset: 0x00010B6C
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

		// Token: 0x040001D7 RID: 471
		private bool replaced = false;
	}
}
