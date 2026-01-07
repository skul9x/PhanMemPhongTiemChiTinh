using System;
using System.ComponentModel;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200000E RID: 14
	[AttributeUsage(AttributeTargets.All)]
	internal class ReportSourceSysCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06000082 RID: 130 RVA: 0x00004991 File Offset: 0x00003991
		public ReportSourceSysCategoryAttribute(string catKey) : base(catKey)
		{
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000049A0 File Offset: 0x000039A0
		protected override string GetLocalizedString(string key)
		{
			return ReportSourceSys.GetString(key);
		}
	}
}
