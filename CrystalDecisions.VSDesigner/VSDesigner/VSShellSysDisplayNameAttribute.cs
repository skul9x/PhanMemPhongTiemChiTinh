using System;
using System.ComponentModel;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x02000003 RID: 3
	[AttributeUsage(AttributeTargets.All)]
	internal class VSShellSysDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x06000009 RID: 9 RVA: 0x000024C3 File Offset: 0x000014C3
		internal VSShellSysDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000024D8 File Offset: 0x000014D8
		public override string DisplayName
		{
			get
			{
				if (!this.m_bDisplayNameSet)
				{
					base.DisplayNameValue = VSShellSys.GetString(base.DisplayName);
					this.m_bDisplayNameSet = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x04000008 RID: 8
		private bool m_bDisplayNameSet = false;
	}
}
