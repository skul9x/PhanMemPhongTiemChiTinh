using System;
using System.ComponentModel;

namespace CrystalDecisions.Web
{
	// Token: 0x0200001C RID: 28
	[AttributeUsage(AttributeTargets.All)]
	internal class ViewerSysDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x06000244 RID: 580 RVA: 0x0000F5FF File Offset: 0x0000E5FF
		internal ViewerSysDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000F614 File Offset: 0x0000E614
		public override string DisplayName
		{
			get
			{
				if (!this.m_bDisplayNameSet)
				{
					base.DisplayNameValue = ViewerSys.GetString(base.DisplayName);
					this.m_bDisplayNameSet = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x0400014C RID: 332
		private bool m_bDisplayNameSet = false;
	}
}
