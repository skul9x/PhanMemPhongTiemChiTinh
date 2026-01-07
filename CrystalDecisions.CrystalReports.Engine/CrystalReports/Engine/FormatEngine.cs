using System;
using System.Collections;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using CrystalDecisions.CrystalReports.EPFPageObjectFactory;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200002D RID: 45
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class FormatEngine : EngineObjectBase, IReportSource
	{
		// Token: 0x06000142 RID: 322 RVA: 0x00005CB2 File Offset: 0x00004CB2
		internal FormatEngine()
		{
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005CE4 File Offset: 0x00004CE4
		~FormatEngine()
		{
			try
			{
				this.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00005D2C File Offset: 0x00004D2C
		public virtual EPFPageOptions EPFPageOptions
		{
			get
			{
				return (EPFPageOptions)base.EngineObjectFactory.GetEngineObject(typeof(EPFPageOptions));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00005D58 File Offset: 0x00004D58
		public virtual ExportOptions ExportOptions
		{
			get
			{
				return this.m_ExportOptions;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00005D70 File Offset: 0x00004D70
		public virtual PrintOptions PrintOptions
		{
			get
			{
				return (PrintOptions)base.EngineObjectFactory.GetEngineObject(typeof(PrintOptions), base.RasDocument.PrintOutputController.GetPrintOptions());
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005DAC File Offset: 0x00004DAC
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00005DC3 File Offset: 0x00004DC3
		public virtual string ProjectDirectory
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00005DC8 File Offset: 0x00004DC8
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00005DE5 File Offset: 0x00004DE5
		public virtual object DataSource
		{
			get
			{
				return this.ReportSource.DataSource;
			}
			set
			{
				this.ReportSource.DataSource = value;
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00005DF8 File Offset: 0x00004DF8
		public virtual Stream GetPage(PageRequestContext reqContext)
		{
			return this.ReportSource.GetPage(reqContext);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005E18 File Offset: 0x00004E18
		public virtual Stream GetTotaller(TotallerRequestContext reqContext)
		{
			return this.ReportSource.GetTotaller(reqContext);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00005E38 File Offset: 0x00004E38
		public virtual int GetLastPageNumber(ReportPageRequestContext reqContext)
		{
			return this.ReportSource.GetLastPageNumber(reqContext);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00005E58 File Offset: 0x00004E58
		public virtual int FindText(FindTextRequestContext reqContext)
		{
			return this.ReportSource.FindText(reqContext);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00005E78 File Offset: 0x00004E78
		public virtual int FindGroup(FindGroupContext reqContext)
		{
			return this.ReportSource.FindGroup(reqContext);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00005E98 File Offset: 0x00004E98
		public virtual TotallerNodeID DrillGraph(DrillDownRequestContext reqContext)
		{
			return this.ReportSource.DrillGraph(reqContext);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005EB8 File Offset: 0x00004EB8
		public virtual Stream ExportToStream(ExportRequestContext reqContext)
		{
			if (reqContext.ExportInfo.ExportFormatType == ExportFormatType.HTML32 || reqContext.ExportInfo.ExportFormatType == ExportFormatType.HTML40)
			{
				if (reqContext.ExportInfo.ExportDestinationType == ExportDestinationType.NoDestination)
				{
					HTMLFormatOptions htmlformatOptions = new HTMLFormatOptions();
					htmlformatOptions.HTMLBaseFolderName = null;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("cr_export_");
					stringBuilder.Append(Guid.NewGuid().ToString());
					stringBuilder.Append(".htm");
					string text = Path.Combine(Path.GetTempPath(), stringBuilder.ToString());
					htmlformatOptions.HTMLFileName = text;
					htmlformatOptions.HTMLEnableSeparatedPages = false;
					reqContext.ExportInfo.ExportFormatOptions = htmlformatOptions;
					HTMLExporter htmlexporter = new HTMLExporter(this, reqContext);
					htmlexporter.Export();
					FileStream fileStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.None);
					try
					{
						MemoryStream memoryStream = new MemoryStream();
						try
						{
							byte[] buffer = new byte[4096];
							int count;
							while ((count = fileStream.Read(buffer, 0, 4096)) > 0)
							{
								memoryStream.Write(buffer, 0, count);
							}
							if (memoryStream != null && memoryStream.Length > 0L)
							{
								return memoryStream;
							}
						}
						catch
						{
							memoryStream.Close();
						}
					}
					finally
					{
						if (fileStream != null)
						{
							fileStream.Close();
						}
						htmlexporter.RemoveTempFiles();
					}
					return null;
				}
			}
			return this.ReportSource.ExportToStream(reqContext);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006068 File Offset: 0x00005068
		public virtual void Refresh(RequestContext reqContext)
		{
			this.ReportSource.Refresh(reqContext);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006078 File Offset: 0x00005078
		public virtual ReportInfo GetReportInfo(RequestContext reqContext)
		{
			return this.ReportSource.GetReportInfo(reqContext);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006098 File Offset: 0x00005098
		public virtual DataSet GetGroupLevelData(GroupLevelDataRequest pRequest)
		{
			return this.ReportSource.GetGroupLevelData(pRequest);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000060B8 File Offset: 0x000050B8
		public virtual Stream GetReportParts(ReportPartRequestContext context)
		{
			return this.ReportSource.GetReportParts(context);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000060D8 File Offset: 0x000050D8
		public virtual TotallerNodeID DrillPartGraph(DrillReportPartRequestContext reqContext)
		{
			return this.ReportSource.DrillPartGraph(reqContext);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000060F8 File Offset: 0x000050F8
		public virtual ReportPartIDs GetInitialReportParts(RequestContext request)
		{
			return this.ReportSource.GetInitialReportParts(request);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00006118 File Offset: 0x00005118
		public virtual ReportPartNavigationResult NavigateToReportPart(ReportPartNavigationRequest request)
		{
			return this.ReportSource.NavigateToReportPart(request);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00006138 File Offset: 0x00005138
		private string GetDefaultExportName(ExportFormatType type)
		{
			string fileName = Path.GetFileName(base.RasDocument.Path);
			string result;
			switch (type)
			{
			case ExportFormatType.CrystalReport:
				result = Path.ChangeExtension(fileName, ".rpt");
				break;
			case ExportFormatType.RichText:
				result = Path.ChangeExtension(fileName, ".rtf");
				break;
			case ExportFormatType.WordForWindows:
				result = Path.ChangeExtension(fileName, ".doc");
				break;
			case ExportFormatType.Excel:
			case ExportFormatType.ExcelRecord:
				result = Path.ChangeExtension(fileName, ".xls");
				break;
			case ExportFormatType.PortableDocFormat:
				result = Path.ChangeExtension(fileName, ".pdf");
				break;
			case ExportFormatType.HTML32:
			case ExportFormatType.HTML40:
				result = Path.ChangeExtension(fileName, ".htm");
				break;
			default:
				result = Path.ChangeExtension(fileName, null);
				break;
			}
			return result;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000061E4 File Offset: 0x000051E4
		public virtual void Export()
		{
			this.Export(new ExportRequestContext
			{
				ExportInfo = this.m_ExportOptions
			});
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006210 File Offset: 0x00005210
		private void WriteStreamToFile(Stream stream, string filename)
		{
			byte[] buffer = new byte[4096];
			FileStream fileStream = new FileStream(filename, FileMode.Create);
			int count;
			while ((count = stream.Read(buffer, 0, 4096)) > 0)
			{
				fileStream.Write(buffer, 0, count);
			}
			fileStream.Close();
			stream.Close();
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006263 File Offset: 0x00005263
		private void ExportStreamToFile(Stream stream, DiskFileDestinationOptions options)
		{
			this.WriteStreamToFile(stream, options.DiskFileName);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00006274 File Offset: 0x00005274
		private void ExportStreamToMAPI(Stream stream, MicrosoftMailDestinationOptions options, string name)
		{
			string tempFileName = Path.GetTempFileName();
			try
			{
				this.WriteStreamToFile(stream, tempFileName);
				MAPIMessage mapimessage = new MAPIMessage();
				mapimessage.To = options.MailToList;
				mapimessage.CC = options.MailCCList;
				mapimessage.Subject = options.MailSubject;
				mapimessage.Message = options.MailMessage;
				mapimessage.UserName = options.UserName;
				mapimessage.Password = options.Password;
				mapimessage.AddAttachment(tempFileName, name);
				mapimessage.Send();
			}
			finally
			{
				File.Delete(tempFileName);
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006314 File Offset: 0x00005314
		private void ExportStreamToExchange(Stream stream, ExchangeFolderDestinationOptions options, string name)
		{
			string tempFileName = Path.GetTempFileName();
			try
			{
				this.WriteStreamToFile(stream, tempFileName);
				ExchangeMessage exchangeMessage = new ExchangeMessage();
				exchangeMessage.DestinationType = (ushort)options.DestinationType;
				exchangeMessage.FolderPath = options.FolderPath;
				exchangeMessage.Profile = options.Profile;
				exchangeMessage.Password = options.Password;
				exchangeMessage.AddAttachment(tempFileName, name);
				exchangeMessage.Send();
			}
			finally
			{
				File.Delete(tempFileName);
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000639C File Offset: 0x0000539C
		public virtual void Export(ExportRequestContext reqContext)
		{
			if (reqContext.ExportInfo.ExportFormatType == ExportFormatType.HTML32 || reqContext.ExportInfo.ExportFormatType == ExportFormatType.HTML40)
			{
				if (reqContext.ExportInfo.ExportDestinationType != ExportDestinationType.MicrosoftMail && reqContext.ExportInfo.ExportDestinationType != ExportDestinationType.ExchangeFolder)
				{
					HTMLExporter htmlexporter = new HTMLExporter(this, reqContext);
					htmlexporter.Export();
				}
			}
			else
			{
				Stream stream = this.ExportToStream(reqContext);
				object destinationOptions = reqContext.ExportInfo.DestinationOptions;
				switch (reqContext.ExportInfo.ExportDestinationType)
				{
				case ExportDestinationType.DiskFile:
					this.ExportStreamToFile(stream, (DiskFileDestinationOptions)destinationOptions);
					break;
				case ExportDestinationType.MicrosoftMail:
					this.ExportStreamToMAPI(stream, (MicrosoftMailDestinationOptions)destinationOptions, this.GetDefaultExportName(reqContext.ExportInfo.ExportFormatType));
					break;
				case ExportDestinationType.ExchangeFolder:
					this.ExportStreamToExchange(stream, (ExchangeFolderDestinationOptions)destinationOptions, this.GetDefaultExportName(reqContext.ExportInfo.ExportFormatType));
					break;
				}
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000649C File Offset: 0x0000549C
		public virtual void PrintToPrinter(int nCopies, bool collated, int startPageN, int endPageN)
		{
			PageRequestContext reqContext = new PageRequestContext();
			int lastPageNumber = this.ReportSource.GetLastPageNumber(reqContext);
			PrintDocument printDocument = new PrintDocument();
			printDocument.PrintController = new StandardPrintController();
			this.PrintOptions.CopyTo(printDocument.PrinterSettings, printDocument.DefaultPageSettings);
			PrinterSettings printerSettings = printDocument.PrinterSettings;
			printerSettings.Collate = collated;
			printerSettings.Copies = (short)nCopies;
			printerSettings.FromPage = Math.Max(1, startPageN);
			printerSettings.ToPage = ((endPageN > 0) ? Math.Min(endPageN, lastPageNumber) : lastPageNumber);
			printDocument.PrintPage += this.PrintPageEventHandler;
			if (printerSettings.FromPage <= printerSettings.ToPage)
			{
				this.m_CurrentPrintingPage = printerSettings.FromPage;
				this.m_XPrintingOffset = 0;
				printDocument.Print();
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00006567 File Offset: 0x00005567
		public virtual void SaveToViewState(Hashtable viewStateTable)
		{
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_RPTSOURCE] = base.GetType().FullName;
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00006581 File Offset: 0x00005581
		public virtual void SaveToViewStateForPrinting(Hashtable viewStateTable)
		{
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_RPTSOURCE] = base.GetType().FullName;
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000659C File Offset: 0x0000559C
		// (set) Token: 0x06000164 RID: 356 RVA: 0x000065B4 File Offset: 0x000055B4
		public virtual bool CreatedFromReportUri
		{
			get
			{
				return this.m_bCreatedFromReportUri;
			}
			set
			{
				this.m_bCreatedFromReportUri = value;
			}
		}

		// Token: 0x06000165 RID: 357 RVA: 0x000065C0 File Offset: 0x000055C0
		public virtual string GetReportUri()
		{
			return this.ReportSource.GetReportUri();
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000166 RID: 358 RVA: 0x000065E0 File Offset: 0x000055E0
		// (set) Token: 0x06000167 RID: 359 RVA: 0x000065F8 File Offset: 0x000055F8
		public virtual ReportServiceVersionHeader ClientVersionHeader
		{
			get
			{
				return this.m_ClientVersionHeader;
			}
			set
			{
				this.m_ClientVersionHeader = value;
				this.ReportSource.ClientVersionHeader = value;
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006610 File Offset: 0x00005610
		public override void Dispose()
		{
			if (this.m_rptSource != null)
			{
				this.m_rptSource.Dispose();
				this.m_rptSource = null;
			}
			base.Dispose();
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00006648 File Offset: 0x00005648
		internal IReportSource ReportSource
		{
			get
			{
				if (this.m_rptSource == null)
				{
					object obj = null;
					try
					{
						obj = base.RasDocument.EnterpriseSession;
						Type type = Type.GetType("CrystalDecisions.ReportSource.EromReportSource, CrystalDecisions.ReportSource, Version=10.5.3700.0, Culture=neutral, PublicKeyToken=692fbea5521e1304");
						if (type != null)
						{
							object obj2 = Activator.CreateInstance(type, new object[]
							{
								base.RasDocument,
								obj,
								false
							});
							if (obj2 != null && obj2 is IReportSource)
							{
								this.m_rptSource = (IReportSource)obj2;
							}
						}
					}
					finally
					{
						SharedUtils.ReleaseComObject(obj);
						obj = null;
					}
				}
				return this.m_rptSource;
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000670C File Offset: 0x0000570C
		private void PrintPageEventHandler(object sender, PrintPageEventArgs e)
		{
			PageRequestContext pageRequestContext = new PageRequestContext();
			pageRequestContext.PageNumber = this.m_CurrentPrintingPage;
			Stream page = this.ReportSource.GetPage(pageRequestContext);
			PageObjectFactory pageObjectFactory = new PageObjectFactory();
			PageObject page2 = pageObjectFactory.GetPage(page);
			if (page2 == null)
			{
				e.Cancel = true;
			}
			else
			{
				e.Graphics.PageUnit = GraphicsUnit.Inch;
				e.Graphics.PageScale = 0.00069444446f;
				FormatEngine.PrinterMargins printerMargins = new FormatEngine.PrinterMargins(e);
				e.Graphics.TranslateTransform((float)(-1 * printerMargins.LeftMargin), (float)(-1 * printerMargins.TopMargin));
				e.Graphics.TranslateTransform((float)(-(float)this.m_XPrintingOffset), 0f);
				new PageRender
				{
					TwipsPerPixel = (int)Math.Round((double)(1440f / e.Graphics.DpiX))
				}.Render(page2, e.Graphics);
				this.m_XPrintingOffset += page2.PhysSize.Width;
				if (this.m_XPrintingOffset >= page2.Size.Width)
				{
					this.m_XPrintingOffset = 0;
					this.m_CurrentPrintingPage++;
				}
				e.HasMorePages = (this.m_CurrentPrintingPage <= e.PageSettings.PrinterSettings.ToPage);
			}
		}

		// Token: 0x04000047 RID: 71
		private const float TwipsPerInch = 1440f;

		// Token: 0x04000048 RID: 72
		protected IReportSource m_rptSource = null;

		// Token: 0x04000049 RID: 73
		protected bool m_bCreatedFromReportUri = false;

		// Token: 0x0400004A RID: 74
		protected ReportServiceVersionHeader m_ClientVersionHeader = new ReportServiceVersionHeader();

		// Token: 0x0400004B RID: 75
		private ExportOptions m_ExportOptions = new ExportOptions();

		// Token: 0x0400004C RID: 76
		private int m_CurrentPrintingPage;

		// Token: 0x0400004D RID: 77
		private int m_XPrintingOffset;

		// Token: 0x0200002E RID: 46
		private class PrinterMargins
		{
			// Token: 0x0600016B RID: 363
			[DllImport("gdi32.dll")]
			private static extern int GetDeviceCaps(IntPtr hdc, int capindex);

			// Token: 0x0600016C RID: 364 RVA: 0x00006864 File Offset: 0x00005864
			public PrinterMargins(PrintPageEventArgs e)
			{
				IntPtr hdc = IntPtr.Zero;
				try
				{
					hdc = e.Graphics.GetHdc();
					this.m_leftMargin = FormatEngine.PrinterMargins.GetDeviceCaps(hdc, 112);
					this.m_topMargin = FormatEngine.PrinterMargins.GetDeviceCaps(hdc, 113);
				}
				finally
				{
					e.Graphics.ReleaseHdc(hdc);
				}
				if (e.Graphics.DpiX != 0f)
				{
					this.m_leftMargin = (int)((float)this.m_leftMargin * 1440f / e.Graphics.DpiX);
				}
				if (e.Graphics.DpiY != 0f)
				{
					this.m_topMargin = (int)((float)this.m_topMargin * 1440f / e.Graphics.DpiY);
				}
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x0600016D RID: 365 RVA: 0x0000693C File Offset: 0x0000593C
			public int LeftMargin
			{
				get
				{
					return this.m_leftMargin;
				}
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x0600016E RID: 366 RVA: 0x00006954 File Offset: 0x00005954
			public int TopMargin
			{
				get
				{
					return this.m_topMargin;
				}
			}

			// Token: 0x0400004E RID: 78
			private const int PHYSICALOFFSETX = 112;

			// Token: 0x0400004F RID: 79
			private const int PHYSICALOFFSETY = 113;

			// Token: 0x04000050 RID: 80
			private int m_leftMargin;

			// Token: 0x04000051 RID: 81
			private int m_topMargin;
		}
	}
}
