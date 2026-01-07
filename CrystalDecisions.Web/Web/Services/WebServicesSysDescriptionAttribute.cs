using System;
using System.ComponentModel;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x0200004A RID: 74
	[AttributeUsage(AttributeTargets.All)]
	internal class WebServicesSysDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x060004E1 RID: 1249 RVA: 0x0001C7BC File Offset: 0x0001B7BC
		public WebServicesSysDescriptionAttribute(string description) : base(description)
		{
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x0001C7D0 File Offset: 0x0001B7D0
		public override string Description
		{
			get
			{
				if (!this.replaced)
				{
					this.replaced = true;
					base.DescriptionValue = WebServicesSys.GetString(base.Description);
				}
				return base.Description;
			}
		}

		// Token: 0x04000298 RID: 664
		private bool replaced = false;
	}
}
