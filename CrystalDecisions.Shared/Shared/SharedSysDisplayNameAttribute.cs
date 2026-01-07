using System;
using System.ComponentModel;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000178 RID: 376
	[AttributeUsage(AttributeTargets.All)]
	internal class SharedSysDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x0600065E RID: 1630 RVA: 0x00018DF4 File Offset: 0x00017DF4
		internal SharedSysDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x00018E08 File Offset: 0x00017E08
		public override string DisplayName
		{
			get
			{
				if (!this.m_bDisplayNameSet)
				{
					base.DisplayNameValue = SharedSys.GetString(base.DisplayName);
					this.m_bDisplayNameSet = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x04000F0D RID: 3853
		private bool m_bDisplayNameSet = false;
	}
}
