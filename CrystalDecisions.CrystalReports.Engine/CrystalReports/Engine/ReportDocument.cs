using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.SCREventLog;
using CrystalDecisions.Enterprise;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.CommLayer;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.DataSetConversion;
using CrystalDecisions.Shared;
using Microsoft.Win32;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000048 RID: 72
	[ToolboxItem("CrystalDecisions.VSDesigner.ReportToolboxItem, CrystalDecisions.VSDesigner")]
	[DefaultEvent("InitReport")]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ParseChildren(true)]
	[PersistChildren(true)]
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[Serializable]
	public class ReportDocument : Component, ICustomTypeDescriptor, IReportID, ISerializable, ICloneable
	{
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00009D38 File Offset: 0x00008D38
		// (set) Token: 0x0600022E RID: 558 RVA: 0x00009D4F File Offset: 0x00008D4F
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public static bool LogLicensingExceptions
		{
			get
			{
				return ReportDocument.sm_bLogLicensingExceptions;
			}
			set
			{
				ReportDocument.sm_bLogLicensingExceptions = value;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00009D58 File Offset: 0x00008D58
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public ReportDocument(SerializationInfo info, StreamingContext context)
		{
			this.m_mainReportDocument = this;
			try
			{
				this.m_entRptDoc = new ReportClientDocumentWrapper(info, context);
				this.m_EngineObjectFactory = new EngineObjectFactory(this.m_entRptDoc, this);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00009E20 File Offset: 0x00008E20
		public ReportDocument()
		{
			this.m_mainReportDocument = this;
			try
			{
				this.Initialize();
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00009ED0 File Offset: 0x00008ED0
		static ReportDocument()
		{
			ReportDocument.CheckForCrystalReportsRuntime();
			ReportDocument.licenseMonitor = new InProcAdapterMonitorClass();
			ReportDocument.m_ReportMappingConfig = (ConfigurationManager.GetSection("businessObjects/crystalReports/reportMappings") as Hashtable);
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000232 RID: 562 RVA: 0x00009F4C File Offset: 0x00008F4C
		protected static Hashtable ReportMapping
		{
			get
			{
				return ReportDocument.m_ReportMappingConfig;
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00009F64 File Offset: 0x00008F64
		private static void CheckForCrystalReportsRuntime()
		{
			string pathList = Registry.LocalMachine + "\\SOFTWARE\\Business Objects\\10.5\\Crystal Reports";
			RegistryPermission registryPermission = new RegistryPermission(RegistryPermissionAccess.Read, pathList);
			registryPermission.Assert();
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Business Objects\\10.5\\Crystal Reports");
			if (registryKey == null)
			{
				string @string = CREngineRes.GetString("IDS_ERROR_CR_RUNTIME_NOT_INSTALLED");
				ReportDocument.LogSCRException(@string, 4096);
				if (SystemInformation.UserInteractive)
				{
					MessageBox.Show(@string, CREngineRes.GetString("IDS_EVENTLOG_SOURCE"));
				}
				throw new LoadSaveReportException(@string, EngineExceptionErrorID.LoadingReportFailed);
			}
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00009FF4 File Offset: 0x00008FF4
		private void Initialize()
		{
			if (ReportDocument.MaxConcurrentUsage == -1)
			{
				lock (ReportDocument.staticLock)
				{
					try
					{
						if (ReportDocument.MaxConcurrentUsage == -1)
						{
							ReportDocument.getMaxUsage();
						}
					}
					catch
					{
						string @string = CREngineRes.GetString("IDS_ERROR_INVALIDKEYCODE");
						if (ReportDocument.LogLicensingExceptions)
						{
							ReportDocument.LogSCRException(@string, 4353);
						}
					}
				}
			}
			try
			{
				this.m_entRptDoc = new ReportClientDocumentWrapper();
				this.m_entRptDoc.ReportAppServer = "inproc:multithreaded";
				this.m_EngineObjectFactory = new EngineObjectFactory(this.m_entRptDoc, this);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000A0E0 File Offset: 0x000090E0
		internal ReportDocument(ReportDocument rptDoc)
		{
			try
			{
				if (rptDoc.m_entRptDoc is ReportClientDocumentWrapper)
				{
					ReportClientDocumentWrapper reportClientDocumentWrapper = (ReportClientDocumentWrapper)rptDoc.m_entRptDoc;
					this.m_entRptDoc = (ISCDReportClientDocument)reportClientDocumentWrapper.Clone();
				}
				this.m_EngineObjectFactory = new EngineObjectFactory(this.m_entRptDoc, this);
				this.m_sSubreportName = rptDoc.m_sSubreportName;
				this.m_bIsSubreport = rptDoc.m_bIsSubreport;
				this.m_mainReportDocument = rptDoc.m_mainReportDocument;
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000A1EC File Offset: 0x000091EC
		private ReportDocument(SubreportWrapper subreport, ReportDocument parentReportDocument)
		{
			try
			{
				this.m_entRptDoc = subreport;
				this.m_EngineObjectFactory = new EngineObjectFactory(this.m_entRptDoc, this);
				this.m_mainReportDocument = parentReportDocument.MainReportDocument;
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000A2B4 File Offset: 0x000092B4
		~ReportDocument()
		{
			try
			{
				this.Dispose(false);
			}
			catch
			{
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000A2FC File Offset: 0x000092FC
		protected override void Dispose(bool bDisposeManaged)
		{
			try
			{
				if (bDisposeManaged)
				{
					this.InternalClose(false);
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000A34C File Offset: 0x0000934C
		public virtual object Clone()
		{
			return new ReportDocument(this);
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000A364 File Offset: 0x00009364
		internal ReportDocument MainReportDocument
		{
			get
			{
				return this.m_mainReportDocument;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000A37C File Offset: 0x0000937C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			try
			{
				if (!(this.m_entRptDoc is ReportClientDocumentWrapper))
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				((ReportClientDocumentWrapper)this.m_entRptDoc).GetObjectData(info, context);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000A3F0 File Offset: 0x000093F0
		internal Strings QuerySubreportNames()
		{
			try
			{
				if (this.m_entRptDoc != null)
				{
					return this.m_entRptDoc.QuerySubreportNames();
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000A448 File Offset: 0x00009448
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public virtual ReportSource ReportSource
		{
			get
			{
				try
				{
					if (this.m_entRptDoc != null)
					{
						return this.m_entRptDoc.ReportSource;
					}
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return null;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000A4A0 File Offset: 0x000094A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual Subreports Subreports
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					this.EnsureLoadReport();
					if (this.m_Subreports == null)
					{
						this.m_Subreports = new Subreports(this);
					}
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return this.m_Subreports;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000A524 File Offset: 0x00009524
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual Database Database
		{
			get
			{
				Database result = null;
				try
				{
					this.EnsureLoadReport();
					result = (Database)this.EngineObjectFactory.GetEngineObject(typeof(Database), this.m_entRptDoc.Database);
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return result;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000A58C File Offset: 0x0000958C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual DataDefinition DataDefinition
		{
			get
			{
				DataDefinition result = null;
				try
				{
					this.EnsureLoadReport();
					result = (DataDefinition)this.EngineObjectFactory.GetEngineObject(typeof(DataDefinition), this.m_entRptDoc.DataDefinition);
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return result;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000A5F4 File Offset: 0x000095F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual ExportOptions ExportOptions
		{
			get
			{
				ExportOptions result = null;
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					result = this.FormatEngine.ExportOptions;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return result;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000A65C File Offset: 0x0000965C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string FilePath
		{
			get
			{
				string text = null;
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					text = ((ReportClientDocumentWrapper)this.m_entRptDoc).DocumentUri;
					if (SharedUtils.IsRasSdkUri(text))
					{
						text = text.Substring(SharedUtils.RASSDK_SCHEME.Length);
					}
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return text;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000A6E8 File Offset: 0x000096E8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual FormatEngine FormatEngine
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					this.EnsureLoadReport();
					if (this.m_formatEngine == null)
					{
						this.m_formatEngine = (FormatEngine)this.EngineObjectFactory.GetEngineObject(typeof(FormatEngine));
					}
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return this.m_formatEngine;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000A780 File Offset: 0x00009780
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool HasSavedData
		{
			get
			{
				bool result = false;
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					this.EnsureLoadReport();
					result = this.m_entRptDoc.RowsetController.IsServerCacheFilled;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return result;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000A7F4 File Offset: 0x000097F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool IsLoaded
		{
			get
			{
				try
				{
					return this.m_entRptDoc.IsOpen;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return false;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000A83C File Offset: 0x0000983C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool IsSubreport
		{
			get
			{
				return this.m_entRptDoc is SubreportWrapper;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000A85C File Offset: 0x0000985C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string Name
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						return ((SubreportWrapper)this.m_entRptDoc).Name;
					}
					return string.Empty;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return string.Empty;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000A8C4 File Offset: 0x000098C4
		[CREngineResDescription("IDS_MSG_PRINTOPTIONS")]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual PrintOptions PrintOptions
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					if (this.IsLoaded)
					{
						return this.FormatEngine.PrintOptions;
					}
					if (this.m_TempPrintOptions == null)
					{
						this.m_TempPrintOptions = (PrintOptions)this.EngineObjectFactory.GetEngineObject(typeof(PrintOptions));
					}
					return this.m_TempPrintOptions;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return this.m_TempPrintOptions;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000A978 File Offset: 0x00009978
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000A9D8 File Offset: 0x000099D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string RecordSelectionFormula
		{
			get
			{
				try
				{
					if (!base.DesignMode)
					{
						return this.DataDefinition.RecordSelectionFormula;
					}
					return this.m_RecordSelectionFormula;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return this.m_RecordSelectionFormula;
			}
			set
			{
				try
				{
					if (!base.DesignMode)
					{
						this.DataDefinition.RecordSelectionFormula = value;
					}
					else
					{
						this.m_RecordSelectionFormula = value;
					}
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000AA30 File Offset: 0x00009A30
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportDefinition ReportDefinition
		{
			get
			{
				ReportDefinition result = null;
				try
				{
					this.EnsureLoadReport();
					result = (ReportDefinition)this.EngineObjectFactory.GetEngineObject(typeof(ReportDefinition), this.m_entRptDoc.ReportDefinition);
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return result;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000AA98 File Offset: 0x00009A98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportOptions ReportOptions
		{
			get
			{
				ReportOptions result = null;
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					this.EnsureLoadReport();
					result = (ReportOptions)this.EngineObjectFactory.GetEngineObject(typeof(ReportOptions), this.m_entRptDoc.ReportOptions);
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return result;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000AB20 File Offset: 0x00009B20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual SummaryInfo SummaryInfo
		{
			get
			{
				SummaryInfo result = null;
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					this.EnsureLoadReport();
					result = (SummaryInfo)this.EngineObjectFactory.GetEngineObject(typeof(SummaryInfo), this.m_entRptDoc.SummaryInfo);
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return result;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600024E RID: 590 RVA: 0x0000ABA8 File Offset: 0x00009BA8
		// (remove) Token: 0x0600024F RID: 591 RVA: 0x0000ABC1 File Offset: 0x00009BC1
		public event EventHandler InitReport;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000250 RID: 592 RVA: 0x0000ABDA File Offset: 0x00009BDA
		// (remove) Token: 0x06000251 RID: 593 RVA: 0x0000ABF3 File Offset: 0x00009BF3
		public event EventHandler RefreshReport;

		// Token: 0x06000252 RID: 594 RVA: 0x0000AC0C File Offset: 0x00009C0C
		internal void EnsureReportIsLoaded()
		{
			this.EnsureLoadReport();
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000AC18 File Offset: 0x00009C18
		internal void EnsureLoadReport()
		{
			try
			{
				if (!this.IsSubreport && !this.IsLoaded)
				{
					this.Load(this.FilePath, OpenReportMethod.OpenReportByTempCopy, 0);
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000AC74 File Offset: 0x00009C74
		private static void getMaxUsage()
		{
			bool flag = false;
			bool flag2 = false;
			ReportDocument.MaxConcurrentUsage = 5;
			ReportDocument.IsUnlimitedWaiting = true;
			try
			{
				KeyDecoderClass keyDecoderClass = new KeyDecoderClass();
				int i = 0;
				while (i < ReportDocument.KEYCODE_REGKEY.Length)
				{
					SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
					try
					{
						securityPermission.Assert();
						keyDecoderClass.ReadFromFile(ReportDocument.KEYCODE_REGKEY[i]);
						flag2 = true;
						int numKeys = keyDecoderClass.NumKeys;
						for (int j = 0; j < numKeys; j++)
						{
							string licenseKey = null;
							bool flag3 = false;
							DateTime dateTime;
							keyDecoderClass.GetKey(j, ref licenseKey, ref flag3, ref dateTime);
							if (flag3)
							{
								ReportDocument.setLicenseKey(licenseKey);
								flag = true;
							}
						}
					}
					catch
					{
					}
					IL_91:
					i++;
					continue;
					goto IL_91;
				}
			}
			catch (FileNotFoundException)
			{
				string @string = CREngineRes.GetString("IDS_ERROR_MISSING_KEYCODE_DLL");
				if (ReportDocument.LogLicensingExceptions)
				{
					ReportDocument.LogSCRException(@string, 4353);
				}
				return;
			}
			catch (COMException ex)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(CREngineRes.GetString("IDS_ERROR_KEYCODE_DLL_CLSID_NOT_FOUND"));
				stringBuilder.Append(" ");
				stringBuilder.Append(ex.Message);
				if (ReportDocument.LogLicensingExceptions)
				{
					ReportDocument.LogSCRException(stringBuilder.ToString(), 4353);
				}
				return;
			}
			if (!flag2)
			{
				string @string = CREngineRes.GetString("IDS_ERROR_MISSING_KEYCODE_REGISTRY_SETTING");
				if (ReportDocument.LogLicensingExceptions)
				{
					ReportDocument.LogSCRException(@string, 4353);
				}
			}
			else if (!flag)
			{
				string @string = CREngineRes.GetString("IDS_ERROR_INVALIDKEYCODE");
				if (ReportDocument.LogLicensingExceptions)
				{
					ReportDocument.LogSCRException(@string, 4353);
				}
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000AE44 File Offset: 0x00009E44
		private static void setLicenseKey(string keycodeString)
		{
			KeyDecoderClass keyDecoderClass = new KeyDecoderClass();
			keyDecoderClass.AddKey(keycodeString);
			int version = keyDecoderClass.Version;
			if (version >= 97)
			{
				if (version >= ReportDocument.KeyCodeVersion)
				{
					kcProductName productNameEnum = keyDecoderClass.ProductNameEnum;
					if (productNameEnum == 6 || productNameEnum == 27 || productNameEnum == 10)
					{
						if (version > ReportDocument.KeyCodeVersion)
						{
							ReportDocument.MaxConcurrentUsage = 5;
							ReportDocument.IsUnlimitedWaiting = true;
						}
						int licenseCount = keyDecoderClass.LicenseCount;
						if ((licenseCount & 2048) != 0)
						{
							ReportDocument.IsUnlimitedWaiting = true;
						}
						int num = (licenseCount & 240) >> 4;
						if (num == 0)
						{
							ReportDocument.MaxConcurrentUsage = int.MaxValue;
						}
						else if (ReportDocument.MaxConcurrentUsage < num)
						{
							ReportDocument.MaxConcurrentUsage = num;
						}
						ReportDocument.KeyCodeVersion = version;
					}
				}
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000AF38 File Offset: 0x00009F38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public static int GetConcurrentUsage()
		{
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
			return ReportDocument.licenseMonitor.GetConcurrentJobCount();
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000AF60 File Offset: 0x00009F60
		protected virtual bool CheckLicenseStatus()
		{
			bool result;
			if (this.IsSubreport)
			{
				result = false;
			}
			else if (!((ReportClientDocumentWrapper)this.m_entRptDoc).ReportAppServer.ToLower().StartsWith("inproc:"))
			{
				result = true;
			}
			else if (ReportDocument.MaxConcurrentUsage == 2147483647)
			{
				result = true;
			}
			else
			{
				int num = 0;
				while (ReportDocument.IsUnlimitedWaiting || num < 2)
				{
					int concurrentUsage = ReportDocument.GetConcurrentUsage();
					if (concurrentUsage < ReportDocument.MaxConcurrentUsage)
					{
						break;
					}
					if (ReportDocument.MaxConcurrentUsage > 0)
					{
						Thread.Sleep(2000);
					}
					num++;
				}
				if (!ReportDocument.IsUnlimitedWaiting && num >= 2)
				{
					if (ReportDocument.LogLicensingExceptions && ReportDocument.GetConcurrentUsage() >= ReportDocument.MaxConcurrentUsage)
					{
						string @string = CREngineRes.GetString("IDS_ERROR_LICENSEOVERLIMIT");
						ReportDocument.LogSCRException(@string, 4352);
						ExceptionThrower.ThrowEngineException("IDS_ERROR_LICENSEOVERLIMIT", EngineExceptionErrorID.OutOfLicense);
					}
				}
				if (ReportDocument.LogLicensingExceptions && num > 0)
				{
					string @string = CREngineRes.GetString("IDS_MSG_LICENCE_EXCEEDED");
					if (@string != null)
					{
						string arg = string.Empty;
						if (num * 2 == 1)
						{
							arg = CREngineRes.GetString("IDS_MSG_SECOND");
						}
						else
						{
							arg = CREngineRes.GetString("IDS_MSG_SECONDS");
						}
						string text = string.Format(@string, (num * 2).ToString(), arg);
						if (text != null)
						{
							ReportDocument.LogSCRWarning(text, 4352);
						}
					}
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000B11C File Offset: 0x0000A11C
		public virtual void Close()
		{
			this.InternalClose(true);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000B128 File Offset: 0x0000A128
		private void InternalClose(bool bSetupForNextReport)
		{
			if (!this.IsSubreport)
			{
				try
				{
					if (this.m_entRptDoc != null)
					{
						IDisposable disposable = (IDisposable)this.m_entRptDoc;
						disposable.Dispose();
						this.m_entRptDoc = null;
						AppDomain.CurrentDomain.DomainUnload -= this.ExitHandler;
						AppDomain.CurrentDomain.ProcessExit -= this.ExitHandler;
						if (this.m_formatEngine != null)
						{
							this.m_formatEngine.Dispose();
							this.m_formatEngine = null;
						}
					}
					if (this.m_EngineObjectFactory != null)
					{
						this.m_EngineObjectFactory.Dispose();
						this.m_EngineObjectFactory = null;
					}
					if (this.m_DataSourceCache != null)
					{
						EngineObjectFactory.DisposeHashTableValues(this.m_DataSourceCache);
						this.m_DataSourceCache.Clear();
					}
					if (this.m_RptDataView != null)
					{
						this.m_RptDataView.Dispose();
						this.m_RptDataView = null;
					}
					if (bSetupForNextReport)
					{
						this.Initialize();
					}
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000B268 File Offset: 0x0000A268
		public static void EnableEventLog(EventLogLevel elLevel)
		{
			lock (ReportDocument.staticLock)
			{
				ReportDocument.m_eventLogLevel = elLevel;
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000B2A8 File Offset: 0x0000A2A8
		internal static bool IsEventLogEnabled()
		{
			return ReportDocument.m_eventLogLevel != EventLogLevel.NoLogging;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000B2C8 File Offset: 0x0000A2C8
		internal static bool IsEventLogEnabled(EventLogLevel elLevel)
		{
			return (ReportDocument.m_eventLogLevel & elLevel) == elLevel;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000B2E4 File Offset: 0x0000A2E4
		public virtual void ExportToHttpResponse(ExportOptions options, HttpResponse response, bool asAttachment, string attachmentName)
		{
			if (options.ExportFormatType == ExportFormatType.HTML40 || options.ExportFormatType == ExportFormatType.HTML32)
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_EXPORT_TO_RESPONSE_IN_HTML_FORMAT_NOT_SUPPORTED"));
			}
			try
			{
				Stream inputStream = this.ExportToStream(options);
				response.Clear();
				SharedUtils.SetResponseContent(response, options.ExportFormatType, asAttachment, attachmentName);
				SharedUtils.WriteToResponse(response, inputStream, true);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000B36C File Offset: 0x0000A36C
		public virtual void ExportToHttpResponse(ExportFormatType formatType, HttpResponse response, bool asAttachment, string attachmentName)
		{
			if (formatType == ExportFormatType.HTML40 || formatType == ExportFormatType.HTML32)
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_EXPORT_TO_RESPONSE_IN_HTML_FORMAT_NOT_SUPPORTED"));
			}
			try
			{
				this.ExportToHttpResponse(new ExportOptions
				{
					ExportFormatType = formatType
				}, response, asAttachment, attachmentName);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000B3DC File Offset: 0x0000A3DC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual void Export()
		{
			try
			{
				this.FormatEngine.Export();
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000B41C File Offset: 0x0000A41C
		public virtual void Export(ExportOptions options)
		{
			try
			{
				ExportRequestContext exportRequestContext = new ExportRequestContext();
				exportRequestContext.ExportInfo = options;
				this.FormatEngine.Export(exportRequestContext);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000B46C File Offset: 0x0000A46C
		public virtual void ExportToDisk(ExportFormatType formatType, string fileName)
		{
			try
			{
				ExportRequestContext exportRequestContext = new ExportRequestContext();
				ExportOptions exportOptions = new ExportOptions();
				exportOptions.ExportFormatType = formatType;
				if (formatType == ExportFormatType.HTML32 || formatType == ExportFormatType.HTML40)
				{
					exportOptions.FormatOptions = new HTMLFormatOptions
					{
						HTMLBaseFolderName = null,
						HTMLFileName = fileName
					};
				}
				else
				{
					exportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
					exportOptions.DestinationOptions = new DiskFileDestinationOptions
					{
						DiskFileName = fileName
					};
				}
				exportRequestContext.ExportInfo = exportOptions;
				this.FormatEngine.Export(exportRequestContext);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000B524 File Offset: 0x0000A524
		private Stream ExportToStream(ExportOptions options)
		{
			try
			{
				ExportRequestContext exportRequestContext = new ExportRequestContext();
				exportRequestContext.ExportInfo = options;
				return this.FormatEngine.ExportToStream(exportRequestContext);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000B578 File Offset: 0x0000A578
		public virtual Stream ExportToStream(ExportFormatType formatType)
		{
			try
			{
				return this.ExportToStream(new ExportOptions
				{
					ExportFormatType = formatType
				});
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000B5C8 File Offset: 0x0000A5C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int IncUseCount()
		{
			return Interlocked.Increment(ref this.m_iUseCount);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000B5E8 File Offset: 0x0000A5E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int DecUseCount()
		{
			int num = Interlocked.Decrement(ref this.m_iUseCount);
			if (num == 0)
			{
				this.Dispose(true);
			}
			return num;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000B61C File Offset: 0x0000A61C
		protected virtual void Load(string filename, OpenReportMethod openMethod, short parentJob)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
				fileIOPermission.Demand();
				if (filename == null || filename.Length == 0)
				{
					ExceptionThrower.ThrowEngineException("IDS_ERROR_NOFILEPATH", EngineExceptionErrorID.LoadingReportFailed);
				}
				if (!this.IsLoaded || string.Compare(filename, this.FilePath, true) != 0)
				{
					string text = string.Empty;
					try
					{
						text = Path.GetFileNameWithoutExtension(filename);
					}
					catch (ArgumentException)
					{
					}
					text = text.ToLower();
					text = text.TrimEnd(null);
					Regex regex = new Regex("^com\\d$");
					if (regex.IsMatch(text))
					{
						ExceptionThrower.ThrowEngineException("IDS_ERROR_NOFILEPATH", EngineExceptionErrorID.LoadingReportFailed);
					}
					Regex regex2 = new Regex("^lpt\\d$");
					if (regex2.IsMatch(text))
					{
						ExceptionThrower.ThrowEngineException("IDS_ERROR_NOFILEPATH", EngineExceptionErrorID.LoadingReportFailed);
					}
					int num = text.IndexOfAny(new char[]
					{
						':',
						'.'
					});
					if (num >= 0)
					{
						text = text.Substring(0, num);
						text = text.TrimEnd(null);
					}
					if (string.Compare(text, "con", true, CultureInfo.InvariantCulture) == 0 || string.Compare(text, "prn", true, CultureInfo.InvariantCulture) == 0 || string.Compare(text, "aux", true, CultureInfo.InvariantCulture) == 0 || string.Compare(text, "clock$", true, CultureInfo.InvariantCulture) == 0 || 0 == string.Compare(text, "nul", true, CultureInfo.InvariantCulture))
					{
						ExceptionThrower.ThrowEngineException("IDS_ERROR_NOFILEPATH", EngineExceptionErrorID.LoadingReportFailed);
					}
					if (this.m_entRptDoc.IsOpen)
					{
						this.Close();
					}
					this.FileName = SharedUtils.MakeRasSdkIfNeeded(filename);
					string reportAppServer = this.m_entRptDoc.ReportAppServer;
					if (!SharedUtils.IsEnterpriseUri(this.FileName) && 0 == string.Compare(reportAppServer, 0, "inproc:", 0, "inproc:".Length, true))
					{
						CRPE.InitCrpe();
					}
					try
					{
						((ReportClientDocumentWrapper)this.m_entRptDoc).EnsureDocumentIsOpened();
					}
					catch
					{
						this.Close();
						throw;
					}
					if (this.IsLoaded)
					{
						this.CheckLicenseStatus();
						this.m_RecordSelectionFormula = this.DataDefinition.RecordSelectionFormula;
						if (this.m_TempPrintOptions != null)
						{
							this.PrintOptions.Copy(this.m_TempPrintOptions);
						}
						if (this.InitReport != null)
						{
							this.InitReport(this, null);
						}
					}
				}
			}
			catch (OutOfLicenseException)
			{
				string fileName = this.FileName;
				this.Close();
				this.FileName = fileName;
				throw;
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000B984 File Offset: 0x0000A984
		public virtual void Load(string filename, OpenReportMethod openMethod)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.Load(filename, openMethod, 0);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000B9E0 File Offset: 0x0000A9E0
		public virtual void Load(InfoObject infoObject, EnterpriseSession enterpriseSession)
		{
			try
			{
				this.EnterpriseSession = enterpriseSession;
				string filename = SharedUtils.ENTERPRISE_CUID + infoObject.CUID;
				this.Load(filename);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x0000BA38 File Offset: 0x0000AA38
		public virtual void Load(string filename, EnterpriseSession enterpriseSession)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.EnterpriseSession = enterpriseSession;
				this.Load(filename);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0000BA9C File Offset: 0x0000AA9C
		public virtual void Load(string filename, string reportAppServer)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.ReportAppServer = reportAppServer;
				this.Load(filename);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0000BB00 File Offset: 0x0000AB00
		public virtual void Load(string filename)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.Load(filename, OpenReportMethod.OpenReportByTempCopy, 0);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000BB5C File Offset: 0x0000AB5C
		private void ExitHandler(object sender, EventArgs e)
		{
			if (this.m_entRptDoc.IsOpen)
			{
				this.Close();
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000BB88 File Offset: 0x0000AB88
		public virtual ReportDocument OpenSubreport(string subreportName)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				return this.Subreports[subreportName];
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000BBEC File Offset: 0x0000ABEC
		internal ReportDocument GetSubreport(string subreportName)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.EnsureLoadReport();
				Subreport subreport = this.m_entRptDoc.get_Subreport(subreportName);
				if (subreport == null)
				{
					return null;
				}
				return new ReportDocument(new SubreportWrapper(subreport), this);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000BC74 File Offset: 0x0000AC74
		public virtual void PrintToPrinter(int nCopies, bool collated, int startPageN, int endPageN)
		{
			try
			{
				this.FormatEngine.PrintToPrinter(nCopies, collated, startPageN, endPageN);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000BCBC File Offset: 0x0000ACBC
		public virtual void Refresh()
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.FormatEngine.Refresh(null);
				this.m_EngineObjectFactory.Clear();
				if (this.RefreshReport != null)
				{
					this.RefreshReport(this, null);
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000BD44 File Offset: 0x0000AD44
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void SaveAs(string filename, ReportFileFormat fileFormat)
		{
			try
			{
				if (fileFormat != ReportFileFormat.VSNetFileFormat)
				{
					ExceptionThrower.ThrowEngineException("IDS_ERROR_INTERNALERROR", EngineExceptionErrorID.InternalError);
				}
				this.SaveAs(filename);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000BDA0 File Offset: 0x0000ADA0
		public virtual void SaveAs(string filename, bool saveDataWithReport)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.EnsureLoadReport();
				bool enableSaveDataWithReport = this.ReportOptions.EnableSaveDataWithReport;
				this.ReportOptions.EnableSaveDataWithReport = saveDataWithReport;
				if (saveDataWithReport)
				{
					RowsetCursor rowsetCursor = this.m_entRptDoc.RowsetController.CreateCursor(null, null, 0);
					if (rowsetCursor != null)
					{
						Marshal.ReleaseComObject(rowsetCursor);
					}
				}
				this.SaveAs(filename);
				this.ReportOptions.EnableSaveDataWithReport = enableSaveDataWithReport;
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000BE58 File Offset: 0x0000AE58
		public virtual void SaveAs(string filename)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				this.EnsureLoadReport();
				object obj;
				string text;
				if (SharedUtils.IsUri(filename))
				{
					int num = filename.IndexOf("://") + 3;
					int num2 = filename.LastIndexOfAny(new char[]
					{
						'\\',
						'/'
					});
					if (num2 >= num)
					{
						obj = filename.Substring(0, num2);
						text = filename.Substring(num2 + 1);
					}
					else
					{
						obj = filename.Substring(0, num) + ".";
						text = filename.Substring(num);
					}
				}
				else
				{
					obj = SharedUtils.RASSDK_SCHEME + Path.GetDirectoryName(filename);
					text = Path.GetFileName(filename);
				}
				this.m_entRptDoc.SaveAs(text, ref obj, 1);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000BF60 File Offset: 0x0000AF60
		private static AreaSectionKind ObjectScopeToSectionScope(ObjectScope scope)
		{
			switch (scope)
			{
			case ObjectScope.ReportHeaderSections:
				return AreaSectionKind.ReportHeader;
			case ObjectScope.PageHeaderSections:
				return AreaSectionKind.PageHeader;
			case ObjectScope.GroupHeaderSections:
				return AreaSectionKind.GroupHeader;
			case ObjectScope.DetailSections:
				return AreaSectionKind.Detail;
			case ObjectScope.GroupFooterSections:
				return AreaSectionKind.GroupFooter;
			case ObjectScope.PageFooterSections:
				return AreaSectionKind.PageFooter;
			case ObjectScope.ReportFooterSections:
				return AreaSectionKind.ReportFooter;
			}
			return (AreaSectionKind)(-1);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000BFBC File Offset: 0x0000AFBC
		private static AreaSectionKind ObjectScopeToSectionObjectsScope(ObjectScope scope)
		{
			switch (scope)
			{
			case ObjectScope.AllReportObjectsInReportHeaderSections:
				return AreaSectionKind.ReportHeader;
			case ObjectScope.AllReportObjectsInPageHeaderSections:
				return AreaSectionKind.PageHeader;
			case ObjectScope.AllReportObjectsInGroupHeaderSections:
				return AreaSectionKind.GroupHeader;
			case ObjectScope.AllReportObjectsInDetailSections:
				return AreaSectionKind.Detail;
			case ObjectScope.AllReportObjectsInGroupFooterSections:
				return AreaSectionKind.GroupFooter;
			case ObjectScope.AllReportObjectsInPageFooterSections:
				return AreaSectionKind.PageFooter;
			case ObjectScope.AllReportObjectsInReportFooterSections:
				return AreaSectionKind.ReportFooter;
			}
			return (AreaSectionKind)(-1);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000C018 File Offset: 0x0000B018
		public virtual void SetCssClass(ObjectScope objectScope, string cssClass)
		{
			try
			{
				this.EnsureLoadReport();
				AreaSectionKind areaSectionKind = ReportDocument.ObjectScopeToSectionScope(objectScope);
				AreaSectionKind areaSectionKind2 = ReportDocument.ObjectScopeToSectionObjectsScope(objectScope);
				if (objectScope == ObjectScope.AllSummaryObjects)
				{
					ReportObjects reportObjects = this.ReportDefinition.ReportObjects;
					for (int i = 0; i < reportObjects.Count; i++)
					{
						ReportObject reportObject = reportObjects[i];
						if (reportObject.Kind == ReportObjectKind.FieldObject)
						{
							FieldDefinition dataSource = ((FieldObject)reportObject).DataSource;
							if (dataSource.Kind == FieldKind.SummaryField || dataSource.Kind == FieldKind.RunningTotalField)
							{
								reportObject.ObjectFormat.CssClass = cssClass;
							}
						}
					}
				}
				Sections sections = this.ReportDefinition.Sections;
				for (int i = 0; i < sections.Count; i++)
				{
					Section section = sections[i];
					AreaSectionKind kind = section.Kind;
					if (objectScope == ObjectScope.AllSections || kind == areaSectionKind)
					{
						section.SectionFormat.CssClass = cssClass;
					}
					else if (objectScope == ObjectScope.AllReportObjects || kind == areaSectionKind2)
					{
						ReportObjects reportObjects = section.ReportObjects;
						for (int j = 0; j < reportObjects.Count; j++)
						{
							ReportObject reportObject = reportObjects[j];
							reportObject.ObjectFormat.CssClass = cssClass;
						}
					}
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000C1C0 File Offset: 0x0000B1C0
		private static void SetTableLogon(Tables tables, string user, string password)
		{
			try
			{
				foreach (object obj in tables)
				{
					Table table = (Table)obj;
					TableLogOnInfo logOnInfo = table.LogOnInfo;
					logOnInfo.ConnectionInfo.UserID = user;
					logOnInfo.ConnectionInfo.Password = password;
					table.ApplyLogOnInfo(logOnInfo);
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000C270 File Offset: 0x0000B270
		private static void SetTableLogon(Tables tables, string user, string password, string server, string database)
		{
			try
			{
				ReportDocument.SetTableLogon(tables, user, password, server, database, true);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000C2B4 File Offset: 0x0000B2B4
		private static void SetTableLogon(Tables tables, string user, string password, string server, string database, bool ignoreCase)
		{
			try
			{
				foreach (object obj in tables)
				{
					Table table = (Table)obj;
					TableLogOnInfo logOnInfo = table.LogOnInfo;
					if (string.Compare(logOnInfo.ConnectionInfo.ServerName, server, true) == 0 && string.Compare(logOnInfo.ConnectionInfo.DatabaseName, database, ignoreCase) == 0)
					{
						logOnInfo.ConnectionInfo.UserID = user;
						logOnInfo.ConnectionInfo.Password = password;
						table.ApplyLogOnInfo(logOnInfo);
						break;
					}
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000C39C File Offset: 0x0000B39C
		public virtual void SetDatabaseLogon(string user, string password)
		{
			try
			{
				this.EnsureLoadReport();
				ReportDocument.SetTableLogon(this.Database.Tables, user, password);
				if (!this.IsSubreport)
				{
					foreach (object obj in this.Subreports)
					{
						ReportDocument reportDocument = (ReportDocument)obj;
						ReportDocument.SetTableLogon(reportDocument.Database.Tables, user, password);
					}
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000C45C File Offset: 0x0000B45C
		public virtual void SetDatabaseLogon(string user, string password, string server, string database)
		{
			try
			{
				this.SetDatabaseLogon(user, password, server, database, true);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000C4A0 File Offset: 0x0000B4A0
		public virtual void SetDatabaseLogon(string user, string password, string server, string database, bool ignoreCase)
		{
			try
			{
				this.EnsureLoadReport();
				ReportDocument.SetTableLogon(this.Database.Tables, user, password, server, database, ignoreCase);
				if (!this.IsSubreport)
				{
					foreach (object obj in this.Subreports)
					{
						ReportDocument reportDocument = (ReportDocument)obj;
						ReportDocument.SetTableLogon(reportDocument.Database.Tables, user, password, server, database, ignoreCase);
					}
				}
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000C568 File Offset: 0x0000B568
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DataSourceConnections DataSourceConnections
		{
			get
			{
				return new InternalDataSourceConnections(this.Database.Tables);
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000C58C File Offset: 0x0000B58C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual void SetDataSource(object dataSet)
		{
			try
			{
				this.SetDataSourceInternal(dataSet, typeof(object));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000C5D4 File Offset: 0x0000B5D4
		public virtual void SetDataSource(IEnumerable enumerable)
		{
			try
			{
				this.SetDataSourceInternal(enumerable, typeof(IEnumerable));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000C61C File Offset: 0x0000B61C
		public virtual void SetDataSource(IDataReader dataReader)
		{
			try
			{
				this.SetDataSourceInternal(dataReader, typeof(IDataReader));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000C664 File Offset: 0x0000B664
		public virtual void SetDataSource(DataTable dataTable)
		{
			try
			{
				this.SetDataSourceInternal(dataTable, typeof(DataTable));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000C6AC File Offset: 0x0000B6AC
		public virtual void SetDataSource(DataSet dataSet)
		{
			try
			{
				this.SetDataSourceInternal(dataSet, typeof(DataSet));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000C6F4 File Offset: 0x0000B6F4
		private void SetDataSourceInternal(object val, Type type)
		{
			try
			{
				this.EnsureLoadReport();
				int count = this.Database.Tables.Count;
				if (count <= 0)
				{
					throw new DataSourceException(CREngineRes.GetString("IDS_ERROR_REPORT_HAS_NO_TABLES"), EngineExceptionErrorID.DataSourceError);
				}
				this.Database.Tables[0].SetDataSource(val, type);
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000C778 File Offset: 0x0000B778
		private ParameterValue BuildParameterValue(object obj)
		{
			try
			{
				if (obj is ParameterValue)
				{
					return (ParameterValue)obj;
				}
				return new ParameterDiscreteValue
				{
					Value = obj
				};
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000C7DC File Offset: 0x0000B7DC
		private ParameterValues BuildParameterValues(object obj)
		{
			try
			{
				if (obj is ParameterValues)
				{
					return (ParameterValues)obj;
				}
				ParameterValues parameterValues = new ParameterValues();
				if (obj is Array)
				{
					Array array = (Array)obj;
					for (int i = 0; i < array.Length; i++)
					{
						parameterValues.Add(this.BuildParameterValue(array.GetValue(i)));
					}
				}
				else
				{
					parameterValues.Add(this.BuildParameterValue(obj));
				}
				return parameterValues;
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
			return null;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000C89C File Offset: 0x0000B89C
		public virtual void SetParameterValue(int index, object val)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				ParameterFieldDefinitions parameterFields = this.DataDefinition.ParameterFields;
				ParameterFieldDefinition parameterFieldDefinition = parameterFields[index];
				parameterFieldDefinition.ApplyCurrentValues(this.BuildParameterValues(val));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000C910 File Offset: 0x0000B910
		public virtual void SetParameterValue(string name, object val)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				ParameterFieldDefinitions parameterFields = this.DataDefinition.ParameterFields;
				ParameterFieldDefinition parameterFieldDefinition = parameterFields[name];
				parameterFieldDefinition.ApplyCurrentValues(this.BuildParameterValues(val));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000C984 File Offset: 0x0000B984
		public virtual void SetParameterValue(string name, object val, string subreport)
		{
			try
			{
				if (this.IsSubreport)
				{
					throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
				}
				ParameterFieldDefinitions parameterFields = this.DataDefinition.ParameterFields;
				ParameterFieldDefinition parameterFieldDefinition = parameterFields[name, subreport];
				parameterFieldDefinition.ApplyCurrentValues(this.BuildParameterValues(val));
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					throw;
				}
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000C9FC File Offset: 0x0000B9FC
		public virtual void VerifyDatabase()
		{
			try
			{
				this.m_entRptDoc.VerifyDatabase();
			}
			catch (COMException ex)
			{
				if (!ConvertDotNetToErom.ThrowDotNetException(ex))
				{
					uint errorCode = (uint)ex.ErrorCode;
					if (errorCode != 2147483648U)
					{
						throw;
					}
					throw new LogOnException(CREngineRes.GetString("IDS_ERROR_LOGONFAILED"), EngineExceptionErrorID.LogOnFailed, ex);
				}
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000CA64 File Offset: 0x0000BA64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ParameterFields ParameterFields
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					return new ParameterFields(new InternalParameterFields(this.DataDefinition.ParameterFields));
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return null;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000CAD4 File Offset: 0x0000BAD4
		[CLSCompliant(false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Always)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ISCDReportClientDocument ReportClientDocument
		{
			get
			{
				try
				{
					this.EnsureLoadReport();
					string reportAppServer = ((ReportClientDocumentWrapper)this.m_entRptDoc).ReportAppServer;
					if (!this.IsLoaded || (reportAppServer != null && reportAppServer.ToLower().StartsWith("inproc:")))
					{
						throw new InvalidOperationException(CREngineRes.GetString("IDS_EXCEPTION_REPORTCLIENTDOCUMENT_ACCESS_VIOLATION"));
					}
					return this.m_entRptDoc;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return null;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000CB68 File Offset: 0x0000BB68
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0000CBD0 File Offset: 0x0000BBD0
		[CREngineResDescription("IDS_ENTRPT_LOGONINFO")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[CREngineResCategory("IDS_CATEGORY_REPORT")]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual InternalEnterpriseLogonInfo EnterpriseLogonInfo
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					return ((ReportClientDocumentWrapper)this.m_entRptDoc).LogonInfo;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return null;
			}
			set
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					((ReportClientDocumentWrapper)this.m_entRptDoc).LogonInfo = value;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000CC34 File Offset: 0x0000BC34
		// (set) Token: 0x0600028F RID: 655 RVA: 0x0000CC9C File Offset: 0x0000BC9C
		[DefaultValue("")]
		[CREngineResDescription("IDS_ENTRPT_DOCUMENTURI")]
		[Browsable(true)]
		[CREngineResCategory("IDS_CATEGORY_REPORT")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Editor(typeof(DocumentUriEditor), typeof(UITypeEditor))]
		public virtual string FileName
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					return ((ReportClientDocumentWrapper)this.m_entRptDoc).DocumentUri;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return null;
			}
			set
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					((ReportClientDocumentWrapper)this.m_entRptDoc).DocumentUri = value;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000CD00 File Offset: 0x0000BD00
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000CD9C File Offset: 0x0000BD9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[CREngineResDescription("IDS_ENTRPT_RPTAPPSERVER")]
		[DefaultValue("<EMBEDDED_REPORT_ENGINE>")]
		[CREngineResCategory("IDS_CATEGORY_REPORT")]
		[Browsable(true)]
		public virtual string ReportAppServer
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					string text = ((ReportClientDocumentWrapper)this.m_entRptDoc).ReportAppServer;
					if (text == null)
					{
						text = string.Empty;
					}
					if (text.ToLower().StartsWith("inproc:"))
					{
						return "<EMBEDDED_REPORT_ENGINE>";
					}
					return text;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return null;
			}
			set
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					if (string.Compare(value, "<EMBEDDED_REPORT_ENGINE>", true) == 0)
					{
						((ReportClientDocumentWrapper)this.m_entRptDoc).ReportAppServer = "inproc:multithreaded";
					}
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000292 RID: 658 RVA: 0x0000CE1C File Offset: 0x0000BE1C
		// (set) Token: 0x06000293 RID: 659 RVA: 0x0000CE98 File Offset: 0x0000BE98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[CREngineResDescription("IDS_ENTRPT_ENTSESSION")]
		[CREngineResCategory("IDS_CATEGORY_REPORT")]
		public virtual EnterpriseSession EnterpriseSession
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					ISEnterpriseSession isenterpriseSession = (ISEnterpriseSession)((ReportClientDocumentWrapper)this.m_entRptDoc).EnterpriseSession;
					return new EnterpriseSession(isenterpriseSession);
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return null;
			}
			set
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					((ReportClientDocumentWrapper)this.m_entRptDoc).EnterpriseSession = value;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000CEFC File Offset: 0x0000BEFC
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000CF64 File Offset: 0x0000BF64
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(true)]
		[Browsable(false)]
		public virtual bool UriIsUserEditable
		{
			get
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					return ((ReportClientDocumentWrapper)this.m_entRptDoc).UriIsUserEditable;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
				return false;
			}
			set
			{
				try
				{
					if (this.IsSubreport)
					{
						throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
					}
					((ReportClientDocumentWrapper)this.m_entRptDoc).UriIsUserEditable = value;
				}
				catch (COMException ex)
				{
					if (!ConvertDotNetToErom.ThrowDotNetException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000CFC8 File Offset: 0x0000BFC8
		internal static void LogCRPEException(short jobID, short eventID, string eventDesc)
		{
			string strDomain = SCREventLogBase.CallerName();
			string strModule = "Crystal Reports";
			SCRPrintEngineEventLog eventLog = ReportDocument.getEventLog(strModule, strDomain);
			eventLog.Category = "PE CALL";
			eventLog.EventDescription = eventDesc;
			eventLog.EventID = (int)eventID;
			eventLog.JobID = (int)jobID;
			eventLog.UserName = SystemInformation.UserName;
			eventLog.ThreadID = Thread.CurrentThread.ManagedThreadId;
			if (jobID <= 0)
			{
				eventLog.ReportName = "N/A";
			}
			eventLog.writeEvent();
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000D048 File Offset: 0x0000C048
		internal static void LogSCRException(string message, int errorCode)
		{
			try
			{
				string strDomain = SCREventLogBase.CallerName();
				string strModule = "Crystal Reports";
				SCRPrintEngineEventLog eventLog = ReportDocument.getEventLog(strModule, strDomain);
				eventLog.Category = "CREngine";
				eventLog.EventDescription = message;
				eventLog.EventID = errorCode;
				eventLog.UserName = SystemInformation.UserName;
				eventLog.ThreadID = Thread.CurrentThread.ManagedThreadId;
				eventLog.writeEvent();
			}
			catch (SecurityException)
			{
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000D0C4 File Offset: 0x0000C0C4
		internal static void LogSCRWarning(string strMessage, int errorCode)
		{
			string appName_ = SCREventLogBase.CallerName();
			string source_ = "Crystal Reports";
			new SCRPrintEngineEventLog(source_, appName_)
			{
				EventSeverity = SCREventSeverity.SCR_ES_WARNING,
				Category = "Crystal2004.NET",
				EventDescription = strMessage,
				EventID = errorCode,
				UserName = SystemInformation.UserName,
				ThreadID = Thread.CurrentThread.ManagedThreadId
			}.writeEvent();
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000D130 File Offset: 0x0000C130
		internal static SCRPrintEngineEventLog getEventLog(string strModule, string strDomain)
		{
			SCRPrintEngineEventLog scrprintEngineEventLog = null;
			if (scrprintEngineEventLog == null)
			{
				if (strModule == null)
				{
					strModule = SCREventLogBase.CallerModule();
				}
				if (strDomain == null)
				{
					strDomain = SCREventLogBase.CallerName();
				}
				scrprintEngineEventLog = new SCRPrintEngineEventLog(strModule, strDomain);
			}
			return scrprintEngineEventLog;
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000D184 File Offset: 0x0000C184
		internal EngineObjectFactory EngineObjectFactory
		{
			get
			{
				return this.m_EngineObjectFactory;
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000D19C File Offset: 0x0000C19C
		public virtual System.ComponentModel.AttributeCollection GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000D1B8 File Offset: 0x0000C1B8
		public virtual string GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000D1D4 File Offset: 0x0000C1D4
		public virtual string GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000D1F0 File Offset: 0x0000C1F0
		public virtual TypeConverter GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000D20C File Offset: 0x0000C20C
		public virtual EventDescriptor GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000D228 File Offset: 0x0000C228
		public virtual PropertyDescriptor GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000D244 File Offset: 0x0000C244
		public virtual object GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000D260 File Offset: 0x0000C260
		public virtual EventDescriptorCollection GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000D27C File Offset: 0x0000C27C
		public virtual EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D298 File Offset: 0x0000C298
		public virtual PropertyDescriptorCollection GetProperties()
		{
			return this.GetPropertyDescriptorCollection(null, this);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000D2B4 File Offset: 0x0000C2B4
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return this.GetPropertyDescriptorCollection(attributes, this);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000D2D0 File Offset: 0x0000C2D0
		internal PropertyDescriptorCollection GetPropertyDescriptorCollection(Attribute[] attributes, object propertyOwner)
		{
			PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(propertyOwner, attributes, true);
			bool uriIsUserEditable = this.UriIsUserEditable;
			PropertyDescriptorCollection result;
			if (uriIsUserEditable)
			{
				result = properties;
			}
			else
			{
				bool flag = this.m_entRptDoc is ReportClientDocumentWrapper && ((ReportClientDocumentWrapper)this.m_entRptDoc).IsEnterpriseManagedDoc;
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < properties.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = properties[i];
					if (string.Equals(propertyDescriptor.Name, "FileName"))
					{
						DocumentUriPropertyDescriptor value = new DocumentUriPropertyDescriptor(propertyDescriptor);
						arrayList.Add(value);
					}
					else if (!flag || !string.Equals(propertyDescriptor.Name, "ReportAppServer"))
					{
						if (flag || !string.Equals(propertyDescriptor.Name, "EnterpriseLogonInfo"))
						{
							arrayList.Add(propertyDescriptor);
						}
					}
				}
				PropertyDescriptor[] properties2 = (PropertyDescriptor[])arrayList.ToArray(typeof(PropertyDescriptor));
				PropertyDescriptorCollection propertyDescriptorCollection = new PropertyDescriptorCollection(properties2);
				result = propertyDescriptorCollection;
			}
			return result;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000D400 File Offset: 0x0000C400
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000D414 File Offset: 0x0000C414
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new IContainer Container
		{
			get
			{
				return base.Container;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000D42C File Offset: 0x0000C42C
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000D444 File Offset: 0x0000C444
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override ISite Site
		{
			get
			{
				return base.Site;
			}
			set
			{
				base.Site = value;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000D450 File Offset: 0x0000C450
		[EditorBrowsable(EditorBrowsableState.Never)]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return base.CreateObjRef(requestedType);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000D46C File Offset: 0x0000C46C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000D484 File Offset: 0x0000C484
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new object GetLifetimeService()
		{
			return base.GetLifetimeService();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000D49C File Offset: 0x0000C49C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public override object InitializeLifetimeService()
		{
			return base.InitializeLifetimeService();
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060002AF RID: 687 RVA: 0x0000D4B4 File Offset: 0x0000C4B4
		internal ISCDReportClientDocument InternalReportClientDocument
		{
			get
			{
				return this.m_entRptDoc;
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000D4CC File Offset: 0x0000C4CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void CreateReportFromDataSet(DataSet dataset, string dataMember, ref ReportDocument newReport)
		{
			if (newReport.IsSubreport)
			{
				throw new NotSupportedException(CREngineRes.GetString("IDS_ERROR_NOT_SUPPORTED_BY_SUBREPORT"));
			}
			ReportClientDocumentWrapper reportClientDocumentWrapper = (ReportClientDocumentWrapper)newReport.InternalReportClientDocument;
			ReportClientDocument innerClientDocument = reportClientDocumentWrapper.InnerClientDocument;
			DataSetConverter.AddDataSource(innerClientDocument, dataset);
			ReportDocument.AddResultFields(innerClientDocument, dataMember);
			ReportDefController2 reportDefController = null;
			try
			{
				reportDefController = innerClientDocument.ReportDefController;
				reportDefController.ApplyReportStyle(7);
			}
			finally
			{
				if (Marshal.IsComObject(reportDefController))
				{
					Marshal.ReleaseComObject(reportDefController);
					reportDefController = null;
				}
			}
			innerClientDocument.Save();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000D568 File Offset: 0x0000C568
		private static void AddResultFields(ReportClientDocument rptClientDoc, string dataMember)
		{
			Tables tables = rptClientDoc.Database.Tables;
			if (tables.Count > 0)
			{
				ISCRTable iscrtable = tables.FindTableByAlias(dataMember);
				if (iscrtable != null)
				{
					ResultFieldController resultFieldController = rptClientDoc.DataDefController.ResultFieldController;
					foreach (object obj in iscrtable.DataFields)
					{
						ISCRField iscrfield = (ISCRField)obj;
						int num = rptClientDoc.DataDefinition.ResultFields.FindIndexOf(iscrfield);
						if (num < 0)
						{
							resultFieldController.Add(-1, iscrfield);
						}
					}
				}
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000D64C File Offset: 0x0000C64C
		internal static bool IsAdoRecordset(object obj)
		{
			Type type = Type.GetType("ADODB.Recordset, ADODB, Version=7.0.3300.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", false);
			return type != null && type.IsInstanceOfType(obj);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000D690 File Offset: 0x0000C690
		private void LookupDataSourceCacheItem(string sSubreportName, string sTargetTableName, string sCacheItemTableNames, ref Hashtable targetTableHashtable, ref DataSourceCacheItem returnedCacheItem)
		{
			object obj = this.m_DataSourceCache[sSubreportName];
			Hashtable hashtable = obj as Hashtable;
			if (hashtable == null)
			{
				hashtable = new Hashtable();
				this.m_DataSourceCache[sSubreportName] = hashtable;
			}
			object obj2 = hashtable[sTargetTableName];
			targetTableHashtable = (obj2 as Hashtable);
			if (obj2 == null)
			{
				targetTableHashtable = new Hashtable();
				hashtable[sTargetTableName] = targetTableHashtable;
			}
			object obj3 = targetTableHashtable[sCacheItemTableNames];
			returnedCacheItem = (obj3 as DataSourceCacheItem);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000D71C File Offset: 0x0000C71C
		internal DataSourceCacheItem GetDataSourceCacheItem(string sSubreportName, string sTargetTableName, string sCacheItemTableNames)
		{
			DataSourceCacheItem dataSourceCacheItem = null;
			Hashtable hashtable = null;
			this.LookupDataSourceCacheItem(sSubreportName, sTargetTableName, sCacheItemTableNames, ref hashtable, ref dataSourceCacheItem);
			if (dataSourceCacheItem == null)
			{
				dataSourceCacheItem = new DataSourceCacheItem();
				hashtable[sCacheItemTableNames] = dataSourceCacheItem;
			}
			return dataSourceCacheItem;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000D760 File Offset: 0x0000C760
		internal void SetDataSourceCacheItem(string sSubreportName, string sTargetTableName, string sCacheItemTableNames, DataSourceCacheItem dataSourceCacheItem)
		{
			DataSourceCacheItem dataSourceCacheItem2 = dataSourceCacheItem;
			Hashtable hashtable = null;
			this.LookupDataSourceCacheItem(sSubreportName, sTargetTableName, sCacheItemTableNames, ref hashtable, ref dataSourceCacheItem2);
			if (dataSourceCacheItem2 != dataSourceCacheItem && dataSourceCacheItem2 != null)
			{
				dataSourceCacheItem2.Dispose();
				dataSourceCacheItem2 = null;
			}
			hashtable[sCacheItemTableNames] = dataSourceCacheItem;
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000D7A8 File Offset: 0x0000C7A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual CrystalReportDataView Rows
		{
			get
			{
				if (this.m_RptDataView == null)
				{
					this.m_RptDataView = new CrystalReportDataView(this);
				}
				return this.m_RptDataView;
			}
		}

		// Token: 0x040000B8 RID: 184
		internal const string EMBEDDED_REPORT_SERVER_TOKEN = "<EMBEDDED_REPORT_ENGINE>";

		// Token: 0x040000B9 RID: 185
		internal const string INPROC_REPORT_SERVER = "inproc:multithreaded";

		// Token: 0x040000BA RID: 186
		internal const string INPROC_REPORT_SERVER_PREFIX = "inproc:";

		// Token: 0x040000BB RID: 187
		private const int CURRENT_VERSION = 97;

		// Token: 0x040000BC RID: 188
		private const string CR_REGKEY = "SOFTWARE\\Business Objects\\10.5\\Crystal Reports";

		// Token: 0x040000BD RID: 189
		private const int DEFAULT_LICENSE_NUMBER = 5;

		// Token: 0x040000BE RID: 190
		private const int DEFAULT_LICENSE_TIMEOUT = 2;

		// Token: 0x040000BF RID: 191
		private const int DEFAULT_LICENSE_CHECKLOOPS = 2;

		// Token: 0x040000C0 RID: 192
		private const bool DEFAULT_UNLIMITED_WAITING = true;

		// Token: 0x040000C1 RID: 193
		private const int UNLIMITEDWAITING_MASK = 2048;

		// Token: 0x040000C2 RID: 194
		private const int CONCURRENT_MASK = 240;

		// Token: 0x040000C3 RID: 195
		private const string REPORTMAPPING_CONFIG_PATH = "businessObjects/crystalReports/reportMappings";

		// Token: 0x040000C4 RID: 196
		private static readonly InProcAdapterMonitor licenseMonitor = null;

		// Token: 0x040000C5 RID: 197
		private static object staticLock = new object();

		// Token: 0x040000C6 RID: 198
		internal static int MaxConcurrentUsage = -1;

		// Token: 0x040000C7 RID: 199
		internal static int KeyCodeVersion = 0;

		// Token: 0x040000C8 RID: 200
		internal static bool IsUnlimitedWaiting = true;

		// Token: 0x040000C9 RID: 201
		private static Hashtable m_ReportMappingConfig = null;

		// Token: 0x040000CA RID: 202
		private static bool sm_bLogLicensingExceptions = false;

		// Token: 0x040000CB RID: 203
		private static string[] KEYCODE_REGKEY = new string[]
		{
			"HKEY_LOCAL_MACHINE\\SOFTWARE\\Business Objects\\10.5\\Crystal Reports\\Keycodes\\CR Ent"
		};

		// Token: 0x040000CE RID: 206
		[CLSCompliant(false)]
		protected ISCDReportClientDocument m_entRptDoc = null;

		// Token: 0x040000CF RID: 207
		protected FormatEngine m_formatEngine = null;

		// Token: 0x040000D0 RID: 208
		protected int m_iUseCount = 0;

		// Token: 0x040000D1 RID: 209
		protected static EventLogLevel m_eventLogLevel = EventLogLevel.NoLogging;

		// Token: 0x040000D2 RID: 210
		private EngineObjectFactory m_EngineObjectFactory = null;

		// Token: 0x040000D3 RID: 211
		private bool m_bIsSubreport = false;

		// Token: 0x040000D4 RID: 212
		private string m_sSubreportName = string.Empty;

		// Token: 0x040000D5 RID: 213
		private ExportOptions m_ExportOptions = new ExportOptions();

		// Token: 0x040000D6 RID: 214
		private PrintOptions m_TempPrintOptions = null;

		// Token: 0x040000D7 RID: 215
		private string m_RecordSelectionFormula = string.Empty;

		// Token: 0x040000D8 RID: 216
		private Subreports m_Subreports = null;

		// Token: 0x040000D9 RID: 217
		private Hashtable m_DataSourceCache = new Hashtable();

		// Token: 0x040000DA RID: 218
		private CrystalReportDataView m_RptDataView = null;

		// Token: 0x040000DB RID: 219
		private ReportDocument m_mainReportDocument;
	}
}
