using System;
using System.ComponentModel;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200002E RID: 46
	[AttributeUsage(AttributeTargets.All)]
	internal class CRViewerSysDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x00011238 File Offset: 0x00010238
		internal CRViewerSysDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0001124C File Offset: 0x0001024C
		public override string DisplayName
		{
			get
			{
				if (!this.m_bDisplayNameSet)
				{
					base.DisplayNameValue = CRViewerSys.GetString(base.DisplayName);
					this.m_bDisplayNameSet = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x040000E6 RID: 230
		private bool m_bDisplayNameSet = false;
	}
}
