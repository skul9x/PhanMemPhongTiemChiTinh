using System;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000073 RID: 115
	internal class GroupOptionsConverter
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x000147D8 File Offset: 0x000137D8
		public static DateTimeCondition EROMDateConditionToDNETDateTimeCondition(CrDateConditionEnum eDateCondition)
		{
			return GroupOptionsConverter.sm_dnetDateTimeConditions[eDateCondition];
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x000147F4 File Offset: 0x000137F4
		public static CrDateConditionEnum DNETDateTimeConditionToEROMDateCondition(DateTimeCondition eDateTimeCondition)
		{
			return GroupOptionsConverter.sm_eromDateConditions[(int)eDateTimeCondition];
		}

		// Token: 0x0400018A RID: 394
		private static CrDateConditionEnum[] sm_eromDateConditions = new CrDateConditionEnum[]
		{
			default(CrDateConditionEnum),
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
			11
		};

		// Token: 0x0400018B RID: 395
		private static DateTimeCondition[] sm_dnetDateTimeConditions = new DateTimeCondition[]
		{
			DateTimeCondition.Daily,
			DateTimeCondition.Weekly,
			DateTimeCondition.Biweekly,
			DateTimeCondition.Semimonthly,
			DateTimeCondition.Monthly,
			DateTimeCondition.Quarterly,
			DateTimeCondition.SemiAnnually,
			DateTimeCondition.Annually,
			DateTimeCondition.BySecond,
			DateTimeCondition.ByMinute,
			DateTimeCondition.ByHour,
			DateTimeCondition.ByAMPM
		};
	}
}
