using System;
using System.ComponentModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200006C RID: 108
	[AttributeUsage(AttributeTargets.All)]
	internal class CREngineResCategoryAttribute : CategoryAttribute
	{
		// Token: 0x06000419 RID: 1049 RVA: 0x00012779 File Offset: 0x00011779
		public CREngineResCategoryAttribute(string catKey) : base(catKey)
		{
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00012788 File Offset: 0x00011788
		protected override string GetLocalizedString(string key)
		{
			return CREngineRes.GetString(key);
		}
	}
}
