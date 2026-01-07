using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000019 RID: 25
	[ToolboxItem(false)]
	internal class ViewerToolbar : WebControl, INamingContainer
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005298 File Offset: 0x00004298
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000052B0 File Offset: 0x000042B0
		internal ToolbarStyle CustomStyle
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000052BC File Offset: 0x000042BC
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000052D4 File Offset: 0x000042D4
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

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000536C File Offset: 0x0000436C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00005384 File Offset: 0x00004384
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

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005390 File Offset: 0x00004390
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x000053A8 File Offset: 0x000043A8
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000053B4 File Offset: 0x000043B4
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x000053CC File Offset: 0x000043CC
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

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000053D8 File Offset: 0x000043D8
		// (set) Token: 0x060000DA RID: 218 RVA: 0x000053F0 File Offset: 0x000043F0
		internal bool AllowContentOverflow
		{
			get
			{
				return this.m_bAllowContentOverflow;
			}
			set
			{
				this.m_bAllowContentOverflow = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000053FC File Offset: 0x000043FC
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00005414 File Offset: 0x00004414
		internal virtual bool SeparatePages
		{
			get
			{
				return this.m_bSeparatePages;
			}
			set
			{
				this.m_bSeparatePages = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00005420 File Offset: 0x00004420
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00005442 File Offset: 0x00004442
		internal virtual bool HasPageNavigationButtons
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.PageNavigationMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.PageNavigationMask] = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00005458 File Offset: 0x00004458
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x0000547A File Offset: 0x0000447A
		internal virtual bool HasGotoPageButton
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.GotoPageMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.GotoPageMask] = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005490 File Offset: 0x00004490
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x000054B2 File Offset: 0x000044B2
		internal virtual bool HasSearchButton
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.SearchMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.SearchMask] = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000054C8 File Offset: 0x000044C8
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000054EA File Offset: 0x000044EA
		internal virtual bool HasZoomList
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.ZoomListMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.ZoomListMask] = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00005500 File Offset: 0x00004500
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00005522 File Offset: 0x00004522
		internal virtual bool HasDrillUpButton
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.DrillUpMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.DrillUpMask] = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00005538 File Offset: 0x00004538
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000555A File Offset: 0x0000455A
		internal virtual bool HasRefreshButton
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.RefreshMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.RefreshMask] = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00005570 File Offset: 0x00004570
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00005594 File Offset: 0x00004594
		internal virtual bool EnableRefreshButton
		{
			get
			{
				this.EnsureChildControls();
				return this.m_RefreshButton.Enabled;
			}
			set
			{
				this.EnsureChildControls();
				this.m_RefreshButton.Enabled = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000055AC File Offset: 0x000045AC
		// (set) Token: 0x060000EC RID: 236 RVA: 0x000055CE File Offset: 0x000045CE
		internal virtual bool HasToggleGroupTreeButton
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.GroupTreeMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.GroupTreeMask] = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000055E4 File Offset: 0x000045E4
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00005606 File Offset: 0x00004606
		internal virtual bool HasExportButton
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.ExportMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.ExportMask] = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000EF RID: 239 RVA: 0x0000561C File Offset: 0x0000461C
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x0000563E File Offset: 0x0000463E
		internal virtual bool HasPrintButton
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.PrintMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.PrintMask] = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00005654 File Offset: 0x00004654
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00005676 File Offset: 0x00004676
		internal virtual bool HasCrystalLogo
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.LogoMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.LogoMask] = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x0000568C File Offset: 0x0000468C
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000056AE File Offset: 0x000046AE
		internal virtual bool HasViewList
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.ViewListMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.ViewListMask] = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000056C4 File Offset: 0x000046C4
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000056E6 File Offset: 0x000046E6
		internal virtual bool ShowGroupTree
		{
			get
			{
				return this.m_ButtonState[ViewerToolbar.GroupTreeStateMask];
			}
			set
			{
				this.m_ButtonState[ViewerToolbar.GroupTreeStateMask] = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000056FC File Offset: 0x000046FC
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000057BC File Offset: 0x000047BC
		internal virtual int GotoPageN
		{
			get
			{
				int result;
				if (!this.isNumericValue(this.m_GotoPageTextBox.Text) || this.m_GotoPageTextBox.Text.Length <= 0)
				{
					result = -1;
				}
				else
				{
					int num;
					if (double.Parse(this.m_GotoPageTextBox.Text) >= 2147483647.0)
					{
						num = 2147483646;
					}
					else
					{
						num = int.Parse(this.m_GotoPageTextBox.Text);
					}
					if (num <= 0)
					{
						result = -1;
					}
					else
					{
						if (this.m_ReportAgent.IsLastPageNumberKnown())
						{
							if (num > this.m_ReportAgent.LastPageNumber)
							{
								num = this.m_ReportAgent.LastPageNumber;
							}
						}
						result = num;
					}
				}
				return result;
			}
			set
			{
				string text = value.ToString();
				if (this.m_GotoPageTextBox != null && this.isNumericValue(text))
				{
					this.m_GotoPageTextBox.Text = text;
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000057F8 File Offset: 0x000047F8
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00005810 File Offset: 0x00004810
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000581C File Offset: 0x0000481C
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00005834 File Offset: 0x00004834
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00005840 File Offset: 0x00004840
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00005858 File Offset: 0x00004858
		internal virtual string ExportType
		{
			get
			{
				return this.m_strExportType;
			}
			set
			{
				this.m_strExportType = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00005864 File Offset: 0x00004864
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0000588B File Offset: 0x0000488B
		internal NavigateEventHandler Navigate
		{
			get
			{
				return (NavigateEventHandler)base.Events[ViewerToolbar.EventNavigate];
			}
			set
			{
				base.Events[ViewerToolbar.EventNavigate] = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000058A0 File Offset: 0x000048A0
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000058C7 File Offset: 0x000048C7
		internal SearchEventHandler Search
		{
			get
			{
				return (SearchEventHandler)base.Events[ViewerToolbar.EventSearch];
			}
			set
			{
				base.Events[ViewerToolbar.EventSearch] = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000058DC File Offset: 0x000048DC
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00005903 File Offset: 0x00004903
		internal ZoomEventHandler Zoom
		{
			get
			{
				return (ZoomEventHandler)base.Events[ViewerToolbar.EventZoom];
			}
			set
			{
				base.Events[ViewerToolbar.EventZoom] = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005918 File Offset: 0x00004918
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000593F File Offset: 0x0000493F
		internal DrillEventHandler DrillUp
		{
			get
			{
				return (DrillEventHandler)base.Events[ViewerToolbar.EventDrillUp];
			}
			set
			{
				base.Events[ViewerToolbar.EventDrillUp] = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00005954 File Offset: 0x00004954
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000597B File Offset: 0x0000497B
		internal RefreshEventHandler Refresh
		{
			get
			{
				return (RefreshEventHandler)base.Events[ViewerToolbar.EventRefresh];
			}
			set
			{
				base.Events[ViewerToolbar.EventRefresh] = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00005990 File Offset: 0x00004990
		// (set) Token: 0x0600010A RID: 266 RVA: 0x000059A8 File Offset: 0x000049A8
		internal string CssFilename
		{
			get
			{
				return this.m_css;
			}
			set
			{
				this.m_css = value;
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000059B4 File Offset: 0x000049B4
		internal ViewerToolbar(ReportAgent reportAgent)
		{
			this.m_ReportAgent = reportAgent;
			this.m_ButtonState[ViewerToolbar.RefreshMask] = false;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005AF8 File Offset: 0x00004AF8
		protected override void LoadViewState(object viewState)
		{
			if (viewState != null)
			{
				this.StateTable = (Hashtable)viewState;
				this.m_ButtonState = new BitVector32((int)this.StateTable[ViewerToolbar.VS_BUTTON_STATE]);
				if (this.StateTable.Contains(ViewerToolbar.VS_INITIAL_SEARCH_PAGE_NUMBER))
				{
					this.m_initialSearchPageNumber = (int)this.StateTable[ViewerToolbar.VS_INITIAL_SEARCH_PAGE_NUMBER];
				}
				if (this.StateTable.Contains(ViewerToolbar.VS_SEARCH_HAS_WRAPPED))
				{
					this.m_searchHasWrapped = (bool)this.StateTable[ViewerToolbar.VS_SEARCH_HAS_WRAPPED];
				}
				if (this.StateTable.Contains(ViewerToolbar.VS_PREV_SEARCH_TEXT))
				{
					this.m_searchText = (string)this.StateTable[ViewerToolbar.VS_PREV_SEARCH_TEXT];
				}
				if (this.StateTable.Contains(ViewerToolbar.VS_CUSTOM_ZOOM))
				{
					this.customZoomFactorItemIndex = (int)this.StateTable[ViewerToolbar.VS_CUSTOM_ZOOM];
				}
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005C08 File Offset: 0x00004C08
		private string getToolbarImagePrefix()
		{
			string result;
			if (this.ImagesFolderUrl != null && this.ImagesFolderUrl.Length > 0)
			{
				result = this.ImagesFolderUrl;
			}
			else if (this.DesignTime)
			{
				result = ViewerGlobal.CrystalTempStaticWebFilesFolder + "\\images\\toolbar\\";
			}
			else
			{
				result = "/CrystalReportWebFormViewer4/images/toolbar/";
			}
			return result;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005C68 File Offset: 0x00004C68
		private string getToolbarImageURL(string imageName)
		{
			string toolbarImagePrefix = this.getToolbarImagePrefix();
			string result;
			if (!this.DesignTime && toolbarImagePrefix.CompareTo("/CrystalReportWebFormViewer4/images/toolbar/") == 0)
			{
				string str = CultureInfo.InvariantCulture.TextInfo.ToLower(ViewerGlobal.ASPNETClientFolderURL);
				result = str + toolbarImagePrefix + imageName;
			}
			else
			{
				result = toolbarImagePrefix + imageName;
			}
			return result;
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005CCC File Offset: 0x00004CCC
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			int num = 0;
			this.m_ExportButton = new ToolbarButton();
			this.m_ExportButton.ImageUrl = this.getToolbarImageURL("export.gif");
			this.m_ExportButton.ImageOverUrl = this.getToolbarImageURL("export_over.gif");
			this.m_ExportButton.Width = new Unit(22);
			this.m_ExportButton.Height = new Unit(22);
			this.m_ExportButton.TabIndex = this.TabIndex;
			this.m_ExportButton.CommandName = "Export";
			this.m_ExportButton.ToolTip = ViewerSys.GetString("ID_Export");
			this.m_ExportButton.EnableViewState = false;
			this.Controls.AddAt(num, this.m_ExportButton);
			this.m_PrintButton = new ToolbarButton();
			this.m_PrintButton.ImageUrl = this.getToolbarImageURL("print.gif");
			this.m_PrintButton.ImageOverUrl = this.getToolbarImageURL("print_over.gif");
			this.m_PrintButton.Width = new Unit(22);
			this.m_PrintButton.Height = new Unit(22);
			this.m_PrintButton.TabIndex = this.TabIndex;
			this.m_PrintButton.CommandName = "Print";
			this.m_PrintButton.ToolTip = ViewerSys.GetString("ID_Print");
			this.m_PrintButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_PrintButton);
			this.m_RefreshButton = new ToolbarButton();
			this.m_RefreshButton.ImageUrl = this.getToolbarImageURL("refresh.gif");
			this.m_RefreshButton.ImageOverUrl = this.getToolbarImageURL("refresh_over.gif");
			this.m_RefreshButton.Width = new Unit(22);
			this.m_RefreshButton.Height = new Unit(22);
			this.m_RefreshButton.TabIndex = this.TabIndex;
			this.m_RefreshButton.CommandName = "Refresh";
			this.m_RefreshButton.ToolTip = ViewerSys.GetString("ID_Refresh");
			this.m_RefreshButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_RefreshButton);
			this.m_ShowGroupTreeButton = new ToolbarButton();
			this.m_ShowGroupTreeButton.ImageUrl = this.getToolbarImageURL("grouptree.gif");
			this.m_ShowGroupTreeButton.ImageOverUrl = this.getToolbarImageURL("grouptree_over.gif");
			this.m_ShowGroupTreeButton.Width = new Unit(22);
			this.m_ShowGroupTreeButton.Height = new Unit(22);
			this.m_ShowGroupTreeButton.TabIndex = this.TabIndex;
			this.m_ShowGroupTreeButton.CommandName = "ShowGroupTree";
			this.m_ShowGroupTreeButton.ToolTip = ViewerSys.GetString("ID_ShowGroupTree");
			this.m_ShowGroupTreeButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_ShowGroupTreeButton);
			this.m_FirstButton = new ToolbarButton();
			this.m_FirstButton.ImageUrl = this.getToolbarImageURL("first.gif");
			this.m_FirstButton.ImageOverUrl = this.getToolbarImageURL("first_over.gif");
			this.m_FirstButton.Width = new Unit(22);
			this.m_FirstButton.Height = new Unit(22);
			this.m_FirstButton.TabIndex = this.TabIndex;
			this.m_FirstButton.CommandName = "Page";
			this.m_FirstButton.CommandArgument = "First";
			this.m_FirstButton.ToolTip = ViewerSys.GetString("ID_FirstPage");
			this.m_FirstButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_FirstButton);
			this.m_PrevButton = new ToolbarButton();
			this.m_PrevButton.ImageUrl = this.getToolbarImageURL("prev.gif");
			this.m_PrevButton.ImageOverUrl = this.getToolbarImageURL("prev_over.gif");
			this.m_PrevButton.Width = new Unit(22);
			this.m_PrevButton.Height = new Unit(22);
			this.m_PrevButton.TabIndex = this.TabIndex;
			this.m_PrevButton.CommandName = "Page";
			this.m_PrevButton.CommandArgument = "Prev";
			this.m_PrevButton.ToolTip = ViewerSys.GetString("ID_PrevPage");
			this.m_PrevButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_PrevButton);
			this.m_NextButton = new ToolbarButton();
			this.m_NextButton.ImageUrl = this.getToolbarImageURL("next.gif");
			this.m_NextButton.ImageOverUrl = this.getToolbarImageURL("next_over.gif");
			this.m_NextButton.Width = new Unit(22);
			this.m_NextButton.Height = new Unit(22);
			this.m_NextButton.TabIndex = this.TabIndex;
			this.m_NextButton.CommandName = "Page";
			this.m_NextButton.CommandArgument = "Next";
			this.m_NextButton.ToolTip = ViewerSys.GetString("ID_NextPage");
			this.m_NextButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_NextButton);
			this.m_LastButton = new ToolbarButton();
			this.m_LastButton.ImageUrl = this.getToolbarImageURL("last.gif");
			this.m_LastButton.ImageOverUrl = this.getToolbarImageURL("last_over.gif");
			this.m_LastButton.Width = new Unit(22);
			this.m_LastButton.Height = new Unit(22);
			this.m_LastButton.TabIndex = this.TabIndex;
			this.m_LastButton.CommandName = "Page";
			this.m_LastButton.CommandArgument = "Last";
			this.m_LastButton.ToolTip = ViewerSys.GetString("ID_LastPage");
			this.m_LastButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_LastButton);
			this.m_PageRangeText = new Label();
			this.m_PageRangeText.Width = new Unit(60);
			this.m_PageRangeText.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_PageRangeText);
			this.m_GotoPageTextBox = new TextBox();
			this.m_GotoPageTextBox.Width = new Unit(40);
			this.m_GotoPageTextBox.Height = new Unit(16);
			this.m_GotoPageTextBox.TabIndex = this.TabIndex;
			this.m_GotoPageTextBox.ToolTip = ViewerSys.GetString("ID_GotoPage");
			this.m_GotoPageTextBox.EnableViewState = false;
			this.m_GotoPageTextBox.CssClass = "crtoolbartextbox";
			this.Controls.AddAt(++num, this.m_GotoPageTextBox);
			this.m_GotoPageButton = new ToolbarButton();
			this.m_GotoPageButton.ImageUrl = this.getToolbarImageURL("gotopage.gif");
			this.m_GotoPageButton.ImageOverUrl = this.getToolbarImageURL("gotopage_over.gif");
			this.m_GotoPageButton.Width = new Unit(22);
			this.m_GotoPageButton.Height = new Unit(22);
			this.m_GotoPageButton.TabIndex = this.TabIndex;
			this.m_GotoPageButton.CommandName = "Page";
			this.m_GotoPageButton.CommandArgument = "Goto";
			this.m_GotoPageButton.ToolTip = ViewerSys.GetString("ID_GotoPage");
			this.m_GotoPageButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_GotoPageButton);
			ViewerToolbar.LinkTextBoxToButton(this.m_GotoPageTextBox, this.m_GotoPageButton);
			this.AddViewList(++num);
			this.m_DrillUpButton = new ToolbarButton();
			this.m_DrillUpButton.ImageUrl = this.getToolbarImageURL("up.gif");
			this.m_DrillUpButton.ImageOverUrl = this.getToolbarImageURL("up_over.gif");
			this.m_DrillUpButton.Width = new Unit(22);
			this.m_DrillUpButton.Height = new Unit(22);
			this.m_DrillUpButton.TabIndex = this.TabIndex;
			this.m_DrillUpButton.CommandName = "Up";
			this.m_DrillUpButton.ToolTip = ViewerSys.GetString("ID_Up");
			this.m_DrillUpButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_DrillUpButton);
			this.m_SearchTextBox = new TextBox();
			this.m_SearchTextBox.Width = new Unit(95);
			this.m_SearchTextBox.Height = new Unit(16);
			this.m_SearchTextBox.TabIndex = this.TabIndex;
			this.m_SearchTextBox.ToolTip = ViewerSys.GetString("ID_Search");
			this.m_SearchTextBox.CssClass = "crtoolbartextbox";
			this.Controls.AddAt(++num, this.m_SearchTextBox);
			this.m_SearchButton = new ToolbarButton();
			this.m_SearchButton.ImageUrl = this.getToolbarImageURL("search.gif");
			this.m_SearchButton.ImageOverUrl = this.getToolbarImageURL("search_over.gif");
			this.m_SearchButton.Width = new Unit(22);
			this.m_SearchButton.Height = new Unit(22);
			this.m_SearchButton.TabIndex = this.TabIndex;
			this.m_SearchButton.CommandName = "Search";
			this.m_SearchButton.ToolTip = ViewerSys.GetString("ID_Search");
			this.m_SearchButton.EnableViewState = false;
			this.Controls.AddAt(++num, this.m_SearchButton);
			ViewerToolbar.LinkTextBoxToButton(this.m_SearchTextBox, this.m_SearchButton);
			this.AddZoomControl(++num);
			this.m_CrystalImage = new HyperLink();
			this.m_CrystalImage.ImageUrl = this.getToolbarImageURL("crlogo.gif");
			this.m_CrystalImage.Width = new Unit(78);
			this.m_CrystalImage.Height = new Unit(22);
			this.m_CrystalImage.TabIndex = this.TabIndex;
			this.m_CrystalImage.ToolTip = ViewerSys.GetString("ID_PoweredByCrystal");
			this.m_CrystalImage.NavigateUrl = "http://www.businessobjects.com/";
			this.m_CrystalImage.EnableViewState = false;
			this.Controls.AddAt(num + 1, this.m_CrystalImage);
			int count = this.Controls.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.Controls[i] is WebControl)
				{
					WebControl webControl = (WebControl)this.Controls[i];
					this.m_tooltipArrayList.Add(webControl.ToolTip);
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000067E0 File Offset: 0x000057E0
		private void AddViewList(int index)
		{
			this.m_ViewList = new DropDownList();
			if (this.m_bDesignTime)
			{
				this.m_ViewList.Width = new Unit(95);
			}
			this.m_ViewList.Height = new Unit(22);
			this.m_ViewList.TabIndex = this.TabIndex;
			this.m_ViewList.SelectedIndexChanged += this.OnViewSelectionChanged;
			this.m_ViewList.ToolTip = ViewerSys.GetString("ID_ViewList");
			this.m_ViewList.AutoPostBack = true;
			this.m_ViewList.CssClass = "crtoolbarlist";
			this.Controls.AddAt(index, this.m_ViewList);
			this.AddCurrentViewToViewList();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000068A8 File Offset: 0x000058A8
		internal void AddCurrentViewToViewList()
		{
			this.EnsureChildControls();
			string viewItemName = this.getViewItemName(this.m_ReportAgent.PageRequestContext);
			string itemValue = this.m_ReportAgent.RequestContextToString();
			this.AddDistinctViewItem(this.m_ViewList.Items, viewItemName, itemValue, this.m_ReportAgent.PageRequestContext);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000068FC File Offset: 0x000058FC
		private string getViewItemName(PageRequestContext req)
		{
			string result;
			if (req == null)
			{
				result = null;
			}
			else if (req.ViewContext == null && req.SubreportContext == null)
			{
				result = ViewerSys.GetString("ID_MainReport");
			}
			else
			{
				string text = null;
				if (req.SubreportContext != null)
				{
					text = req.SubreportContext.SubreportName;
				}
				if (text != null || text == string.Empty)
				{
					if (req.ViewContext != null)
					{
						text += ".";
						text += this.getNodeIdName(req.ViewContext);
					}
				}
				else if (req.ViewContext != null)
				{
					text = this.getNodeIdName(req.ViewContext);
				}
				result = text;
			}
			return result;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000069D0 File Offset: 0x000059D0
		private string getNodeIdName(TotallerNodeID id)
		{
			string result = null;
			if (id != null)
			{
				if (id.GroupName != null && !(id.GroupName == string.Empty))
				{
					result = id.GroupName;
				}
				else if (id.GroupNamePath != null && !(id.GroupNamePath == string.Empty))
				{
					result = id.GroupNamePath;
				}
				else if (id.GroupPath != null)
				{
					result = ViewerGlobal.ConvertGroupPathToString(id.GroupPath);
				}
			}
			return result;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00006A60 File Offset: 0x00005A60
		private void AddDistinctViewItem(ListItemCollection col, string itemName, string itemValue, PageRequestContext reqContext)
		{
			ListItem listItem = col.FindByText(itemName);
			if (listItem == null)
			{
				int num = this.findViewIndex(reqContext);
				if (num < 0)
				{
					ListItem item = new ListItem(itemName, itemValue);
					col.Add(item);
				}
				else if (col[num].Text.EndsWith(ViewerSys.GetString("ID_UnknownView")))
				{
					col[num].Text = itemName;
				}
			}
			else
			{
				listItem.Value = itemValue;
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00006AEC File Offset: 0x00005AEC
		private void AddZoomControl(int index)
		{
			this.m_ZoomList = new DropDownList();
			this.m_ZoomList.Height = new Unit(22);
			this.m_ZoomList.TabIndex = this.TabIndex;
			this.m_ZoomList.SelectedIndexChanged += this.OnZoomSelectionChanged;
			this.m_ZoomList.ToolTip = ViewerSys.GetString("ID_Zoom");
			this.m_ZoomList.AutoPostBack = true;
			this.m_ZoomList.EnableViewState = false;
			this.m_ZoomList.CssClass = "crtoolbarlist";
			this.Controls.AddAt(index, this.m_ZoomList);
			ListItemCollection items = this.m_ZoomList.Items;
			this.AppendDistinctZoomItem(items, 25);
			this.AppendDistinctZoomItem(items, 50);
			this.AppendDistinctZoomItem(items, 75);
			this.AppendDistinctZoomItem(items, 100);
			this.AppendDistinctZoomItem(items, 125);
			this.AppendDistinctZoomItem(items, 150);
			this.AppendDistinctZoomItem(items, 200);
			this.AppendDistinctZoomItem(items, 300);
			this.AppendDistinctZoomItem(items, 400);
			this.m_ZoomList.SelectedIndex = 3;
			if (this.Parent != null && this.Parent is CrystalReportViewer)
			{
				int pageZoomFactor = ((CrystalReportViewer)this.Parent).PageZoomFactor;
				this.UpdateZoomListSelection(pageZoomFactor);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006C54 File Offset: 0x00005C54
		private bool AppendDistinctZoomItem(ListItemCollection items, int zoomfactor)
		{
			ListItem item = new ListItem(zoomfactor.ToString() + "%", zoomfactor.ToString());
			bool result;
			if (!items.Contains(item))
			{
				items.Add(item);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006CA0 File Offset: 0x00005CA0
		private int AddDistinctZoomItem(ListItemCollection items, int zoomfactor)
		{
			ListItem item = new ListItem(zoomfactor.ToString() + "%", zoomfactor.ToString());
			int num = items.IndexOf(item);
			if (num < 0)
			{
				int count = items.Count;
				for (int i = 0; i < count; i++)
				{
					if (int.Parse(items[i].Value) > zoomfactor)
					{
						items.Insert(i, item);
						num = i;
						break;
					}
				}
				if (num < 0)
				{
					num = items.Count;
					items.Add(item);
				}
			}
			return num;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006D50 File Offset: 0x00005D50
		internal void UpdateZoomListSelection(int zf)
		{
			if (this.m_ZoomList != null)
			{
				ListItemCollection items = this.m_ZoomList.Items;
				ListItem item = new ListItem(zf.ToString() + "%", zf.ToString());
				int num = items.IndexOf(item);
				if (num > 0)
				{
					this.m_ZoomList.SelectedIndex = num;
				}
				else
				{
					if (items.Count > this.customZoomFactorItemIndex + 1 && this.customZoomFactorItemIndex >= 0)
					{
						items.RemoveAt(this.customZoomFactorItemIndex);
					}
					this.customZoomFactorItemIndex = this.AddDistinctZoomItem(items, zf);
					if (this.customZoomFactorItemIndex >= 0)
					{
						this.m_ZoomList.SelectedIndex = this.customZoomFactorItemIndex;
					}
					else
					{
						this.m_ZoomList.SelectedIndex = 3;
					}
				}
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006E2C File Offset: 0x00005E2C
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			if (e is CommandEventArgs)
			{
				string commandName = ((CommandEventArgs)e).CommandName;
				if (string.Compare(commandName, "Page", true) == 0)
				{
					this.OnNavigateInternal((CommandEventArgs)e);
				}
				else if (string.Compare(commandName, "Search", true) == 0)
				{
					if (this.m_SearchTextBox.Text.Equals(string.Empty) || this.m_SearchTextBox.Text.Equals(ViewerSys.GetString("ID_SearchEnd")))
					{
						return true;
					}
					this.OnSearchInternal((CommandEventArgs)e);
					this.SetFocusControl(this.m_SearchButton);
				}
				else if (string.Compare(commandName, "Up", true) == 0)
				{
					this.OnDrillUpInternal((CommandEventArgs)e);
					this.SetFocusControl(this.m_DrillUpButton);
				}
				else if (string.Compare(commandName, "Refresh", true) == 0)
				{
					this.OnRefreshInternal((CommandEventArgs)e);
					this.SetFocusControl(this.m_RefreshButton);
				}
				else if (string.Compare(commandName, "Zoom", true) == 0)
				{
					this.OnZoomInternal((CommandEventArgs)e);
					this.SetFocusControl(this.m_ZoomList);
				}
				else if (string.Compare(commandName, "ChangeView", true) == 0)
				{
					this.OnChangeViewInternal((CommandEventArgs)e);
					this.SetFocusControl(this.m_ViewList);
				}
				else if (string.Compare(commandName, "ShowGroupTree", true) == 0)
				{
					this.ShowGroupTree = !this.ShowGroupTree;
					this.SetFocusControl(this.m_ShowGroupTreeButton);
				}
				else if (string.Compare(commandName, "Export", true) == 0)
				{
					ViewerGlobal.ParseArgument(this.Page.Server, (string)((CommandEventArgs)e).CommandArgument);
					this.ExportType = commandName;
					this.m_bIsExporting = true;
					if (((CrystalReportViewer)this.Parent).PageViewer != null && this.IsExporting)
					{
						this.renderExportDialog();
					}
				}
				else if (string.Compare(commandName, "Print", true) == 0)
				{
					ViewerGlobal.ParseArgument(this.Page.Server, (string)((CommandEventArgs)e).CommandArgument);
					this.ExportType = commandName;
					this.m_bIsPrinting = true;
					if (((CrystalReportViewer)this.Parent).PageViewer != null && this.IsPrinting && ((CrystalReportViewer)this.Parent).PrintMode == PrintMode.ActiveX)
					{
						this.renderPrintControl();
					}
					if (((CrystalReportViewer)this.Parent).PageViewer != null && this.IsPrinting && ((CrystalReportViewer)this.Parent).PrintMode == PrintMode.Pdf)
					{
						this.renderExportDialog();
					}
				}
			}
			return true;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000715C File Offset: 0x0000615C
		protected internal virtual void OnExportInternal(CommandEventArgs e)
		{
			Hashtable hashtable = ViewerGlobal.ParseArgument(this.Page.Server, (string)e.CommandArgument);
			string text = string.Empty;
			bool flag = false;
			int nStartPage = 1;
			int nEndPage = 1;
			if (hashtable.ContainsKey("text"))
			{
				text = (string)hashtable["text"];
			}
			if (hashtable.ContainsKey("range"))
			{
				string value = (string)hashtable["range"];
				flag = bool.Parse(value);
				if (flag)
				{
					if (hashtable.ContainsKey("from"))
					{
						string s = (string)hashtable["from"];
						nStartPage = int.Parse(s);
					}
					if (hashtable.ContainsKey("to"))
					{
						string s2 = (string)hashtable["to"];
						nEndPage = int.Parse(s2);
					}
				}
			}
			string text2 = text;
			switch (text2)
			{
			case "MSWord":
				this.ExportCurrentView(ExportFormatType.WordForWindows, flag, nStartPage, nEndPage);
				break;
			case "MSExcel":
				this.ExportCurrentView(ExportFormatType.Excel, flag, nStartPage, nEndPage);
				break;
			case "PDF":
				this.ExportCurrentView(ExportFormatType.PortableDocFormat, flag, nStartPage, nEndPage);
				break;
			case "RTF":
				this.ExportCurrentView(ExportFormatType.RichText, flag, nStartPage, nEndPage);
				break;
			case "CrystalReports":
				this.ExportCurrentView(ExportFormatType.CrystalReport, flag, nStartPage, nEndPage);
				break;
			case "RecordToMSExcel":
				this.ExportCurrentView(ExportFormatType.ExcelRecord, flag, nStartPage, nEndPage);
				break;
			}
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000734C File Offset: 0x0000634C
		protected internal virtual void OnPrintInternal(CommandEventArgs e)
		{
			Hashtable hashtable = ViewerGlobal.ParseArgument(this.Page.Server, (string)e.CommandArgument);
			bool flag = false;
			int nStartPage = 1;
			int nEndPage = 1;
			if (hashtable.ContainsKey("range"))
			{
				string value = (string)hashtable["range"];
				flag = bool.Parse(value);
				if (flag)
				{
					if (hashtable.ContainsKey("from"))
					{
						string s = (string)hashtable["from"];
						nStartPage = int.Parse(s);
					}
					if (hashtable.ContainsKey("to"))
					{
						string s2 = (string)hashtable["to"];
						nEndPage = int.Parse(s2);
					}
				}
			}
			this.ExportCurrentView(ExportFormatType.PortableDocFormat, flag, nStartPage, nEndPage);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00007428 File Offset: 0x00006428
		private void ExportToResponse(Stream stream)
		{
			try
			{
				if (stream != null)
				{
					stream.Position = 0L;
					stream.Seek(0L, SeekOrigin.Begin);
					int num = (int)stream.Length;
					byte[] buffer = new byte[num];
					int num2 = stream.Read(buffer, 0, num);
					stream.Close();
					if (num2 == num)
					{
						this.Page.Response.BinaryWrite(buffer);
						this.Page.Response.Flush();
						this.Page.Response.End();
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000074D4 File Offset: 0x000064D4
		private object createPdfRtfWordFormatOptions(bool bUsePageRange, int startPageNum, int endPageNum)
		{
			PdfRtfWordFormatOptions pdfRtfWordFormatOptions = new PdfRtfWordFormatOptions();
			if (bUsePageRange)
			{
				pdfRtfWordFormatOptions.UsePageRange = bUsePageRange;
				pdfRtfWordFormatOptions.FirstPageNumber = startPageNum;
				pdfRtfWordFormatOptions.LastPageNumber = endPageNum;
			}
			return pdfRtfWordFormatOptions;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000750F File Offset: 0x0000650F
		protected override void OnInit(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnInit(e);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00007524 File Offset: 0x00006524
		protected override void OnPreRender(EventArgs e)
		{
			string viewItemName = this.getViewItemName(this.m_ReportAgent.PageRequestContext);
			if (this.m_ViewList != null)
			{
				ListItem listItem = this.m_ViewList.Items.FindByText(viewItemName);
				if (listItem != null && !listItem.Equals(this.m_ViewList.SelectedItem))
				{
					this.m_ViewList.SelectedIndex = this.m_ViewList.Items.IndexOf(listItem);
				}
			}
			if (this.m_SearchTextBox != null && this.m_SearchTextBox.Text.Length == 0)
			{
				this.m_SearchTextBox.EnableViewState = false;
			}
			base.OnPreRender(e);
			this.SetGroupTreeToggleButtonImage();
		}

		// Token: 0x06000120 RID: 288 RVA: 0x000075E0 File Offset: 0x000065E0
		private void SetGroupTreeToggleButtonImage()
		{
			if (this.ShowGroupTree)
			{
				this.m_ShowGroupTreeButton.ImageUrl = this.getToolbarImageURL("grouptree.gif");
			}
			else
			{
				this.m_ShowGroupTreeButton.ImageUrl = this.getToolbarImageURL("grouptreed.gif");
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000762C File Offset: 0x0000662C
		internal void ExportCurrentView(ExportFormatType format, bool bUsePageRange, int nStartPage, int nEndPage)
		{
			ExportOptions exportOptions = new ExportOptions();
			exportOptions.ExportFormatType = format;
			string text = "attachment; filename=" + ViewerSys.GetString("ID_UntitleFilename");
			string contentType = null;
			switch (format)
			{
			case ExportFormatType.CrystalReport:
				text += ".rpt";
				contentType = "application/x-rpt";
				break;
			case ExportFormatType.RichText:
				text += ".rtf";
				contentType = "application/rtf";
				exportOptions.FormatOptions = this.createPdfRtfWordFormatOptions(bUsePageRange, nStartPage, nEndPage);
				break;
			case ExportFormatType.WordForWindows:
				text += ".doc";
				contentType = "application/msword";
				exportOptions.FormatOptions = this.createPdfRtfWordFormatOptions(bUsePageRange, nStartPage, nEndPage);
				break;
			case ExportFormatType.Excel:
				text += ".xls";
				contentType = "application/vnd.ms-excel";
				exportOptions.FormatOptions = new ExcelFormatOptions
				{
					UsePageRange = bUsePageRange,
					FirstPageNumber = nStartPage,
					LastPageNumber = nEndPage
				};
				break;
			case ExportFormatType.PortableDocFormat:
				text += ".pdf";
				contentType = "application/pdf";
				exportOptions.FormatOptions = this.createPdfRtfWordFormatOptions(bUsePageRange, nStartPage, nEndPage);
				break;
			case ExportFormatType.ExcelRecord:
				text += ".xls";
				contentType = "application/vnd.ms-excel";
				break;
			}
			ExportRequestContext exportRequestContext = new ExportRequestContext();
			exportRequestContext.ExportInfo = exportOptions;
			if (this.m_ReportAgent.RequestContext is PageRequestContext)
			{
				PageRequestContext pageRequestContext = (PageRequestContext)this.m_ReportAgent.RequestContext;
				exportRequestContext.ViewContext = pageRequestContext.ViewContext;
				exportRequestContext.SubreportContext = pageRequestContext.SubreportContext;
			}
			this.Page.Response.Clear();
			this.Page.Response.ContentType = contentType;
			this.Page.Response.AddHeader("content-disposition", text);
			Stream stream = this.m_ReportAgent.Export(exportRequestContext);
			this.ExportToResponse(stream);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x0000781C File Offset: 0x0000681C
		protected override object SaveViewState()
		{
			if (this.StateTable == null)
			{
				this.StateTable = new Hashtable();
			}
			this.StateTable[ViewerToolbar.VS_BUTTON_STATE] = this.m_ButtonState.Data;
			if (this.customZoomFactorItemIndex != -1 || this.StateTable.Contains(ViewerToolbar.VS_CUSTOM_ZOOM))
			{
				this.StateTable[ViewerToolbar.VS_CUSTOM_ZOOM] = this.customZoomFactorItemIndex;
			}
			this.StateTable[ViewerToolbar.VS_INITIAL_SEARCH_PAGE_NUMBER] = this.m_initialSearchPageNumber;
			this.StateTable[ViewerToolbar.VS_SEARCH_HAS_WRAPPED] = this.m_searchHasWrapped;
			if (!this.m_hasSearchedForText)
			{
				this.m_searchText = null;
			}
			this.StateTable[ViewerToolbar.VS_PREV_SEARCH_TEXT] = this.m_searchText;
			return (this.StateTable.Count > 0) ? this.StateTable : null;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00007924 File Offset: 0x00006924
		protected override void Render(HtmlTextWriter output)
		{
			this.EnsureChildControls();
			this.UpdateChildControlsBehavior();
			HtmlTextWriter htmlTextWriter = output;
			StringWriter stringWriter = null;
			if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
			{
				stringWriter = new StringWriter();
				htmlTextWriter = new HtmlTextWriter(stringWriter);
			}
			if (this.m_ReportAgent.IsUpLevel)
			{
				base.ApplyStyle(this.CustomStyle);
				this.AddAttributesToRender(htmlTextWriter);
				if (!this.AllowContentOverflow)
				{
					htmlTextWriter.AddStyleAttribute("overflow", "hidden");
				}
				htmlTextWriter.AddStyleAttribute("top", this.Top.ToString());
				htmlTextWriter.AddStyleAttribute("left", this.Left.ToString());
				htmlTextWriter.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			else
			{
				htmlTextWriter.WriteLine("<tr><td>");
				output.Write("<table style=\"width:");
				output.Write(this.Width.ToString());
				output.Write(";height:");
				output.Write(this.Height.ToString());
				output.Write(";\" ");
				output.WriteLine("cellspacing=0 cellpadding=0><tr nowrap><td>");
			}
			htmlTextWriter.Write("<table ");
			if (base.ControlStyle.CssClass == null || base.ControlStyle.CssClass.Length == 0)
			{
				htmlTextWriter.Write("class=\"");
				htmlTextWriter.Write("crtoolbar");
				htmlTextWriter.Write("\" ");
			}
			if (this.m_bDesignTime && (this.m_css == null || (this.m_css != null && this.m_css.Length == 0)))
			{
				if (base.ControlStyle.BackColor.Equals(Color.Empty))
				{
					htmlTextWriter.Write("style=\"background-color:#E4E4EC;color:#000000;font-size:8pt;font-family:verdana,Arial;border-bottom:1px solid #BEBED1;border-top:1px solid #FFFFFF;\" ");
				}
			}
			htmlTextWriter.WriteLine("cellspacing=0 cellpadding=0><tr nowrap>");
			int count = this.Controls.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.Controls[i].Visible)
				{
					htmlTextWriter.Write("<td nowrap width=");
					if (this.Controls[i] == this.m_PrevButton || this.Controls[i] == this.m_PageRangeText)
					{
						htmlTextWriter.Write(4);
					}
					else if (this.Controls[i] == this.m_GotoPageButton || this.Controls[i] == this.m_SearchButton)
					{
						htmlTextWriter.Write(1);
					}
					else
					{
						htmlTextWriter.Write(8);
					}
					htmlTextWriter.Write(">&nbsp;</td>");
					string text = ((WebControl)this.Controls[i]).Width.ToString();
					string value;
					if (this.Controls[i] == this.m_PageRangeText)
					{
						value = string.Format("<td nowrap valign=middle align=center width={0}>", new object[]
						{
							text
						});
					}
					else
					{
						value = string.Format("<td nowrap width={0}>", new object[]
						{
							text
						});
					}
					htmlTextWriter.Write(value);
					if (this.m_bDesignTime && this.Controls[i] == this.m_CrystalImage)
					{
						this.m_CrystalImage.NavigateUrl = "";
						this.Controls[i].RenderControl(htmlTextWriter);
					}
					else
					{
						this.Controls[i].RenderControl(htmlTextWriter);
					}
					htmlTextWriter.WriteLine("</td>");
				}
			}
			htmlTextWriter.WriteLine("<td nowrap width=\"100%\"></td>");
			htmlTextWriter.WriteLine("</tr></table>");
			if (this.m_ReportAgent.IsUpLevel)
			{
				htmlTextWriter.RenderEndTag();
			}
			else
			{
				output.WriteLine("</td></tr></table>");
				htmlTextWriter.WriteLine("</td></tr>");
			}
			if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
			{
				output.Write(stringWriter.GetStringBuilder().ToString());
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00007DB8 File Offset: 0x00006DB8
		protected virtual void FireNavigateEvent(NavigateEventArgs e)
		{
			NavigateEventHandler navigateEventHandler = (NavigateEventHandler)base.Events[ViewerToolbar.EventNavigate];
			if (navigateEventHandler != null)
			{
				navigateEventHandler(this, e);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00007DF0 File Offset: 0x00006DF0
		protected virtual void FireSearchEvent(SearchEventArgs e)
		{
			SearchEventHandler searchEventHandler = (SearchEventHandler)base.Events[ViewerToolbar.EventSearch];
			if (searchEventHandler != null)
			{
				searchEventHandler(this, e);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00007E28 File Offset: 0x00006E28
		protected virtual void FireZoomEvent(ZoomEventArgs e)
		{
			ZoomEventHandler zoomEventHandler = (ZoomEventHandler)base.Events[ViewerToolbar.EventZoom];
			if (zoomEventHandler != null)
			{
				zoomEventHandler(this, e);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00007E60 File Offset: 0x00006E60
		protected virtual void FireDrillUpEvent(DrillEventArgs e)
		{
			DrillEventHandler drillEventHandler = (DrillEventHandler)base.Events[ViewerToolbar.EventDrillUp];
			if (drillEventHandler != null)
			{
				drillEventHandler(this, e);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00007E98 File Offset: 0x00006E98
		protected virtual void FireRefreshEvent(ViewerEventArgs e)
		{
			RefreshEventHandler refreshEventHandler = (RefreshEventHandler)base.Events[ViewerToolbar.EventRefresh];
			if (refreshEventHandler != null)
			{
				refreshEventHandler(this, e);
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00007ED0 File Offset: 0x00006ED0
		internal virtual void OnNavigateInternal(CommandEventArgs e)
		{
			string strA = (string)e.CommandArgument;
			if (string.Compare(strA, "First", true) == 0)
			{
				this.ShowFirstPage();
				this.SetFocusControl(this.m_FirstButton);
			}
			else if (string.Compare(strA, "Prev", true) == 0)
			{
				this.ShowPreviousPage();
				this.SetFocusControl(this.m_PrevButton);
			}
			else if (string.Compare(strA, "Next", true) == 0)
			{
				this.ShowNextPage();
				this.SetFocusControl(this.m_NextButton);
			}
			else if (string.Compare(strA, "Last", true) == 0)
			{
				this.ShowLastPage();
				this.SetFocusControl(this.m_LastButton);
			}
			else if (string.Compare(strA, "Goto", true) == 0)
			{
				this.ShowNthPage(this.GotoPageN);
				this.SetFocusControl(this.m_GotoPageTextBox);
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00007FDC File Offset: 0x00006FDC
		internal virtual void OnSearchInternal(CommandEventArgs e)
		{
			if (!this.m_SearchTextBox.Text.Equals(string.Empty))
			{
				bool flag = this.SearchText(this.m_SearchTextBox.Text, SearchDirection.Forward);
				if (flag)
				{
					this.m_SearchTextBox.Text = ViewerSys.GetString("ID_SearchEnd");
				}
			}
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000803B File Offset: 0x0000703B
		internal virtual void OnChangeViewInternal(CommandEventArgs e)
		{
			this.m_ReportAgent.RestoreRequestContextFromString(this.m_ViewList.SelectedItem.Value);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000805C File Offset: 0x0000705C
		internal virtual void OnZoomInternal(CommandEventArgs e)
		{
			int zoomFactor = Convert.ToInt32(this.m_ZoomList.SelectedItem.Value);
			this.ZoomPage(zoomFactor);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00008088 File Offset: 0x00007088
		internal virtual void OnDrillUpInternal(CommandEventArgs e)
		{
			this.PageDrillUp();
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00008092 File Offset: 0x00007092
		internal virtual void OnRefreshInternal(CommandEventArgs e)
		{
			this.RefreshReport();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000809C File Offset: 0x0000709C
		internal virtual void OnGotoPageTextChanged(object source, EventArgs e)
		{
			e = new CommandEventArgs("Page", "Goto");
			this.OnBubbleEvent(this, e);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000080B9 File Offset: 0x000070B9
		internal virtual void OnSearchTextChanged(object source, EventArgs e)
		{
			e = new CommandEventArgs("Search", null);
			this.OnBubbleEvent(this, e);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000080D2 File Offset: 0x000070D2
		internal virtual void OnZoomSelectionChanged(object source, EventArgs e)
		{
			e = new CommandEventArgs("Zoom", null);
			this.OnBubbleEvent(this, e);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000080EB File Offset: 0x000070EB
		internal virtual void OnViewSelectionChanged(object source, EventArgs e)
		{
			e = new CommandEventArgs("ChangeView", null);
			this.OnBubbleEvent(this, e);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00008104 File Offset: 0x00007104
		protected virtual void UpdateChildControlVisibility()
		{
			if (this.m_FirstButton != null)
			{
				this.m_FirstButton.Visible = this.m_ButtonState[ViewerToolbar.PageNavigationMask];
			}
			if (this.m_PrevButton != null)
			{
				this.m_PrevButton.Visible = this.m_ButtonState[ViewerToolbar.PageNavigationMask];
			}
			if (this.m_NextButton != null)
			{
				this.m_NextButton.Visible = this.m_ButtonState[ViewerToolbar.PageNavigationMask];
			}
			if (this.m_LastButton != null)
			{
				this.m_LastButton.Visible = this.m_ButtonState[ViewerToolbar.PageNavigationMask];
			}
			if (this.m_PageRangeText != null)
			{
				this.m_PageRangeText.Visible = this.m_ButtonState[ViewerToolbar.PageNavigationMask];
			}
			if (this.m_GotoPageTextBox != null)
			{
				this.m_GotoPageTextBox.Visible = this.m_ButtonState[ViewerToolbar.GotoPageMask];
			}
			if (this.m_GotoPageButton != null)
			{
				this.m_GotoPageButton.Visible = this.m_ButtonState[ViewerToolbar.GotoPageMask];
			}
			if (this.m_SearchButton != null)
			{
				this.m_SearchButton.Visible = this.m_ButtonState[ViewerToolbar.SearchMask];
			}
			if (this.m_SearchTextBox != null)
			{
				this.m_SearchTextBox.Visible = this.m_ButtonState[ViewerToolbar.SearchMask];
			}
			if (this.m_ZoomList != null)
			{
				this.m_ZoomList.Visible = this.m_ButtonState[ViewerToolbar.ZoomListMask];
			}
			if (this.m_DrillUpButton != null)
			{
				this.m_DrillUpButton.Visible = this.m_ButtonState[ViewerToolbar.DrillUpMask];
			}
			if (this.m_RefreshButton != null)
			{
				this.m_RefreshButton.Visible = this.m_ButtonState[ViewerToolbar.RefreshMask];
			}
			if (this.m_ShowGroupTreeButton != null)
			{
				this.m_ShowGroupTreeButton.Visible = this.m_ButtonState[ViewerToolbar.GroupTreeMask];
			}
			if (this.m_ExportButton != null)
			{
				this.m_ExportButton.Visible = this.m_ButtonState[ViewerToolbar.ExportMask];
			}
			if (this.m_PrintButton != null)
			{
				this.m_PrintButton.Visible = this.m_ButtonState[ViewerToolbar.PrintMask];
			}
			if (this.m_CrystalImage != null)
			{
				this.m_CrystalImage.Visible = this.m_ButtonState[ViewerToolbar.LogoMask];
			}
			if (this.m_ViewList != null)
			{
				this.m_ViewList.Visible = this.m_ButtonState[ViewerToolbar.ViewListMask];
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000083F0 File Offset: 0x000073F0
		protected virtual void UpdateChildControlsBehavior()
		{
			this.m_ShowGroupTreeButton.ImageUrl = this.getToolbarImageURL("grouptree.gif");
			this.m_ShowGroupTreeButton.ImageOverUrl = this.getToolbarImageURL("grouptree_over.gif");
			this.m_ExportButton.ImageUrl = this.getToolbarImageURL("export.gif");
			this.m_ExportButton.ImageOverUrl = this.getToolbarImageURL("export_over.gif");
			this.m_RefreshButton.ImageUrl = this.getToolbarImageURL("refresh.gif");
			this.m_RefreshButton.ImageOverUrl = this.getToolbarImageURL("refresh_over.gif");
			this.m_PrintButton.ImageUrl = this.getToolbarImageURL("print.gif");
			this.m_PrintButton.ImageOverUrl = this.getToolbarImageURL("print_over.gif");
			this.m_DrillUpButton.ImageUrl = this.getToolbarImageURL("up.gif");
			this.m_DrillUpButton.ImageOverUrl = this.getToolbarImageURL("up_over.gif");
			this.m_FirstButton.ImageUrl = this.getToolbarImageURL("first.gif");
			this.m_FirstButton.ImageOverUrl = this.getToolbarImageURL("first_over.gif");
			this.m_PrevButton.ImageUrl = this.getToolbarImageURL("prev.gif");
			this.m_PrevButton.ImageOverUrl = this.getToolbarImageURL("prev_over.gif");
			this.m_NextButton.ImageUrl = this.getToolbarImageURL("next.gif");
			this.m_NextButton.ImageOverUrl = this.getToolbarImageURL("next_over.gif");
			this.m_LastButton.ImageUrl = this.getToolbarImageURL("last.gif");
			this.m_LastButton.ImageOverUrl = this.getToolbarImageURL("last_over.gif");
			this.m_GotoPageButton.ImageUrl = this.getToolbarImageURL("gotopage.gif");
			this.m_GotoPageButton.ImageOverUrl = this.getToolbarImageURL("gotopage_over.gif");
			this.m_SearchButton.ImageUrl = this.getToolbarImageURL("search.gif");
			this.m_SearchButton.ImageOverUrl = this.getToolbarImageURL("search_over.gif");
			this.m_CrystalImage.ImageUrl = this.getToolbarImageURL("crlogo.gif");
			this.SetGroupTreeToggleButtonImage();
			this.UpdateChildControlVisibility();
			if (!this.SeparatePages)
			{
				this.m_FirstButton.Visible = false;
				this.m_LastButton.Visible = false;
				this.m_PrevButton.Visible = false;
				this.m_NextButton.Visible = false;
				this.m_GotoPageTextBox.Visible = false;
				this.m_GotoPageButton.Visible = false;
			}
			if (this.HasPageNavigationButtons && this.SeparatePages)
			{
				if (this.m_ReportAgent.PageRequestContext.PageNumber <= 1)
				{
					this.m_FirstButton.ImageUrl = this.getToolbarImageURL("firstd.gif");
					this.m_FirstButton.ImageOverUrl = this.getToolbarImageURL("firstd.gif");
					this.m_PrevButton.ImageUrl = this.getToolbarImageURL("prevd.gif");
					this.m_PrevButton.ImageOverUrl = this.getToolbarImageURL("prevd.gif");
					this.m_FirstButton.Enabled = false;
					this.m_PrevButton.Enabled = false;
				}
				if (this.m_ReportAgent.IsLastPageNumberKnown() && this.m_ReportAgent.PageRequestContext.PageNumber >= this.m_ReportAgent.LastPageNumber)
				{
					this.m_NextButton.ImageUrl = this.getToolbarImageURL("nextd.gif");
					this.m_NextButton.ImageOverUrl = this.getToolbarImageURL("nextd.gif");
					this.m_LastButton.ImageUrl = this.getToolbarImageURL("lastd.gif");
					this.m_LastButton.ImageOverUrl = this.getToolbarImageURL("lastd.gif");
					this.m_NextButton.Enabled = false;
					this.m_LastButton.Enabled = false;
				}
				int num = this.m_ReportAgent.PageRequestContext.PageNumber;
				if (num <= 0)
				{
					this.m_ReportAgent.PageRequestContext.PageNumber = 1;
					num = 1;
				}
				int num2;
				if (this.m_ReportAgent.IsLastPageNumberKnown())
				{
					num2 = this.m_ReportAgent.LastPageNumber;
					if (num > num2)
					{
						num = num2;
					}
				}
				else if (this.m_ReportAgent.MaxLastPageNumberKnown > num)
				{
					num2 = this.m_ReportAgent.MaxLastPageNumberKnown;
				}
				else
				{
					num2 = num;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(num);
				stringBuilder.Append("&nbsp;/&nbsp;");
				stringBuilder.Append(num2);
				if (!this.m_ReportAgent.IsLastPageNumberKnown())
				{
					stringBuilder.Append(ViewerSys.GetString("ID_UnknownLastPageNumberSign"));
				}
				this.m_PageRangeText.Text = stringBuilder.ToString();
			}
			if (this.m_DrillUpButton != null && this.HasDrillUpButton)
			{
				if (this.m_ReportAgent.PageRequestContext.ViewContext == null || this.m_ReportAgent.PageRequestContext.ViewContext.GroupLevel <= 0)
				{
					this.m_DrillUpButton.ImageUrl = this.getToolbarImageURL("upd.gif");
					this.m_DrillUpButton.ImageOverUrl = this.getToolbarImageURL("upd.gif");
					this.m_DrillUpButton.Enabled = false;
				}
			}
			if (this.HasGotoPageButton && this.SeparatePages)
			{
				this.m_GotoPageTextBox.Text = string.Empty;
			}
			if (this.m_RefreshButton != null && !this.m_RefreshButton.Enabled)
			{
				this.m_RefreshButton.ImageUrl = this.getToolbarImageURL("refreshd.gif");
				this.m_RefreshButton.ImageOverUrl = this.getToolbarImageURL("refreshd.gif");
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000089A4 File Offset: 0x000079A4
		protected virtual bool isNumericValue(string str)
		{
			int length = str.Length;
			char[] array = str.ToCharArray();
			for (int i = 0; i < length; i++)
			{
				if (!char.IsDigit(array[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000089EB File Offset: 0x000079EB
		internal virtual void ShowFirstPage()
		{
			this.ShowNthPage(1);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x000089F8 File Offset: 0x000079F8
		internal virtual void ShowNextPage()
		{
			int num = this.m_ReportAgent.PageRequestContext.PageNumber;
			num++;
			this.ShowNthPage(num);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00008A24 File Offset: 0x00007A24
		internal virtual void ShowPreviousPage()
		{
			int num = this.m_ReportAgent.PageRequestContext.PageNumber;
			if (num > 1)
			{
				num--;
			}
			this.ShowNthPage(num);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00008A5A File Offset: 0x00007A5A
		internal virtual void ShowLastPage()
		{
			this.ShowNthPage(this.m_ReportAgent.LastPageNumber);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00008A70 File Offset: 0x00007A70
		internal virtual void ShowNthPage(int pageNumber)
		{
			if (pageNumber >= 0)
			{
				int pageNumber2 = this.m_ReportAgent.PageRequestContext.PageNumber;
				NavigateEventArgs navigateEventArgs = new NavigateEventArgs(pageNumber2, pageNumber, string.Empty);
				this.FireNavigateEvent(navigateEventArgs);
				if (!navigateEventArgs.Handled)
				{
					this.m_ReportAgent.PageRequestContext.PageNumber = navigateEventArgs.NewPageNumber;
				}
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00008AD4 File Offset: 0x00007AD4
		internal virtual bool SearchText(string strTextToSearch, SearchDirection direction)
		{
			bool result;
			if (strTextToSearch.Equals(string.Empty))
			{
				result = true;
			}
			else
			{
				bool isNewSearch = false;
				if (this.m_searchText == null || !this.m_searchText.Equals(strTextToSearch))
				{
					isNewSearch = true;
				}
				this.m_searchText = strTextToSearch;
				this.m_hasSearchedForText = true;
				result = this.SearchText(strTextToSearch, direction, isNewSearch);
			}
			return result;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00008B34 File Offset: 0x00007B34
		internal virtual bool SearchText(string strTextToSearch, SearchDirection direction, bool isNewSearch)
		{
			bool result;
			if (strTextToSearch.Equals(string.Empty))
			{
				result = true;
			}
			else
			{
				int pageNumber = this.m_ReportAgent.PageRequestContext.PageNumber;
				int num;
				if (isNewSearch)
				{
					num = pageNumber;
					this.m_initialSearchPageNumber = num;
					this.m_searchHasWrapped = false;
				}
				else
				{
					num = pageNumber + 1;
				}
				SearchEventArgs searchEventArgs = new SearchEventArgs(strTextToSearch, num);
				this.FireSearchEvent(searchEventArgs);
				bool flag = false;
				if (!searchEventArgs.Handled)
				{
					flag = this.m_ReportAgent.FindText(searchEventArgs.PageNumberToBeginSearch, searchEventArgs.TextToSearch, searchEventArgs.Direction);
					if (flag && !this.m_searchHasWrapped)
					{
						this.m_searchHasWrapped = true;
						flag = this.m_ReportAgent.FindText(1, searchEventArgs.TextToSearch, searchEventArgs.Direction);
					}
					if (!flag && this.m_searchHasWrapped && this.m_ReportAgent.PageRequestContext.PageNumber >= this.m_initialSearchPageNumber)
					{
						flag = true;
						this.m_ReportAgent.PageRequestContext.PageNumber = pageNumber;
					}
					if (!flag)
					{
						HighlightContent highlightContent = new HighlightContent();
						highlightContent.Value = strTextToSearch;
						highlightContent.FirstOccurrenceOnly = false;
						this.m_ReportAgent.Highlight = highlightContent;
					}
				}
				result = flag;
			}
			return result;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00008C84 File Offset: 0x00007C84
		internal virtual void ZoomPage(int zoomFactor)
		{
			if (this.Parent != null && this.Parent is CrystalReportViewer)
			{
				ZoomEventArgs zoomEventArgs = new ZoomEventArgs(((CrystalReportViewer)this.Parent).PageZoomFactor, zoomFactor);
				this.FireZoomEvent(zoomEventArgs);
				if (!zoomEventArgs.Handled)
				{
					((CrystalReportViewer)this.Parent).PageZoomFactor = zoomEventArgs.NewZoomFactor;
					this.UpdateZoomListSelection(zoomEventArgs.NewZoomFactor);
				}
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00008D04 File Offset: 0x00007D04
		internal virtual void PageDrillUp()
		{
			if (this.m_ReportAgent.PageRequestContext.ViewContext != null && this.m_ReportAgent.PageRequestContext.ViewContext.GroupLevel > 0)
			{
				short num = this.m_ReportAgent.PageRequestContext.ViewContext.GroupLevel - 1;
				int[] array = new int[(int)num];
				for (short num2 = 0; num2 < num; num2 += 1)
				{
					array[(int)num2] = this.m_ReportAgent.PageRequestContext.ViewContext.GroupPath[(int)num2];
				}
				TotallerNodeID totallerNodeID = new TotallerNodeID();
				totallerNodeID.GroupPath = array;
				totallerNodeID.GroupLevel = num;
				string arg = ViewerGlobal.ConvertGroupPathToString(array);
				totallerNodeID.GroupName = string.Format(ViewerSys.GetString("ID_UnknownView"), arg);
				if (this.m_ReportAgent.PageRequestContext.ViewContext.GroupNamePath != null && this.m_ReportAgent.PageRequestContext.ViewContext.GroupNamePath != string.Empty)
				{
					string groupNamePath = this.m_ReportAgent.PageRequestContext.ViewContext.GroupNamePath;
					string[] array2 = groupNamePath.Split(new char[]
					{
						'/'
					});
					if (array2.Length > 0)
					{
						if (array2.Length == 1)
						{
							totallerNodeID.GroupName = string.Empty;
						}
						else
						{
							string text = array2[array2.Length - 2];
							int num3 = text.IndexOf('[');
							int num4 = text.IndexOf(']');
							if (num3 != -1 && num4 != -1)
							{
								totallerNodeID.GroupName = text.Substring(num3 + 1, num4 - num3 - 1);
							}
						}
						int num5 = groupNamePath.LastIndexOf('/');
						if (num5 != -1)
						{
							totallerNodeID.GroupNamePath = groupNamePath.Substring(0, num5);
						}
					}
				}
				DrillEventArgs drillEventArgs = new DrillEventArgs(this.m_ReportAgent.PageRequestContext.ViewContext, totallerNodeID);
				this.FireDrillUpEvent(drillEventArgs);
				if (!drillEventArgs.Handled)
				{
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupLevel = drillEventArgs.NewGroupLevel;
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupName = drillEventArgs.NewGroupName;
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupPath = ViewerGlobal.ConvertStringToIntArray(drillEventArgs.NewGroupPath);
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupNamePath = drillEventArgs.NewGroupNamePath;
					this.m_ReportAgent.PageRequestContext.PageNumber = 1;
					this.m_ReportAgent.ResetLastPageNumber();
					int num6 = this.findViewIndex(this.m_ReportAgent.PageRequestContext);
					if (num6 >= 0)
					{
						this.m_ViewList.SelectedIndex = num6;
						this.m_ReportAgent.RestoreRequestContextFromString(this.m_ViewList.SelectedItem.Value);
					}
				}
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00009004 File Offset: 0x00008004
		protected int findViewIndex(PageRequestContext reqContext)
		{
			int count = this.m_ViewList.Items.Count;
			for (int i = 0; i < count; i++)
			{
				PageRequestContext pageRequestContext = new PageRequestContext();
				this.m_ReportAgent.RestoreRequestContextFromString(pageRequestContext, this.m_ViewList.Items[i].Value);
				bool flag = false;
				if (pageRequestContext.ViewContext == null)
				{
					if (reqContext.ViewContext == null)
					{
						flag = true;
					}
					else if (reqContext.ViewContext.GroupLevel == 0)
					{
						flag = true;
					}
				}
				else if (reqContext.ViewContext != null)
				{
					flag = reqContext.ViewContext.matchID(pageRequestContext.ViewContext);
				}
				bool flag2 = false;
				if (pageRequestContext.SubreportContext == null && reqContext.SubreportContext == null)
				{
					flag2 = true;
				}
				else if (pageRequestContext.SubreportContext != null && reqContext.SubreportContext != null)
				{
					flag2 = pageRequestContext.SubreportContext.MatchSubreport(reqContext.SubreportContext);
				}
				if (flag && flag2)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00009144 File Offset: 0x00008144
		internal virtual void RefreshReport()
		{
			ViewerEventArgs viewerEventArgs = new ViewerEventArgs();
			this.FireRefreshEvent(viewerEventArgs);
			if (!viewerEventArgs.Handled)
			{
				this.m_ReportAgent.Refresh();
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00009178 File Offset: 0x00008178
		internal bool IsExporting
		{
			get
			{
				return this.m_bIsExporting;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00009190 File Offset: 0x00008190
		internal bool IsPrinting
		{
			get
			{
				return this.m_bIsPrinting;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000091A8 File Offset: 0x000081A8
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

		// Token: 0x06000144 RID: 324 RVA: 0x000091F8 File Offset: 0x000081F8
		private string getJSFileURL(string jsFileName)
		{
			return ViewerGlobal.ASPNETClientFolderURL + "/CrystalReportWebFormViewer4/js/" + jsFileName;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000921C File Offset: 0x0000821C
		private string getExportDialogPageURL()
		{
			return ViewerGlobal.ASPNETClientFolderURL + "/CrystalReportWebFormViewer4/html/crystalexportdialog.htm";
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00009240 File Offset: 0x00008240
		private string getPrintHostPageURL()
		{
			return ViewerGlobal.ASPNETClientFolderURL + "/CrystalReportWebFormViewer4/html/crystalprinthost.html";
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00009264 File Offset: 0x00008264
		private string getPrintControlCabFileURL()
		{
			NameValueCollection nameValueCollection = ConfigurationManager.GetSection("businessObjects/crystalReports/printControl") as NameValueCollection;
			if (nameValueCollection != null)
			{
				string text = nameValueCollection["url"];
				if (text != null)
				{
					return text;
				}
			}
			return "http://support.businessobjects.com/CRforVS2008/PrintControl.cab";
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000092B0 File Offset: 0x000082B0
		internal void renderExportDialog(HtmlTextWriter output)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n<INPUT type=\"hidden\" id=\"crystal_handler_page\" value=\"");
			stringBuilder.Append(this.Page.Response.ApplyAppPathModifier(this.Page.Request.Url.PathAndQuery));
			stringBuilder.Append("\"/>");
			stringBuilder.Append("\r\n<script language=\"JavaScript\" src=\"");
			stringBuilder.Append(this.getJSFileURL("strings_" + ViewerSys.GetString("ID_Local_File_Ext") + ".js"));
			stringBuilder.Append("\"></script>");
			stringBuilder.Append("\r\n<script language=\"JavaScript\" src=\"");
			stringBuilder.Append(this.getJSFileURL("export.js"));
			stringBuilder.Append("\"></script>");
			stringBuilder.Append("\r\n<SCRIPT>\r\n<!--");
			if (this.IsExporting)
			{
				stringBuilder.Append("\r\nprint = false;");
			}
			else
			{
				stringBuilder.Append("\r\nprint = true;");
			}
			stringBuilder.Append("crystal_postback=\"");
			stringBuilder.Append(this.CreatePostBackFormFields(this.Parent.UniqueID, "export").Replace("\\", "\\\\"));
			stringBuilder.Append("\";\r\n");
			stringBuilder.Append(this.getExportFormatVariables());
			stringBuilder.Append("window.open(\"");
			stringBuilder.Append(this.getExportDialogPageURL());
			stringBuilder.Append("\", \"\", \"dependent,menubar,height=450,resizable,width=600\");\r\n-->\r\n</SCRIPT>\r\n");
			output.Write(stringBuilder.ToString());
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000942C File Offset: 0x0000842C
		internal void renderExportDialog()
		{
			StringBuilder stringBuilder = new StringBuilder();
			CrystalReportClientScriptManager.RegisterHiddenField(this, "crystal_handler_page", this.Page.Response.ApplyAppPathModifier(this.Page.Request.Url.PathAndQuery));
			CrystalReportClientScriptManager.RegisterClientScriptInclude(this, "clientLocaljsScript", this.getJSFileURL("strings_" + ViewerSys.GetString("ID_Local_File_Ext") + ".js"));
			CrystalReportClientScriptManager.RegisterClientScriptInclude(this, "clientExportjsScript", this.getJSFileURL("export.js"));
			stringBuilder.Append("\r\n<SCRIPT>\r\n<!--");
			if (this.IsExporting)
			{
				stringBuilder.Append("\r\nprint = false;");
			}
			else
			{
				stringBuilder.Append("\r\nprint = true;");
			}
			stringBuilder.Append("crystal_postback=\"");
			stringBuilder.Append(this.CreatePostBackFormFields(this.Parent.UniqueID, "export").Replace("\\", "\\\\"));
			stringBuilder.Append("\";\r\n");
			stringBuilder.Append(this.getExportFormatVariables());
			stringBuilder.Append("window.open(\"");
			stringBuilder.Append(this.getExportDialogPageURL());
			stringBuilder.Append("\", \"\", \"dependent,menubar,height=450,resizable,width=600\");\r\n-->\r\n</SCRIPT>\r\n");
			CrystalReportClientScriptManager.RegisterClientScriptBlock(this, "clientExporthtmlScript", stringBuilder.ToString(), false);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00009574 File Offset: 0x00008574
		private string getExportFormatVariables()
		{
			return "rpt=true;\r\npdf=true;\r\nword=true;\r\nxls=true;\r\n;recXls=true;\r\n;rtf=true;\r\n";
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000958C File Offset: 0x0000858C
		internal void renderPrintControl(HtmlTextWriter output)
		{
			PrinterInfo printerInfo = this.m_ReportAgent.PrinterInfo;
			StringBuilder stringBuilder = new StringBuilder();
			HttpBrowserCapabilities browser = this.Context.Request.Browser;
			if (browser.Browser == "IE")
			{
				stringBuilder.Append("<SCRIPT language=\"javascript\">\r\n");
				stringBuilder.Append("<!--\r\nvar prm = new Object();\r\n");
				stringBuilder.Append("prm.codebase = \"");
				stringBuilder.Append(this.getPrintControlCabFileURL());
				stringBuilder.Append("\";\r\n");
				stringBuilder.Append("prm.url = \"");
				string relativeUri = this.Page.Response.ApplyAppPathModifier(this.Page.Request.Url.PathAndQuery);
				Uri uri = new Uri(this.Page.Request.Url, relativeUri);
				stringBuilder.Append(uri.AbsoluteUri);
				stringBuilder.Append("\";\r\nprm.postbackdata = \"");
				stringBuilder.Append(this.CreatePostBack(this.Parent.UniqueID, "print").Replace("\\", "\\\\"));
				stringBuilder.Append("\";\r\nprm.title = \"");
				stringBuilder.Append(this.Parent.Parent.ClientID);
				stringBuilder.Append("\";\r\n");
				if (this.m_ReportAgent.IsLastPageNumberKnown())
				{
					stringBuilder.Append("prm.maxpage = \"");
					stringBuilder.Append(this.m_ReportAgent.LastPageNumber);
					stringBuilder.Append("\";\r\n");
				}
				if (printerInfo != null)
				{
					stringBuilder.Append("prm.paperorientation = \"");
					stringBuilder.Append((int)printerInfo.Orientation);
					stringBuilder.Append("\";\r\nprm.papersize = \"");
					stringBuilder.Append((int)printerInfo.PaperSize);
					stringBuilder.Append("\";\r\nprm.drivername = \"");
					stringBuilder.Append(printerInfo.DriverName);
					stringBuilder.Append("\";\r\nprm.usedefprinter = \"");
					stringBuilder.Append(printerInfo.UseDefaultPrinter ? "1" : "0");
					stringBuilder.Append("\";\r\nprm.usedefprintersettings = \"");
					stringBuilder.Append(printerInfo.UseDefaultPrinterSettings ? "1" : "0");
					stringBuilder.Append("\";\r\n");
				}
				stringBuilder.Append("prm.sendpostdataonce = \"0\";\r\nwindow.showModalDialog('");
				stringBuilder.Append(this.getPrintHostPageURL());
				stringBuilder.Append("', prm, 'dialogHeight:250px;dialogWidth:300px;scroll:no;status:no');\r\n// -->\r\n</SCRIPT>\r\n");
				output.Write(stringBuilder.ToString());
			}
			else
			{
				this.renderExportDialog(output);
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000980C File Offset: 0x0000880C
		internal void renderPrintControl()
		{
			PrinterInfo printerInfo = this.m_ReportAgent.PrinterInfo;
			StringBuilder stringBuilder = new StringBuilder();
			HttpBrowserCapabilities browser = this.Context.Request.Browser;
			if (browser.Browser == "IE")
			{
				stringBuilder.Append("<SCRIPT language=\"javascript\">\r\n");
				stringBuilder.Append("<!--\r\nvar prm = new Object();\r\n");
				stringBuilder.Append("prm.codebase = \"");
				stringBuilder.Append(this.getPrintControlCabFileURL());
				stringBuilder.Append("\";\r\n");
				stringBuilder.Append("prm.url = \"");
				string relativeUri = this.Page.Response.ApplyAppPathModifier(this.Page.Request.Url.PathAndQuery);
				Uri uri = new Uri(this.Page.Request.Url, relativeUri);
				stringBuilder.Append(uri.AbsoluteUri);
				stringBuilder.Append("\";\r\nprm.postbackdata = \"");
				stringBuilder.Append(this.CreatePostBack(this.Parent.UniqueID, "print").Replace("\\", "\\\\"));
				stringBuilder.Append("\";\r\nprm.title = \"");
				stringBuilder.Append(this.Parent.Parent.ClientID);
				stringBuilder.Append("\";\r\n");
				if (this.m_ReportAgent.IsLastPageNumberKnown())
				{
					stringBuilder.Append("prm.maxpage = \"");
					stringBuilder.Append(this.m_ReportAgent.LastPageNumber);
					stringBuilder.Append("\";\r\n");
				}
				if (printerInfo != null)
				{
					stringBuilder.Append("prm.paperorientation = \"");
					stringBuilder.Append((int)printerInfo.Orientation);
					stringBuilder.Append("\";\r\nprm.papersize = \"");
					stringBuilder.Append((int)printerInfo.PaperSize);
					stringBuilder.Append("\";\r\nprm.drivername = \"");
					stringBuilder.Append(printerInfo.DriverName);
					stringBuilder.Append("\";\r\nprm.usedefprinter = \"");
					stringBuilder.Append(printerInfo.UseDefaultPrinter ? "1" : "0");
					stringBuilder.Append("\";\r\nprm.usedefprintersettings = \"");
					stringBuilder.Append(printerInfo.UseDefaultPrinterSettings ? "1" : "0");
					stringBuilder.Append("\";\r\n");
				}
				stringBuilder.Append("prm.sendpostdataonce = \"0\";\r\nwindow.showModalDialog('");
				stringBuilder.Append(this.getPrintHostPageURL());
				stringBuilder.Append("', prm, 'dialogHeight:250px;dialogWidth:300px;scroll:no;status:no');\r\n// -->\r\n</SCRIPT>\r\n");
				CrystalReportClientScriptManager.RegisterClientScriptBlock(this, "clientPrinthtmlScript", stringBuilder.ToString(), false);
			}
			else
			{
				this.renderExportDialog();
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00009A90 File Offset: 0x00008A90
		private string CreatePostBack(string target, string argument)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0}={1}", "__EVENTTARGET", HttpUtility.UrlEncode(target));
			stringBuilder.Append('&');
			stringBuilder.AppendFormat("{0}={1}", "__EVENTARGUMENT", HttpUtility.UrlEncode(argument));
			string value = "";
			if (this.m_ExportButton != null)
			{
				value = this.m_ExportButton.UniqueID + ".";
			}
			string value2 = "";
			if (this.m_PrintButton != null)
			{
				value2 = this.m_PrintButton.UniqueID + ".";
			}
			foreach (object obj in this.Page.Request.Form)
			{
				string text = (string)obj;
				if (text.IndexOf(value) == -1)
				{
					if (text.IndexOf(value2) == -1)
					{
						string text2 = text;
						if (text2 == null)
						{
							goto IL_110;
						}
						if (!(text2 == "__EVENTTARGET") && !(text2 == "__EVENTARGUMENT"))
						{
							goto IL_110;
						}
						continue;
						IL_110:
						foreach (string str in this.Page.Request.Form.GetValues(text))
						{
							stringBuilder.Append('&');
							stringBuilder.AppendFormat("{0}={1}", HttpUtility.UrlEncode(text), HttpUtility.UrlEncode(str));
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00009C5C File Offset: 0x00008C5C
		private string CreatePostBackFormFields(string target, string argument)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("<input type='hidden' name='{0}' value='{1}'>", "__EVENTTARGET", target);
			stringBuilder.AppendFormat("<input type='hidden' name='{0}' value='{1}'>", "__EVENTARGUMENT", argument);
			string value = "";
			if (this.m_ExportButton != null)
			{
				value = this.m_ExportButton.UniqueID + ".";
			}
			string value2 = "";
			if (this.m_PrintButton != null)
			{
				value2 = this.m_PrintButton.UniqueID + ".";
			}
			foreach (object obj in this.Page.Request.Form)
			{
				string text = (string)obj;
				if (text.IndexOf(value) == -1)
				{
					if (text.IndexOf(value2) == -1)
					{
						string text2 = text;
						if (text2 == null)
						{
							goto IL_FA;
						}
						if (!(text2 == "__EVENTTARGET") && !(text2 == "__EVENTARGUMENT"))
						{
							goto IL_FA;
						}
						continue;
						IL_FA:
						foreach (string s in this.Page.Request.Form.GetValues(text))
						{
							stringBuilder.AppendFormat("<input type='hidden' name='{0}' value='{1}'>", HttpUtility.HtmlEncode(text), HttpUtility.HtmlEncode(s));
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00009E08 File Offset: 0x00008E08
		internal void ClearViewList()
		{
			this.EnsureChildControls();
			if (this.m_ViewList != null)
			{
				if (this.m_ViewList.Items != null)
				{
					this.m_ViewList.Items.Clear();
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (set) Token: 0x06000150 RID: 336 RVA: 0x00009E58 File Offset: 0x00008E58
		internal bool EnableToolTips
		{
			set
			{
				this.m_bEnableToolTips = value;
				this.EnsureChildControls();
				int count = this.Controls.Count;
				int num = 0;
				for (int i = 0; i < count; i++)
				{
					if (this.Controls[i] is WebControl)
					{
						WebControl webControl = (WebControl)this.Controls[i];
						if (this.m_bEnableToolTips)
						{
							webControl.ToolTip = (string)this.m_tooltipArrayList[num++];
						}
						else
						{
							webControl.ToolTip = "";
						}
					}
				}
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00009F00 File Offset: 0x00008F00
		private void SetFocusControl(WebControl control)
		{
			if (control.Enabled)
			{
				string script = string.Concat(new string[]
				{
					"<script language='javascript'><!--",
					Environment.NewLine,
					"var c=document.getElementById('",
					control.ClientID,
					"');if(c!=null&&!c.disabled){c.focus();}",
					Environment.NewLine,
					"--></script>"
				});
				CrystalReportClientScriptManager.RegisterStartupScript(this, "CrystalToolbarFocus", script, false);
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00009F72 File Offset: 0x00008F72
		private static void LinkTextBoxToButton(TextBox textBox, Control button)
		{
			textBox.Attributes["onkeypress"] = string.Format("if ((event.which && event.which == 13) || (event.keyCode && event.keyCode == 13)) {{ document.getElementById('{0}').click(); return false;}}", button.ClientID);
			textBox.AutoPostBack = false;
		}

		// Token: 0x040000BE RID: 190
		protected const int DEFAULT_ZOOM_FACTOR_SEL_INDEX = 3;

		// Token: 0x040000BF RID: 191
		private const string TOOLBAR_ITEM_TD = "<td nowrap width={0}>";

		// Token: 0x040000C0 RID: 192
		private const string TOOLBAR_PAGE_RANGE_TD = "<td nowrap valign=middle align=center width={0}>";

		// Token: 0x040000C1 RID: 193
		private const string InputFieldFormat = "<input type='hidden' name='{0}' value='{1}'>";

		// Token: 0x040000C2 RID: 194
		private const string PostDataFormat = "{0}={1}";

		// Token: 0x040000C3 RID: 195
		private const string PRINTCONTROL_NSREG_VERSION = "Plugins/Crystal Decisions/10.0/ActiveX Print Control";

		// Token: 0x040000C4 RID: 196
		private const string PRINTCONTROL_CONFIG_PATH = "businessObjects/crystalReports/printControl";

		// Token: 0x040000C5 RID: 197
		protected static readonly object EventNavigate = new object();

		// Token: 0x040000C6 RID: 198
		protected static readonly object EventSearch = new object();

		// Token: 0x040000C7 RID: 199
		protected static readonly object EventDrillUp = new object();

		// Token: 0x040000C8 RID: 200
		protected static readonly object EventRefresh = new object();

		// Token: 0x040000C9 RID: 201
		protected static readonly object EventZoom = new object();

		// Token: 0x040000CA RID: 202
		private static readonly string VS_CUSTOM_ZOOM = "cz";

		// Token: 0x040000CB RID: 203
		private static readonly string VS_BUTTON_STATE = "bs";

		// Token: 0x040000CC RID: 204
		private static readonly string VS_INITIAL_SEARCH_PAGE_NUMBER = "sipn";

		// Token: 0x040000CD RID: 205
		private static readonly string VS_SEARCH_HAS_WRAPPED = "shw";

		// Token: 0x040000CE RID: 206
		private static readonly string VS_PREV_SEARCH_TEXT = "pst";

		// Token: 0x040000CF RID: 207
		private static readonly int PageNavigationMask = BitVector32.CreateMask();

		// Token: 0x040000D0 RID: 208
		private static readonly int GotoPageMask = BitVector32.CreateMask(ViewerToolbar.PageNavigationMask);

		// Token: 0x040000D1 RID: 209
		private static readonly int SearchMask = BitVector32.CreateMask(ViewerToolbar.GotoPageMask);

		// Token: 0x040000D2 RID: 210
		private static readonly int ZoomListMask = BitVector32.CreateMask(ViewerToolbar.SearchMask);

		// Token: 0x040000D3 RID: 211
		private static readonly int DrillUpMask = BitVector32.CreateMask(ViewerToolbar.ZoomListMask);

		// Token: 0x040000D4 RID: 212
		private static readonly int RefreshMask = BitVector32.CreateMask(ViewerToolbar.DrillUpMask);

		// Token: 0x040000D5 RID: 213
		private static readonly int GroupTreeMask = BitVector32.CreateMask(ViewerToolbar.RefreshMask);

		// Token: 0x040000D6 RID: 214
		private static readonly int GroupTreeStateMask = BitVector32.CreateMask(ViewerToolbar.GroupTreeMask);

		// Token: 0x040000D7 RID: 215
		private static readonly int ExportMask = BitVector32.CreateMask(ViewerToolbar.GroupTreeStateMask);

		// Token: 0x040000D8 RID: 216
		private static readonly int PrintMask = BitVector32.CreateMask(ViewerToolbar.ExportMask);

		// Token: 0x040000D9 RID: 217
		private static readonly int LogoMask = BitVector32.CreateMask(ViewerToolbar.PrintMask);

		// Token: 0x040000DA RID: 218
		private static readonly int ViewListMask = BitVector32.CreateMask(ViewerToolbar.LogoMask);

		// Token: 0x040000DB RID: 219
		private BitVector32 m_ButtonState = new BitVector32(-1);

		// Token: 0x040000DC RID: 220
		private Hashtable m_viewState = null;

		// Token: 0x040000DD RID: 221
		protected ReportAgent m_ReportAgent = null;

		// Token: 0x040000DE RID: 222
		protected ToolbarButton m_FirstButton = null;

		// Token: 0x040000DF RID: 223
		protected ToolbarButton m_PrevButton = null;

		// Token: 0x040000E0 RID: 224
		protected ToolbarButton m_NextButton = null;

		// Token: 0x040000E1 RID: 225
		protected ToolbarButton m_LastButton = null;

		// Token: 0x040000E2 RID: 226
		protected Label m_PageRangeText = null;

		// Token: 0x040000E3 RID: 227
		internal TextBox m_GotoPageTextBox = null;

		// Token: 0x040000E4 RID: 228
		protected ToolbarButton m_GotoPageButton = null;

		// Token: 0x040000E5 RID: 229
		internal TextBox m_SearchTextBox = null;

		// Token: 0x040000E6 RID: 230
		protected ToolbarButton m_SearchButton = null;

		// Token: 0x040000E7 RID: 231
		protected ToolbarButton m_DrillUpButton = null;

		// Token: 0x040000E8 RID: 232
		protected ToolbarButton m_RefreshButton = null;

		// Token: 0x040000E9 RID: 233
		protected ToolbarButton m_ExportButton = null;

		// Token: 0x040000EA RID: 234
		protected ToolbarButton m_PrintButton = null;

		// Token: 0x040000EB RID: 235
		protected ToolbarButton m_ShowGroupTreeButton = null;

		// Token: 0x040000EC RID: 236
		protected HyperLink m_CrystalImage = null;

		// Token: 0x040000ED RID: 237
		protected DropDownList m_ZoomList = null;

		// Token: 0x040000EE RID: 238
		protected DropDownList m_ViewList = null;

		// Token: 0x040000EF RID: 239
		protected bool m_bSeparatePages = true;

		// Token: 0x040000F0 RID: 240
		protected bool m_bAllowContentOverflow = true;

		// Token: 0x040000F1 RID: 241
		protected Unit m_Top = new Unit(0);

		// Token: 0x040000F2 RID: 242
		protected Unit m_Left = new Unit(0);

		// Token: 0x040000F3 RID: 243
		protected int customZoomFactorItemIndex = -1;

		// Token: 0x040000F4 RID: 244
		protected bool m_bIsExporting = false;

		// Token: 0x040000F5 RID: 245
		private bool m_bIsPrinting = false;

		// Token: 0x040000F6 RID: 246
		protected string m_strExportType;

		// Token: 0x040000F7 RID: 247
		private string m_css = null;

		// Token: 0x040000F8 RID: 248
		private bool m_bDesignTime = false;

		// Token: 0x040000F9 RID: 249
		private bool m_bEnableToolTips = true;

		// Token: 0x040000FA RID: 250
		private int m_initialSearchPageNumber;

		// Token: 0x040000FB RID: 251
		private bool m_searchHasWrapped = false;

		// Token: 0x040000FC RID: 252
		private string m_searchText = null;

		// Token: 0x040000FD RID: 253
		private bool m_hasSearchedForText = false;

		// Token: 0x040000FE RID: 254
		private ArrayList m_tooltipArrayList = new ArrayList();

		// Token: 0x040000FF RID: 255
		protected ToolbarStyle m_style = new ToolbarStyle();

		// Token: 0x04000100 RID: 256
		private string m_ImagesFolderUrl = null;
	}
}
