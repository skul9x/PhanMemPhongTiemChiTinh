using System;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x0200006F RID: 111
	internal class AreaConverter
	{
		// Token: 0x06000439 RID: 1081 RVA: 0x00013048 File Offset: 0x00012048
		public static AreaSectionKind EROMAreaSectionKindToDNETAreaSectionKind(CrAreaSectionKindEnum eAreaSectionKind)
		{
			AreaSectionKind result;
			if (eAreaSectionKind == 255)
			{
				result = AreaSectionKind.WholeReport;
			}
			else
			{
				result = AreaConverter.sm_dnetAreaSectionKinds[eAreaSectionKind];
			}
			return result;
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001307C File Offset: 0x0001207C
		public static CrAreaSectionKindEnum DNETAreaSectionKindToEROMAreaSectionKind(AreaSectionKind eAreaSectionKind)
		{
			CrAreaSectionKindEnum result;
			if (eAreaSectionKind == AreaSectionKind.WholeReport)
			{
				result = 255;
			}
			else
			{
				result = AreaConverter.sm_eromAreaSectionKinds[(int)eAreaSectionKind];
			}
			return result;
		}

		// Token: 0x0400015A RID: 346
		private static CrAreaSectionKindEnum[] sm_eromAreaSectionKinds = new CrAreaSectionKindEnum[]
		{
			default(CrAreaSectionKindEnum),
			1,
			2,
			3,
			4,
			5,
			-1,
			7,
			8
		};

		// Token: 0x0400015B RID: 347
		private static AreaSectionKind[] sm_dnetAreaSectionKinds = new AreaSectionKind[]
		{
			AreaSectionKind.Invalid,
			AreaSectionKind.ReportHeader,
			AreaSectionKind.PageHeader,
			AreaSectionKind.GroupHeader,
			AreaSectionKind.Detail,
			AreaSectionKind.GroupFooter,
			(AreaSectionKind)(-1),
			AreaSectionKind.PageFooter,
			AreaSectionKind.ReportFooter
		};
	}
}
