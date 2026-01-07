using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Enterprise;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.CommLayer;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ObjectFactory;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.ReportAppServer.XmlSerialize;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportAppServer
{
	// Token: 0x02000087 RID: 135
	[DesignerCategory("Component")]
	[ToolboxBitmap(typeof(ServerFileReport), "report.bmp")]
	[CLSCompliant(false)]
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.Demand)]
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	[Serializable]
	public class ReportClientDocumentWrapper : Component, ISCDReportClientDocument, ISCDClientDocument, _ISCDClientDocumentEvents_Event, ISerializable, ICustomTypeDescriptor, ICloneable, IDisposable
	{
		// Token: 0x06000575 RID: 1397 RVA: 0x0001C81C File Offset: 0x0001B81C
		public static ReportClientDocument CreateRptDoc()
		{
			ReportClientDocument reportClientDocument = new ReportClientDocumentClass();
			int contentLocale = SharedUtils.GetContentLocale();
			reportClientDocument.LocaleID = contentLocale;
			return reportClientDocument;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001C844 File Offset: 0x0001B844
		public static string GetDefaultReportAppServer()
		{
			return "";
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001C85C File Offset: 0x0001B85C
		public ReportClientDocumentWrapper()
		{
			this.LogonInfo.ParentDoc = this;
			this.InitializeEventRelay();
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001C8E8 File Offset: 0x0001B8E8
		public ReportClientDocumentWrapper(ReportClientDocumentWrapper entRptDoc) : this()
		{
			this.DocumentUri = entRptDoc.DocumentUri;
			this.LogonInfo = new InternalEnterpriseLogonInfo(entRptDoc.LogonInfo);
			this.ReportAppServer = entRptDoc.ReportAppServer;
			this.UriIsUserEditable = entRptDoc.UriIsUserEditable;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001C937 File Offset: 0x0001B937
		public ReportClientDocumentWrapper(SerializationInfo info, StreamingContext context) : this()
		{
			this.Deserialize(info, context);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001C94C File Offset: 0x0001B94C
		~ReportClientDocumentWrapper()
		{
			try
			{
				this.Dispose(false);
			}
			catch
			{
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001C994 File Offset: 0x0001B994
		protected override void Dispose(bool bDisposeManaged)
		{
			if (bDisposeManaged)
			{
				bool bAutoClose = true;
				if (this.IsOpen)
				{
					bAutoClose = this.AutoClose;
				}
				this.InternalClose(false, bAutoClose);
			}
			this.TerminateEventRelay();
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001C9DC File Offset: 0x0001B9DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void EnsureDocumentIsOpened()
		{
			lock (this)
			{
				if (!this.m_rptClientDoc.IsOpen)
				{
					if (this.DocumentUri == null || this.DocumentUri.Length == 0)
					{
						throw new CrystalReportsException(CREngineRes.GetString("IDS_EXCEPTION_NO_REPORT_FILENAME"));
					}
					try
					{
						if (this.EnterpriseSession == null)
						{
							if (this.LogonInfo != null && this.LogonInfo.CmsServer.Length > 0 && this.LogonInfo.Username.Length > 0)
							{
								this.DoEnterpriseLogon();
							}
						}
						object documentUri = this.DocumentUri;
						this.Open(ref documentUri, 0);
					}
					catch (Exception innerException)
					{
						throw new CrystalReportsException(CREngineRes.GetString("IDS_ERROR_INVALIDREPORTNAME"), innerException);
					}
					catch
					{
						throw new CrystalReportsException(CREngineRes.GetString("IDS_ERROR_INVALIDREPORTNAME"), new CrystalReportsException("Non-CLS Exception"));
					}
				}
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001CB10 File Offset: 0x0001BB10
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public bool IsEnterpriseManagedDoc
		{
			get
			{
				return this.ReportID.IsEnterpriseManagedDoc;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001CB30 File Offset: 0x0001BB30
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x0001CB48 File Offset: 0x0001BB48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		internal ReportID ReportID
		{
			get
			{
				return this.m_reportID;
			}
			set
			{
				this.m_reportID = value;
				this.m_reportID.LogonInfo.ParentDoc = this;
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001CB64 File Offset: 0x0001BB64
		protected void DoEnterpriseLogon()
		{
			EnterpriseReport entRptLoc = this.LogonInfo.ToEnterpriseReport();
			EnterpriseSession enterpriseSession = EnterpriseClient.Login(entRptLoc);
			this.EnterpriseSession = enterpriseSession;
			GC.KeepAlive(enterpriseSession);
			enterpriseSession.Dispose();
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001CBA0 File Offset: 0x0001BBA0
		internal void CloseDocIfNeeded()
		{
			if (this.IsOpen)
			{
				this.Close();
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001CBC4 File Offset: 0x0001BBC4
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001CBE4 File Offset: 0x0001BBE4
		[CREngineResDescription("IDS_ENTRPT_LOGONINFO")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(true)]
		[CREngineResCategory("IDS_CATEGORY_REPORT")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public virtual InternalEnterpriseLogonInfo LogonInfo
		{
			get
			{
				return this.ReportID.LogonInfo;
			}
			set
			{
				this.ReportID.LogonInfo = value;
				if (this.ReportID.LogonInfo != null)
				{
					this.ReportID.LogonInfo.ParentDoc = this;
				}
				this.CloseDocIfNeeded();
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0001CC2C File Offset: 0x0001BC2C
		// (set) Token: 0x06000585 RID: 1413 RVA: 0x0001CC49 File Offset: 0x0001BC49
		[Browsable(true)]
		[CREngineResDescription("IDS_ENTRPT_DOCUMENTURI")]
		[Editor(typeof(DocumentUriEditor), typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[CREngineResCategory("IDS_CATEGORY_REPORT")]
		public virtual string DocumentUri
		{
			get
			{
				return this.ReportID.DocumentUri;
			}
			set
			{
				this.ReportID.DocumentUri = value;
				this.CloseDocIfNeeded();
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0001CC60 File Offset: 0x0001BC60
		// (set) Token: 0x06000587 RID: 1415 RVA: 0x0001CC7D File Offset: 0x0001BC7D
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public virtual bool UriIsUserEditable
		{
			get
			{
				return this.ReportID.UriIsUserEditable;
			}
			set
			{
				this.ReportID.UriIsUserEditable = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0001CC90 File Offset: 0x0001BC90
		// (set) Token: 0x06000589 RID: 1417 RVA: 0x0001CCB4 File Offset: 0x0001BCB4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool AutoClose
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.AutoClose;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.AutoClose = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001CCCC File Offset: 0x0001BCCC
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x0001CCF0 File Offset: 0x0001BCF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int CubeBuilderType
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.CubeBuilderType;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.CubeBuilderType = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001CD08 File Offset: 0x0001BD08
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual object CubeDefController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.CubeDefController;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001CD2C File Offset: 0x0001BD2C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual CustomFunctionController CustomFunctionController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.CustomFunctionController;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001CD50 File Offset: 0x0001BD50
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual Database Database
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.Database;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600058F RID: 1423 RVA: 0x0001CD74 File Offset: 0x0001BD74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual DatabaseController DatabaseController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.DatabaseController;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001CD98 File Offset: 0x0001BD98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual DataDefController DataDefController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.DataDefController;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001CDBC File Offset: 0x0001BDBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual DataDefinition DataDefinition
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.DataDefinition;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001CDE0 File Offset: 0x0001BDE0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string DisplayName
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.DisplayName;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0001CE04 File Offset: 0x0001BE04
		// (set) Token: 0x06000594 RID: 1428 RVA: 0x0001CE28 File Offset: 0x0001BE28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int DocumentWindow
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.DocumentWindow;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.DocumentWindow = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0001CE40 File Offset: 0x0001BE40
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x0001CE60 File Offset: 0x0001BE60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual object EnterpriseSession
		{
			get
			{
				return this.m_rptClientDoc.EnterpriseSession;
			}
			set
			{
				this.CloseDocIfNeeded();
				if (value is EnterpriseSession)
				{
					ISEnterpriseSession @interface = ((EnterpriseSession)value).Interface;
					this.m_rptClientDoc.EnterpriseSession = @interface;
				}
				else
				{
					this.m_rptClientDoc.EnterpriseSession = value;
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0001CEB0 File Offset: 0x0001BEB0
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0001CED4 File Offset: 0x0001BED4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ErrorReporter ErrorReporter
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.ErrorReporter;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.ErrorReporter = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x0001CEEC File Offset: 0x0001BEEC
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x0001CF10 File Offset: 0x0001BF10
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool HasUI
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.HasUI;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.HasUI = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0001CF28 File Offset: 0x0001BF28
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x0001CF4C File Offset: 0x0001BF4C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsModified
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.IsModified;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.IsModified = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x0001CF64 File Offset: 0x0001BF64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual bool IsOpen
		{
			get
			{
				bool result = false;
				try
				{
					if (this.m_rptClientDoc != null)
					{
						result = this.m_rptClientDoc.IsOpen;
					}
				}
				catch
				{
					this.m_rptClientDoc = null;
				}
				return result;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0001CFB8 File Offset: 0x0001BFB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsReadOnly
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.IsReadOnly;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001CFDC File Offset: 0x0001BFDC
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001D000 File Offset: 0x0001C000
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual CeLocale LocaleID
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.LocaleID;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.LocaleID = value;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0001D018 File Offset: 0x0001C018
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int MajorVersion
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.MajorVersion;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0001D03C File Offset: 0x0001C03C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int MinorVersion
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.MinorVersion;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0001D060 File Offset: 0x0001C060
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual string Path
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.Path;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0001D084 File Offset: 0x0001C084
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual PrintOutputController PrintOutputController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.PrintOutputController;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0001D0A8 File Offset: 0x0001C0A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual CdProcessingStateEnum ProcessingState
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.ProcessingState;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001D0CC File Offset: 0x0001C0CC
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x0001D0F0 File Offset: 0x0001C0F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ISTextWriter RecordingOutputFile
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.RecordingOutputFile;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.RecordingOutputFile = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001D108 File Offset: 0x0001C108
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0001D125 File Offset: 0x0001C125
		[CREngineResCategory("IDS_CATEGORY_REPORT")]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[CREngineResDescription("IDS_ENTRPT_RPTAPPSERVER")]
		public virtual string ReportAppServer
		{
			get
			{
				return this.m_rptClientDoc.ReportAppServer;
			}
			set
			{
				this.CloseDocIfNeeded();
				this.m_rptClientDoc.ReportAppServer = value;
				this.ReportID.ReportAppServer = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001D14C File Offset: 0x0001C14C
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x0001D169 File Offset: 0x0001C169
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportAppSession ReportAppSession
		{
			get
			{
				return this.m_rptClientDoc.ReportAppSession;
			}
			set
			{
				this.m_rptClientDoc.ReportAppSession = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x0001D17C File Offset: 0x0001C17C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportDefController2 ReportDefController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.ReportDefController;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001D1A0 File Offset: 0x0001C1A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportDefinition ReportDefinition
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.ReportDefinition;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x0001D1C4 File Offset: 0x0001C1C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportDocument ReportDocument
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.ReportDocument;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x0001D1E8 File Offset: 0x0001C1E8
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x0001D20C File Offset: 0x0001C20C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ReportOptions ReportOptions
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.ReportOptions;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.ReportOptions = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x0001D224 File Offset: 0x0001C224
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual ReportSource ReportSource
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.ReportSource;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0001D248 File Offset: 0x0001C248
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x0001D26C File Offset: 0x0001C26C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual RepositoryLogonInfo RepositoryLogonInfo
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.RepositoryLogonInfo;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.RepositoryLogonInfo = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0001D284 File Offset: 0x0001C284
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual RowsetController RowsetController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.RowsetController;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x0001D2A8 File Offset: 0x0001C2A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual SearchController SearchController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.SearchController;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0001D2CC File Offset: 0x0001C2CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual SubreportController SubreportController
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.SubreportController;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0001D2F0 File Offset: 0x0001C2F0
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x0001D314 File Offset: 0x0001C314
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual SummaryInfo SummaryInfo
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.SummaryInfo;
			}
			set
			{
				this.EnsureDocumentIsOpened();
				this.m_rptClientDoc.SummaryInfo = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0001D32C File Offset: 0x0001C32C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual PropertyBag UID
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.UID;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0001D350 File Offset: 0x0001C350
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual object UndoManager
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc.UndoManager;
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001D374 File Offset: 0x0001C374
		public virtual void BuildCube()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.BuildCube();
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001D38A File Offset: 0x0001C38A
		public virtual void CancelProcessing()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.CancelProcessing();
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001D3A0 File Offset: 0x0001C3A0
		public virtual void Close()
		{
			this.InternalClose(true, true);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001D3AC File Offset: 0x0001C3AC
		private void InternalClose(bool bSetupForNextReport, bool bAutoClose)
		{
			if (this.IsOpen)
			{
				if (this.m_rptClientDoc != null)
				{
					string reportAppServer = this.m_rptClientDoc.ReportAppServer;
					try
					{
						if (bAutoClose)
						{
							try
							{
								new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
							}
							catch (SecurityException)
							{
							}
							try
							{
								this.m_rptClientDoc.Close();
							}
							catch (SecurityException)
							{
							}
						}
						this.DisconnectEventRelay();
					}
					finally
					{
						Marshal.ReleaseComObject(this.m_rptClientDoc);
						this.m_rptClientDoc = null;
					}
					if (bSetupForNextReport)
					{
						this.m_rptClientDoc = ReportClientDocumentWrapper.CreateRptDoc();
						this.m_rptClientDoc.ReportAppServer = reportAppServer;
					}
				}
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001D48C File Offset: 0x0001C48C
		public virtual void FlushRequests()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.FlushRequests();
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001D4A4 File Offset: 0x0001C4A4
		public virtual FormulaFunctionCatalog GetFormulaFunctionCatalog()
		{
			this.EnsureDocumentIsOpened();
			return this.m_rptClientDoc.GetFormulaFunctionCatalog();
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001D4C8 File Offset: 0x0001C4C8
		public virtual SQLFunctionCatalog GetSQLFunctionCatalog()
		{
			this.EnsureDocumentIsOpened();
			return this.m_rptClientDoc.GetSQLFunctionCatalog();
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001D4EC File Offset: 0x0001C4EC
		public virtual void New()
		{
			this.m_rptClientDoc.New();
			this.ConnectEventRelay();
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001D504 File Offset: 0x0001C504
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void Open(ref object DocumentPath, int Options)
		{
			try
			{
				if (this.IsEnterpriseManagedDoc)
				{
					this.ReportAppServer = null;
				}
				this.m_rptClientDoc.Open(ref DocumentPath, Options);
				if (DocumentPath is string)
				{
					this.ReportID.DocumentUri = (string)DocumentPath;
				}
				else
				{
					this.ReportID.DocumentUri = this.m_rptClientDoc.Path;
				}
				this.ConnectEventRelay();
			}
			catch (ArgumentException e)
			{
				if (this.IsEnterpriseManagedDoc)
				{
					throw new LoadSaveReportException(CREngineRes.GetString("IDS_ERROR_INVALID_CE_URI"), EngineExceptionErrorID.LoadingReportFailed, e);
				}
				throw;
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001D5BC File Offset: 0x0001C5BC
		public void Open(string sDocumentPath, int Options)
		{
			object obj = sDocumentPath;
			this.Open(ref obj, Options);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001D5D6 File Offset: 0x0001C5D6
		public virtual void PlayBackRequests(string bsFilePath, string bsLogFilePath)
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.PlayBackRequests(bsFilePath, bsLogFilePath);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001D5EE File Offset: 0x0001C5EE
		public virtual void Redo()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.Redo();
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001D604 File Offset: 0x0001C604
		public virtual void reserved1()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved1();
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0001D61A File Offset: 0x0001C61A
		public virtual void reserved2()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved2();
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0001D630 File Offset: 0x0001C630
		public virtual void reserved3()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved3();
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0001D646 File Offset: 0x0001C646
		public virtual void reserved4()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved4();
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001D65C File Offset: 0x0001C65C
		public virtual void reserved5()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved5();
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001D672 File Offset: 0x0001C672
		public virtual void reserved6()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved6();
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001D688 File Offset: 0x0001C688
		public virtual void reserved7()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved7();
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001D69E File Offset: 0x0001C69E
		public virtual void reserved8()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved8();
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001D6B4 File Offset: 0x0001C6B4
		public virtual void reserved9()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.reserved9();
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001D6CA File Offset: 0x0001C6CA
		public virtual void Save()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.Save();
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001D6E0 File Offset: 0x0001C6E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public virtual void SaveAs(string DisplayName, ref object ParentFolderPath, int Options)
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.SaveAs(DisplayName, ref ParentFolderPath, Options);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001D6FC File Offset: 0x0001C6FC
		public void SaveAs(string DisplayName, string ParentFolderPath, int Options)
		{
			object obj = ParentFolderPath;
			this.SaveAs(DisplayName, ref obj, Options);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001D717 File Offset: 0x0001C717
		public virtual void Undo()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.Undo();
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0001D72D File Offset: 0x0001C72D
		public virtual void VerifyDatabase()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.VerifyDatabase();
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0001D743 File Offset: 0x0001C743
		public virtual void RefreshReportDocument()
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.RefreshReportDocument();
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0001D759 File Offset: 0x0001C759
		public virtual void ModifyReportOptions(ReportOptions newVal)
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.ModifyReportOptions(newVal);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0001D770 File Offset: 0x0001C770
		public virtual void ModifySummaryInfo(SummaryInfo newVal)
		{
			this.EnsureDocumentIsOpened();
			this.m_rptClientDoc.ModifySummaryInfo(newVal);
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0001D788 File Offset: 0x0001C788
		public virtual Strings QuerySubreportNames()
		{
			this.EnsureDocumentIsOpened();
			return this.m_rptClientDoc.QuerySubreportNames();
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0001D7AC File Offset: 0x0001C7AC
		public virtual Subreport get_Subreport(string name)
		{
			this.EnsureDocumentIsOpened();
			return this.m_rptClientDoc.get_Subreport(name);
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060005DA RID: 1498 RVA: 0x0001D7D1 File Offset: 0x0001C7D1
		// (remove) Token: 0x060005DB RID: 1499 RVA: 0x0001D7E6 File Offset: 0x0001C7E6
		public virtual event _ISCDClientDocumentEvents_OnClosedEventHandler OnClosed
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventOnClosed, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventOnClosed, value);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060005DC RID: 1500 RVA: 0x0001D7FB File Offset: 0x0001C7FB
		// (remove) Token: 0x060005DD RID: 1501 RVA: 0x0001D810 File Offset: 0x0001C810
		public virtual event _ISCDClientDocumentEvents_OnClosingEventHandler OnClosing
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventOnClosing, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventOnClosing, value);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060005DE RID: 1502 RVA: 0x0001D825 File Offset: 0x0001C825
		// (remove) Token: 0x060005DF RID: 1503 RVA: 0x0001D83A File Offset: 0x0001C83A
		public virtual event _ISCDClientDocumentEvents_OnPropertyChangedEventHandler OnPropertyChanged
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventOnPropertyChanged, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventOnPropertyChanged, value);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060005E0 RID: 1504 RVA: 0x0001D84F File Offset: 0x0001C84F
		// (remove) Token: 0x060005E1 RID: 1505 RVA: 0x0001D864 File Offset: 0x0001C864
		public virtual event _ISCDClientDocumentEvents_OnPropertyChangingEventHandler OnPropertyChanging
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventOnPropertyChanging, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventOnPropertyChanging, value);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060005E2 RID: 1506 RVA: 0x0001D879 File Offset: 0x0001C879
		// (remove) Token: 0x060005E3 RID: 1507 RVA: 0x0001D88E File Offset: 0x0001C88E
		public virtual event _ISCDClientDocumentEvents_OnSavedEventHandler OnSaved
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventOnSaved, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventOnSaved, value);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060005E4 RID: 1508 RVA: 0x0001D8A3 File Offset: 0x0001C8A3
		// (remove) Token: 0x060005E5 RID: 1509 RVA: 0x0001D8B8 File Offset: 0x0001C8B8
		public virtual event _ISCDClientDocumentEvents_OnSavingEventHandler OnSaving
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventOnSaving, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventOnSaving, value);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060005E6 RID: 1510 RVA: 0x0001D8CD File Offset: 0x0001C8CD
		// (remove) Token: 0x060005E7 RID: 1511 RVA: 0x0001D8E2 File Offset: 0x0001C8E2
		public virtual event _ISCDClientDocumentEvents_PreClosingEventHandler PreClosing
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventPreClosing, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventPreClosing, value);
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060005E8 RID: 1512 RVA: 0x0001D8F7 File Offset: 0x0001C8F7
		// (remove) Token: 0x060005E9 RID: 1513 RVA: 0x0001D90C File Offset: 0x0001C90C
		public virtual event _ISCDClientDocumentEvents_PreSavingEventHandler PreSaving
		{
			add
			{
				this.m_Events.AddHandler(ReportClientDocumentWrapper.EventPreSaving, value);
			}
			remove
			{
				this.m_Events.RemoveHandler(ReportClientDocumentWrapper.EventPreSaving, value);
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001D924 File Offset: 0x0001C924
		private void InitializeEventRelay()
		{
			this.m_OnClosedEventHandler = new _ISCDClientDocumentEvents_OnClosedEventHandler(this, (UIntPtr)ldftn(OnRelayClosed));
			this.m_OnClosingEventHandler = new _ISCDClientDocumentEvents_OnClosingEventHandler(this, (UIntPtr)ldftn(OnRelayClosing));
			this.m_OnPropertyChangedEventHandler = new _ISCDClientDocumentEvents_OnPropertyChangedEventHandler(this, (UIntPtr)ldftn(OnRelayPropertyChanged));
			this.m_OnPropertyChangingEventHandler = new _ISCDClientDocumentEvents_OnPropertyChangingEventHandler(this, (UIntPtr)ldftn(OnRelayPropertyChanging));
			this.m_OnSavedEventHandler = new _ISCDClientDocumentEvents_OnSavedEventHandler(this, (UIntPtr)ldftn(OnRelaySaved));
			this.m_OnSavingEventHandler = new _ISCDClientDocumentEvents_OnSavingEventHandler(this, (UIntPtr)ldftn(OnRelaySaving));
			this.m_PreClosingEventHandler = new _ISCDClientDocumentEvents_PreClosingEventHandler(this, (UIntPtr)ldftn(OnRelayPreClosing));
			this.m_PreSavingEventHandler = new _ISCDClientDocumentEvents_PreSavingEventHandler(this, (UIntPtr)ldftn(OnRelayPreSaving));
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001D9C2 File Offset: 0x0001C9C2
		private void TerminateEventRelay()
		{
			this.m_OnClosedEventHandler = null;
			this.m_OnClosingEventHandler = null;
			this.m_OnPropertyChangedEventHandler = null;
			this.m_OnPropertyChangingEventHandler = null;
			this.m_OnSavedEventHandler = null;
			this.m_OnSavingEventHandler = null;
			this.m_PreClosingEventHandler = null;
			this.m_PreSavingEventHandler = null;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001DA00 File Offset: 0x0001CA00
		protected void ConnectEventRelay()
		{
			if (this.m_EventProvider == null)
			{
				this.m_EventProvider = new ISCDClientDocumentEvents_EventProvider(this.m_rptClientDoc);
			}
			this.m_EventProvider.OnClosed += this.m_OnClosedEventHandler;
			this.m_EventProvider.OnClosing += this.m_OnClosingEventHandler;
			this.m_EventProvider.OnPropertyChanged += this.m_OnPropertyChangedEventHandler;
			this.m_EventProvider.OnPropertyChanging += this.m_OnPropertyChangingEventHandler;
			this.m_EventProvider.OnSaved += this.m_OnSavedEventHandler;
			this.m_EventProvider.OnSaving += this.m_OnSavingEventHandler;
			this.m_EventProvider.PreClosing += this.m_PreClosingEventHandler;
			this.m_EventProvider.PreSaving += this.m_PreSavingEventHandler;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001DAC4 File Offset: 0x0001CAC4
		protected void DisconnectEventRelay()
		{
			if (this.m_EventProvider != null)
			{
				this.m_EventProvider.OnClosed -= this.m_OnClosedEventHandler;
				this.m_EventProvider.OnClosing -= this.m_OnClosingEventHandler;
				this.m_EventProvider.OnPropertyChanged -= this.m_OnPropertyChangedEventHandler;
				this.m_EventProvider.OnPropertyChanging -= this.m_OnPropertyChangingEventHandler;
				this.m_EventProvider.OnSaved -= this.m_OnSavedEventHandler;
				this.m_EventProvider.OnSaving -= this.m_OnSavingEventHandler;
				this.m_EventProvider.PreClosing -= this.m_PreClosingEventHandler;
				this.m_EventProvider.PreSaving -= this.m_PreSavingEventHandler;
				this.m_EventProvider.Dispose();
				this.m_EventProvider = null;
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001DB8C File Offset: 0x0001CB8C
		private void OnRelayClosed(ClientDocument clientDoc)
		{
			_ISCDClientDocumentEvents_OnClosedEventHandler iscdclientDocumentEvents_OnClosedEventHandler = (_ISCDClientDocumentEvents_OnClosedEventHandler)this.m_Events[ReportClientDocumentWrapper.EventOnClosed];
			if (iscdclientDocumentEvents_OnClosedEventHandler != null)
			{
				iscdclientDocumentEvents_OnClosedEventHandler.Invoke(clientDoc);
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001DBC0 File Offset: 0x0001CBC0
		private void OnRelayClosing(ClientDocument clientDoc)
		{
			_ISCDClientDocumentEvents_OnClosingEventHandler iscdclientDocumentEvents_OnClosingEventHandler = (_ISCDClientDocumentEvents_OnClosingEventHandler)this.m_Events[ReportClientDocumentWrapper.EventOnClosing];
			if (iscdclientDocumentEvents_OnClosingEventHandler != null)
			{
				iscdclientDocumentEvents_OnClosingEventHandler.Invoke(clientDoc);
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001DBF4 File Offset: 0x0001CBF4
		private void OnRelayPropertyChanged(int dispID, string sPropertyName)
		{
			_ISCDClientDocumentEvents_OnPropertyChangedEventHandler iscdclientDocumentEvents_OnPropertyChangedEventHandler = (_ISCDClientDocumentEvents_OnPropertyChangedEventHandler)this.m_Events[ReportClientDocumentWrapper.EventOnPropertyChanged];
			if (iscdclientDocumentEvents_OnPropertyChangedEventHandler != null)
			{
				iscdclientDocumentEvents_OnPropertyChangedEventHandler.Invoke(dispID, sPropertyName);
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001DC2C File Offset: 0x0001CC2C
		private void OnRelayPropertyChanging(int dispID, string sPropertyName)
		{
			_ISCDClientDocumentEvents_OnPropertyChangingEventHandler iscdclientDocumentEvents_OnPropertyChangingEventHandler = (_ISCDClientDocumentEvents_OnPropertyChangingEventHandler)this.m_Events[ReportClientDocumentWrapper.EventOnPropertyChanging];
			if (iscdclientDocumentEvents_OnPropertyChangingEventHandler != null)
			{
				iscdclientDocumentEvents_OnPropertyChangingEventHandler.Invoke(dispID, sPropertyName);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001DC64 File Offset: 0x0001CC64
		private void OnRelaySaved(ClientDocument clientDoc)
		{
			_ISCDClientDocumentEvents_OnSavedEventHandler iscdclientDocumentEvents_OnSavedEventHandler = (_ISCDClientDocumentEvents_OnSavedEventHandler)this.m_Events[ReportClientDocumentWrapper.EventOnSaved];
			if (iscdclientDocumentEvents_OnSavedEventHandler != null)
			{
				iscdclientDocumentEvents_OnSavedEventHandler.Invoke(clientDoc);
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001DC98 File Offset: 0x0001CC98
		private void OnRelaySaving(ClientDocument clientDoc)
		{
			_ISCDClientDocumentEvents_OnSavingEventHandler iscdclientDocumentEvents_OnSavingEventHandler = (_ISCDClientDocumentEvents_OnSavingEventHandler)this.m_Events[ReportClientDocumentWrapper.EventOnSaving];
			if (iscdclientDocumentEvents_OnSavingEventHandler != null)
			{
				iscdclientDocumentEvents_OnSavingEventHandler.Invoke(clientDoc);
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001DCCC File Offset: 0x0001CCCC
		private void OnRelayPreClosing(ClientDocument clientDoc, out bool bCancel)
		{
			bCancel = false;
			_ISCDClientDocumentEvents_PreClosingEventHandler iscdclientDocumentEvents_PreClosingEventHandler = (_ISCDClientDocumentEvents_PreClosingEventHandler)this.m_Events[ReportClientDocumentWrapper.EventPreClosing];
			if (iscdclientDocumentEvents_PreClosingEventHandler != null)
			{
				iscdclientDocumentEvents_PreClosingEventHandler.Invoke(clientDoc, ref bCancel);
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001DD04 File Offset: 0x0001CD04
		private void OnRelayPreSaving(ClientDocument clientDoc, out bool bCancel)
		{
			bCancel = false;
			_ISCDClientDocumentEvents_PreSavingEventHandler iscdclientDocumentEvents_PreSavingEventHandler = (_ISCDClientDocumentEvents_PreSavingEventHandler)this.m_Events[ReportClientDocumentWrapper.EventPreSaving];
			if (iscdclientDocumentEvents_PreSavingEventHandler != null)
			{
				iscdclientDocumentEvents_PreSavingEventHandler.Invoke(clientDoc, ref bCancel);
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001DD3C File Offset: 0x0001CD3C
		public virtual AttributeCollection GetAttributes()
		{
			return TypeDescriptor.GetAttributes(this, true);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0001DD58 File Offset: 0x0001CD58
		public virtual string GetClassName()
		{
			return TypeDescriptor.GetClassName(this, true);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0001DD74 File Offset: 0x0001CD74
		public virtual string GetComponentName()
		{
			return TypeDescriptor.GetComponentName(this, true);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0001DD90 File Offset: 0x0001CD90
		public virtual TypeConverter GetConverter()
		{
			return TypeDescriptor.GetConverter(this, true);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0001DDAC File Offset: 0x0001CDAC
		public virtual EventDescriptor GetDefaultEvent()
		{
			return TypeDescriptor.GetDefaultEvent(this, true);
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001DDC8 File Offset: 0x0001CDC8
		public virtual PropertyDescriptor GetDefaultProperty()
		{
			return TypeDescriptor.GetDefaultProperty(this, true);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001DDE4 File Offset: 0x0001CDE4
		public virtual object GetEditor(Type editorBaseType)
		{
			return TypeDescriptor.GetEditor(this, editorBaseType, true);
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001DE00 File Offset: 0x0001CE00
		public virtual EventDescriptorCollection GetEvents()
		{
			return TypeDescriptor.GetEvents(this, true);
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001DE1C File Offset: 0x0001CE1C
		public virtual EventDescriptorCollection GetEvents(Attribute[] attributes)
		{
			return TypeDescriptor.GetEvents(this, attributes, true);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001DE38 File Offset: 0x0001CE38
		public virtual PropertyDescriptorCollection GetProperties()
		{
			return this.ReportID.GetPropertyDescriptorCollection(null, this);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001DE58 File Offset: 0x0001CE58
		public virtual PropertyDescriptorCollection GetProperties(Attribute[] attributes)
		{
			return this.ReportID.GetPropertyDescriptorCollection(attributes, this);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001DE78 File Offset: 0x0001CE78
		public virtual object GetPropertyOwner(PropertyDescriptor pd)
		{
			return this;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001DE8C File Offset: 0x0001CE8C
		public virtual object Clone()
		{
			return new ReportClientDocumentWrapper(this);
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001DEA4 File Offset: 0x0001CEA4
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			this.Serialize(info, context);
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0001DEB0 File Offset: 0x0001CEB0
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0001DECF File Offset: 0x0001CECF
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ReportClientDocument InnerClientDocument
		{
			get
			{
				this.EnsureDocumentIsOpened();
				return this.m_rptClientDoc;
			}
			set
			{
				this.m_rptClientDoc = value;
			}
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001DEDC File Offset: 0x0001CEDC
		protected void Serialize(SerializationInfo info, StreamingContext context)
		{
			this.m_rptClientDoc.AutoClose = false;
			this.ReportID.Serialize(info, context);
			XmlSerializerClass xmlSerializerClass = new XmlSerializerClass();
			try
			{
				ISPersistXml ispersistXml = (ISPersistXml)this.m_rptClientDoc;
				string value = xmlSerializerClass.SaveObjectToString(ispersistXml);
				info.AddValue("ENTRPTDOC_RPTCLIENTDOC", value);
			}
			catch
			{
			}
			finally
			{
				if (xmlSerializerClass != null)
				{
					SharedUtils.ReleaseComObject(xmlSerializerClass);
					xmlSerializerClass = null;
				}
			}
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001DF6C File Offset: 0x0001CF6C
		protected void Deserialize(SerializationInfo info, StreamingContext context)
		{
			this.ReportID.Deserialize(info, context);
			XmlSerializerClass xmlSerializerClass = new XmlSerializerClass();
			xmlSerializerClass.ObjectCreater = (ICRXmlObjectCreator)new ObjectFactoryClass();
			try
			{
				string @string = info.GetString("ENTRPTDOC_RPTCLIENTDOC");
				ISPersistXml ispersistXml = xmlSerializerClass.CreateObjectFromString(@string);
				this.m_rptClientDoc = (ReportClientDocument)ispersistXml;
				this.m_rptClientDoc.AutoClose = false;
				if (this.IsReadOnly)
				{
				}
				this.ConnectEventRelay();
			}
			catch (Exception innerException)
			{
				string message = string.Format(CREngineRes.GetString("IDS_ERROR_DESERIALIZATIONFAILED"), this.ReportID.DocumentUri);
				throw new CrystalReportsException(message, innerException);
			}
			catch
			{
				string message = string.Format(CREngineRes.GetString("IDS_ERROR_DESERIALIZATIONFAILED"), this.ReportID.DocumentUri);
				throw new CrystalReportsException(message, new CrystalReportsException("Non-CLS Exception"));
			}
			finally
			{
				if (xmlSerializerClass != null)
				{
					SharedUtils.ReleaseComObject(xmlSerializerClass);
					xmlSerializerClass = null;
				}
			}
		}

		// Token: 0x04000435 RID: 1077
		protected const string TAG_ENTRPTDOC_RPTCLIENTDOC = "ENTRPTDOC_RPTCLIENTDOC";

		// Token: 0x04000436 RID: 1078
		private ReportClientDocument m_rptClientDoc = ReportClientDocumentWrapper.CreateRptDoc();

		// Token: 0x04000437 RID: 1079
		private ReportID m_reportID = new ReportID();

		// Token: 0x04000438 RID: 1080
		protected static readonly object EventOnClosed = new object();

		// Token: 0x04000439 RID: 1081
		protected static readonly object EventOnClosing = new object();

		// Token: 0x0400043A RID: 1082
		protected static readonly object EventOnPropertyChanged = new object();

		// Token: 0x0400043B RID: 1083
		protected static readonly object EventOnPropertyChanging = new object();

		// Token: 0x0400043C RID: 1084
		protected static readonly object EventOnSaved = new object();

		// Token: 0x0400043D RID: 1085
		protected static readonly object EventOnSaving = new object();

		// Token: 0x0400043E RID: 1086
		protected static readonly object EventPreClosing = new object();

		// Token: 0x0400043F RID: 1087
		protected static readonly object EventPreSaving = new object();

		// Token: 0x04000440 RID: 1088
		protected EventHandlerList m_Events = new EventHandlerList();

		// Token: 0x04000441 RID: 1089
		private _ISCDClientDocumentEvents_OnClosedEventHandler m_OnClosedEventHandler = null;

		// Token: 0x04000442 RID: 1090
		private _ISCDClientDocumentEvents_OnClosingEventHandler m_OnClosingEventHandler = null;

		// Token: 0x04000443 RID: 1091
		private _ISCDClientDocumentEvents_OnPropertyChangedEventHandler m_OnPropertyChangedEventHandler = null;

		// Token: 0x04000444 RID: 1092
		private _ISCDClientDocumentEvents_OnPropertyChangingEventHandler m_OnPropertyChangingEventHandler = null;

		// Token: 0x04000445 RID: 1093
		private _ISCDClientDocumentEvents_OnSavedEventHandler m_OnSavedEventHandler = null;

		// Token: 0x04000446 RID: 1094
		private _ISCDClientDocumentEvents_OnSavingEventHandler m_OnSavingEventHandler = null;

		// Token: 0x04000447 RID: 1095
		private _ISCDClientDocumentEvents_PreClosingEventHandler m_PreClosingEventHandler = null;

		// Token: 0x04000448 RID: 1096
		private _ISCDClientDocumentEvents_PreSavingEventHandler m_PreSavingEventHandler = null;

		// Token: 0x04000449 RID: 1097
		private ISCDClientDocumentEvents_EventProvider m_EventProvider = null;
	}
}
