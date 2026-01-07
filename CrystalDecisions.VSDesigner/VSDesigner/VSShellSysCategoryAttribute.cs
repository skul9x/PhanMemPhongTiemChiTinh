using System;
using System.ComponentModel;

namespace CrystalDecisions.VSDesigner
{
	// Token: 0x02000004 RID: 4
	[AttributeUsage(AttributeTargets.All)]
	internal class VSShellSysCategoryAttribute : CategoryAttribute
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002515 File Offset: 0x00001515
		public VSShellSysCategoryAttribute(string catKey) : base(catKey)
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002524 File Offset: 0x00001524
		protected override string GetLocalizedString(string key)
		{
			return VSShellSys.GetString(key);
		}
	}
}
