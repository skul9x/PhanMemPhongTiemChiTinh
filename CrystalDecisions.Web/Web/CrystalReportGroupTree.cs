using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000004 RID: 4
	[ToolboxItem(false)]
	internal class CrystalReportGroupTree : WebControl, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000031CC File Offset: 0x000021CC
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000031E4 File Offset: 0x000021E4
		internal virtual bool DesignTime
		{
			get
			{
				return this.m_bDesignTime;
			}
			set
			{
				this.m_bDesignTime = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000031F0 File Offset: 0x000021F0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00003208 File Offset: 0x00002208
		internal string ImagesFolderUrl
		{
			get
			{
				return this.m_ImagesFolderUrl;
			}
			set
			{
				if (value != null && value.Length > 0)
				{
					if (value.EndsWith("/") || value.EndsWith("\\"))
					{
						this.m_ImagesFolderUrl = value;
					}
					else
					{
						this.m_ImagesFolderUrl = value + "/";
					}
					if (this.m_ImagesFolderUrl.IndexOf('\\') > -1)
					{
						this.m_ImagesFolderUrl = this.m_ImagesFolderUrl.Replace('\\', '/');
					}
				}
				else
				{
					this.m_ImagesFolderUrl = null;
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000032A0 File Offset: 0x000022A0
		private string GetImageUrl(string name)
		{
			string result;
			if (this.DesignTime)
			{
				result = ViewerGlobal.CrystalTempStaticWebFilesFolder + "\\images\\tree\\" + name;
			}
			else
			{
				string str = CultureInfo.InvariantCulture.TextInfo.ToLower(ViewerGlobal.ASPNETClientFolderURL);
				result = str + "/CrystalReportWebFormViewer4/images/tree/" + name;
			}
			return result;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000032F8 File Offset: 0x000022F8
		private Hashtable ImageUrlTable
		{
			get
			{
				if (this.m_imageUrlTable == null)
				{
					this.m_imageUrlTable = new Hashtable(16);
				}
				if (this.m_imageUrlTable.Count == 0)
				{
					this.m_imageUrlTable.Add("beginplus.gif", this.GetImageUrl("beginplus.gif"));
					this.m_imageUrlTable.Add("plus.gif", this.GetImageUrl("plus.gif"));
					this.m_imageUrlTable.Add("lastplus.gif", this.GetImageUrl("lastplus.gif"));
					this.m_imageUrlTable.Add("singleplus.gif", this.GetImageUrl("singleplus.gif"));
					this.m_imageUrlTable.Add("beginminus.gif", this.GetImageUrl("beginminus.gif"));
					this.m_imageUrlTable.Add("minus.gif", this.GetImageUrl("minus.gif"));
					this.m_imageUrlTable.Add("lastminus.gif", this.GetImageUrl("lastminus.gif"));
					this.m_imageUrlTable.Add("singleminus.gif", this.GetImageUrl("singleminus.gif"));
					this.m_imageUrlTable.Add("blankdots.gif", this.GetImageUrl("blankdots.gif"));
					this.m_imageUrlTable.Add("begindots.gif", this.GetImageUrl("begindots.gif"));
					this.m_imageUrlTable.Add("dots.gif", this.GetImageUrl("dots.gif"));
					this.m_imageUrlTable.Add("lastdots.gif", this.GetImageUrl("lastdots.gif"));
					this.m_imageUrlTable.Add("minusbox.gif", this.GetImageUrl("minusbox.gif"));
					this.m_imageUrlTable.Add("plusbox.gif", this.GetImageUrl("plusbox.gif"));
					this.m_imageUrlTable.Add("magnify.gif", this.GetImageUrl("magnify.gif"));
					this.m_imageUrlTable.Add("blank.gif", this.GetImageUrl("blank.gif"));
				}
				return this.m_imageUrlTable;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00003508 File Offset: 0x00002508
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003520 File Offset: 0x00002520
		internal Hashtable StateTable
		{
			get
			{
				return this.m_viewState;
			}
			set
			{
				this.m_viewState = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000036 RID: 54 RVA: 0x0000352C File Offset: 0x0000252C
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00003544 File Offset: 0x00002544
		internal ReportAgent ReportAgent
		{
			get
			{
				return this.m_ReportAgent;
			}
			set
			{
				this.m_ReportAgent = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00003550 File Offset: 0x00002550
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00003568 File Offset: 0x00002568
		internal GroupTreeStyle CustomStyle
		{
			get
			{
				return this.m_style;
			}
			set
			{
				this.m_style = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00003574 File Offset: 0x00002574
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000358C File Offset: 0x0000258C
		internal virtual string DisplayGroupPath
		{
			get
			{
				return this.m_sDisplayGroupPath;
			}
			set
			{
				this.m_sDisplayGroupPath = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00003598 File Offset: 0x00002598
		// (set) Token: 0x0600003D RID: 61 RVA: 0x000035B0 File Offset: 0x000025B0
		internal virtual Unit Top
		{
			get
			{
				return this.m_Top;
			}
			set
			{
				this.m_Top = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000035BC File Offset: 0x000025BC
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000035D4 File Offset: 0x000025D4
		internal virtual Unit Left
		{
			get
			{
				return this.m_Left;
			}
			set
			{
				this.m_Left = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000035E0 File Offset: 0x000025E0
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003607 File Offset: 0x00002607
		internal DrillEventHandler DrillDown
		{
			get
			{
				return (DrillEventHandler)base.Events[CrystalReportGroupTree.EventDrillDown];
			}
			set
			{
				base.Events[CrystalReportGroupTree.EventDrillDown] = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000361C File Offset: 0x0000261C
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00003643 File Offset: 0x00002643
		internal NavigateEventHandler Navigate
		{
			get
			{
				return (NavigateEventHandler)base.Events[CrystalReportGroupTree.EventNavigate];
			}
			set
			{
				base.Events[CrystalReportGroupTree.EventNavigate] = value;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003658 File Offset: 0x00002658
		internal CrystalReportGroupTree(ReportAgent reportAgent)
		{
			this.m_ReportAgent = reportAgent;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000036C8 File Offset: 0x000026C8
		protected override void LoadViewState(object viewState)
		{
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				if (hashtable.ContainsKey(CrystalReportGroupTree.VS_DISPLAY_GROUP_PATH))
				{
					this.DisplayGroupPath = (string)hashtable[CrystalReportGroupTree.VS_DISPLAY_GROUP_PATH];
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003710 File Offset: 0x00002710
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null)
			{
				Hashtable hashtable = ViewerGlobal.ParseArgument(this.Context, eventArgument);
				if (hashtable.ContainsKey("grp"))
				{
					this.OnGroupTreeNavigateInternal(hashtable);
				}
				else if (hashtable.ContainsKey("brch"))
				{
					this.OnGroupTreeDrillDownInternal(hashtable);
				}
				else if (hashtable.ContainsKey("grow"))
				{
					this.OnGroupTreeGrowInternal(hashtable);
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003790 File Offset: 0x00002790
		protected override object SaveViewState()
		{
			if (this.StateTable == null)
			{
				this.StateTable = new Hashtable();
			}
			if ((this.DisplayGroupPath != null && !this.DisplayGroupPath.Equals(string.Empty)) || this.StateTable.Contains(CrystalReportGroupTree.VS_DISPLAY_GROUP_PATH))
			{
				this.StateTable[CrystalReportGroupTree.VS_DISPLAY_GROUP_PATH] = SharedUtils.Encode(this.DisplayGroupPath);
			}
			return (this.StateTable.Count > 0) ? this.StateTable : null;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003828 File Offset: 0x00002828
		private string getGroupTreeImagePrefix()
		{
			string result;
			if (this.ImagesFolderUrl != null && this.ImagesFolderUrl.Length > 0)
			{
				result = this.ImagesFolderUrl;
			}
			else
			{
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003868 File Offset: 0x00002868
		protected override void Render(HtmlTextWriter output)
		{
			HtmlTextWriter htmlTextWriter = output;
			StringWriter stringWriter = null;
			if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
			{
				stringWriter = new StringWriter();
				htmlTextWriter = new HtmlTextWriter(stringWriter);
			}
			htmlTextWriter.WriteLine("<A NAME=\"tree\"></A>");
			this.CustomStyle.ImageUrlTable = this.ImageUrlTable;
			string groupTreeImagePrefix = base.ResolveClientUrl(this.getGroupTreeImagePrefix());
			HtmlContent htmlContent = this.m_ReportAgent.RenderTotaller(this.GetPostBackPrefix(), this.CustomStyle, groupTreeImagePrefix);
			if (htmlContent.Body.Length > 0)
			{
				htmlTextWriter.AddStyleAttribute("position", "absolute");
				htmlTextWriter.AddStyleAttribute("top", this.Top.ToString());
				htmlTextWriter.AddStyleAttribute("left", this.Left.ToString());
				htmlTextWriter.AddStyleAttribute("height", this.Height.ToString());
				htmlTextWriter.AddStyleAttribute("width", this.Width.ToString());
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				base.ApplyStyle(this.CustomStyle);
				this.AddAttributesToRender(htmlTextWriter);
				if (base.ControlStyle.CssClass == null || base.ControlStyle.CssClass.Length == 0)
				{
					htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Class, "crgrptr");
				}
				htmlTextWriter.AddStyleAttribute("overflow", "auto");
				htmlTextWriter.AddStyleAttribute("height", "100%");
				htmlTextWriter.AddStyleAttribute("width", this.Width.ToString());
				htmlTextWriter.AddAttribute(HtmlTextWriterAttribute.Dir, "ltr");
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
				if (htmlContent.Style.Length > 0)
				{
					htmlTextWriter.WriteLine(htmlContent.Style);
				}
				if (htmlContent.Script.Length > 0)
				{
					htmlTextWriter.WriteLine(htmlContent.Script);
				}
				htmlTextWriter.WriteLine(htmlContent.Body);
				htmlTextWriter.RenderEndTag();
				htmlTextWriter.RenderEndTag();
			}
			if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
			{
				output.Write(stringWriter.GetStringBuilder().ToString());
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003ADC File Offset: 0x00002ADC
		internal virtual void FireDrillDownEvent(DrillEventArgs e)
		{
			DrillEventHandler drillEventHandler = (DrillEventHandler)base.Events[CrystalReportGroupTree.EventDrillDown];
			if (drillEventHandler != null)
			{
				drillEventHandler(this, e);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003B14 File Offset: 0x00002B14
		internal virtual void FireNavigateEvent(NavigateEventArgs e)
		{
			NavigateEventHandler navigateEventHandler = (NavigateEventHandler)base.Events[CrystalReportGroupTree.EventNavigate];
			if (navigateEventHandler != null)
			{
				navigateEventHandler(this, e);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003B4C File Offset: 0x00002B4C
		internal virtual void OnGroupTreeDrillDownInternal(Hashtable argumentTable)
		{
			string sValue = (string)argumentTable["brch"];
			TotallerNodeID totallerNodeID = new TotallerNodeID();
			totallerNodeID.GroupPath = ViewerGlobal.ConvertStringToIntArray(sValue);
			totallerNodeID.GroupLevel = (short)totallerNodeID.GroupPath.Length;
			if (argumentTable.ContainsKey("drillname"))
			{
				totallerNodeID.GroupName = (string)argumentTable["drillname"];
			}
			else
			{
				totallerNodeID.GroupName = string.Empty;
			}
			DrillEventArgs drillEventArgs = new DrillEventArgs(this.m_ReportAgent.PageRequestContext.ViewContext, totallerNodeID);
			this.FireDrillDownEvent(drillEventArgs);
			if (!drillEventArgs.Handled)
			{
				if (this.m_ReportAgent.PageRequestContext.ViewContext == null)
				{
					this.m_ReportAgent.PageRequestContext.ViewContext = new TotallerNodeID();
				}
				this.m_ReportAgent.PageRequestContext.ViewContext.GroupLevel = drillEventArgs.NewGroupLevel;
				this.m_ReportAgent.PageRequestContext.ViewContext.GroupName = drillEventArgs.NewGroupName;
				this.m_ReportAgent.PageRequestContext.ViewContext.GroupPath = ViewerGlobal.ConvertStringToIntArray(drillEventArgs.NewGroupPath);
				this.m_ReportAgent.PageRequestContext.ViewContext.GroupNamePath = drillEventArgs.NewGroupNamePath;
				this.m_ReportAgent.PageRequestContext.PageNumber = 1;
				this.DisplayGroupPath = string.Empty;
				this.m_ReportAgent.ResetLastPageNumber();
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003CC4 File Offset: 0x00002CC4
		internal virtual void OnGroupTreeNavigateInternal(Hashtable argumentTable)
		{
			string text = (string)argumentTable["grp"];
			int[] groupPath = ViewerGlobal.ConvertStringToIntArray(text);
			PageRequestContext pageRequestContext;
			try
			{
				pageRequestContext = this.m_ReportAgent.FindGroup(groupPath);
			}
			catch (InvalidArgumentException)
			{
				return;
			}
			string value = string.Empty;
			if (argumentTable.ContainsKey("drillname"))
			{
				value = (string)argumentTable["drillname"];
			}
			HighlightContent highlightContent = new HighlightContent();
			highlightContent.DataContext = text;
			highlightContent.Value = value;
			if (this.m_ReportAgent != null)
			{
				this.m_ReportAgent.Highlight = highlightContent;
			}
			NavigateEventArgs navigateEventArgs = new NavigateEventArgs(this.m_ReportAgent.PageRequestContext.PageNumber, pageRequestContext.PageNumber, text);
			this.FireNavigateEvent(navigateEventArgs);
			if (!navigateEventArgs.Handled)
			{
				this.m_ReportAgent.PageRequestContext.PageNumber = navigateEventArgs.NewPageNumber;
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003DC4 File Offset: 0x00002DC4
		internal virtual void OnGroupTreeGrowInternal(Hashtable argumentTable)
		{
			this.DisplayGroupPath = (string)argumentTable["grow"];
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003DE0 File Offset: 0x00002DE0
		protected virtual string GetPostBackPrefix()
		{
			return ViewerGlobal.GetPostBackPrefix(this);
		}

		// Token: 0x0400007C RID: 124
		private const int DEFAULT_NUM_IMAGES = 16;

		// Token: 0x0400007D RID: 125
		protected static readonly object EventDrillDown = new object();

		// Token: 0x0400007E RID: 126
		protected static readonly object EventNavigate = new object();

		// Token: 0x0400007F RID: 127
		private static readonly string VS_DISPLAY_GROUP_PATH = "dgp";

		// Token: 0x04000080 RID: 128
		protected string m_sDisplayGroupPath = string.Empty;

		// Token: 0x04000081 RID: 129
		protected ReportAgent m_ReportAgent = null;

		// Token: 0x04000082 RID: 130
		protected Unit m_Top = new Unit(0);

		// Token: 0x04000083 RID: 131
		protected Unit m_Left = new Unit(0);

		// Token: 0x04000084 RID: 132
		protected GroupTreeStyle m_style = new GroupTreeStyle();

		// Token: 0x04000085 RID: 133
		private bool m_bDesignTime = false;

		// Token: 0x04000086 RID: 134
		private string m_ImagesFolderUrl = null;

		// Token: 0x04000087 RID: 135
		private Hashtable m_imageUrlTable = null;

		// Token: 0x04000088 RID: 136
		private Hashtable m_viewState = null;
	}
}
