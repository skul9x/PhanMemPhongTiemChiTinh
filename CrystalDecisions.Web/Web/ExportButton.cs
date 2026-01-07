using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CrystalDecisions.Web
{
	// Token: 0x0200002D RID: 45
	internal class ExportButton : UrlImageControl
	{
		// Token: 0x0600030E RID: 782 RVA: 0x00014A18 File Offset: 0x00013A18
		public override void RaisePostBackEvent(string eventArgument)
		{
			CommandEventArgs args = new CommandEventArgs("Export", eventArgument);
			base.RaiseBubbleEvent(this, args);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00014A3C File Offset: 0x00013A3C
		protected override void setOnClickAttribute()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("javascript:");
			stringBuilder.Append(this.Page.ClientScript.GetPostBackEventReference(this, ""));
			((IAttributeAccessor)this).SetAttribute("onclick", stringBuilder.ToString());
		}
	}
}
