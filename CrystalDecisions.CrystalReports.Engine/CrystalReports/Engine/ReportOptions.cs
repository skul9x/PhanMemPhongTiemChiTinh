using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200004C RID: 76
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class ReportOptions : EngineObjectBase
	{
		// Token: 0x060002D1 RID: 721 RVA: 0x0000E13F File Offset: 0x0000D13F
		internal ReportOptions()
		{
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000E154 File Offset: 0x0000D154
		private ISCRReportOptions RasReportOptions
		{
			get
			{
				return (ISCRReportOptions)base.RasObject;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000E174 File Offset: 0x0000D174
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000E194 File Offset: 0x0000D194
		public virtual bool EnableSaveDataWithReport
		{
			get
			{
				return this.RasReportOptions.EnableSaveDataWithReport;
			}
			set
			{
				ReportOptions reportOptions = this.RasReportOptions.Clone(true);
				reportOptions.EnableSaveDataWithReport = value;
				this.Modify(reportOptions);
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000E1C0 File Offset: 0x0000D1C0
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000E204 File Offset: 0x0000D204
		public bool EnableSavePreviewPicture
		{
			get
			{
				bool isSavingWithPreview;
				if (this.m_RasSummaryInfo == null)
				{
					isSavingWithPreview = base.RasDocument.SummaryInfo.IsSavingWithPreview;
				}
				else
				{
					isSavingWithPreview = this.m_RasSummaryInfo.IsSavingWithPreview;
				}
				return isSavingWithPreview;
			}
			set
			{
				this.m_RasSummaryInfo = base.RasDocument.SummaryInfo;
				try
				{
					SummaryInfo summaryInfo = (SummaryInfo)base.EngineObjectFactory.GetEngineObject(typeof(SummaryInfo), this.m_RasSummaryInfo);
					summaryInfo.EnableSavePreviewPicture = value;
				}
				finally
				{
					this.m_RasSummaryInfo = null;
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000E26C File Offset: 0x0000D26C
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000E28C File Offset: 0x0000D28C
		public virtual bool EnableSaveSummariesWithReport
		{
			get
			{
				return this.RasReportOptions.EnableSaveSummariesWithReport;
			}
			set
			{
				ReportOptions reportOptions = this.RasReportOptions.Clone(true);
				reportOptions.EnableSaveSummariesWithReport = value;
				this.Modify(reportOptions);
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000E2B8 File Offset: 0x0000D2B8
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0000E2D8 File Offset: 0x0000D2D8
		public virtual bool EnableUseDummyData
		{
			get
			{
				return this.RasReportOptions.EnableUseDummyData;
			}
			set
			{
				ReportOptions reportOptions = this.RasReportOptions.Clone(true);
				reportOptions.EnableUseDummyData = value;
				this.Modify(reportOptions);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000E304 File Offset: 0x0000D304
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000E324 File Offset: 0x0000D324
		public virtual string InitialDataContext
		{
			get
			{
				return this.RasReportOptions.InitialDataContext;
			}
			set
			{
				ReportOptions reportOptions = this.RasReportOptions.Clone(true);
				reportOptions.InitialDataContext = value;
				this.Modify(reportOptions);
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000E350 File Offset: 0x0000D350
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000E370 File Offset: 0x0000D370
		public virtual string InitialReportPartName
		{
			get
			{
				return this.RasReportOptions.InitialReportPartName;
			}
			set
			{
				ReportOptions reportOptions = this.RasReportOptions.Clone(true);
				reportOptions.InitialReportPartName = value;
				this.Modify(reportOptions);
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000E39C File Offset: 0x0000D39C
		private void Modify(ReportOptions newObject)
		{
			object rasObject = base.RasObject;
			base.RasDocument.ModifyReportOptions(newObject);
			base.RasObject = base.RasDocument.ReportOptions;
			base.EngineObjectFactory.UpdateEngineObject(base.GetType(), rasObject, base.RasObject);
		}

		// Token: 0x040000E0 RID: 224
		private SummaryInfo m_RasSummaryInfo = null;
	}
}
