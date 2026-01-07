using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x02000049 RID: 73
	[AttributeUsage(AttributeTargets.All)]
	internal class WebServicesSysCategoryAttribute : CategoryAttribute
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x0001C795 File Offset: 0x0001B795
		public WebServicesSysCategoryAttribute(string catKey) : base(catKey)
		{
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001C7A4 File Offset: 0x0001B7A4
		protected override string GetLocalizedString(string key)
		{
			return WebServicesSys.GetString(key);
		}
	}
}
