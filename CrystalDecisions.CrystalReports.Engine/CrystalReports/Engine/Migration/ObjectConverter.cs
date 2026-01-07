using System;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000074 RID: 116
	internal class ObjectConverter
	{
		// Token: 0x06000477 RID: 1143 RVA: 0x000148A8 File Offset: 0x000138A8
		public static ReportObjectKind EROMReportObjectKindToDNETReportObjectKind(CrReportObjectKindEnum eReportObjectKind)
		{
			ReportObjectKind reportObjectKind = ObjectConverter.sm_dnetReportObjectKinds[eReportObjectKind];
			if (reportObjectKind < (ReportObjectKind)0)
			{
				throw new NotSupportedException();
			}
			return reportObjectKind;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000148D8 File Offset: 0x000138D8
		public static CrReportObjectKindEnum DNETReportObjectKindToEROMReportObjectKind(ReportObjectKind eReportObjectKind)
		{
			CrReportObjectKindEnum crReportObjectKindEnum = ObjectConverter.sm_eromReportObjectKinds[(int)eReportObjectKind];
			if (crReportObjectKindEnum < 0)
			{
				throw new NotSupportedException();
			}
			return crReportObjectKindEnum;
		}

		// Token: 0x0400018C RID: 396
		private static CrReportObjectKindEnum[] sm_eromReportObjectKinds = new CrReportObjectKindEnum[]
		{
			-1,
			1,
			2,
			3,
			4,
			5,
			6,
			7,
			8,
			9,
			10,
			11,
			12
		};

		// Token: 0x0400018D RID: 397
		private static ReportObjectKind[] sm_dnetReportObjectKinds = new ReportObjectKind[]
		{
			(ReportObjectKind)(-1),
			ReportObjectKind.FieldObject,
			ReportObjectKind.TextObject,
			ReportObjectKind.LineObject,
			ReportObjectKind.BoxObject,
			ReportObjectKind.SubreportObject,
			ReportObjectKind.PictureObject,
			ReportObjectKind.ChartObject,
			ReportObjectKind.CrossTabObject,
			ReportObjectKind.BlobFieldObject,
			ReportObjectKind.MapObject,
			ReportObjectKind.OlapGridObject,
			ReportObjectKind.FieldHeadingObject
		};
	}
}
