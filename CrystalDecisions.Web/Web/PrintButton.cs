using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CrystalDecisions.Web
{
	// Token: 0x0200002C RID: 44
	internal class PrintButton : UrlImageControl
	{
		// Token: 0x0600030B RID: 779 RVA: 0x00014998 File Offset: 0x00013998
		public override void RaisePostBackEvent(string eventArgument)
		{
			CommandEventArgs args = new CommandEventArgs("Print", eventArgument);
			base.RaiseBubbleEvent(this, args);
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000149BC File Offset: 0x000139BC
		protected override void setOnClickAttribute()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("javascript:");
			stringBuilder.Append(this.Page.ClientScript.GetPostBackEventReference(this, ""));
			((IAttributeAccessor)this).SetAttribute("onclick", stringBuilder.ToString());
		}
	}
}
