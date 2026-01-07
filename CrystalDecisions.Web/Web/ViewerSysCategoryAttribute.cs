using System;
using System.ComponentModel;

namespace CrystalDecisions.Web
{
	// Token: 0x0200001D RID: 29
	[AttributeUsage(AttributeTargets.All)]
	internal class ViewerSysCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06000246 RID: 582 RVA: 0x0000F651 File Offset: 0x0000E651
		public ViewerSysCategoryAttribute(string catKey) : base(catKey)
		{
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000F660 File Offset: 0x0000E660
		protected override string GetLocalizedString(string key)
		{
			return ViewerSys.GetString(key);
		}
	}
}
