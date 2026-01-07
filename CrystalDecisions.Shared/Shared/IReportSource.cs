using System;
using System.Collections;
using System.Data;
using System.IO;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000F1 RID: 241
	[CLSCompliant(true)]
	public interface IReportSource
	{
		// Token: 0x06000353 RID: 851
		void Dispose();

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000354 RID: 852
		// (set) Token: 0x06000355 RID: 853
		object DataSource { get; set; }

		// Token: 0x06000356 RID: 854
		Stream GetPage(PageRequestContext pageContext);

		// Token: 0x06000357 RID: 855
		Stream GetTotaller(TotallerRequestContext totallerReqContext);

		// Token: 0x06000358 RID: 856
		int GetLastPageNumber(ReportPageRequestContext reqContext);

		// Token: 0x06000359 RID: 857
		int FindText(FindTextRequestContext reqContext);

		// Token: 0x0600035A RID: 858
		int FindGroup(FindGroupContext reqContext);

		// Token: 0x0600035B RID: 859
		TotallerNodeID DrillGraph(DrillDownRequestContext reqContext);

		// Token: 0x0600035C RID: 860
		Stream ExportToStream(ExportRequestContext reqContext);

		// Token: 0x0600035D RID: 861
		void Refresh(RequestContext reqContext);

		// Token: 0x0600035E RID: 862
		ReportInfo GetReportInfo(RequestContext reqContext);

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600035F RID: 863
		// (set) Token: 0x06000360 RID: 864
		string ProjectDirectory { get; set; }

		// Token: 0x06000361 RID: 865
		DataSet GetGroupLevelData(GroupLevelDataRequest request);

		// Token: 0x06000362 RID: 866
		Stream GetReportParts(ReportPartRequestContext context);

		// Token: 0x06000363 RID: 867
		TotallerNodeID DrillPartGraph(DrillReportPartRequestContext reqContext);

		// Token: 0x06000364 RID: 868
		ReportPartIDs GetInitialReportParts(RequestContext request);

		// Token: 0x06000365 RID: 869
		ReportPartNavigationResult NavigateToReportPart(ReportPartNavigationRequest request);

		// Token: 0x06000366 RID: 870
		void SaveToViewState(Hashtable viewStateTable);

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000367 RID: 871
		// (set) Token: 0x06000368 RID: 872
		bool CreatedFromReportUri { get; set; }

		// Token: 0x06000369 RID: 873
		string GetReportUri();

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600036A RID: 874
		// (set) Token: 0x0600036B RID: 875
		ReportServiceVersionHeader ClientVersionHeader { get; set; }

		// Token: 0x0600036C RID: 876
		void SaveToViewStateForPrinting(Hashtable viewStateTable);
	}
}
