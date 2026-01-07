using System;
using System.Collections;
using System.ComponentModel;
using System.Web.UI;
using CrystalDecisions.ReportAppServer;

namespace CrystalDecisions.Web
{
	// Token: 0x02000057 RID: 87
	public class ReportSourceHierarchicalView : HierarchicalDataSourceView
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x0001F190 File Offset: 0x0001E190
		public ReportSourceHierarchicalView(ReportSourceHierarchicalView parentView, CrystalReportSource rptSource, string groupPath, string toStringFormat)
		{
			this.m_ParentView = parentView;
			this.m_RptSourceControl = rptSource;
			this.m_GroupPath = groupPath;
			this.m_RptDataView = new CrystalReportDataView(rptSource.ReportDocument);
			((ISupportInitialize)this.m_RptDataView).BeginInit();
			this.m_RptDataView.GroupPath = this.m_GroupPath;
			this.m_RptDataView.ToStringFormat = toStringFormat;
			((ISupportInitialize)this.m_RptDataView).EndInit();
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x0001F224 File Offset: 0x0001E224
		// (set) Token: 0x06000580 RID: 1408 RVA: 0x0001F241 File Offset: 0x0001E241
		public string ToStringFormat
		{
			get
			{
				return this.m_RptDataView.ToStringFormat;
			}
			set
			{
				this.m_RptDataView.ToStringFormat = value;
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001F254 File Offset: 0x0001E254
		public override IHierarchicalEnumerable Select()
		{
			IHierarchicalEnumerable result;
			if (this.m_RptSourceControl == null)
			{
				result = null;
			}
			else
			{
				IEnumerable rptDataView = this.m_RptDataView;
				CrystalReportDataViewEnumerator rptDataViewEnumerator = (CrystalReportDataViewEnumerator)rptDataView.GetEnumerator();
				result = new ReportSourceHierarchicalEnumerable(this, rptDataViewEnumerator, this.m_RptSourceControl)
				{
					CurrentPath = this.m_GroupPath
				};
			}
			return result;
		}

		// Token: 0x040002CA RID: 714
		private CrystalReportDataView m_RptDataView = null;

		// Token: 0x040002CB RID: 715
		private CrystalReportSource m_RptSourceControl = null;

		// Token: 0x040002CC RID: 716
		private string m_GroupPath = string.Empty;

		// Token: 0x040002CD RID: 717
		private ReportSourceHierarchicalView m_ParentView = null;
	}
}
