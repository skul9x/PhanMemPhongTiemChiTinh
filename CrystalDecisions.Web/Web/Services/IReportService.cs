using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x02000044 RID: 68
	public interface IReportService
	{
		// Token: 0x060004B1 RID: 1201
		ResponseContext GetPage(PageRequestContext reqContext);

		// Token: 0x060004B2 RID: 1202
		ResponseContext GetTotaller(TotallerRequestContext reqContext);

		// Token: 0x060004B3 RID: 1203
		ResponseContext GetLastPageNumber(ReportPageRequestContext reqContext);

		// Token: 0x060004B4 RID: 1204
		ResponseContext FindText(FindTextRequestContext reqContext);

		// Token: 0x060004B5 RID: 1205
		ResponseContext FindGroup(FindGroupContext reqContext);

		// Token: 0x060004B6 RID: 1206
		ResponseContext DrillGraph(DrillDownRequestContext reqContext);

		// Token: 0x060004B7 RID: 1207
		ResponseContext Refresh(RequestContext reqContext);

		// Token: 0x060004B8 RID: 1208
		ResponseContext Export(ExportRequestContext reqContext);

		// Token: 0x060004B9 RID: 1209
		ResponseContext GetReportInfo(RequestContext reqContext);

		// Token: 0x060004BA RID: 1210
		ResponseContext GetGroupLevelData(GroupLevelDataRequest request);

		// Token: 0x060004BB RID: 1211
		ResponseContext GetReportParts(ReportPartRequestContext request);

		// Token: 0x060004BC RID: 1212
		ResponseContext DrillPartGraph(DrillReportPartRequestContext request);

		// Token: 0x060004BD RID: 1213
		ResponseContext GetInitialReportParts(RequestContext request);

		// Token: 0x060004BE RID: 1214
		ResponseContext NavigateToReportPart(ReportPartNavigationRequest request);
	}
}
