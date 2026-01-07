using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x02000048 RID: 72
	[AttributeUsage(AttributeTargets.All)]
	internal class WebServicesSysDisplayNameAttribute : DisplayNameAttribute
	{
		// Token: 0x060004DD RID: 1245 RVA: 0x0001C744 File Offset: 0x0001B744
		internal WebServicesSysDisplayNameAttribute(string displayName) : base(displayName)
		{
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x0001C758 File Offset: 0x0001B758
		public override string DisplayName
		{
			get
			{
				if (!this.m_bDisplayNameSet)
				{
					base.DisplayNameValue = WebServicesSys.GetString(base.DisplayName);
					this.m_bDisplayNameSet = true;
				}
				return base.DisplayName;
			}
		}

		// Token: 0x04000297 RID: 663
		private bool m_bDisplayNameSet = false;
	}
}
