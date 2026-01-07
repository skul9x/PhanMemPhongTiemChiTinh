using System;
using System.Text.RegularExpressions;
using CrystalDecisions.CrystalReports.ViewerObjectModel;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000245 RID: 581
	public class ReportPartsRender : ReportContentRender
	{
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0003A890 File Offset: 0x00039890
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x0003A8A8 File Offset: 0x000398A8
		public bool HasBorder
		{
			get
			{
				return this.m_bHasBorder;
			}
			set
			{
				this.m_bHasBorder = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0003A8B4 File Offset: 0x000398B4
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x0003A8CC File Offset: 0x000398CC
		public bool IsDisplayTitle
		{
			get
			{
				return this.m_bIsDisplayTitle;
			}
			set
			{
				this.m_bIsDisplayTitle = value;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x0003A8D8 File Offset: 0x000398D8
		// (set) Token: 0x06000E43 RID: 3651 RVA: 0x0003A8F0 File Offset: 0x000398F0
		public bool HasPrevButton
		{
			get
			{
				return this.m_bHasPrevButton;
			}
			set
			{
				this.m_bHasPrevButton = value;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000E44 RID: 3652 RVA: 0x0003A8FC File Offset: 0x000398FC
		// (set) Token: 0x06000E45 RID: 3653 RVA: 0x0003A914 File Offset: 0x00039914
		public bool HasNextButton
		{
			get
			{
				return this.m_bHasNextButton;
			}
			set
			{
				this.m_bHasNextButton = value;
			}
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x0003A920 File Offset: 0x00039920
		protected internal override void RenderContent(object reportContent, CrystalHtmlTextWriter writer)
		{
			if (reportContent is PageObject)
			{
				double zoomFactor = writer.ZoomFactor;
				writer.ZoomFactor = base.ZoomFactor;
				PageObject page = (PageObject)reportContent;
				new PartsRender
				{
					HasBorder = this.m_bHasBorder
				}.Render(page, this, writer);
				writer.ZoomFactor = zoomFactor;
			}
		}

		// Token: 0x06000E47 RID: 3655 RVA: 0x0003A980 File Offset: 0x00039980
		protected internal override string GetDefaultStyle()
		{
			return "\r\n    div.crystalpartstyle a {text-decoration:none}\r\n    div.crystalpartstyle a img {border-style:none; border-width:0}\r\n";
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0003A998 File Offset: 0x00039998
		protected internal override string GetDefaultScript()
		{
			return "\r\n    <script>\r\n        ie4up=false;\r\n        var agt = navigator.userAgent.toLowerCase();\r\n        var major = parseInt(navigator.appVersion);\r\n        if ((agt.indexOf('msie') != -1) && (major >= 4))\r\n            ie4up = true;\r\n    </script>\r\n    <script language=\"javascript\">\r\n        <!--\r\n        function {0}(event, name, brch, offsetX, offsetY, pageNumber, nextpart) {{\r\n        if (ie4up)\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.offsetX*{2} / {4}) + '-' + (event.offsetY*{2} / {4}) + '&nextpart=' + nextpart{3}\r\n        else\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.layerX*{2} / {4})  + '-' + (event.layerY*{2} / {4})  + '&nextpart=' + nextpart{3}\r\n        }}\r\n        // -->\r\n    </script>\r\n";
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0003A9B0 File Offset: 0x000399B0
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x0003A9F3 File Offset: 0x000399F3
		internal new string GraphDrilldownFunctionName
		{
			get
			{
				string result;
				if (this.m_strPostBackFunctionName == null || this.m_strPostBackFunctionName == string.Empty)
				{
					result = this.GenerateGraphDrilldownFunctionName();
				}
				else
				{
					result = this.m_strPostBackFunctionName;
				}
				return result;
			}
			set
			{
				this.m_strPostBackFunctionName = value;
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x0003AA00 File Offset: 0x00039A00
		private string GenerateGraphDrilldownFunctionName()
		{
			string input = "doGraphDrilldown_" + this.PostBackControlID;
			return Regex.Replace(input, ":", "_");
		}

		// Token: 0x04001376 RID: 4982
		private const string PARTS_DEFAULT_STYLE = "\r\n    div.crystalpartstyle a {text-decoration:none}\r\n    div.crystalpartstyle a img {border-style:none; border-width:0}\r\n";

		// Token: 0x04001377 RID: 4983
		private const string PARTS_DEFAULT_SCRIPT = "\r\n    <script>\r\n        ie4up=false;\r\n        var agt = navigator.userAgent.toLowerCase();\r\n        var major = parseInt(navigator.appVersion);\r\n        if ((agt.indexOf('msie') != -1) && (major >= 4))\r\n            ie4up = true;\r\n    </script>\r\n    <script language=\"javascript\">\r\n        <!--\r\n        function {0}(event, name, brch, offsetX, offsetY, pageNumber, nextpart) {{\r\n        if (ie4up)\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.offsetX*{2} / {4}) + '-' + (event.offsetY*{2} / {4}) + '&nextpart=' + nextpart{3}\r\n        else\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.layerX*{2} / {4})  + '-' + (event.layerY*{2} / {4})  + '&nextpart=' + nextpart{3}\r\n        }}\r\n        // -->\r\n    </script>\r\n";

		// Token: 0x04001378 RID: 4984
		private string m_strPostBackFunctionName = null;

		// Token: 0x04001379 RID: 4985
		private bool m_bHasBorder = false;

		// Token: 0x0400137A RID: 4986
		private bool m_bIsDisplayTitle = false;

		// Token: 0x0400137B RID: 4987
		private bool m_bHasPrevButton = false;

		// Token: 0x0400137C RID: 4988
		private bool m_bHasNextButton = false;
	}
}
