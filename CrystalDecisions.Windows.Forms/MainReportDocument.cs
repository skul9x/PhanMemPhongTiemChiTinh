using System;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.CrystalReports.EPFPageObjectFactory;
using CrystalDecisions.CrystalReports.ETFTotallerTreeFactory;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000006 RID: 6
	public class MainReportDocument : ViewerDocument
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00004460 File Offset: 0x00003460
		public MainReportDocument(IntPtr ownerHWnd)
		{
			this.m_OwnerHWnd = ownerHWnd;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005F RID: 95 RVA: 0x000044E8 File Offset: 0x000034E8
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00004500 File Offset: 0x00003500
		internal IntPtr ReportOwner
		{
			get
			{
				return this.m_OwnerHWnd;
			}
			set
			{
				this.m_OwnerHWnd = value;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0000450C File Offset: 0x0000350C
		public void Dispose()
		{
			this.rawReportSource = null;
			if (this.reportSource != null)
			{
				this.reportSource.Dispose();
				this.reportSource = null;
			}
		}

		// Token: 0x17000017 RID: 23
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00004543 File Offset: 0x00003543
		internal object RawReportSource
		{
			set
			{
				this.rawReportSource = value;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00004550 File Offset: 0x00003550
		internal void InitReportInfo()
		{
			try
			{
				if (this.ReportSource != null)
				{
					ReportPageRequestContext reqContext = new ReportPageRequestContext();
					this.ReportInfo = this.ReportSource.GetReportInfo(reqContext);
				}
			}
			catch (Exception e)
			{
				this.reportSource = null;
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				this.reportSource = null;
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
				}
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004600 File Offset: 0x00003600
		internal void ResetPrompting()
		{
			this.hasDatabaseLogonPrompted = false;
			this.hasParameterFieldPrompted = false;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004614 File Offset: 0x00003614
		private bool RegetReportInfo()
		{
			try
			{
				ReportPageRequestContext reportPageRequestContext = new ReportPageRequestContext();
				this.GetRequestContext(reportPageRequestContext);
				ReportInfo reportInfo = this.ReportSource.GetReportInfo(reportPageRequestContext);
				this.ReportInfo = reportInfo;
				return true;
			}
			catch (Exception e)
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
				}
			}
			return false;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000046BC File Offset: 0x000036BC
		private bool PromptForLogonInfo(TableLogOnInfos promptingLogonInfo)
		{
			bool result;
			if (this.m_PromptingDlg == null)
			{
				if (!this.m_DesignMode && promptingLogonInfo.Count > 0)
				{
					DBLoginDlg dbloginDlg = new DBLoginDlg(promptingLogonInfo);
					dbloginDlg.RightToLeft = base.Viewer.RightToLeft;
					this.m_PromptingDlg = dbloginDlg;
					if (dbloginDlg.DoModal(Control.FromHandle(this.m_OwnerHWnd)) == -1)
					{
						this.m_PromptingDlg = null;
						return false;
					}
					this.reportInfo.LogOnInfo.MergeByConnection(promptingLogonInfo);
				}
				this.m_PromptingDlg = null;
				result = true;
			}
			else
			{
				this.m_PromptingDlg.Activate();
				result = false;
			}
			return result;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004774 File Offset: 0x00003774
		private string GetSubreportName(RequestContext reqContext)
		{
			string result = null;
			if (reqContext is ReportPageRequestContext)
			{
				ReportPageRequestContext reportPageRequestContext = (ReportPageRequestContext)reqContext;
				SubreportContext subreportContext = reportPageRequestContext.SubreportContext;
				if (subreportContext != null)
				{
					result = subreportContext.SubreportName;
				}
			}
			return result;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000047C0 File Offset: 0x000037C0
		private TableLogOnInfos GetDatabaseLogonInfosForPrompting(RequestContext context)
		{
			try
			{
				RequestContext requestContext = (RequestContext)context.Clone();
				PromptingRequestInfo promptingRequestInfo = new PromptingRequestInfo();
				promptingRequestInfo.FetchFlags = PromptingRequestInfo.EnumFetchFlags.DatabaseLogons;
				string subreportName = this.GetSubreportName(requestContext);
				if (subreportName == null || subreportName.Length == 0)
				{
					promptingRequestInfo.All = false;
					promptingRequestInfo.IncludeOnDemandSubreport = false;
				}
				else
				{
					promptingRequestInfo.All = false;
					promptingRequestInfo.IncludeOnDemandSubreport = true;
					promptingRequestInfo.ReportName = subreportName;
				}
				requestContext.PromptingRequestInfo = promptingRequestInfo;
				ReportInfo reportInfo = this.ReportSource.GetReportInfo(requestContext);
				return reportInfo.LogOnInfo;
			}
			catch (Exception e)
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
				}
			}
			return null;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000048CC File Offset: 0x000038CC
		private bool PromptForParameterFieldInfo()
		{
			bool result;
			if (this.m_PromptingDlg == null)
			{
				TableLogOnInfos tableLogOnInfos = this.reportInfo.LogOnInfo;
				this.reportInfo = null;
				if (!this.RegetReportInfo())
				{
					result = false;
				}
				else
				{
					this.ReportInfo.LogOnInfo = tableLogOnInfos;
					if (!this.m_DesignMode && this.reportInfo.ParameterFieldInfo.Count > 0)
					{
						PromptingDialog promptingDialog = new PromptingDialog();
						promptingDialog.RightToLeft = base.Viewer.RightToLeft;
						this.m_PromptingDlg = promptingDialog;
						ParameterFields parameterFields = this.reportInfo.ParameterFieldInfo;
						if (promptingDialog.DoModal(Control.FromHandle(this.m_OwnerHWnd), parameterFields) == -1)
						{
							this.m_PromptingDlg = null;
							return false;
						}
						this.reportInfo.ParameterFieldInfo = parameterFields;
					}
					this.m_PromptingDlg = null;
					result = true;
				}
			}
			else
			{
				this.m_PromptingDlg.Activate();
				result = false;
			}
			return result;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000049CC File Offset: 0x000039CC
		// (set) Token: 0x0600006B RID: 107 RVA: 0x000049E4 File Offset: 0x000039E4
		public int CachedPageNumberPerDoc
		{
			get
			{
				return this.cachedPageNumberPerDoc;
			}
			set
			{
				this.cachedPageNumberPerDoc = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000049F0 File Offset: 0x000039F0
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00004A08 File Offset: 0x00003A08
		internal bool DesignMode
		{
			get
			{
				return this.m_DesignMode;
			}
			set
			{
				this.m_DesignMode = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00004A14 File Offset: 0x00003A14
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00004A2C File Offset: 0x00003A2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DesignOnly(true)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string DesignTimeWinFormDirectory
		{
			get
			{
				return this.m_sDesignTimeWinFormDirectory;
			}
			set
			{
				this.m_sDesignTimeWinFormDirectory = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00004A38 File Offset: 0x00003A38
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00004A50 File Offset: 0x00003A50
		public object EnterpriseLogon
		{
			get
			{
				return this.m_EnterpriseLogon;
			}
			set
			{
				this.m_EnterpriseLogon = value;
				this.m_EnterpriseSession = null;
				this.m_EnterpriseSession = EnterpriseClient.LoginToEnterprise(this.m_EnterpriseLogon);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00004A74 File Offset: 0x00003A74
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00004A8C File Offset: 0x00003A8C
		public string ReportSourceClassFactoryName
		{
			get
			{
				return this.m_sReportSourceClassFactoryName;
			}
			set
			{
				this.m_sReportSourceClassFactoryName = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00004A98 File Offset: 0x00003A98
		internal bool IsParameterFieldInfoModified
		{
			get
			{
				return this.parameterFieldInfo != null;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004AB8 File Offset: 0x00003AB8
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00004B12 File Offset: 0x00003B12
		public ParameterFields ParameterFieldInfo
		{
			get
			{
				ParameterFields result;
				if (this.parameterFieldInfo == null)
				{
					if (this.ReportInfo != null)
					{
						this.parameterFieldInfo = this.ReportInfo.ParameterFieldInfo;
						result = this.ReportInfo.ParameterFieldInfo;
					}
					else
					{
						result = null;
					}
				}
				else
				{
					result = this.parameterFieldInfo;
				}
				return result;
			}
			set
			{
				this.parameterFieldInfo = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00004B1C File Offset: 0x00003B1C
		internal bool IsLogOnInfoUsingIntegratedSecurity
		{
			get
			{
				TableLogOnInfos tableLogOnInfos = null;
				if (this.logOnInfo != null)
				{
					tableLogOnInfos = this.logOnInfo;
				}
				else if (this.ReportInfo != null)
				{
					tableLogOnInfos = this.ReportInfo.LogOnInfo;
				}
				if (tableLogOnInfos != null)
				{
					foreach (object obj in tableLogOnInfos)
					{
						TableLogOnInfo tableLogOnInfo = (TableLogOnInfo)obj;
						if (tableLogOnInfo.ConnectionInfo != null && tableLogOnInfo.ConnectionInfo.IntegratedSecurity)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00004BE4 File Offset: 0x00003BE4
		internal bool IsLogOnInfoModified
		{
			get
			{
				return this.logOnInfo != null;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004C04 File Offset: 0x00003C04
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00004C5E File Offset: 0x00003C5E
		public TableLogOnInfos LogOnInfo
		{
			get
			{
				TableLogOnInfos result;
				if (this.logOnInfo == null)
				{
					if (this.ReportInfo != null)
					{
						this.logOnInfo = this.ReportInfo.LogOnInfo;
						result = this.ReportInfo.LogOnInfo;
					}
					else
					{
						result = null;
					}
				}
				else
				{
					result = this.logOnInfo;
				}
				return result;
			}
			set
			{
				this.logOnInfo = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004C68 File Offset: 0x00003C68
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004C98 File Offset: 0x00003C98
		public virtual ReportInfo ReportInfo
		{
			get
			{
				if (this.reportInfo == null)
				{
					this.InitReportInfo();
				}
				return this.reportInfo;
			}
			set
			{
				this.reportInfo = value;
				if (this.SelectionFormula == null)
				{
					this.SelectionFormula = this.reportInfo.RecordSelectionFormula;
				}
				if (this.ViewTimeSelectionFormula == null)
				{
					this.ViewTimeSelectionFormula = this.reportInfo.ViewTimeSelectionFormula;
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00004CF4 File Offset: 0x00003CF4
		internal IReportSource ReportSource
		{
			[DummyPermission(SecurityAction.Demand)]
			get
			{
				EnvironmentPermission environmentPermission = new EnvironmentPermission(EnvironmentPermissionAccess.Read, "windir");
				environmentPermission.Assert();
				string environmentVariable = Environment.GetEnvironmentVariable("windir");
				string path = Path.Combine(environmentVariable, "assembly\\gac\\crystaldecisions.crystalreports.engine\\10.5.3700.0__692fbea5521e1304");
				CodeAccessPermission.RevertAssert();
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery, path);
				fileIOPermission.Assert();
				if (this.reportSource == null)
				{
					if (this.rawReportSource != null)
					{
						IReportSourceFactory reportSourceFactory = ReportSourceFactoryBase.CreateFactory(this.ReportSourceClassFactoryName);
						this.reportSource = reportSourceFactory.CreateReportSource(this.rawReportSource, this.m_EnterpriseSession, this.m_DesignMode, false);
						this.reportSource.ProjectDirectory = this.DesignTimeWinFormDirectory;
					}
				}
				return this.reportSource;
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004DB4 File Offset: 0x00003DB4
		public PageObject GetPage(PageRequestContext context)
		{
			PageObject result;
			try
			{
				try
				{
					PageObjectFactory pageObjectFactory = new PageObjectFactory();
					Stream page = this.ReportSource.GetPage(context);
					PageObject page2 = pageObjectFactory.GetPage(page);
					if (page2 == null)
					{
					}
					result = page2;
				}
				catch (Exception innerException)
				{
					throw new MainReportDocument.WrapperException(innerException);
				}
				catch
				{
					throw new MainReportDocument.WrapperException(new CrystalReportsException("Non-CLS Exception"));
				}
			}
			catch (MainReportDocument.WrapperException ex)
			{
				Exception innerException = ex.InnerException;
				ExceptionEventArgs exceptionEventArgs = new ExceptionEventArgs(innerException);
				if (base.Viewer != null)
				{
					base.Viewer.FireHandleExceptionEvent(this, exceptionEventArgs);
				}
				if (exceptionEventArgs.Handled)
				{
					result = null;
				}
				else if (exceptionEventArgs.UserData != null && exceptionEventArgs.UserData is string)
				{
					MessageBox.Show((string)exceptionEventArgs.UserData, CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
				else if (innerException is LogOnException)
				{
					TableLogOnInfos databaseLogonInfosForPrompting = this.GetDatabaseLogonInfosForPrompting(context);
					if (databaseLogonInfosForPrompting.Count == 0 || this.hasDatabaseLogonPrompted)
					{
						string text = CRViewerSys.GetString("IDS_LOGON_FAILED") + " " + CRViewerSys.GetString("IDS_TRY_AGAIN");
						MessageBox.Show(text, CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					if (databaseLogonInfosForPrompting.Count == 0)
					{
						result = null;
					}
					else if (!this.PromptForLogonInfo(databaseLogonInfosForPrompting))
					{
						result = null;
					}
					else
					{
						this.hasDatabaseLogonPrompted = true;
						this.LogOnInfo = this.reportInfo.LogOnInfo;
						context.ReportState.LogOnInfo = this.LogOnInfo;
						result = this.GetPage(context);
					}
				}
				else if (innerException is ParameterFieldException)
				{
					if (this.hasParameterFieldPrompted)
					{
						string text = CRViewerSys.GetString("IDS_MISSING_PARAMETERFIELD_CURRENTVALUE") + " " + CRViewerSys.GetString("IDS_TRY_AGAIN");
						MessageBox.Show(text, CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					if (!this.PromptForParameterFieldInfo())
					{
						result = null;
					}
					else
					{
						this.hasParameterFieldPrompted = true;
						this.ParameterFieldInfo = this.reportInfo.ParameterFieldInfo;
						context.ReportState.ParameterFieldInfo = this.ParameterFieldInfo;
						result = this.GetPage(context);
					}
				}
				else
				{
					MessageBox.Show(innerException.Message, CRViewerSys.GetString("IDS_MSG_TITLE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00005094 File Offset: 0x00004094
		public TotallerTree GetGroupTreeFromEngine(TotallerRequestContext context)
		{
			try
			{
				TotallerTreeFactory totallerTreeFactory = new TotallerTreeFactory();
				Stream totaller = this.reportSource.GetTotaller(context);
				TotallerTree totallerTree = totallerTreeFactory.GetTotallerTree(totaller);
				if (context.ViewContext != null && context.ViewContext.GroupPath != null)
				{
					TotallerTree totallerTree2 = totallerTree.findSubtree(context.ViewContext.GroupPath);
					if (totallerTree2 != null)
					{
						return totallerTree2;
					}
				}
				return totallerTree;
			}
			catch (Exception e)
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
				}
			}
			return null;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x0000517C File Offset: 0x0000417C
		public int GetLastPageNumberFromEngine(ReportPageRequestContext context)
		{
			return this.ReportSource.GetLastPageNumber(context);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000519C File Offset: 0x0000419C
		public int FindGroupFromEngine(FindGroupContext context)
		{
			return this.ReportSource.FindGroup(context);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000051BC File Offset: 0x000041BC
		public int FindText(FindTextRequestContext context)
		{
			return this.ReportSource.FindText(context);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000051DC File Offset: 0x000041DC
		public TotallerNodeID GetGroupInfoForDrillOnGraph(DrillDownRequestContext context)
		{
			return this.ReportSource.DrillGraph(context);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000051FC File Offset: 0x000041FC
		public override bool IsMainReportDocument()
		{
			return true;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00005210 File Offset: 0x00004210
		public bool Refresh()
		{
			try
			{
				ReportPageRequestContext reportPageRequestContext = new ReportPageRequestContext();
				this.GetRequestContext(reportPageRequestContext);
				this.ReportSource.Refresh(reportPageRequestContext);
				this.Reset();
				ReportInfo reportInfo = this.ReportSource.GetReportInfo(reportPageRequestContext);
				this.ReportInfo = reportInfo;
				this.ParameterFieldInfo = null;
				return true;
			}
			catch (Exception e)
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
				}
			}
			return false;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000052D4 File Offset: 0x000042D4
		public bool Export(ExportRequestContext context, string filePath)
		{
			try
			{
				Stream stream = this.ReportSource.ExportToStream(context);
				if (stream != null)
				{
					FileStream fileStream = new FileStream(filePath, FileMode.Create);
					int num = 4096;
					byte[] buffer = new byte[num];
					int num2 = (int)stream.Length;
					for (int i = 0; i < num2; i += num)
					{
						if (num + i > num2)
						{
							num = num2 - i;
						}
						stream.Read(buffer, 0, num);
						fileStream.Write(buffer, 0, num);
					}
					fileStream.Flush();
					fileStream.Close();
					return true;
				}
			}
			catch (Exception e)
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				if (base.Viewer != null)
				{
					base.Viewer.HandleExceptionEvent(this, new CrystalReportsException("Non-CLS Exception"));
				}
			}
			return false;
		}

		// Token: 0x04000020 RID: 32
		private IReportSource reportSource = null;

		// Token: 0x04000021 RID: 33
		private int cachedPageNumberPerDoc = 10;

		// Token: 0x04000022 RID: 34
		private ReportInfo reportInfo = null;

		// Token: 0x04000023 RID: 35
		private bool m_DesignMode = false;

		// Token: 0x04000024 RID: 36
		private string m_sReportSourceClassFactoryName = ReportSourceFactory.DEFAULT_REPORTSOURCEFACTORYCLASSNAME;

		// Token: 0x04000025 RID: 37
		private object m_EnterpriseLogon = null;

		// Token: 0x04000026 RID: 38
		private object m_EnterpriseSession = null;

		// Token: 0x04000027 RID: 39
		private ParameterFields parameterFieldInfo = null;

		// Token: 0x04000028 RID: 40
		private TableLogOnInfos logOnInfo = null;

		// Token: 0x04000029 RID: 41
		private object rawReportSource = null;

		// Token: 0x0400002A RID: 42
		private bool hasDatabaseLogonPrompted = false;

		// Token: 0x0400002B RID: 43
		private bool hasParameterFieldPrompted = false;

		// Token: 0x0400002C RID: 44
		private IntPtr m_OwnerHWnd;

		// Token: 0x0400002D RID: 45
		private Form m_PromptingDlg = null;

		// Token: 0x0400002E RID: 46
		private string m_sDesignTimeWinFormDirectory = string.Empty;

		// Token: 0x02000007 RID: 7
		private class WrapperException : Exception
		{
			// Token: 0x06000087 RID: 135 RVA: 0x000053E8 File Offset: 0x000043E8
			public WrapperException(Exception innerException) : base("WrapperException", innerException)
			{
			}
		}
	}
}
