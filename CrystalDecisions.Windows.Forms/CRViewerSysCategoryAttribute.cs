using System;
using System.ComponentModel;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x0200002F RID: 47
	[AttributeUsage(AttributeTargets.All)]
	internal class CRViewerSysCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x00011289 File Offset: 0x00010289
		public CRViewerSysCategoryAttribute(string catKey) : base(catKey)
		{
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00011298 File Offset: 0x00010298
		protected override string GetLocalizedString(string key)
		{
			return CRViewerSys.GetString(key);
		}
	}
}
