using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CrystalDecisions.Web
{
	// Token: 0x0200002E RID: 46
	internal class ToolbarButton : ImageButton
	{
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00014AA0 File Offset: 0x00013AA0
		// (set) Token: 0x06000312 RID: 786 RVA: 0x00014AB8 File Offset: 0x00013AB8
		public string ImageOverUrl
		{
			get
			{
				return this.m_sImageOverUrl;
			}
			set
			{
				this.m_sImageOverUrl = value;
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00014AC4 File Offset: 0x00013AC4
		protected override void AddAttributesToRender(HtmlTextWriter writer)
		{
			base.AddAttributesToRender(writer);
			if (this.m_sImageOverUrl != null && this.m_sImageOverUrl.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("this.src='");
				stringBuilder.Append(base.ResolveClientUrl(this.m_sImageOverUrl));
				stringBuilder.Append("'");
				writer.AddAttribute("onmouseover", stringBuilder.ToString());
			}
			if (this.ImageUrl != null && this.ImageUrl.Length > 0)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("this.src='");
				stringBuilder2.Append(base.ResolveClientUrl(this.ImageUrl));
				stringBuilder2.Append("'");
				writer.AddAttribute("onmouseout", stringBuilder2.ToString());
			}
		}

		// Token: 0x04000222 RID: 546
		private string m_sImageOverUrl = null;
	}
}
