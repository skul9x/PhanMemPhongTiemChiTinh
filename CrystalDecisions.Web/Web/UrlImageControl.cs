using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x0200002B RID: 43
	internal abstract class UrlImageControl : Image, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x06000300 RID: 768 RVA: 0x00014711 File Offset: 0x00013711
		public UrlImageControl()
		{
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00014724 File Offset: 0x00013724
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0001473C File Offset: 0x0001373C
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

		// Token: 0x06000303 RID: 771 RVA: 0x00014746 File Offset: 0x00013746
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.setOnClickAttribute();
			this.setOnMouseOverAttribute();
			this.setOnMouseOutAttribute();
		}

		// Token: 0x06000304 RID: 772 RVA: 0x00014768 File Offset: 0x00013768
		protected virtual void setOnClickAttribute()
		{
			CrystalReportClientScriptManager.RegisterClientScriptBlock(this, "clientGetUrlScript", "\r\n    <script language=\"javascript\">\r\n        <!--\r\n        function getUrl(htmlPageUrl, controlID, formName) {\r\n            window.open(htmlPageUrl + '?' + controlID + '&' + formName);\r\n        }\r\n        // -->\r\n    </script>\r\n", false);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("javascript:getUrl('");
			stringBuilder.Append(this.getRequestUrl());
			stringBuilder.Append("', '");
			stringBuilder.Append(SharedUtils.Encode(this.UniqueID));
			stringBuilder.Append("', '");
			stringBuilder.Append(SharedUtils.Encode(this.getFormName()));
			stringBuilder.Append("')");
			((IAttributeAccessor)this).SetAttribute("onclick", stringBuilder.ToString());
		}

		// Token: 0x06000305 RID: 773 RVA: 0x00014804 File Offset: 0x00013804
		protected virtual void setOnMouseOverAttribute()
		{
			if (this.m_sImageOverUrl != null && this.m_sImageOverUrl.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("this.src='");
				stringBuilder.Append(this.m_sImageOverUrl);
				stringBuilder.Append("'");
				((IAttributeAccessor)this).SetAttribute("onmouseover", stringBuilder.ToString());
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x00014874 File Offset: 0x00013874
		protected virtual void setOnMouseOutAttribute()
		{
			if (this.ImageUrl != null && this.ImageUrl.Length > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("this.src='");
				stringBuilder.Append(this.ImageUrl);
				stringBuilder.Append("'");
				((IAttributeAccessor)this).SetAttribute("onmouseout", stringBuilder.ToString());
			}
		}

		// Token: 0x06000307 RID: 775
		public abstract void RaisePostBackEvent(string eventArgument);

		// Token: 0x06000308 RID: 776 RVA: 0x000148E4 File Offset: 0x000138E4
		protected string getFormName()
		{
			Control parent = this.Parent;
			while (!(parent is HtmlForm))
			{
				parent = parent.Parent;
				if (parent == null)
				{
					return null;
				}
			}
			return ((HtmlForm)parent).Name;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00014934 File Offset: 0x00013934
		protected string getRequestUrl()
		{
			Control parent = this.Parent;
			while (!(parent is Page))
			{
				parent = parent.Parent;
				if (parent == null)
				{
					return null;
				}
			}
			return ((Page)parent).Request.Url.ToString();
		}

		// Token: 0x04000220 RID: 544
		private const string GET_URL_SCRIPT = "\r\n    <script language=\"javascript\">\r\n        <!--\r\n        function getUrl(htmlPageUrl, controlID, formName) {\r\n            window.open(htmlPageUrl + '?' + controlID + '&' + formName);\r\n        }\r\n        // -->\r\n    </script>\r\n";

		// Token: 0x04000221 RID: 545
		private string m_sImageOverUrl = null;
	}
}
