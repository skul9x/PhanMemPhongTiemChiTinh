using System;
using System.ComponentModel;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.Adapters;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.HtmlReportRender
{
	// Token: 0x02000230 RID: 560
	public class ReportContentRender : ReportRenderBase
	{
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00033AF0 File Offset: 0x00032AF0
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00033B08 File Offset: 0x00032B08
		public virtual PageAdapter PageAdapter
		{
			get
			{
				return this.m_PageAdapter;
			}
			set
			{
				this.m_PageAdapter = value;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00033B14 File Offset: 0x00032B14
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x00033B2C File Offset: 0x00032B2C
		public virtual HtmlTextWriter PostBackWriter
		{
			get
			{
				return this.m_PostBackWriter;
			}
			set
			{
				this.m_PostBackWriter = value;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00033B38 File Offset: 0x00032B38
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00033B50 File Offset: 0x00032B50
		public virtual string PostBackControlID
		{
			get
			{
				return this.m_strPostBackControlID;
			}
			set
			{
				this.m_strPostBackControlID = value;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000D43 RID: 3395 RVA: 0x00033B5C File Offset: 0x00032B5C
		// (set) Token: 0x06000D44 RID: 3396 RVA: 0x00033B74 File Offset: 0x00032B74
		public double ZoomFactor
		{
			get
			{
				return this.m_ZoomFactor;
			}
			set
			{
				this.m_ZoomFactor = value;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000D45 RID: 3397 RVA: 0x00033B80 File Offset: 0x00032B80
		// (set) Token: 0x06000D46 RID: 3398 RVA: 0x00033B98 File Offset: 0x00032B98
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool EnableImageCleanerStartupSettings
		{
			get
			{
				return this.m_enableImageCleanerStartupSettings;
			}
			set
			{
				this.m_enableImageCleanerStartupSettings = value;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00033BA4 File Offset: 0x00032BA4
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x00033BBC File Offset: 0x00032BBC
		public bool DesignTimeRender
		{
			get
			{
				return this.m_DesignTimeRender;
			}
			set
			{
				this.m_DesignTimeRender = value;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00033BC8 File Offset: 0x00032BC8
		// (set) Token: 0x06000D4A RID: 3402 RVA: 0x00033BE0 File Offset: 0x00032BE0
		public virtual string ImageOutputDirectory
		{
			get
			{
				return this.m_strImageOutputDirectory;
			}
			set
			{
				this.m_strImageOutputDirectory = value;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x00033BEC File Offset: 0x00032BEC
		// (set) Token: 0x06000D4C RID: 3404 RVA: 0x00033C04 File Offset: 0x00032C04
		public virtual string HyperlinkTarget
		{
			get
			{
				return this.m_strHyperlinkTarget;
			}
			set
			{
				this.m_strHyperlinkTarget = value;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00033C10 File Offset: 0x00032C10
		// (set) Token: 0x06000D4E RID: 3406 RVA: 0x00033C28 File Offset: 0x00032C28
		public virtual string ImageFilePrefix
		{
			get
			{
				return this.m_strImageFilePrefix;
			}
			set
			{
				this.m_strImageFilePrefix = value;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x00033C34 File Offset: 0x00032C34
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x00033C4C File Offset: 0x00032C4C
		public virtual string GraphDrilldownPrefix
		{
			get
			{
				return this.m_strGraphDrilldownPrefix;
			}
			set
			{
				this.m_strGraphDrilldownPrefix = value;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00033C58 File Offset: 0x00032C58
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x00033C70 File Offset: 0x00032C70
		public virtual string GraphDrilldownSuffix
		{
			get
			{
				return this.m_strGraphDrilldownSuffix;
			}
			set
			{
				this.m_strGraphDrilldownSuffix = value;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x00033C7C File Offset: 0x00032C7C
		// (set) Token: 0x06000D54 RID: 3412 RVA: 0x00033C94 File Offset: 0x00032C94
		public virtual string SubreportDrilldownPrefix
		{
			get
			{
				return this.m_strSubreportDrilldownPrefix;
			}
			set
			{
				this.m_strSubreportDrilldownPrefix = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x00033CA0 File Offset: 0x00032CA0
		// (set) Token: 0x06000D56 RID: 3414 RVA: 0x00033CB8 File Offset: 0x00032CB8
		public virtual string SubreportDrilldownSuffix
		{
			get
			{
				return this.m_strSubreportDrilldownSuffix;
			}
			set
			{
				this.m_strSubreportDrilldownSuffix = value;
			}
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x00033CC4 File Offset: 0x00032CC4
		protected override string AddOnScript(object reportContent)
		{
			string result = null;
			if (this.OutputSchema == HtmlOutputSchema.Html40)
			{
				int num = (int)(10000.0 / (double)CrystalHtmlTextWriter.TwipsToPixels(10000) + 0.5);
				if (this.m_styleSheetManager != null && !this.m_styleSheetManager.FirstStyleSheet)
				{
					return null;
				}
				result = string.Format(this.GetDefaultScript(), new object[]
				{
					this.GraphDrilldownFunctionName,
					this.GraphDrilldownPrefix,
					num.ToString(),
					this.GraphDrilldownSuffix,
					this.ZoomFactor.ToString()
				});
			}
			return result;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00033D84 File Offset: 0x00032D84
		protected internal virtual string GetDefaultScript()
		{
			return "\r\n    <script>\r\n        ie4up=false;\r\n        var agt = navigator.userAgent.toLowerCase();\r\n        var major = parseInt(navigator.appVersion);\r\n        if ((agt.indexOf('msie') != -1) && (major >= 4))\r\n            ie4up = true;\r\n    </script>\r\n    <script language=\"javascript\">\r\n        <!--\r\n        function {0}(event, name, brch, offsetX, offsetY, pageNumber, nextpart) {{\r\n        if (ie4up)\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.offsetX*{2} / {4}\r\n+parseInt(offsetX)) + '-' + (event.offsetY*{2} / {4} +parseInt(offsetY)) +\r\n'&pagenumber=' + pageNumber + '&nextpart=' + nextpart{3}\r\n        else\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.layerX*{2} / {4}\r\n+parseInt(offsetX)) + '-'  + (event.layerY*{2} / {4} +parseInt(offsetY)) +\r\n'&pagenumber=' + pageNumber + '&nextpart=' + nextpart{3}\r\n        }}\r\n        // -->\r\n    </script>";
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00033D9C File Offset: 0x00032D9C
		protected internal virtual string GetDefaultStyle()
		{
			return "\r\n    div.crystalstyle div {position:absolute; z-index:25}\r\n    div.crystalstyle a {text-decoration:none}\r\n    div.crystalstyle a img {border-style:none; border-width:0}\r\n";
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00033DB4 File Offset: 0x00032DB4
		protected override string AddOnStyle(object reportContent)
		{
			string result = null;
			if (this.OutputSchema == HtmlOutputSchema.Html40)
			{
				if (this.m_styleSheetManager == null)
				{
					this.m_styleSheetManager = new StyleSheetManager(3);
				}
				this.m_styleSheetManager.BuildStyleSheet(reportContent);
				CrystalHtmlTextWriter crystalHtmlTextWriter = new CrystalHtmlTextWriter(HtmlOutputSchema.Html40);
				crystalHtmlTextWriter.ZoomFactor = this.ZoomFactor;
				this.m_styleSheetManager.RenderStyleSheet(crystalHtmlTextWriter);
				StringBuilder stringBuilder = new StringBuilder();
				if (this.m_styleSheetManager.FirstStyleSheet)
				{
					stringBuilder.Append("<style>");
					stringBuilder.Append(this.GetDefaultStyle());
					stringBuilder.Append(crystalHtmlTextWriter.ToString());
					stringBuilder.Append("</style>");
					this.m_styleSheetManager.FirstStyleSheet = false;
				}
				else if (crystalHtmlTextWriter.ToString().Length > 0)
				{
					stringBuilder.Append("<style>");
					stringBuilder.Append(crystalHtmlTextWriter.ToString());
					stringBuilder.Append("</style>");
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00033ED4 File Offset: 0x00032ED4
		public virtual FontColorManager FontColorManager
		{
			get
			{
				FontColorManager result;
				if (this.m_styleSheetManager != null)
				{
					result = this.m_styleSheetManager.FontColorManager;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x00033F04 File Offset: 0x00032F04
		public virtual AdornmentManager AdornmentManager
		{
			get
			{
				AdornmentManager result;
				if (this.m_styleSheetManager != null)
				{
					result = this.m_styleSheetManager.AdornmentManager;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00033F34 File Offset: 0x00032F34
		internal static bool IsForReportParts(ReportContentRender topRender)
		{
			return !(topRender is ReportPageRender) || ((ReportPageRender)topRender).IsForReportParts;
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00033F68 File Offset: 0x00032F68
		internal static ReportObjectRender CreateObjectRender(ReportObjectInstance instance, ReportContentRender topRender)
		{
			ReportObjectRender result;
			switch (instance.Kind)
			{
			case ReportObjectInstanceKind.FieldObjectInstance:
			case ReportObjectInstanceKind.FieldInstanceInGridObject:
				return new FieldObjectRender();
			case ReportObjectInstanceKind.NumericFieldObjectInstance:
			case ReportObjectInstanceKind.NumericFieldInstanceInGridObject:
				return new NumericFieldObjectRender();
			case ReportObjectInstanceKind.TextObjectInstance:
			case ReportObjectInstanceKind.TextInstanceInGridObject:
				return new TextObjectRender();
			case ReportObjectInstanceKind.TextFieldObjectInstance:
			case ReportObjectInstanceKind.TextFieldInstanceInGridObject:
				return new TextFieldObjectRender();
			case ReportObjectInstanceKind.SubreportObjectInstance:
				if (topRender.OutputSchema == HtmlOutputSchema.Html40 || topRender.OutputSchema == HtmlOutputSchema.Xhtml)
				{
					if (topRender is ReportPageRender)
					{
						result = new PageSubreportObjectRender();
					}
					else
					{
						result = new SubreportObjectRender();
					}
				}
				else
				{
					result = new SubreportObjectRender32();
				}
				return result;
			case ReportObjectInstanceKind.OleObjectInstance:
			case ReportObjectInstanceKind.BlobFieldObjectInstance:
				return new ImageObjectRender();
			case ReportObjectInstanceKind.ChartObjectInstance:
			case ReportObjectInstanceKind.MapObjectInstance:
			{
				bool flag = instance.HasHyperLink() || instance.HasReportPartBookmark();
				ImageObjectInstance imageObjectInstance = (ImageObjectInstance)instance;
				if (!flag && topRender.EnableDrilldown && imageObjectInstance.canDrillDown() && topRender.OutputSchema == HtmlOutputSchema.Html40)
				{
					if (topRender is ReportPageRender)
					{
						result = new PageGraphObjectRender();
					}
					else if (topRender is ReportPartsRender)
					{
						result = new PartGraphObjectRender();
					}
					else
					{
						result = new GraphObjectRender();
					}
				}
				else
				{
					result = new ImageObjectRender();
				}
				return result;
			}
			case ReportObjectInstanceKind.GridObjectInstance:
				if ((topRender.OutputSchema == HtmlOutputSchema.Html40 || topRender.OutputSchema == HtmlOutputSchema.Xhtml) && topRender is ReportPageRender)
				{
					result = new GridObjectRender();
				}
				else
				{
					result = new GridObjectRender32();
				}
				return result;
			case ReportObjectInstanceKind.OlapGridObjectInstance:
				if ((topRender.OutputSchema == HtmlOutputSchema.Html40 || topRender.OutputSchema == HtmlOutputSchema.Xhtml) && topRender is ReportPageRender)
				{
					result = new OlapGridObjectRender();
				}
				else
				{
					result = new OlapGridObjectRender32();
				}
				return result;
			}
			result = new ReportObjectRender();
			return result;
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x00034160 File Offset: 0x00033160
		// (set) Token: 0x06000D60 RID: 3424 RVA: 0x000341A3 File Offset: 0x000331A3
		internal string GraphDrilldownFunctionName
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

		// Token: 0x06000D61 RID: 3425 RVA: 0x000341B0 File Offset: 0x000331B0
		private string GenerateGraphDrilldownFunctionName()
		{
			string input = "doGraphDrilldown_" + this.PostBackControlID;
			return Regex.Replace(input, ":", "_");
		}

		// Token: 0x040012C6 RID: 4806
		private const string DEFAULT_STYLE = "\r\n    div.crystalstyle div {position:absolute; z-index:25}\r\n    div.crystalstyle a {text-decoration:none}\r\n    div.crystalstyle a img {border-style:none; border-width:0}\r\n";

		// Token: 0x040012C7 RID: 4807
		private const string DEFAULT_SCRIPT = "\r\n    <script>\r\n        ie4up=false;\r\n        var agt = navigator.userAgent.toLowerCase();\r\n        var major = parseInt(navigator.appVersion);\r\n        if ((agt.indexOf('msie') != -1) && (major >= 4))\r\n            ie4up = true;\r\n    </script>\r\n    <script language=\"javascript\">\r\n        <!--\r\n        function {0}(event, name, brch, offsetX, offsetY, pageNumber, nextpart) {{\r\n        if (ie4up)\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.offsetX*{2} / {4}\r\n+parseInt(offsetX)) + '-' + (event.offsetY*{2} / {4} +parseInt(offsetY)) +\r\n'&pagenumber=' + pageNumber + '&nextpart=' + nextpart{3}\r\n        else\r\n            {1}'name=' + name + '&brch=' + brch + '&coord=' + (event.layerX*{2} / {4}\r\n+parseInt(offsetX)) + '-'  + (event.layerY*{2} / {4} +parseInt(offsetY)) +\r\n'&pagenumber=' + pageNumber + '&nextpart=' + nextpart{3}\r\n        }}\r\n        // -->\r\n    </script>";

		// Token: 0x040012C8 RID: 4808
		protected StyleSheetManager m_styleSheetManager = null;

		// Token: 0x040012C9 RID: 4809
		private string m_strHyperlinkTarget = null;

		// Token: 0x040012CA RID: 4810
		private string m_strPostBackControlID = null;

		// Token: 0x040012CB RID: 4811
		private string m_strPostBackFunctionName = null;

		// Token: 0x040012CC RID: 4812
		private string m_strGraphDrilldownPrefix = "alert(";

		// Token: 0x040012CD RID: 4813
		private string m_strGraphDrilldownSuffix = ")";

		// Token: 0x040012CE RID: 4814
		private string m_strSubreportDrilldownPrefix = null;

		// Token: 0x040012CF RID: 4815
		private string m_strSubreportDrilldownSuffix = null;

		// Token: 0x040012D0 RID: 4816
		private string m_strImageOutputDirectory = null;

		// Token: 0x040012D1 RID: 4817
		private string m_strImageFilePrefix = null;

		// Token: 0x040012D2 RID: 4818
		private double m_ZoomFactor = 1.0;

		// Token: 0x040012D3 RID: 4819
		private bool m_DesignTimeRender = false;

		// Token: 0x040012D4 RID: 4820
		private bool m_enableImageCleanerStartupSettings = true;

		// Token: 0x040012D5 RID: 4821
		private PageAdapter m_PageAdapter = null;

		// Token: 0x040012D6 RID: 4822
		private HtmlTextWriter m_PostBackWriter = null;
	}
}
