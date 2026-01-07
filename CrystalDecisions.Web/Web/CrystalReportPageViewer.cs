using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000018 RID: 24
	[ToolboxItem(false)]
	internal class CrystalReportPageViewer : WebControl, IPostBackEventHandler, INamingContainer
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00004540 File Offset: 0x00003540
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00004558 File Offset: 0x00003558
		protected Hashtable StateTable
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

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004564 File Offset: 0x00003564
		// (set) Token: 0x060000AD RID: 173 RVA: 0x0000457C File Offset: 0x0000357C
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

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004588 File Offset: 0x00003588
		// (set) Token: 0x060000AF RID: 175 RVA: 0x000045A0 File Offset: 0x000035A0
		internal int ZoomFactor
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

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000045AC File Offset: 0x000035AC
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x000045C4 File Offset: 0x000035C4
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

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000045D0 File Offset: 0x000035D0
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x000045E8 File Offset: 0x000035E8
		internal virtual bool BestFitPage
		{
			get
			{
				return this.m_bBestFitPage;
			}
			set
			{
				this.m_bBestFitPage = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x000045F4 File Offset: 0x000035F4
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000460C File Offset: 0x0000360C
		internal virtual bool ShowAllPageIds
		{
			get
			{
				return this.m_bShowAllPageIds;
			}
			set
			{
				this.m_bShowAllPageIds = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004618 File Offset: 0x00003618
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00004630 File Offset: 0x00003630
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

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x0000463C File Offset: 0x0000363C
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00004654 File Offset: 0x00003654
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004660 File Offset: 0x00003660
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00004687 File Offset: 0x00003687
		internal DrillEventHandler DrillDown
		{
			get
			{
				return (DrillEventHandler)base.Events[CrystalReportPageViewer.EventDrillDown];
			}
			set
			{
				base.Events[CrystalReportPageViewer.EventDrillDown] = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000469C File Offset: 0x0000369C
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000046C3 File Offset: 0x000036C3
		internal DrillSubreportEventHandler DrillDownSubreport
		{
			get
			{
				return (DrillSubreportEventHandler)base.Events[CrystalReportPageViewer.EventDrillDownSubreport];
			}
			set
			{
				base.Events[CrystalReportPageViewer.EventDrillDownSubreport] = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000BE RID: 190 RVA: 0x000046D8 File Offset: 0x000036D8
		// (set) Token: 0x060000BF RID: 191 RVA: 0x000046FF File Offset: 0x000036FF
		internal InternalBubbleUpEventHandler InternalBubbleUp
		{
			get
			{
				return (InternalBubbleUpEventHandler)base.Events[CrystalReportPageViewer.EventInternalBubbleUp];
			}
			set
			{
				base.Events[CrystalReportPageViewer.EventInternalBubbleUp] = value;
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004714 File Offset: 0x00003714
		internal CrystalReportPageViewer(ReportAgent reportAgent)
		{
			this.m_ReportAgent = reportAgent;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004774 File Offset: 0x00003774
		protected override void LoadViewState(object viewState)
		{
			if (viewState != null)
			{
				this.StateTable = (Hashtable)viewState;
				if (this.StateTable.Contains(CrystalReportPageViewer.VS_SEPARATE_PAGES))
				{
					this.SeparatePages = (bool)this.StateTable[CrystalReportPageViewer.VS_SEPARATE_PAGES];
				}
				if (this.StateTable.Contains(CrystalReportPageViewer.VS_ZOOM_FACTOR))
				{
					this.ZoomFactor = (int)this.StateTable[CrystalReportPageViewer.VS_ZOOM_FACTOR];
					if (this.Parent != null && this.Parent is CrystalReportViewer)
					{
						((CrystalReportViewer)this.Parent).PageZoomFactor = this.ZoomFactor;
					}
				}
				if (this.StateTable.Contains(CrystalReportPageViewer.VS_BEST_FIT_PAGE))
				{
					this.BestFitPage = (bool)this.StateTable[CrystalReportPageViewer.VS_BEST_FIT_PAGE];
				}
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004870 File Offset: 0x00003870
		public virtual void RaisePostBackEvent(string eventArgument)
		{
			if (eventArgument != null)
			{
				Hashtable hashtable = ViewerGlobal.ParseArgument(this.Context, eventArgument);
				if (hashtable.ContainsKey("coord"))
				{
					this.OnChartDrillDownInternal(hashtable);
				}
				else if (hashtable.ContainsKey("subrpt"))
				{
					this.OnSubreportDrillDownInternal(hashtable);
				}
				else if (hashtable.ContainsKey("brch"))
				{
					this.OnPageDrillDownInternal(hashtable);
				}
				else if (hashtable.ContainsKey("navbookmark"))
				{
					InternalBubbleUpEventArgs e = new InternalBubbleUpEventArgs(hashtable);
					this.FireInternalBubbleUpEvent(e);
				}
			}
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004918 File Offset: 0x00003918
		protected override object SaveViewState()
		{
			if (this.StateTable == null)
			{
				this.StateTable = new Hashtable();
			}
			if (!this.SeparatePages || this.StateTable.Contains(CrystalReportPageViewer.VS_SEPARATE_PAGES))
			{
				this.StateTable[CrystalReportPageViewer.VS_SEPARATE_PAGES] = this.SeparatePages;
			}
			if (this.ZoomFactor != 100 || this.StateTable.Contains(CrystalReportPageViewer.VS_ZOOM_FACTOR))
			{
				this.StateTable[CrystalReportPageViewer.VS_ZOOM_FACTOR] = this.ZoomFactor;
			}
			if (!this.BestFitPage || this.StateTable.Contains(CrystalReportPageViewer.VS_BEST_FIT_PAGE))
			{
				this.StateTable[CrystalReportPageViewer.VS_BEST_FIT_PAGE] = this.BestFitPage;
			}
			return (this.StateTable.Count > 0) ? this.StateTable : null;
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004A1C File Offset: 0x00003A1C
		protected override void Render(HtmlTextWriter output)
		{
			HtmlTextWriter htmlTextWriter = output;
			StringWriter stringWriter = null;
			if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
			{
				stringWriter = new StringWriter();
				htmlTextWriter = new HtmlTextWriter(stringWriter);
			}
			htmlTextWriter.WriteLine("<A NAME=\"page\"></A>");
			HtmlContent htmlContent = this.m_ReportAgent.RenderPage(this.GetPostBackPrefix(), this.UniqueID, this.m_bSeparatePages, this.m_ZoomFactor, this.m_bShowAllPageIds);
			htmlTextWriter.WriteLine(htmlContent.Script);
			htmlTextWriter.WriteLine(htmlContent.Style);
			if (this.m_ReportAgent.IsUpLevel)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<div class=\"crystalstyle\" style=\"");
				if (!this.BestFitPage || this.ZoomFactor > 100)
				{
					stringBuilder.Append("overflow:auto;");
				}
				stringBuilder.Append("width:");
				stringBuilder.Append(this.Width);
				stringBuilder.Append(";height:");
				stringBuilder.Append(this.Height);
				stringBuilder.Append(";position:absolute;top:");
				stringBuilder.Append(this.Top);
				stringBuilder.Append(";left:");
				stringBuilder.Append(this.Left);
				stringBuilder.Append("\">");
				htmlTextWriter.WriteLine(stringBuilder.ToString());
			}
			else
			{
				htmlTextWriter.WriteLine("<tr><td>");
			}
			htmlTextWriter.WriteLine(htmlContent.Body);
			if (this.m_ReportAgent.IsUpLevel)
			{
				htmlTextWriter.WriteLine("</div>");
			}
			else
			{
				htmlTextWriter.WriteLine("</td></tr>");
			}
			if (ViewerGlobal.IsNetscape6Up || ViewerGlobal.IsSafari)
			{
				output.Write(stringWriter.GetStringBuilder().ToString());
			}
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004C08 File Offset: 0x00003C08
		internal virtual void FireDrillDownEvent(DrillEventArgs e)
		{
			DrillEventHandler drillEventHandler = (DrillEventHandler)base.Events[CrystalReportPageViewer.EventDrillDown];
			if (drillEventHandler != null)
			{
				drillEventHandler(this, e);
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004C40 File Offset: 0x00003C40
		internal virtual void FireDrillDownSubreportEvent(DrillSubreportEventArgs e)
		{
			DrillSubreportEventHandler drillSubreportEventHandler = (DrillSubreportEventHandler)base.Events[CrystalReportPageViewer.EventDrillDownSubreport];
			if (drillSubreportEventHandler != null)
			{
				drillSubreportEventHandler(this, e);
			}
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004C78 File Offset: 0x00003C78
		internal virtual void FireInternalBubbleUpEvent(InternalBubbleUpEventArgs e)
		{
			InternalBubbleUpEventHandler internalBubbleUpEventHandler = (InternalBubbleUpEventHandler)base.Events[CrystalReportPageViewer.EventInternalBubbleUp];
			if (internalBubbleUpEventHandler != null)
			{
				internalBubbleUpEventHandler(this, e);
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004CB0 File Offset: 0x00003CB0
		protected virtual void OnPageDrillDownInternal(Hashtable argumentTable)
		{
			string sValue = (string)argumentTable["brch"];
			TotallerNodeID totallerNodeID = new TotallerNodeID();
			totallerNodeID.GroupPath = ViewerGlobal.ConvertStringToIntArray(sValue);
			totallerNodeID.GroupLevel = (short)totallerNodeID.GroupPath.Length;
			string groupNamePath = null;
			if (argumentTable.ContainsKey("gnpath"))
			{
				groupNamePath = (string)argumentTable["gnpath"];
			}
			totallerNodeID.GroupNamePath = groupNamePath;
			if (argumentTable.ContainsKey("drillname"))
			{
				totallerNodeID.GroupName = (string)argumentTable["drillname"];
			}
			DrillEventArgs e = new DrillEventArgs(this.m_ReportAgent.PageRequestContext.ViewContext, totallerNodeID);
			this.FireDrillDownEvent(e);
			this.UpdateViewContextFromDrillEvent(e);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004D74 File Offset: 0x00003D74
		private void UpdateViewContextFromDrillEvent(DrillEventArgs e)
		{
			if (!e.Handled)
			{
				if (e.NewGroupPath != null && e.NewGroupPath.Length > 0)
				{
					if (this.m_ReportAgent.PageRequestContext.ViewContext == null)
					{
						this.m_ReportAgent.PageRequestContext.ViewContext = new TotallerNodeID();
					}
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupLevel = e.NewGroupLevel;
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupName = e.NewGroupName;
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupPath = ViewerGlobal.ConvertStringToIntArray(e.NewGroupPath);
					this.m_ReportAgent.PageRequestContext.ViewContext.GroupNamePath = e.NewGroupNamePath;
				}
				this.m_ReportAgent.PageRequestContext.PageNumber = 1;
				this.m_ReportAgent.ResetLastPageNumber();
				if (this.Parent is CrystalReportViewer)
				{
					if (((CrystalReportViewer)this.Parent).GroupTree != null)
					{
						((CrystalReportViewer)this.Parent).GroupTree.DisplayGroupPath = string.Empty;
					}
				}
			}
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004EC4 File Offset: 0x00003EC4
		protected virtual void OnChartDrillDownInternal(Hashtable argumentTable)
		{
			string text = (string)argumentTable["coord"];
			if (!text.Equals(string.Empty))
			{
				string[] array = text.Split(ViewerGlobal.DASH_SPLIT_CHAR);
				int[] array2 = new int[2];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = (int)double.Parse(array[i]);
				}
				string s = (string)argumentTable["pagenumber"];
				int pageNumber = int.Parse(s);
				this.m_ReportAgent.PageRequestContext.PageNumber = pageNumber;
				PageRequestContext pageRequestContext = null;
				try
				{
					pageRequestContext = this.m_ReportAgent.DrillGraph(array2[0], array2[1]);
				}
				catch
				{
					return;
				}
				DrillEventArgs drillEventArgs = new DrillEventArgs(this.m_ReportAgent.PageRequestContext.ViewContext, pageRequestContext.ViewContext);
				this.FireDrillDownEvent(drillEventArgs);
				this.UpdateViewContextFromDrillEvent(drillEventArgs);
				if (!drillEventArgs.Handled)
				{
					this.m_ReportAgent.PageRequestContext.PageNumber = pageRequestContext.PageNumber;
				}
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004FE0 File Offset: 0x00003FE0
		protected virtual void OnSubreportDrillDownInternal(Hashtable argumentTable)
		{
			string text = (string)argumentTable["subrpt"];
			if (!text.Equals(string.Empty))
			{
				string[] array = text.Split(ViewerGlobal.COLON_SPLIT_CHAR);
				int x = 0;
				int y = 0;
				int num = array[4].IndexOf('-');
				int num2 = array[4].IndexOf('&');
				if (num != -1)
				{
					x = int.Parse(array[4].Substring(0, num));
					if (num2 == -1)
					{
						y = int.Parse(array[4].Substring(num + 1));
					}
					else
					{
						y = int.Parse(array[4].Substring(num + 1, num2 - num - 1));
					}
				}
				SubreportContext subreportContext = new SubreportContext();
				subreportContext.ContainingGroupInfo = this.m_ReportAgent.PageRequestContext.ViewContext;
				subreportContext.SubreportName = Encoding.UTF8.GetString(Convert.FromBase64String(array[1]));
				subreportContext.PageNumber = int.Parse(array[3]);
				subreportContext.Position = new Point(x, y);
				DrillSubreportEventArgs drillSubreportEventArgs = new DrillSubreportEventArgs(this.m_ReportAgent.PageRequestContext.SubreportContext, subreportContext);
				this.FireDrillDownSubreportEvent(drillSubreportEventArgs);
				if (!drillSubreportEventArgs.Handled)
				{
					this.m_ReportAgent.PageRequestContext.SubreportContext = subreportContext;
					this.m_ReportAgent.PageRequestContext.SubreportContext.SubreportName = drillSubreportEventArgs.NewSubreportName;
					this.m_ReportAgent.PageRequestContext.SubreportContext.PageNumber = drillSubreportEventArgs.NewSubreportPageNumber;
					this.m_ReportAgent.PageRequestContext.SubreportContext.Position = drillSubreportEventArgs.NewSubreportPosition;
					this.m_ReportAgent.PageRequestContext.ViewContext = null;
					this.m_ReportAgent.PageRequestContext.PageNumber = 1;
					this.m_ReportAgent.ResetLastPageNumber();
					if (this.Parent is CrystalReportViewer)
					{
						if (((CrystalReportViewer)this.Parent).GroupTree != null)
						{
							((CrystalReportViewer)this.Parent).GroupTree.DisplayGroupPath = string.Empty;
						}
					}
				}
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0000520C File Offset: 0x0000420C
		protected virtual string GetPostBackPrefix()
		{
			return ViewerGlobal.GetPostBackPrefix(this);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005224 File Offset: 0x00004224
		internal void DrillDownInternal(TotallerNodeID groupPath)
		{
			this.m_ReportAgent.PageRequestContext.ViewContext = groupPath;
			this.m_ReportAgent.PageRequestContext.PageNumber = 1;
			this.m_ReportAgent.ResetLastPageNumber();
		}

		// Token: 0x040000B0 RID: 176
		protected static readonly object EventDrillDown = new object();

		// Token: 0x040000B1 RID: 177
		protected static readonly object EventDrillDownSubreport = new object();

		// Token: 0x040000B2 RID: 178
		protected static readonly object EventInternalBubbleUp = new object();

		// Token: 0x040000B3 RID: 179
		private static readonly string VS_ZOOM_FACTOR = "zf";

		// Token: 0x040000B4 RID: 180
		private static readonly string VS_SEPARATE_PAGES = "sp";

		// Token: 0x040000B5 RID: 181
		private static readonly string VS_BEST_FIT_PAGE = "bfp";

		// Token: 0x040000B6 RID: 182
		protected bool m_bSeparatePages = true;

		// Token: 0x040000B7 RID: 183
		protected bool m_bBestFitPage = true;

		// Token: 0x040000B8 RID: 184
		protected bool m_bShowAllPageIds = false;

		// Token: 0x040000B9 RID: 185
		protected ReportAgent m_ReportAgent = null;

		// Token: 0x040000BA RID: 186
		protected Unit m_Top = new Unit(0);

		// Token: 0x040000BB RID: 187
		protected Unit m_Left = new Unit(0);

		// Token: 0x040000BC RID: 188
		private int m_ZoomFactor = 100;

		// Token: 0x040000BD RID: 189
		private Hashtable m_viewState = null;
	}
}
