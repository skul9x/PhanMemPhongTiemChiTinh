using System;
using System.ComponentModel;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200000D RID: 13
	[AttributeUsage(AttributeTargets.All)]
	internal class ReportSourceSysDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x06000080 RID: 128 RVA: 0x00004940 File Offset: 0x00003940
		internal ReportSourceSysDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00004954 File Offset: 0x00003954
		public override string DisplayName
		{
			get
			{
				if (!this.m_bDisplayNameSet)
				{
					base.DisplayNameValue = ReportSourceSys.GetString(base.DisplayName);
					this.m_bDisplayNameSet = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x04000017 RID: 23
		private bool m_bDisplayNameSet = false;
	}
}
