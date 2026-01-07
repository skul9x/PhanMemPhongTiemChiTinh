using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200005C RID: 92
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class SummaryInfo : EngineObjectBase
	{
		// Token: 0x06000347 RID: 839 RVA: 0x0000F58D File Offset: 0x0000E58D
		internal SummaryInfo()
		{
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000F598 File Offset: 0x0000E598
		private ISCRSummaryInfo RasSummaryInfo
		{
			get
			{
				return (ISCRSummaryInfo)base.RasObject;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000F5B8 File Offset: 0x0000E5B8
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0000F5D8 File Offset: 0x0000E5D8
		public virtual string KeywordsInReport
		{
			get
			{
				return this.RasSummaryInfo.Keywords;
			}
			set
			{
				SummaryInfo summaryInfo = this.RasSummaryInfo.Clone(true);
				summaryInfo.Keywords = value;
				this.Modify(summaryInfo);
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600034B RID: 843 RVA: 0x0000F604 File Offset: 0x0000E604
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000F624 File Offset: 0x0000E624
		public virtual string ReportAuthor
		{
			get
			{
				return this.RasSummaryInfo.Author;
			}
			set
			{
				SummaryInfo summaryInfo = this.RasSummaryInfo.Clone(true);
				summaryInfo.Author = value;
				this.Modify(summaryInfo);
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600034D RID: 845 RVA: 0x0000F650 File Offset: 0x0000E650
		// (set) Token: 0x0600034E RID: 846 RVA: 0x0000F670 File Offset: 0x0000E670
		public virtual string ReportComments
		{
			get
			{
				return this.RasSummaryInfo.Comments;
			}
			set
			{
				SummaryInfo summaryInfo = this.RasSummaryInfo.Clone(true);
				summaryInfo.Comments = value;
				this.Modify(summaryInfo);
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600034F RID: 847 RVA: 0x0000F69C File Offset: 0x0000E69C
		// (set) Token: 0x06000350 RID: 848 RVA: 0x0000F6BC File Offset: 0x0000E6BC
		public virtual string ReportSubject
		{
			get
			{
				return this.RasSummaryInfo.Subject;
			}
			set
			{
				SummaryInfo summaryInfo = this.RasSummaryInfo.Clone(true);
				summaryInfo.Subject = value;
				this.Modify(summaryInfo);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000351 RID: 849 RVA: 0x0000F6E8 File Offset: 0x0000E6E8
		// (set) Token: 0x06000352 RID: 850 RVA: 0x0000F708 File Offset: 0x0000E708
		public virtual string ReportTitle
		{
			get
			{
				return this.RasSummaryInfo.Title;
			}
			set
			{
				SummaryInfo summaryInfo = this.RasSummaryInfo.Clone(true);
				summaryInfo.Title = value;
				this.Modify(summaryInfo);
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000353 RID: 851 RVA: 0x0000F734 File Offset: 0x0000E734
		// (set) Token: 0x06000354 RID: 852 RVA: 0x0000F754 File Offset: 0x0000E754
		internal bool EnableSavePreviewPicture
		{
			get
			{
				return this.RasSummaryInfo.IsSavingWithPreview;
			}
			set
			{
				SummaryInfo summaryInfo = this.RasSummaryInfo.Clone(true);
				summaryInfo.IsSavingWithPreview = value;
				this.Modify(summaryInfo);
			}
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000F780 File Offset: 0x0000E780
		private void Modify(SummaryInfo newObject)
		{
			object rasObject = base.RasObject;
			base.RasDocument.ModifySummaryInfo(newObject);
			base.RasObject = base.RasDocument.SummaryInfo;
			base.EngineObjectFactory.UpdateEngineObject(base.GetType(), rasObject, base.RasObject);
		}
	}
}
