using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000032 RID: 50
	[DesignerCategory("Form")]
	[ToolboxItem(typeof(WebControlToolboxItem))]
	[ToolboxBitmap(typeof(CrystalReportPartsViewer))]
	[ToolboxData("<{0}:CrystalReportPartsViewer runat=\"server\" AutoDataBind=\"true\"></{0}:CrystalReportPartsViewer>")]
	[Designer("CrystalDecisions.Web.Design.ReportPartsViewerDesigner, CrystalDecisions.CrystalReports.Design, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304")]
	[DefaultProperty("ReportSourceID")]
	public class CrystalReportPartsViewer : CrystalReportViewerBase
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00014FB0 File Offset: 0x00013FB0
		// (set) Token: 0x0600032A RID: 810 RVA: 0x00014FC8 File Offset: 0x00013FC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(false)]
		[ViewerSysDescription("ID_ReportPartsDescr")]
		[DefaultValue(null)]
		[Browsable(false)]
		public object ReportParts
		{
			get
			{
				return this.m_ReportParts;
			}
			[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
			set
			{
				if (value == null)
				{
					this.m_ReportParts = new ReportPartsDefinition();
				}
				else if (value is string)
				{
					string text = (string)value;
					text = text.ToLower();
					XmlTextReader xmlTextReader;
					if (text.EndsWith("xml"))
					{
						xmlTextReader = new XmlTextReader(new FileStream((string)value, FileMode.Open, FileAccess.Read));
					}
					else
					{
						xmlTextReader = new XmlTextReader((string)value);
					}
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ReportPartsDefinition));
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);
					securityPermission.Assert();
					this.m_ReportParts = (ReportPartsDefinition)xmlSerializer.Deserialize(xmlTextReader);
					CodeAccessPermission.RevertAssert();
					xmlTextReader.Close();
				}
				else if (value is Stream)
				{
					XmlTextReader xmlTextReader = new XmlTextReader((Stream)value);
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(ReportPartsDefinition));
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.SerializationFormatter);
					securityPermission.Assert();
					this.m_ReportParts = (ReportPartsDefinition)xmlSerializer.Deserialize(xmlTextReader);
					CodeAccessPermission.RevertAssert();
					xmlTextReader.Close();
				}
				else
				{
					if (!(value is ReportPartsDefinition))
					{
						return;
					}
					this.m_ReportParts = (ReportPartsDefinition)value;
				}
				this.m_CurrentPartIDs = this.GetDrillDownParts(null);
				this.m_CurrentPartIDs.CompleteDataContext(this.m_ReportParts.DataContext);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00015148 File Offset: 0x00014148
		// (set) Token: 0x0600032C RID: 812 RVA: 0x00015160 File Offset: 0x00014160
		public override object ReportSource
		{
			get
			{
				return base.ReportSource;
			}
			set
			{
				if (base.ReportSource != null)
				{
					this.m_CurrentPartIDs.Clear();
				}
				base.ReportSource = value;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00015194 File Offset: 0x00014194
		// (set) Token: 0x0600032E RID: 814 RVA: 0x000151B8 File Offset: 0x000141B8
		[ViewerSysDescription("ID_RecordNumberDescr")]
		[Category("Layout")]
		[DefaultValue(10)]
		public int BatchSize
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.RecordNumber;
			}
			set
			{
				if (value <= 0 || value > 65535)
				{
					throw new ArgumentOutOfRangeException("BatchSize", ViewerSys.GetString("ID_InvalidBatchSize"));
				}
				this.EnsureChildControls();
				this.m_ReportAgent.RecordNumber = value;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00015208 File Offset: 0x00014208
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0001522C File Offset: 0x0001422C
		[ViewerSysDescription("ID_EnableDrillDownDescr")]
		[DefaultValue(true)]
		[Category("Behavior")]
		public bool EnableDrillDown
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.EnableDrillDown;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.EnableDrillDown = value;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00015244 File Offset: 0x00014244
		// (set) Token: 0x06000332 RID: 818 RVA: 0x00015268 File Offset: 0x00014268
		[Category("Appearance")]
		[DefaultValue(false)]
		[ViewerSysDescription("ID_RotateSectionsDescr")]
		public bool RotateSections
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.RotateSections;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.RotateSections = value;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00015280 File Offset: 0x00014280
		// (set) Token: 0x06000334 RID: 820 RVA: 0x000152A4 File Offset: 0x000142A4
		[Category("Appearance")]
		[DefaultValue(false)]
		[ViewerSysDescription("ID_HasBorderDescr")]
		public bool HasBorder
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.HasBorder;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.HasBorder = value;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000335 RID: 821 RVA: 0x000152BC File Offset: 0x000142BC
		// (set) Token: 0x06000336 RID: 822 RVA: 0x000152D4 File Offset: 0x000142D4
		[DefaultValue(null)]
		[ViewerSysDescription("ID_ReportTitleDescr")]
		[Category("Behavior")]
		public string ReportTitle
		{
			get
			{
				return this.m_sReportTitle;
			}
			set
			{
				this.m_sReportTitle = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000337 RID: 823 RVA: 0x000152E0 File Offset: 0x000142E0
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00015304 File Offset: 0x00014304
		[Category("Appearance")]
		[ViewerSysDescription("ID_IsDisplayTitleDescr")]
		[DefaultValue(false)]
		public bool IsDisplayTitle
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.IsDisplayTitle;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.IsDisplayTitle = value;
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0001531C File Offset: 0x0001431C
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00015340 File Offset: 0x00014340
		[ViewerSysDescription("ID_IsDisplayHeaderDescr")]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool IsDisplayHeadings
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.IsDisplayHeadings;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.IsDisplayHeadings = value;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00015358 File Offset: 0x00014358
		// (set) Token: 0x0600033C RID: 828 RVA: 0x00015370 File Offset: 0x00014370
		[ViewerSysDescription("ID_HasPageNavigationLinksDescr")]
		[DefaultValue(true)]
		[Category("Appearance")]
		public bool HasPageNavigationLinks
		{
			get
			{
				return this.m_bHasPageNavigationLinks;
			}
			set
			{
				this.m_bHasPageNavigationLinks = value;
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0001537A File Offset: 0x0001437A
		public void NextPage()
		{
			this.m_ePagingState = EnumPagingState.NextPage;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00015384 File Offset: 0x00014384
		public void PrevPage()
		{
			this.m_ePagingState = EnumPagingState.PreviousPage;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00015390 File Offset: 0x00014390
		public bool IsFirstPage()
		{
			if (this.m_ReportAgent != null)
			{
				return this.m_ReportAgent.IsFirstPage();
			}
			throw new CrystalReportsException("programming error");
		}

		// Token: 0x06000340 RID: 832 RVA: 0x000153C8 File Offset: 0x000143C8
		public bool IsLastPage()
		{
			if (this.m_ReportAgent != null)
			{
				return this.m_ReportAgent.IsLastPage();
			}
			throw new CrystalReportsException("programming error");
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00015400 File Offset: 0x00014400
		public void Refresh()
		{
			try
			{
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent.Refresh();
				}
			}
			catch (Exception e)
			{
				this.OutputTrace(e);
				throw;
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00015458 File Offset: 0x00014458
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0001547C File Offset: 0x0001447C
		[Category("Appearance")]
		[ViewerSysDescription("ID_ZoomFactorDescr")]
		[DefaultValue(100)]
		public int ZoomFactor
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.ZoomFactor;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.ZoomFactor = value;
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent.ResetCachedPage();
				}
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000344 RID: 836 RVA: 0x000154B8 File Offset: 0x000144B8
		// (set) Token: 0x06000345 RID: 837 RVA: 0x000154DC File Offset: 0x000144DC
		[ViewerSysDescription("ID_PersistLayoutDescr")]
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool PreserveLayout
		{
			get
			{
				this.EnsureChildControls();
				return this.m_ReportAgent.PersistLayout;
			}
			set
			{
				this.EnsureChildControls();
				this.m_ReportAgent.PersistLayout = value;
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x000154F4 File Offset: 0x000144F4
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			try
			{
				base.CreateChildControls();
				if (this.m_ReportAgent == null)
				{
					if (this.DesignTime)
					{
						this.m_ReportAgent = new DesignTimeReportPartsAgent();
					}
					else
					{
						this.m_ReportAgent = new ReportPartsAgent();
					}
				}
			}
			catch (Exception e)
			{
				this.OutputTrace(e);
				throw;
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00015570 File Offset: 0x00014570
		private void InitDesignTimeReportAgent()
		{
			if (this.DesignTime)
			{
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent = new DesignTimeReportPartsAgent(this.m_ReportAgent);
				}
				else
				{
					this.m_ReportAgent = new DesignTimeReportPartsAgent();
				}
				this.m_ReportAgent.WebFormPhysicalPath = this.DesignTimeWebFormPhysicalPath;
				this.EnsureChildControls();
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000155D4 File Offset: 0x000145D4
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnInit(EventArgs e)
		{
			try
			{
				this.InitDesignTimeReportAgent();
				base.OnInit(e);
				this.EnsureChildControls();
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnInitStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnInitStage);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00015650 File Offset: 0x00014650
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void LoadViewState(object viewState)
		{
			base.LoadViewState(viewState);
			if (viewState != null)
			{
				Hashtable hashtable = (Hashtable)viewState;
				if (hashtable.Contains(CrystalReportPartsViewer.VS_ZOOM_FACTOR))
				{
					this.ZoomFactor = (int)hashtable[CrystalReportPartsViewer.VS_ZOOM_FACTOR];
				}
				if (hashtable.Contains(CrystalReportPartsViewer.VS_ENABLE_DRILL_DOWN))
				{
					this.EnableDrillDown = (bool)hashtable[CrystalReportPartsViewer.VS_ENABLE_DRILL_DOWN];
				}
				if (hashtable.Contains(CrystalReportPartsViewer.VS_HAS_PAGE_NAV_LINKS))
				{
					this.HasPageNavigationLinks = (bool)hashtable[CrystalReportPartsViewer.VS_HAS_PAGE_NAV_LINKS];
				}
				if (hashtable.Contains(CrystalReportPartsViewer.VS_REPORT_TITLE))
				{
					this.ReportTitle = (string)hashtable[CrystalReportPartsViewer.VS_REPORT_TITLE];
				}
				if (hashtable.Contains(CrystalReportPartsViewer.VS_REPORT_PART_IDS))
				{
					Hashtable hashtable2 = (Hashtable)hashtable[CrystalReportPartsViewer.VS_REPORT_PART_IDS];
					if (hashtable2 != null)
					{
						this.m_CurrentPartIDs = ReportPartIDs.LoadFromHashtable(hashtable2);
					}
				}
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0001575C File Offset: 0x0001475C
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override object SaveViewState()
		{
			Hashtable hashtable = (Hashtable)base.SaveViewState();
			if (this.ZoomFactor != 100)
			{
				hashtable[CrystalReportPartsViewer.VS_ZOOM_FACTOR] = this.ZoomFactor;
			}
			if (!this.EnableDrillDown)
			{
				hashtable[CrystalReportPartsViewer.VS_ENABLE_DRILL_DOWN] = this.EnableDrillDown;
			}
			if (this.ReportTitle != null && !this.ReportTitle.Equals(string.Empty))
			{
				hashtable[CrystalReportPartsViewer.VS_REPORT_TITLE] = this.ReportTitle;
			}
			if (!this.HasPageNavigationLinks)
			{
				hashtable[CrystalReportPartsViewer.VS_HAS_PAGE_NAV_LINKS] = this.HasPageNavigationLinks;
			}
			if (this.m_CurrentPartIDs != null)
			{
				hashtable[CrystalReportPartsViewer.VS_REPORT_PART_IDS] = this.m_CurrentPartIDs.SaveToHashtable();
			}
			return hashtable;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0001583C File Offset: 0x0001483C
		private ReportPartIDs GetDrillDownParts(string name)
		{
			ReportPartIDs result;
			if (name == null)
			{
				result = this.m_ReportParts.GetReportPartIDs();
			}
			else
			{
				result = this.m_ReportParts.FindDrillDownParts(name);
			}
			return result;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00015874 File Offset: 0x00014874
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.m_ReportAgent != null)
			{
				try
				{
					if (!ViewerGlobal.IsMobileDevice)
					{
						output.Write("\r<LINK rel=\"stylesheet\" type=\"text/css\" href=\"");
						if (this.m_css == null || this.m_css.Length == 0)
						{
							output.Write(ViewerGlobal.ASPNETClientFolderURL + "/CrystalReportWebFormViewer4/css/default.css");
						}
						else
						{
							output.Write(this.m_css);
						}
						output.Write("\">");
					}
					if (this.m_ReportAgent.ReportSource == null)
					{
						if (this.DesignTime)
						{
							this.AddAttributesToRender(output);
							output.RenderBeginTag(HtmlTextWriterTag.Div);
							output.Write(base.GetNoReportSourceHTML());
							output.RenderEndTag();
						}
					}
					else if (this.m_bPromptDatabaseLogon)
					{
						if (!ViewerGlobal.IsMobileDevice)
						{
							this.RenderStartTags(output);
							base.DatabaseLogOnList.RenderControl(output);
							this.RenderEndTags(output);
						}
						else
						{
							output.RenderBeginTag(HtmlTextWriterTag.P);
							output.Write(ViewerSys.GetString("ID_LogonPromptNotSupported"));
							output.RenderEndTag();
						}
					}
					else if (this.m_bPromptParameter)
					{
						if (!ViewerGlobal.IsMobileDevice)
						{
							this.RenderStartTags(output);
							base.ParameterList.RenderControl(output);
							this.RenderEndTags(output);
						}
						else
						{
							output.RenderBeginTag(HtmlTextWriterTag.P);
							output.Write(ViewerSys.GetString("ID_ParamPromptNotSupported"));
							output.RenderEndTag();
						}
					}
					else if (this.m_ReportParts.ReportPartNodes.Count == 0 && this.m_CurrentPartIDs.Count == 0)
					{
						if (this.DesignTime)
						{
							this.AddAttributesToRender(output);
							output.RenderBeginTag(HtmlTextWriterTag.Div);
							output.Write(this.GetNoReportPartsHTML());
							output.RenderEndTag();
						}
					}
					else if (this.m_LastErrMessage.Length != 0)
					{
						if (this.DesignTime)
						{
							this.AddAttributesToRender(output);
							output.RenderBeginTag(HtmlTextWriterTag.Div);
							output.Write(ViewerGlobal.GetNoReportSourceHTML(this.m_LastErrMessage, base.Site, this.ID, this.Width, this.Height, base.GetType()));
							output.RenderEndTag();
							this.m_LastErrMessage = string.Empty;
						}
					}
					else
					{
						if (!SharedUtils.StringIsEmpty(this.m_ErrorMessage))
						{
							output.Write(this.m_ErrorMessage);
							this.m_ErrorMessage = string.Empty;
						}
						if (this.m_ReportAgent.HasReportPartsData)
						{
							string postBackPrefix = ViewerGlobal.GetPostBackPrefix(this);
							HtmlContent htmlContent = this.m_ReportAgent.Render(postBackPrefix, this.UniqueID, this.HasPageNavigationLinks);
							if (!ViewerGlobal.IsMobileDevice)
							{
								this.RenderStartTags(output);
							}
							if (htmlContent.Script.Length > 0)
							{
								output.WriteLine(htmlContent.Script);
							}
							if (htmlContent.Style.Length > 0)
							{
								output.WriteLine(htmlContent.Style);
							}
							if (htmlContent.Body.Length > 0)
							{
								output.WriteLine(htmlContent.Body);
							}
							if (!ViewerGlobal.IsMobileDevice)
							{
								this.RenderEndTags(output);
							}
						}
						else if (this.DesignTime)
						{
							this.AddAttributesToRender(output);
							output.RenderBeginTag(HtmlTextWriterTag.Div);
							output.Write(this.GetNoDataHTML());
							output.RenderEndTag();
						}
					}
				}
				catch (Exception e)
				{
					output.WriteLine(base.GetErrorDisplayHTML(e));
				}
				catch
				{
					CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
					output.WriteLine(base.GetErrorDisplayHTML(e2));
				}
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00015CA8 File Offset: 0x00014CA8
		protected void RenderStartTags(HtmlTextWriter output)
		{
			this.AddAttributesToRender(output);
			if (this.BorderStyle != BorderStyle.None && this.BorderStyle != BorderStyle.NotSet)
			{
				Color borderColor = this.BorderColor;
				if (!borderColor.IsEmpty)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Bordercolor, ColorTranslator.ToHtml(borderColor));
				}
			}
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			if (this.m_ReportAgent.IsUpLevel)
			{
				output.WriteLine("<tr><td>");
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<div ");
				if (this.PreserveLayout)
				{
					stringBuilder.Append("class=\"crystalstyle\" ");
				}
				else
				{
					stringBuilder.Append("class=\"crystalpartstyle\" ");
				}
				stringBuilder.Append("style=\"");
				if (!this.Width.IsEmpty)
				{
					stringBuilder.Append("width:");
					stringBuilder.Append(this.Width.ToString());
					stringBuilder.Append(";");
				}
				if (!this.Height.IsEmpty)
				{
					stringBuilder.Append("height:");
					stringBuilder.Append(this.Height.ToString());
					stringBuilder.Append(";");
				}
				stringBuilder.Append("position:relative\">");
				output.WriteLine(stringBuilder.ToString());
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00015E14 File Offset: 0x00014E14
		protected void RenderEndTags(HtmlTextWriter output)
		{
			if (this.m_ReportAgent.IsUpLevel)
			{
				output.WriteLine("</div>");
				output.WriteLine("</td></tr>");
			}
			output.RenderEndTag();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00015E58 File Offset: 0x00014E58
		public virtual void DesignTimeRender(HtmlTextWriter output)
		{
			if (this.m_ReportAgent == null)
			{
				string text = null;
				text.GetType();
			}
			this.InitDesignTimeReportAgent();
			this.OnPreRender(null);
			this.Render(output);
			this.m_ErrorMessage = string.Empty;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00015EA3 File Offset: 0x00014EA3
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		public override void Dispose()
		{
			this.m_ReportAgent.Dispose();
			base.Dispose();
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00015EBC File Offset: 0x00014EBC
		// (set) Token: 0x06000352 RID: 850 RVA: 0x00015ED4 File Offset: 0x00014ED4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ReportAgentBase ReportAgent
		{
			get
			{
				return this.m_ReportAgent;
			}
			set
			{
				if (value is ReportPartsAgent)
				{
					this.m_ReportAgent = (ReportPartsAgent)value;
					return;
				}
				throw new CrystalReportsException("Programming Error");
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x00015F0C File Offset: 0x00014F0C
		protected override bool HandleCrystalEvent(Hashtable argumentTable)
		{
			bool result;
			if (base.HandleCrystalEvent(argumentTable))
			{
				result = true;
			}
			else if (argumentTable.ContainsKey("navnext"))
			{
				this.OnNextPageInternal();
				result = true;
			}
			else if (argumentTable.ContainsKey("navprev"))
			{
				this.OnPrevPageInternal();
				result = true;
			}
			else if (argumentTable.ContainsKey("coord"))
			{
				this.OnChartDrillDownInternal(argumentTable);
				result = true;
			}
			else if (argumentTable.ContainsKey("brch"))
			{
				this.OnFieldDrillDownInternal(argumentTable);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00015FB4 File Offset: 0x00014FB4
		internal void FireFieldDrillDown(object source, DrillDownEventArgs e)
		{
			DrillDownEventHandler drillDownEventHandler = (DrillDownEventHandler)base.Events[CrystalReportPartsViewer.EventFieldDrillDown];
			if (drillDownEventHandler != null)
			{
				drillDownEventHandler(this, e);
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00015FEC File Offset: 0x00014FEC
		internal void FireChartDrillDown(object source, DrillDownEventArgs e)
		{
			DrillDownEventHandler drillDownEventHandler = (DrillDownEventHandler)base.Events[CrystalReportPartsViewer.EventChartDrillDown];
			if (drillDownEventHandler != null)
			{
				drillDownEventHandler(this, e);
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00016024 File Offset: 0x00015024
		protected virtual void OnFieldDrillDownInternal(Hashtable argumentTable)
		{
			string text = (string)argumentTable["name"];
			string text2 = null;
			string text3 = null;
			if (argumentTable.ContainsKey("brch"))
			{
				text2 = (string)argumentTable["brch"];
			}
			if (argumentTable.ContainsKey("gnpath"))
			{
				text3 = (string)argumentTable["gnpath"];
			}
			string sDrilldownPartName = null;
			if (argumentTable.ContainsKey("nextpart"))
			{
				sDrilldownPartName = (string)argumentTable["nextpart"];
			}
			ReportPartIDs currentPartIDs = this.m_CurrentPartIDs;
			this.m_CurrentPartIDs = this.GetDrillDownParts(text);
			SharedUtils.SetToDefaultDrilldownIfNeeded(ref this.m_CurrentPartIDs, text, text2, sDrilldownPartName);
			if (this.m_CurrentPartIDs.Count > 0 && !text.Equals(this.m_CurrentPartIDs[0].ObjectName))
			{
				if (text2[0] == '/')
				{
					text2 += "/*";
				}
				else
				{
					text2 += "-*";
				}
			}
			this.m_CurrentPartIDs.CompleteDataContext(text2);
			DrillDownEventArgs drillDownEventArgs = new DrillDownEventArgs();
			drillDownEventArgs.ObjectName = text;
			if (text3 != null)
			{
				drillDownEventArgs.DataContext = text3;
			}
			else
			{
				drillDownEventArgs.DataContext = text2;
			}
			drillDownEventArgs.DrillDownParts = this.m_CurrentPartIDs;
			drillDownEventArgs.GroupPath = text2;
			this.FireFieldDrillDown(this, drillDownEventArgs);
			if (!drillDownEventArgs.Handled)
			{
				this.m_ReportAgent.ResetContext();
			}
			else
			{
				this.m_CurrentPartIDs = currentPartIDs;
			}
		}

		// Token: 0x06000357 RID: 855 RVA: 0x000161C0 File Offset: 0x000151C0
		protected override void NavigateToInternal(string sUri, string sDataContext, string sObjectName, ref bool bRollbackRptSrc)
		{
			try
			{
				ReportPartBookmark reportPartBookmark = new ReportPartBookmark();
				reportPartBookmark.DataContext = sDataContext;
				reportPartBookmark.ObjectName = sObjectName;
				reportPartBookmark.ReportUri = sUri;
				ReportPartNavigationResult reportPartNavigationResult = new ReportPartNavigationResult();
				reportPartNavigationResult.PageNumber = 0;
				reportPartNavigationResult.SectionNumber = -1;
				reportPartNavigationResult.DrillDownContext = null;
				ReportPartBookmarkNavigationEventArgs reportPartBookmarkNavigationEventArgs = new ReportPartBookmarkNavigationEventArgs();
				reportPartBookmarkNavigationEventArgs.ReportPartBookmark = reportPartBookmark;
				reportPartBookmarkNavigationEventArgs.NavigationResult = reportPartNavigationResult;
				this.m_ReportAgent.GetReportInfo();
				base.FireReportPartBookmarkNavigationEvent(reportPartBookmarkNavigationEventArgs);
				bRollbackRptSrc = reportPartBookmarkNavigationEventArgs.Handled;
				if (!reportPartBookmarkNavigationEventArgs.Handled)
				{
					this.m_CurrentPartIDs = SharedUtils.SetCurrentPartsFromPartName(sDataContext, sObjectName, null);
					this.m_ReportAgent.ResetContext();
				}
			}
			catch (Exception ex)
			{
				if (!(ex is LogOnException) && !(ex is ParameterFieldException))
				{
					if (!base.HandleError(ex, EnumAspNetLifeCycleStage.RaisePostBackEventStage))
					{
						bRollbackRptSrc = true;
					}
				}
			}
			catch
			{
				CrystalReportsException exception = new CrystalReportsException("Non-CLS Exception");
				base.HandleError(exception, EnumAspNetLifeCycleStage.RaisePostBackEventStage);
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000162D8 File Offset: 0x000152D8
		protected virtual void OnChartDrillDownInternal(Hashtable argumentTable)
		{
			string text = (string)argumentTable["coord"];
			string text2 = null;
			string text3 = null;
			string sDrilldownPartName = null;
			if (argumentTable.ContainsKey("name"))
			{
				text2 = (string)argumentTable["name"];
			}
			if (argumentTable.ContainsKey("brch"))
			{
				text3 = (string)argumentTable["brch"];
			}
			if (argumentTable.ContainsKey("nextpart"))
			{
				sDrilldownPartName = (string)argumentTable["nextpart"];
			}
			if (!text.Equals(string.Empty) && text2 != null && !text2.Equals(string.Empty) && text3 != null)
			{
				string[] array = text.Split(ViewerGlobal.DASH_SPLIT_CHAR);
				int[] array2 = new int[2];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = (int)double.Parse(array[i]);
				}
				ReportPartIDs currentPartIDs = this.m_CurrentPartIDs;
				try
				{
					DrillDownEventArgs drillDownEventArgs = new DrillDownEventArgs();
					this.m_CurrentPartIDs = this.GetDrillDownParts(text2);
					SharedUtils.SetToDefaultDrilldownIfNeeded(ref this.m_CurrentPartIDs, text2, text3, sDrilldownPartName);
					TotallerNodeID totallerNodeID = this.m_ReportAgent.DrillGraph(text2, text3, array2[0], array2[1]);
					this.m_CurrentPartIDs.CompleteDataContext(SharedUtils.ConvertIntArrayToString(totallerNodeID.GroupPath));
					drillDownEventArgs.GroupName = totallerNodeID.GroupName;
					drillDownEventArgs.GroupPath = SharedUtils.ConvertIntArrayToString(totallerNodeID.GroupPath);
					drillDownEventArgs.DataContext = totallerNodeID.GroupNamePath;
					if (this.m_CurrentPartIDs.Count > 0 && !text2.Equals(this.m_CurrentPartIDs[0].ObjectName))
					{
						text3 = SharedUtils.ConvertIntArrayToString(totallerNodeID.GroupPath);
					}
					this.m_CurrentPartIDs.CompleteDataContext(text3);
					drillDownEventArgs.DrillDownParts = this.m_CurrentPartIDs;
					drillDownEventArgs.ObjectName = text2;
					this.FireChartDrillDown(this, drillDownEventArgs);
					if (!drillDownEventArgs.Handled)
					{
						this.m_ReportAgent.ResetContext();
					}
					else
					{
						this.m_CurrentPartIDs = currentPartIDs;
					}
				}
				catch
				{
					this.m_CurrentPartIDs = currentPartIDs;
				}
			}
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000359 RID: 857 RVA: 0x00016524 File Offset: 0x00015524
		// (remove) Token: 0x0600035A RID: 858 RVA: 0x00016539 File Offset: 0x00015539
		[ViewerSysDescription("ID_OnFieldDrillDescr")]
		[Category("Action")]
		public event DrillDownEventHandler FieldDrillDown
		{
			add
			{
				base.Events.AddHandler(CrystalReportPartsViewer.EventFieldDrillDown, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportPartsViewer.EventFieldDrillDown, value);
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x0600035B RID: 859 RVA: 0x0001654E File Offset: 0x0001554E
		// (remove) Token: 0x0600035C RID: 860 RVA: 0x00016563 File Offset: 0x00015563
		[Category("Action")]
		[ViewerSysDescription("ID_OnChartDrillDescr")]
		public event DrillDownEventHandler ChartDrillDown
		{
			add
			{
				base.Events.AddHandler(CrystalReportPartsViewer.EventChartDrillDown, value);
			}
			remove
			{
				base.Events.RemoveHandler(CrystalReportPartsViewer.EventChartDrillDown, value);
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00016578 File Offset: 0x00015578
		// (set) Token: 0x0600035E RID: 862 RVA: 0x00016590 File Offset: 0x00015590
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[DesignOnly(true)]
		public new bool DesignTime
		{
			get
			{
				return base.DesignTime;
			}
			set
			{
				base.DesignTime = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0001659C File Offset: 0x0001559C
		// (set) Token: 0x06000360 RID: 864 RVA: 0x000165B4 File Offset: 0x000155B4
		[Browsable(false)]
		[DesignOnly(true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string DesignTimeWebFormPhysicalPath
		{
			get
			{
				return this.m_sDesignTimeWebFormPhysicalPath;
			}
			set
			{
				this.m_sDesignTimeWebFormPhysicalPath = value;
				if (this.m_ReportAgent != null && this.DesignTime)
				{
					this.m_ReportAgent.WebFormPhysicalPath = this.DesignTimeWebFormPhysicalPath;
				}
			}
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000165F8 File Offset: 0x000155F8
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnPreRender(EventArgs e)
		{
			try
			{
				base.OnPreRender(e);
				if (this.m_ReportAgent.ReportSource != null)
				{
					if (this.m_CurrentPartIDs == null || this.m_CurrentPartIDs.Count == 0)
					{
						ReportPartIDs initialReportParts = this.m_ReportAgent.GetInitialReportParts();
						if (initialReportParts == null)
						{
							return;
						}
						this.m_CurrentPartIDs = initialReportParts;
					}
					string title = null;
					if (this.ReportTitle != null)
					{
						title = this.ReportTitle;
					}
					else if (this.m_ReportParts != null && this.m_ReportParts.Title != null)
					{
						title = this.m_ReportParts.Title;
					}
					this.m_ReportAgent.GetParts(this.m_CurrentPartIDs, this.m_ePagingState, title);
				}
				base.DatabaseLogOnList.EnableViewState = false;
				base.ParameterList.EnableViewState = false;
			}
			catch (LogOnException exception)
			{
				if (!base.HandleError(exception, EnumAspNetLifeCycleStage.OnPreRenderStage))
				{
					if (base.EnableDatabaseLogonPrompt)
					{
						this.m_ErrorMessage = string.Empty;
						this.m_bPromptDatabaseLogon = true;
						base.DatabaseLogOnList.Visible = true;
						base.DatabaseLogOnList.LogOnInfos = this.ReportAgent.GetDatabaseLogonInfosForPrompting();
					}
				}
			}
			catch (ParameterFieldException exception2)
			{
				if (!base.HandleError(exception2, EnumAspNetLifeCycleStage.OnPreRenderStage))
				{
					if (base.EnableParameterPrompt)
					{
						this.m_ErrorMessage = string.Empty;
						this.m_bPromptParameter = true;
						base.ParameterList.Visible = true;
						base.ParameterList.ParameterFieldInfo = this.ReportAgent.GetParameterFieldsForPrompting();
					}
				}
			}
			catch (NoReportPartsException exception3)
			{
				if (!base.HandleError(exception3, EnumAspNetLifeCycleStage.OnPreRenderStage))
				{
					if (this.m_CurrentPartIDs != null && this.m_CurrentPartIDs.Count > 0)
					{
						this.m_LastErrMessage = ViewerSys.GetString("ID_InvalidReportParts");
					}
				}
			}
			catch (Exception ex)
			{
				this.OutputTrace(ex);
				base.HandleError(ex, EnumAspNetLifeCycleStage.OnPreRenderStage);
			}
			catch
			{
				CrystalReportsException ex2 = new CrystalReportsException("Non-CLS Exception");
				this.OutputTrace(ex2);
				base.HandleError(ex2, EnumAspNetLifeCycleStage.OnPreRenderStage);
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00016894 File Offset: 0x00015894
		protected void OutputTrace(Exception e)
		{
			if (e == null)
			{
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000168B0 File Offset: 0x000158B0
		private string GetNoReportPartsHTML()
		{
			return ViewerGlobal.GetNoReportSourceHTML(ViewerSys.GetString("ID_NoReportParts"), base.Site, this.ID, this.Width, this.Height, base.GetType());
		}

		// Token: 0x06000364 RID: 868 RVA: 0x000168F0 File Offset: 0x000158F0
		private string GetNoDataHTML()
		{
			return ViewerGlobal.GetNoReportSourceHTML(ViewerSys.GetString("ID_NoData"), base.Site, this.ID, this.Width, this.Height, base.GetType());
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0001692F File Offset: 0x0001592F
		internal void OnNextPageInternal()
		{
			this.NextPage();
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00016939 File Offset: 0x00015939
		internal void OnPrevPageInternal()
		{
			this.PrevPage();
		}

		// Token: 0x0400022C RID: 556
		protected static readonly object EventFieldDrillDown = new object();

		// Token: 0x0400022D RID: 557
		protected static readonly object EventChartDrillDown = new object();

		// Token: 0x0400022E RID: 558
		private static readonly string VS_ZOOM_FACTOR = "zf";

		// Token: 0x0400022F RID: 559
		private static readonly string VS_ENABLE_DRILL_DOWN = "edd";

		// Token: 0x04000230 RID: 560
		private static readonly string VS_HAS_PAGE_NAV_LINKS = "hpnl";

		// Token: 0x04000231 RID: 561
		private static readonly string VS_REPORT_TITLE = "rt";

		// Token: 0x04000232 RID: 562
		private static readonly string VS_REPORT_PART_IDS = "rpi";

		// Token: 0x04000233 RID: 563
		private ReportPartsDefinition m_ReportParts = new ReportPartsDefinition();

		// Token: 0x04000234 RID: 564
		private ReportPartsAgent m_ReportAgent = null;

		// Token: 0x04000235 RID: 565
		private ReportPartIDs m_CurrentPartIDs = new ReportPartIDs();

		// Token: 0x04000236 RID: 566
		private EnumPagingState m_ePagingState = EnumPagingState.CurrentPage;

		// Token: 0x04000237 RID: 567
		private string m_sReportTitle = null;

		// Token: 0x04000238 RID: 568
		private string m_LastErrMessage = string.Empty;

		// Token: 0x04000239 RID: 569
		private bool m_bHasPageNavigationLinks = true;

		// Token: 0x0400023A RID: 570
		private string m_sDesignTimeWebFormPhysicalPath = string.Empty;
	}
}
