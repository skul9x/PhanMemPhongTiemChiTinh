using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using CrystalDecisions.Enterprise;
using CrystalDecisions.ReportAppServer;
using CrystalDecisions.ReportAppServer.ClientDoc;
using CrystalDecisions.ReportAppServer.Controllers;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.XmlSerialize;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200001A RID: 26
	public class EromReportSource : EromReportSourceBase
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000072A0 File Offset: 0x000062A0
		// (set) Token: 0x06000175 RID: 373 RVA: 0x000072B3 File Offset: 0x000062B3
		protected override bool ReleaseISCRReportSource
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000072B8 File Offset: 0x000062B8
		public static IReportSource CreateEromReportSource(object objToBind, object entLogonInfo, string sReportAppServer, bool bCreateIfNoPrefix, bool bIsDesignMode)
		{
			ReportClientDocument reportClientDocument = null;
			string text = objToBind as string;
			if (text != null && !SharedUtils.IsEnterpriseUri(text))
			{
				if (SharedUtils.IsRasUri(text) || SharedUtils.IsRasSdkUri(text))
				{
					reportClientDocument = EromReportSource.CreateRptClientDocFromRasString(text, sReportAppServer);
				}
				if (reportClientDocument == null)
				{
					if (!bCreateIfNoPrefix)
					{
						return null;
					}
					reportClientDocument = EromReportSource.CreateRptClientDocFromRasString(text, sReportAppServer);
				}
			}
			else
			{
				reportClientDocument = EromReportSource.CreateRptClientDocInEnterprise(objToBind, entLogonInfo);
				if (reportClientDocument == null)
				{
					return null;
				}
			}
			return new EromReportSource(reportClientDocument, null, bIsDesignMode)
			{
				CreatedFromReportUri = true,
				CloseOnDispose = true,
				Uri = text
			};
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00007378 File Offset: 0x00006378
		protected static ReportClientDocument CreateRptClientDocFromRasString(string strObjToBind, string sReportAppServer)
		{
			ReportClientDocument reportClientDocument = new ReportClientDocumentClass();
			int contentLocale = SharedUtils.GetContentLocale();
			reportClientDocument.LocaleID = contentLocale;
			if (sReportAppServer != null && sReportAppServer.Length > 0)
			{
				reportClientDocument.ReportAppServer = sReportAppServer;
			}
			object obj = strObjToBind;
			reportClientDocument.Open(ref obj, 65536);
			return reportClientDocument;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000073D4 File Offset: 0x000063D4
		protected static ReportClientDocument CreateRptClientDocInEnterprise(object docID, object logon)
		{
			if (!(docID is string) && !(docID is ISCRPropertyBag) && !(docID is InfoObject))
			{
				return null;
			}
			if (logon == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000741C File Offset: 0x0000641C
		public EromReportSource(ISCDReportClientDocument rptClientDoc, object objEnterpriseLogon, bool bIsDesignMode)
		{
			this.m_rptClientDoc = rptClientDoc;
			if (!this.m_rptClientDoc.IsOpen)
			{
				EnterpriseHelper enterpriseHelper = new EnterpriseHelper();
				EnterpriseSession enterpriseSession = null;
				try
				{
					enterpriseSession = enterpriseHelper.GetEnterpriseSession(objEnterpriseLogon);
					if (enterpriseSession != null)
					{
						ISEnterpriseSession @interface = enterpriseSession.Interface;
						this.m_rptClientDoc.EnterpriseSession = @interface;
					}
					base.SetDummyDataMode(bIsDesignMode);
				}
				finally
				{
					if (!(objEnterpriseLogon is EnterpriseSession) && !(objEnterpriseLogon is ISEnterpriseSession) && enterpriseSession != null)
					{
						enterpriseSession.Dispose();
						enterpriseSession = null;
					}
				}
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000074CC File Offset: 0x000064CC
		~EromReportSource()
		{
			try
			{
				this.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00007514 File Offset: 0x00006514
		protected bool DocIsOpen()
		{
			return this.m_rptClientDoc != null && this.m_rptClientDoc.IsOpen;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007546 File Offset: 0x00006546
		public override void SaveToViewState(Hashtable viewStateTable)
		{
			base.SaveToViewState(viewStateTable);
			this.SaveToViewStateInternal(viewStateTable);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000755C File Offset: 0x0000655C
		private void SaveToViewStateInternal(Hashtable viewStateTable)
		{
			if (this.CreatedFromReportUri || this.m_rptClientDoc is EnterpriseReportDocument)
			{
				string reportUri = this.GetReportUri();
				viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTURI] = reportUri;
				if (!SharedUtils.IsEnterpriseUri(reportUri))
				{
					viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTAPPSERVER] = this.m_rptClientDoc.ReportAppServer;
				}
			}
			if (this.m_rptClientDoc is EnterpriseReportDocument)
			{
				viewStateTable[ReportSourceBase.VIEWSTATEKEY_RPTCLIENTDOC_CLASS] = typeof(EnterpriseReportDocument).FullName;
				EnterpriseReportDocument enterpriseReportDocument = this.m_rptClientDoc as EnterpriseReportDocument;
				if (enterpriseReportDocument.LogonInfo != null)
				{
					Hashtable hashtable = new Hashtable();
					enterpriseReportDocument.LogonInfo.SaveToViewState(hashtable);
					viewStateTable[ReportSourceBase.VIEWSTATEKEY_ENTLOGONINFO] = hashtable;
				}
			}
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00007630 File Offset: 0x00006630
		public override void SaveToViewStateForPrinting(Hashtable viewStateTable)
		{
			base.SaveToViewStateForPrinting(viewStateTable);
			this.SaveToViewStateInternal(viewStateTable);
			ISPersistXml ispersistXml;
			if (this.m_rptClientDoc is EnterpriseReportDocument)
			{
				EnterpriseReportDocument enterpriseReportDocument = (EnterpriseReportDocument)this.m_rptClientDoc;
				ispersistXml = (enterpriseReportDocument.InnerClientDocument as ISPersistXml);
			}
			else
			{
				ispersistXml = (this.m_rptClientDoc as ISPersistXml);
			}
			if (ispersistXml != null)
			{
				base.saveToViewStateInternal(viewStateTable, ReportSourceBase.VIEWSTATEKEY_RPTCLIENTDOC, ispersistXml);
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000076A8 File Offset: 0x000066A8
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.NoFlags)]
		public static IReportSource CreateFromViewState(object objEnterpriseLogon, Hashtable viewStateTable)
		{
			IReportSource reportSource = null;
			string text = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTAPPSERVER];
			string text2 = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTURI];
			IReportSource result;
			if (text == null && text2 == null)
			{
				result = reportSource;
			}
			else
			{
				string text3 = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_RPTCLIENTDOC_CLASS];
				ReportClientDocument reportClientDocument = null;
				ISPersistXml serializable = EromReportSourceBase.getSerializable(viewStateTable, ReportSourceBase.VIEWSTATEKEY_RPTCLIENTDOC);
				if (serializable != null)
				{
					reportClientDocument = (serializable as ReportClientDocument);
				}
				if (text3 != null)
				{
					Hashtable viewStateTable2 = (Hashtable)viewStateTable[ReportSourceBase.VIEWSTATEKEY_ENTLOGONINFO];
					Type type = Type.GetType(text3);
					object obj = Activator.CreateInstance(type);
					EnterpriseReportDocument enterpriseReportDocument = (EnterpriseReportDocument)obj;
					enterpriseReportDocument.DocumentUri = text2;
					enterpriseReportDocument.LogonInfo.LoadFromViewState(viewStateTable2);
					if (reportClientDocument != null)
					{
						enterpriseReportDocument.InnerClientDocument = reportClientDocument;
					}
					else
					{
						enterpriseReportDocument.ReportAppServer = text;
					}
					reportSource = new EromReportSource(enterpriseReportDocument, objEnterpriseLogon, false)
					{
						CloseOnDispose = (reportClientDocument == null)
					};
				}
				else if (reportClientDocument == null)
				{
					reportSource = EromReportSource.CreateEromReportSource(text2, objEnterpriseLogon, text, true, false);
				}
				else
				{
					reportSource = new EromReportSource(reportClientDocument, null, false)
					{
						CreatedFromReportUri = true,
						CloseOnDispose = true,
						Uri = text2
					};
				}
				result = reportSource;
			}
			return result;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00007810 File Offset: 0x00006810
		internal string ReportAppServer
		{
			get
			{
				return this.m_rptClientDoc.ReportAppServer;
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007830 File Offset: 0x00006830
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public override void Dispose()
		{
			if (this.m_rptClientDoc != null)
			{
				if (base.CloseOnDispose)
				{
					this.m_rptClientDoc.Close();
					if (Marshal.IsComObject(this.m_rptClientDoc))
					{
						Marshal.ReleaseComObject(this.m_rptClientDoc);
					}
				}
				this.m_rptClientDoc = null;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00007898 File Offset: 0x00006898
		public override ISCRReportSource ReportSourceInterface
		{
			get
			{
				return this.m_rptClientDoc.ReportSource;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000183 RID: 387 RVA: 0x000078B8 File Offset: 0x000068B8
		protected override string ReportPath
		{
			get
			{
				return this.m_rptClientDoc.Path;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000078D8 File Offset: 0x000068D8
		protected override string ReportTitle
		{
			get
			{
				return this.m_rptClientDoc.SummaryInfo.Title;
			}
		}

		// Token: 0x0400006A RID: 106
		protected ISCDReportClientDocument m_rptClientDoc = null;
	}
}
