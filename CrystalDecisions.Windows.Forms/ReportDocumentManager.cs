using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Windows.Forms
{
	// Token: 0x02000002 RID: 2
	public class ReportDocumentManager
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		// (set) Token: 0x06000002 RID: 2 RVA: 0x000020E8 File Offset: 0x000010E8
		internal CrystalReportViewer Viewer
		{
			get
			{
				return this.viewer;
			}
			set
			{
				this.viewer = value;
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020F2 File Offset: 0x000010F2
		public ReportDocumentManager(IntPtr ownerHWnd)
		{
			this.m_OwnerHWnd = ownerHWnd;
			this.InitDocumentManager();
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002120 File Offset: 0x00001120
		public void Dispose()
		{
			for (int i = 0; i < this.reports.Count; i++)
			{
				if (this.reports[i] is MainReportDocument)
				{
					((MainReportDocument)this.reports[i]).Dispose();
				}
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000005 RID: 5 RVA: 0x0000217C File Offset: 0x0000117C
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002194 File Offset: 0x00001194
		public int ActiveMainDocumentIndex
		{
			get
			{
				return this.activeMainDocIndex;
			}
			set
			{
				this.activeMainDocIndex = value;
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021A0 File Offset: 0x000011A0
		public MainReportDocument GetActiveMainDocument()
		{
			return (MainReportDocument)this.reports[this.activeMainDocIndex];
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021C8 File Offset: 0x000011C8
		private void InitDocumentManager()
		{
			try
			{
				this.reports = new ReportDocuments();
			}
			catch (Exception e)
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e);
				}
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e2);
				}
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002250 File Offset: 0x00001250
		public MainReportDocument GetMainReportDocument(string reportURI)
		{
			MainReportDocument result;
			if (reportURI == null)
			{
				result = (MainReportDocument)this.reports[this.reports.Count - 1];
			}
			else
			{
				for (int i = 0; i < this.reports.Count; i++)
				{
					ReportDocumentBase reportDocumentBase = this.reports[i].FindDocument(reportURI);
					if (reportDocumentBase != null)
					{
						return (MainReportDocument)reportDocumentBase;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022D0 File Offset: 0x000012D0
		public MainReportDocument GetMainReportDocument(int index)
		{
			return (MainReportDocument)this.reports[index];
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022F4 File Offset: 0x000012F4
		public bool AddReport(object report, bool isDesignMode, string sDesignTimeWinFormDirectory)
		{
			try
			{
				MainReportDocument mainReportDocument = new MainReportDocument(this.m_OwnerHWnd);
				mainReportDocument.Viewer = this.Viewer;
				mainReportDocument.DocumentURI = CRViewerSys.GetString("IDS_MAIN_REPORT");
				mainReportDocument.Name = CRViewerSys.GetString("IDS_PREVIEW");
				this.reports.Add(mainReportDocument);
				mainReportDocument.DesignMode = isDesignMode;
				mainReportDocument.RawReportSource = report;
				mainReportDocument.DesignTimeWinFormDirectory = sDesignTimeWinFormDirectory;
			}
			catch (Exception e)
			{
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e);
				}
				return false;
			}
			catch
			{
				CrystalReportsException e2 = new CrystalReportsException("Non-CLS Exception");
				if (this.Viewer != null)
				{
					this.Viewer.HandleExceptionEvent(this, e2);
				}
				return false;
			}
			return true;
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000023DC File Offset: 0x000013DC
		public virtual ReportDocumentBase FindDocument(string docURI)
		{
			for (int i = 0; i < this.reports.Count; i++)
			{
				ReportDocumentBase reportDocumentBase = this.reports[i].FindDocument(docURI);
				if (reportDocumentBase != null)
				{
					return reportDocumentBase;
				}
			}
			return null;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000242A File Offset: 0x0000142A
		public void GetTopLevelGroupTree()
		{
		}

		// Token: 0x04000001 RID: 1
		private ReportDocuments reports = null;

		// Token: 0x04000002 RID: 2
		private int activeMainDocIndex = 0;

		// Token: 0x04000003 RID: 3
		private IntPtr m_OwnerHWnd;

		// Token: 0x04000004 RID: 4
		private CrystalReportViewer viewer = null;
	}
}
