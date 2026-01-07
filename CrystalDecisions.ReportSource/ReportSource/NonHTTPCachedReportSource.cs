using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x0200000C RID: 12
	public class NonHTTPCachedReportSource : LocalReportSourceBase
	{
		// Token: 0x06000070 RID: 112 RVA: 0x00004410 File Offset: 0x00003410
		public NonHTTPCachedReportSource(ReportDocument report, bool isDesignMode) : base(isDesignMode)
		{
			this.m_scrReport = report;
			this.m_bNeedDisposeReport = false;
			this.m_RptFilename = report.FilePath;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x0000444F File Offset: 0x0000344F
		public NonHTTPCachedReportSource(string reportFileName, bool isDesignMode) : base(isDesignMode)
		{
			this.m_RptFilename = reportFileName;
			this.m_bNeedDisposeReport = true;
			this.CreatedFromReportUri = true;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000448C File Offset: 0x0000348C
		~NonHTTPCachedReportSource()
		{
			try
			{
				this.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000044D4 File Offset: 0x000034D4
		[DummyPermission(SecurityAction.Demand)]
		protected override ReportDocument GetReport(RequestContext context, bool bAddToCacheWhenCreated)
		{
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			try
			{
				if (this.m_scrReport == null)
				{
					this.m_scrReport = new ReportDocument();
					this.m_scrReport.Load(this.m_RptFilename);
				}
				else if (this.m_IsDesignMode && this.m_scrReport is ReportClass && HttpContext.Current == null)
				{
					ReportClass reportClass = this.m_scrReport as ReportClass;
					Type type = reportClass.GetType();
					string path = string.Empty;
					if (type.Namespace != null)
					{
						path = type.Namespace.Replace('.', Path.DirectorySeparatorChar);
					}
					string text = Path.Combine(path, reportClass.ResourceName);
					while (text.Length > 0 && !File.Exists(Path.Combine(this.ProjectDirectory, text)))
					{
						int num = text.IndexOf(Path.DirectorySeparatorChar);
						if (num < 0)
						{
							text = string.Empty;
						}
						else
						{
							text = text.Substring(num + 1);
						}
					}
					if (text == null || text.Length == 0)
					{
						text = this.GetReportPathInProject(this.ProjectDirectory, reportClass.ResourceName);
					}
					else
					{
						text = Path.Combine(this.ProjectDirectory, text);
					}
					if (text != null && text.Length != 0)
					{
						this.m_scrReport = new ReportDocument();
						this.m_scrReport.Load(text);
					}
				}
				else if (!this.m_scrReport.IsLoaded)
				{
					this.m_RptFilename = this.m_scrReport.FilePath;
					this.m_scrReport.Load(this.m_RptFilename);
				}
			}
			catch
			{
				throw;
			}
			return this.m_scrReport;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000046E0 File Offset: 0x000036E0
		protected string GetReportPathInProject(string searchDir, string reportName)
		{
			string[] files = Directory.GetFiles(searchDir);
			string[] directories = Directory.GetDirectories(searchDir);
			foreach (string text in files)
			{
				if (Path.GetFileName(text) == reportName)
				{
					return text;
				}
			}
			foreach (string searchDir2 in directories)
			{
				string reportPathInProject = this.GetReportPathInProject(searchDir2, reportName);
				if (reportPathInProject != null && reportPathInProject.Length > 0)
				{
					return reportPathInProject;
				}
			}
			return string.Empty;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00004798 File Offset: 0x00003798
		internal ReportDocument ReportDocument
		{
			get
			{
				return this.m_scrReport;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000076 RID: 118 RVA: 0x000047B0 File Offset: 0x000037B0
		// (set) Token: 0x06000077 RID: 119 RVA: 0x000047C8 File Offset: 0x000037C8
		public override string ProjectDirectory
		{
			get
			{
				return this.m_sProjectDir;
			}
			set
			{
				this.m_sProjectDir = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000047D4 File Offset: 0x000037D4
		// (set) Token: 0x06000079 RID: 121 RVA: 0x000047EC File Offset: 0x000037EC
		public override object DataSource
		{
			get
			{
				return this.m_DataSource;
			}
			set
			{
				base.DataSource = value;
				if (this.ReportDocument != null)
				{
					this.ReportDocument.SetDataSource(value);
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004820 File Offset: 0x00003820
		public override void Dispose()
		{
			if (this.m_bNeedDisposeReport && this.m_scrReport != null)
			{
				this.m_scrReport.Dispose();
			}
			this.m_scrReport = null;
			base.Dispose();
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004862 File Offset: 0x00003862
		public override void SaveToViewState(Hashtable viewStateTable)
		{
			base.SaveToViewState(viewStateTable);
			this.SaveToViewStateInternal(viewStateTable);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004875 File Offset: 0x00003875
		public override void SaveToViewStateForPrinting(Hashtable viewStateTable)
		{
			base.SaveToViewStateForPrinting(viewStateTable);
			this.SaveToViewStateInternal(viewStateTable);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004888 File Offset: 0x00003888
		private void SaveToViewStateInternal(Hashtable viewStateTable)
		{
			viewStateTable[ReportSourceBase.VIEWSTATEKEY_DESIGNMODE] = this.m_IsDesignMode;
			if (!SharedUtils.IsEnterpriseUri(this.m_RptFilename))
			{
				viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTURI] = this.m_RptFilename;
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000048D0 File Offset: 0x000038D0
		public static IReportSource CreateFromViewState(Hashtable viewStateTable)
		{
			IReportSource result = null;
			bool isDesignMode = (bool)viewStateTable[ReportSourceBase.VIEWSTATEKEY_DESIGNMODE];
			string text = (string)viewStateTable[ReportSourceBase.VIEWSTATEKEY_REPORTURI];
			if (text != null && text.Length > 0)
			{
				result = new NonHTTPCachedReportSource(text, isDesignMode);
			}
			return result;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004928 File Offset: 0x00003928
		public override string GetReportUri()
		{
			return this.m_RptFilename;
		}

		// Token: 0x04000014 RID: 20
		protected ReportDocument m_scrReport = null;

		// Token: 0x04000015 RID: 21
		protected string m_sProjectDir = string.Empty;

		// Token: 0x04000016 RID: 22
		private bool m_bNeedDisposeReport = false;
	}
}
