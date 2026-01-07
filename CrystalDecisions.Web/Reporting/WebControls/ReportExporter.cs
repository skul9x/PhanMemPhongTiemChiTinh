using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using CrystalDecisions.Web.Design;

namespace CrystalDecisions.Reporting.WebControls
{
	// Token: 0x0200003F RID: 63
	[ToolboxData("<{0}:ReportExporter runat=\"server\" AutoDataBind=\"true\"></{0}:ReportExporter>")]
	[DefaultProperty("ReportSource")]
	[ToolboxBitmap(typeof(ReportExporter))]
	[Designer("CrystalDecisions.Web.Design.ReportSourceBoundDesigner, CrystalDecisions.CrystalReports.Design, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304")]
	[DesignerCategory("Form")]
	[ToolboxItem(typeof(WebControlToolboxItem))]
	public class ReportExporter : CrystalReportViewerBase
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00019350 File Offset: 0x00018350
		// (set) Token: 0x06000409 RID: 1033 RVA: 0x00019384 File Offset: 0x00018384
		[ViewerSysDescription("ID_ExportFormatTypeDescr")]
		[Category("Behavior")]
		[DefaultValue(ExportFormatType.NoFormat)]
		[TypeConverter(typeof(ExportFormatTypeBehaviorConverter))]
		public ExportFormatType ExportFormatType
		{
			get
			{
				ExportFormatType result;
				if (this.m_ExportOptions == null)
				{
					result = ExportFormatType.NoFormat;
				}
				else
				{
					result = this.m_ExportOptions.ExportFormatType;
				}
				return result;
			}
			set
			{
				if (value == ExportFormatType.HTML40 || value == ExportFormatType.HTML32)
				{
					throw new CrystalReportsException(ViewerSys.GetString("ID_UnsupportExportFormatErr"));
				}
				if (this.m_ExportOptions == null)
				{
					this.m_ExportOptions = new ExportOptions();
					switch (value)
					{
					case ExportFormatType.RichText:
					case ExportFormatType.WordForWindows:
					case ExportFormatType.PortableDocFormat:
						this.m_ExportOptions.FormatOptions = new PdfRtfWordFormatOptions();
						break;
					case ExportFormatType.Excel:
						this.m_ExportOptions.FormatOptions = new ExcelFormatOptions();
						break;
					}
				}
				this.m_ExportOptions.ExportFormatType = value;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00019434 File Offset: 0x00018434
		// (set) Token: 0x0600040B RID: 1035 RVA: 0x00019467 File Offset: 0x00018467
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ExportOptions ExportOptions
		{
			get
			{
				if (this.m_ExportOptions == null)
				{
					this.m_ExportOptions = new ExportOptions();
				}
				return this.m_ExportOptions;
			}
			set
			{
				this.m_ExportOptions = value;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00019474 File Offset: 0x00018474
		// (set) Token: 0x0600040D RID: 1037 RVA: 0x0001948C File Offset: 0x0001848C
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool ExportAsAttachment
		{
			get
			{
				return this.m_ExportAsAttachment;
			}
			set
			{
				this.m_ExportAsAttachment = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000194B8 File Offset: 0x000184B8
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x000194D0 File Offset: 0x000184D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override ReportAgentBase ReportAgent
		{
			get
			{
				return this.m_ReportAgent;
			}
			set
			{
				if (value is ReportAgent)
				{
					this.m_ReportAgent = (ReportAgent)value;
					return;
				}
				throw new CrystalReportsException("Programming Error");
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00019508 File Offset: 0x00018508
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			try
			{
				base.CreateChildControls();
				if (this.m_ReportAgent == null)
				{
					this.m_ReportAgent = new ReportAgent();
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

		// Token: 0x06000412 RID: 1042 RVA: 0x0001956C File Offset: 0x0001856C
		protected void OutputTrace(Exception e)
		{
			if (e == null)
			{
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00019588 File Offset: 0x00018588
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnInit(EventArgs e)
		{
			try
			{
				base.OnInit(e);
				if (this.m_ReportAgent == null)
				{
					this.m_ReportAgent = new ReportAgent();
				}
				this.InitProperties();
			}
			catch (Exception e2)
			{
				this.OutputTrace(e2);
				throw;
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x000195F4 File Offset: 0x000185F4
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void OnPreRender(EventArgs e)
		{
			try
			{
				base.OnPreRender(e);
				this.Page.Response.ContentType = "text/html";
				if (this.ExportOptions.ExportFormatType == ExportFormatType.HTML40 || this.ExportOptions.ExportFormatType == ExportFormatType.HTML32)
				{
					throw new CrystalReportsException(ViewerSys.GetString("ID_UnsupportExportFormatErr"));
				}
				if (this.ExportOptions.ExportFormatType != ExportFormatType.NoFormat)
				{
					this.onExportInternal();
				}
				base.DatabaseLogOnList.EnableViewState = false;
				base.ParameterList.EnableViewState = false;
			}
			catch (LogOnException)
			{
				if (!base.EnableDatabaseLogonPrompt)
				{
					throw;
				}
				this.m_bPromptDatabaseLogon = true;
				base.DatabaseLogOnList.Visible = true;
				base.DatabaseLogOnList.LogOnInfos = this.ReportAgent.GetDatabaseLogonInfosForPrompting();
			}
			catch (ParameterFieldException)
			{
				if (!base.EnableParameterPrompt)
				{
					throw;
				}
				this.m_bPromptParameter = true;
				base.ParameterList.Visible = true;
				base.ParameterList.ParameterFieldInfo = this.ReportAgent.GetParameterFieldsForPrompting();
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

		// Token: 0x06000415 RID: 1045 RVA: 0x0001977C File Offset: 0x0001877C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void DesignTimeRender(HtmlTextWriter output)
		{
			this.Render(output);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00019788 File Offset: 0x00018788
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void Render(HtmlTextWriter output)
		{
			try
			{
				if (this.m_bPromptDatabaseLogon)
				{
					this.AddAttributesToRender(output);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					base.DatabaseLogOnList.RenderControl(output);
					output.RenderEndTag();
				}
				else if (this.m_bPromptParameter)
				{
					this.AddAttributesToRender(output);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					base.ParameterList.RenderControl(output);
					output.RenderEndTag();
				}
				else if (this.m_ReportAgent.ReportSource == null)
				{
					this.AddAttributesToRender(output);
					output.RenderBeginTag(HtmlTextWriterTag.Div);
					output.Write(base.GetNoReportSourceHTML());
					output.RenderEndTag();
				}
				else if (!SharedUtils.StringIsEmpty(this.m_ErrorMessage))
				{
					output.Write(HttpUtility.HtmlEncode(this.m_ErrorMessage));
				}
			}
			catch (Exception e)
			{
				output.WriteLine(base.GetErrorDisplayHTML(e));
				this.OutputTrace(e);
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				output.WriteLine(base.GetErrorDisplayHTML(e2));
				this.OutputTrace(e2);
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x000198CC File Offset: 0x000188CC
		public void onExportInternal()
		{
			ExportRequestContext exportRequestContext = new ExportRequestContext();
			exportRequestContext.ExportInfo = this.ExportOptions;
			if (this.m_ReportAgent != null && this.m_ReportAgent.RequestContext is PageRequestContext)
			{
				PageRequestContext pageRequestContext = (PageRequestContext)this.m_ReportAgent.RequestContext;
				exportRequestContext.ViewContext = pageRequestContext.ViewContext;
				exportRequestContext.SubreportContext = pageRequestContext.SubreportContext;
				exportRequestContext.ReportState = pageRequestContext.ReportState;
			}
			Stream stream = this.m_ReportAgent.Export(exportRequestContext);
			this.Page.Response.Clear();
			SharedUtils.SetResponseContent(this.Page.Response, this.ExportOptions.ExportFormatType, this.m_ExportAsAttachment, this.ID);
			this.ExportToResponse(stream);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0001999C File Offset: 0x0001899C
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
						try
						{
							this.Page.Response.End();
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00019A60 File Offset: 0x00018A60
		[EditorBrowsable(EditorBrowsableState.Never)]
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		public override void Dispose()
		{
			try
			{
				if (this.m_ReportAgent != null)
				{
					this.m_ReportAgent.Dispose();
					this.m_ReportAgent = null;
				}
				base.Dispose();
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

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600041A RID: 1050 RVA: 0x00019AC8 File Offset: 0x00018AC8
		// (set) Token: 0x0600041B RID: 1051 RVA: 0x00019AE0 File Offset: 0x00018AE0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Color BackColor
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.BackColor;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600041C RID: 1052 RVA: 0x00019AEC File Offset: 0x00018AEC
		// (set) Token: 0x0600041D RID: 1053 RVA: 0x00019B04 File Offset: 0x00018B04
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override Color BorderColor
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.BorderColor;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.BorderColor = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00019B10 File Offset: 0x00018B10
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00019B28 File Offset: 0x00018B28
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override BorderStyle BorderStyle
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.BorderStyle;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.BorderStyle = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00019B34 File Offset: 0x00018B34
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00019B4C File Offset: 0x00018B4C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override Unit BorderWidth
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.BorderWidth;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.BorderWidth = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00019B58 File Offset: 0x00018B58
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ControlCollection Controls
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.Controls;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x00019B70 File Offset: 0x00018B70
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Style ControlStyle
		{
			get
			{
				return base.ControlStyle;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00019B88 File Offset: 0x00018B88
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new bool ControlStyleCreated
		{
			get
			{
				return base.ControlStyleCreated;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00019BA0 File Offset: 0x00018BA0
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00019BB8 File Offset: 0x00018BB8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override string CssClass
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.CssClass;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.CssClass = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00019BC4 File Offset: 0x00018BC4
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00019BDC File Offset: 0x00018BDC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool EnableViewState
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.EnableViewState;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.EnableViewState = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00019BE8 File Offset: 0x00018BE8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override FontInfo Font
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.Font;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00019C00 File Offset: 0x00018C00
		// (set) Token: 0x0600042B RID: 1067 RVA: 0x00019C18 File Offset: 0x00018C18
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00019C24 File Offset: 0x00018C24
		// (set) Token: 0x0600042D RID: 1069 RVA: 0x00019C3C File Offset: 0x00018C3C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Unit Height
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.Height;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.Height = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00019C48 File Offset: 0x00018C48
		// (set) Token: 0x0600042F RID: 1071 RVA: 0x00019C60 File Offset: 0x00018C60
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override Unit Width
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.Width;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.Width = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00019C6C File Offset: 0x00018C6C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new CssStyleCollection Style
		{
			get
			{
				return base.Style;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00019C84 File Offset: 0x00018C84
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00019C9C File Offset: 0x00018C9C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToolTip
		{
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			get
			{
				return base.ToolTip;
			}
			[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
			set
			{
				base.ToolTip = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00019CA8 File Offset: 0x00018CA8
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00019CC0 File Offset: 0x00018CC0
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new string HyperlinkTarget
		{
			get
			{
				return base.HyperlinkTarget;
			}
			set
			{
				base.HyperlinkTarget = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00019CCC File Offset: 0x00018CCC
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00019CE4 File Offset: 0x00018CE4
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override string ClientTarget
		{
			get
			{
				return base.ClientTarget;
			}
			set
			{
				base.ClientTarget = value;
			}
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00019CEF File Offset: 0x00018CEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void LoadViewStateInternal(object viewState)
		{
			base.LoadViewState(viewState);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00019CFC File Offset: 0x00018CFC
		[EditorBrowsable(EditorBrowsableState.Never)]
		[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
		public override Control FindControl(string ctl)
		{
			return base.FindControl(ctl);
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00019D18 File Offset: 0x00018D18
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00019D2B File Offset: 0x00018D2B
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public override bool ReuseParameterValuesOnRefresh
		{
			get
			{
				throw new InvalidOperationException();
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x04000272 RID: 626
		private static TraceSwitch TRACESWITCH = new TraceSwitch(typeof(ReportExporter).FullName, "Report Exporter trace switch");

		// Token: 0x04000273 RID: 627
		private ReportAgent m_ReportAgent = null;

		// Token: 0x04000274 RID: 628
		private ExportOptions m_ExportOptions = null;

		// Token: 0x04000275 RID: 629
		private bool m_ExportAsAttachment = false;
	}
}
