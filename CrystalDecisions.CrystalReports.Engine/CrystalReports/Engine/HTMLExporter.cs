using System;
using System.IO;
using System.Text;
using System.Threading;
using CrystalDecisions.CrystalReports.EPFPageObjectFactory;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;
using CrystalDecisions.Web.HtmlReportRender;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000036 RID: 54
	internal class HTMLExporter
	{
		// Token: 0x06000197 RID: 407 RVA: 0x00007014 File Offset: 0x00006014
		public HTMLExporter(FormatEngine formatEngine, ExportRequestContext requestContext)
		{
			this.m_formatEngine = formatEngine;
			ReportStateInfo reportState = requestContext.ReportState;
			this.m_pageContext = new PageRequestContext();
			this.m_pageContext.SubreportContext = requestContext.SubreportContext;
			this.m_pageContext.ViewContext = requestContext.ViewContext;
			this.m_pageContext.ReportState = requestContext.ReportState;
			if (reportState != null)
			{
				this.m_pageContext.ReportState.RecordSelectionFormula = reportState.RecordSelectionFormula;
				this.m_pageContext.ReportState.ParameterFieldInfo = reportState.ParameterFieldInfo;
				this.m_pageContext.ReportState.LogOnInfo = reportState.LogOnInfo;
			}
			this.m_pageContext.IsForDesignMode = false;
			this.m_pageContext.PageNumber = 1;
			this.m_formatType = requestContext.ExportInfo.ExportFormatType;
			HTMLFormatOptions htmlformatOptions = (HTMLFormatOptions)requestContext.ExportInfo.FormatOptions;
			this.m_enableSeparatedPages = htmlformatOptions.HTMLEnableSeparatedPages;
			this.m_exportPageRange = htmlformatOptions.UsePageRange;
			this.m_firstPageNumber = htmlformatOptions.FirstPageNumber;
			this.m_lastPageNumber = htmlformatOptions.LastPageNumber;
			if (!this.m_exportPageRange)
			{
				this.m_firstPageNumber = 1;
				this.m_lastPageNumber = this.m_formatEngine.GetLastPageNumber(this.m_pageContext);
			}
			this.m_hasPageNavigator = htmlformatOptions.HTMLHasPageNavigator;
			if (!this.m_enableSeparatedPages || this.m_firstPageNumber >= this.m_lastPageNumber)
			{
				this.m_hasPageNavigator = false;
			}
			this.m_currentPage = this.m_firstPageNumber;
			if (htmlformatOptions.HTMLBaseFolderName == null)
			{
				this.m_dirName = Path.GetDirectoryName(htmlformatOptions.HTMLFileName);
			}
			else
			{
				this.m_dirName = HTMLExporter.GetDir(htmlformatOptions.HTMLBaseFolderName, this.m_formatEngine.GetReportUri());
			}
			this.m_fileName = Path.GetFileNameWithoutExtension(htmlformatOptions.HTMLFileName);
			this.m_extensionName = "htm";
			this.m_destinationType = requestContext.ExportInfo.ExportDestinationType;
			this.m_destinationOptions = requestContext.ExportInfo.DestinationOptions;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000721C File Offset: 0x0000621C
		public void Export()
		{
			this.m_currentPage = this.m_firstPageNumber;
			if (!this.m_enableSeparatedPages)
			{
				string page = this.GetPage(false, this.m_formatType == ExportFormatType.HTML40, this.m_firstPageNumber, this.m_lastPageNumber);
				FileStream stream = new FileStream(this.MakeHTMLName(this.m_firstPageNumber, true), FileMode.Create, FileAccess.Write);
				StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(true, false));
				streamWriter.Write(page);
				streamWriter.Close();
			}
			else
			{
				this.m_currentPage = this.m_firstPageNumber;
				while (this.m_currentPage <= this.m_lastPageNumber)
				{
					string page = this.GetPage(true, this.m_formatType == ExportFormatType.HTML40, this.m_currentPage, this.m_currentPage);
					FileStream stream = new FileStream(this.MakeHTMLName(this.m_currentPage, true), FileMode.Create, FileAccess.Write);
					StreamWriter streamWriter = new StreamWriter(stream, new UTF8Encoding(true, false));
					streamWriter.Write(page);
					streamWriter.Close();
					this.m_currentPage++;
				}
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000731A File Offset: 0x0000631A
		internal virtual void OnBeforeRender(object source, BeforeRenderEvent ev)
		{
			ev.AddAtBeginning = "<HTML>";
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000732C File Offset: 0x0000632C
		internal virtual void OnBeforeRenderContent(object source, BeforeRenderContentEvent ev)
		{
			StringBuilder stringBuilder = new StringBuilder("\r\n");
			stringBuilder.Append("<TITLE>Crystal Report Viewer</TITLE>\r\n");
			stringBuilder.Append("<BODY BGCOLOR=\"FFFFFF\" LEFTMARGIN=31 TOPMARGIN=31>\r\n");
			if (this.m_formatType == ExportFormatType.HTML40)
			{
				stringBuilder.Append("<Div class=\"crystalstyle\" style=\"position:absolute; top:31px; left:31px; \">\r\n");
			}
			ev.AddBeforeContent = stringBuilder.ToString();
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00007388 File Offset: 0x00006388
		internal virtual void OnAfterRenderContent(object source, AfterRenderContentEvent ev)
		{
			StringBuilder stringBuilder = new StringBuilder("\r\n");
			if (this.m_formatType == ExportFormatType.HTML40)
			{
				stringBuilder.Append("<DIV style=\"position:absolute; top:");
				stringBuilder.Append((this.render.HtmlPageHeight / 20 + 62).ToString());
				stringBuilder.Append("pt\">\r\n");
			}
			if (this.m_hasPageNavigator)
			{
				stringBuilder.Append("<HR width=\"100%\"><CENTER><TABLE CELLSPACING=20 CELLPADDING=0 >\r\n");
				stringBuilder.Append("<TR><TD><FONT COLOR=\"#08801A\"><I>View Pages</I></FONT></TD>\r\n");
				if (this.m_currentPage > this.m_firstPageNumber)
				{
					stringBuilder.Append("<TD><I><A href=\"");
					stringBuilder.Append(this.MakeHTMLName(this.m_firstPageNumber, false));
					stringBuilder.Append("\">");
					stringBuilder.Append("First");
					stringBuilder.Append("</A></I></TD>\r\n");
					stringBuilder.Append("<TD><I><A href=\"");
					stringBuilder.Append(this.MakeHTMLName(this.m_currentPage - 1, false));
					stringBuilder.Append("\">");
					stringBuilder.Append("Previous");
					stringBuilder.Append("</A></I></TD>\r\n");
				}
				if (this.m_currentPage < this.m_lastPageNumber)
				{
					stringBuilder.Append("<TD><I><A href=\"");
					stringBuilder.Append(this.MakeHTMLName(this.m_currentPage + 1, false));
					stringBuilder.Append("\">");
					stringBuilder.Append("Next");
					stringBuilder.Append("</A></I></TD>\r\n");
					stringBuilder.Append("<TD><I><A href=\"");
					stringBuilder.Append(this.MakeHTMLName(this.m_lastPageNumber, false));
					stringBuilder.Append("\">");
					stringBuilder.Append("Last");
					stringBuilder.Append("</A></I></TD>\r\n");
				}
			}
			stringBuilder.Append("</TR></TABLE></CENTER>");
			if (this.m_formatType == ExportFormatType.HTML40)
			{
				stringBuilder.Append("</Div>\r\n");
			}
			stringBuilder.Append("</BODY>\r\n");
			ev.AddAfterContent = stringBuilder.ToString();
		}

		// Token: 0x0600019C RID: 412 RVA: 0x000075A0 File Offset: 0x000065A0
		internal virtual void OnAfterRender(object source, AfterRenderEvent ev)
		{
			ev.AddAtEnd = "</HTML>";
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000075B0 File Offset: 0x000065B0
		internal void RemoveTempFiles()
		{
			this.m_currentPage = this.m_firstPageNumber;
			if (!this.m_enableSeparatedPages)
			{
				File.Delete(this.MakeHTMLName(this.m_firstPageNumber, true));
			}
			else
			{
				this.m_currentPage = this.m_firstPageNumber;
				while (this.m_currentPage <= this.m_lastPageNumber)
				{
					File.Delete(this.MakeHTMLName(this.m_currentPage, true));
					this.m_currentPage++;
				}
			}
			string path = this.m_dirName + "\\images";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.m_fileName);
			stringBuilder.Append("_*.*");
			string[] files = Directory.GetFiles(path, stringBuilder.ToString());
			for (int i = 0; i < files.Length; i++)
			{
				File.Delete(Path.GetFullPath(files[i]));
			}
			files = Directory.GetFiles(path);
			if (files.Length == 0)
			{
				Thread.Sleep(444);
				Directory.Delete(path);
			}
			files = Directory.GetFiles(this.m_dirName);
			if (files.Length == 0)
			{
				Thread.Sleep(444);
				Directory.Delete(this.m_dirName);
			}
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000076F8 File Offset: 0x000066F8
		private static string GetDir(string fullPath, string reportPath)
		{
			if (fullPath == null || fullPath.Length == 0)
			{
				fullPath = ".";
			}
			StringBuilder stringBuilder = new StringBuilder(Path.GetFullPath(fullPath));
			if (!fullPath.EndsWith("\\"))
			{
				stringBuilder.Append("\\");
			}
			stringBuilder.Append(Path.GetFileNameWithoutExtension(reportPath));
			return stringBuilder.ToString();
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00007768 File Offset: 0x00006768
		private string GetPage(bool bSeparatePages, bool bDHTML, int startPage, int endPage)
		{
			int pageXOffset = 0;
			int num = 0;
			StringBuilder stringBuilder = new StringBuilder();
			if (!bSeparatePages && bDHTML)
			{
				StyleSheetManager styleSheetMgr = new StyleSheetManager();
				this.render = new ReportPageRender(styleSheetMgr);
			}
			else
			{
				this.render = new ReportPageRender();
			}
			for (int i = startPage; i <= endPage; i++)
			{
				this.m_pageContext.PageNumber = i;
				Stream page = this.m_formatEngine.GetPage(this.m_pageContext);
				if (page == null)
				{
					ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
				}
				try
				{
					PageObjectFactory pageObjectFactory = new PageObjectFactory();
					PageObject page2 = pageObjectFactory.GetPage(page);
					page2.PageInfo = new PageInfo
					{
						SubreportContext = this.m_pageContext.SubreportContext,
						DrillDownInfo = this.m_pageContext.ViewContext
					};
					this.render.HtmlPageHeight = 0;
					this.render.HtmlPageWidth = 0;
					this.render.OutputSchema = (bDHTML ? HtmlOutputSchema.Html40 : HtmlOutputSchema.Html32);
					this.render.NeedRenderPageSection = bSeparatePages;
					string text = this.m_dirName + "\\images";
					if (!Directory.Exists(text))
					{
						Directory.CreateDirectory(text);
					}
					this.render.ImageOutputDirectory = text;
					this.render.EnableImageCleanerStartupSettings = false;
					this.render.ImageFilePrefix = this.m_fileName + "_";
					this.render.ImagePrefix = "images/";
					this.render.ImageSuffix = "";
					this.render.EnableDrilldown = false;
					this.render.PageXOffset = pageXOffset;
					this.render.PageYOffset = num;
					if (i == startPage)
					{
						this.render.BeforeRender += this.OnBeforeRender;
						this.render.BeforeRenderContent += this.OnBeforeRenderContent;
					}
					if (i == endPage)
					{
						this.render.AfterRenderContent += this.OnAfterRenderContent;
						this.render.AfterRender += this.OnAfterRender;
					}
					stringBuilder.Append(this.render.Render(page2));
					if (i == endPage)
					{
						this.render.AfterRender -= this.OnAfterRender;
						this.render.AfterRenderContent -= this.OnAfterRenderContent;
					}
					if (i == startPage)
					{
						this.render.BeforeRenderContent -= this.OnBeforeRenderContent;
						this.render.BeforeRender -= this.OnBeforeRender;
					}
					num += this.render.HtmlPageHeight;
				}
				catch
				{
					ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00007AB0 File Offset: 0x00006AB0
		private string MakeHTMLName(int currentPage, bool bFullName)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (bFullName)
			{
				stringBuilder.Append(this.m_dirName);
				stringBuilder.Append("\\");
			}
			stringBuilder.Append(this.m_fileName);
			if (currentPage != this.m_firstPageNumber)
			{
				if (currentPage == this.m_lastPageNumber)
				{
					stringBuilder.Append("Last");
				}
				else
				{
					stringBuilder.Append((currentPage - this.m_firstPageNumber).ToString());
				}
			}
			stringBuilder.Append(".");
			stringBuilder.Append(this.m_extensionName);
			return stringBuilder.ToString();
		}

		// Token: 0x04000054 RID: 84
		private int m_currentPage;

		// Token: 0x04000055 RID: 85
		private ReportPageRender render;

		// Token: 0x04000056 RID: 86
		private FormatEngine m_formatEngine;

		// Token: 0x04000057 RID: 87
		private ExportFormatType m_formatType;

		// Token: 0x04000058 RID: 88
		private string m_fileName;

		// Token: 0x04000059 RID: 89
		private string m_extensionName;

		// Token: 0x0400005A RID: 90
		private string m_dirName;

		// Token: 0x0400005B RID: 91
		private bool m_enableSeparatedPages;

		// Token: 0x0400005C RID: 92
		private bool m_hasPageNavigator;

		// Token: 0x0400005D RID: 93
		private bool m_exportPageRange;

		// Token: 0x0400005E RID: 94
		private int m_firstPageNumber;

		// Token: 0x0400005F RID: 95
		private int m_lastPageNumber;

		// Token: 0x04000060 RID: 96
		private ExportDestinationType m_destinationType;

		// Token: 0x04000061 RID: 97
		private object m_destinationOptions;

		// Token: 0x04000062 RID: 98
		private PageRequestContext m_pageContext;
	}
}
