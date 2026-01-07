using System;
using System.ComponentModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200006B RID: 107
	[AttributeUsage(AttributeTargets.All)]
	internal class CREngineResDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x00012728 File Offset: 0x00011728
		internal CREngineResDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000418 RID: 1048 RVA: 0x0001273C File Offset: 0x0001173C
		public override string DisplayName
		{
			get
			{
				if (!this.m_bDisplayNameSet)
				{
					base.DisplayNameValue = CREngineRes.GetString(base.DisplayName);
					this.m_bDisplayNameSet = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x04000103 RID: 259
		private bool m_bDisplayNameSet = false;
	}
}
