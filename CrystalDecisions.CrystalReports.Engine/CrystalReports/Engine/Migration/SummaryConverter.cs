using System;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine.Migration
{
	// Token: 0x02000079 RID: 121
	internal class SummaryConverter
	{
		// Token: 0x060004C9 RID: 1225 RVA: 0x00017320 File Offset: 0x00016320
		public static SummaryOperation EROMSummaryOperationToDNETSummaryOperation(CrSummaryOperationEnum eSummaryOperation)
		{
			return SummaryConverter.sm_dnetSummaryOperations[eSummaryOperation];
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001733C File Offset: 0x0001633C
		public static CrSummaryOperationEnum DNETSummaryOperationToEROMSummaryOperation(SummaryOperation eSummaryOperation)
		{
			return SummaryConverter.sm_eromSummaryOperations[(int)eSummaryOperation];
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00017358 File Offset: 0x00016358
		public static RunningTotalCondition EROMRunningTotalConditionToDNETRunningTotalCondition(CrRunningTotalConditionEnum eRunningTotalCondition)
		{
			return SummaryConverter.sm_dnetRunningTotalConditions[eRunningTotalCondition];
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00017374 File Offset: 0x00016374
		public static CrRunningTotalConditionEnum DNETRunningTotalConditionToEROMRunningTotalCondition(RunningTotalCondition eRunningTotalCondition)
		{
			return SummaryConverter.sm_eromRunningTotalConditions[(int)eRunningTotalCondition];
		}

		// Token: 0x040001C4 RID: 452
		private static CrSummaryOperationEnum[] sm_eromSummaryOperations = new CrSummaryOperationEnum[]
		{
			default(CrSummaryOperationEnum),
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
			12,
			13,
			14,
			15,
			16,
			17,
			18,
			19
		};

		// Token: 0x040001C5 RID: 453
		private static SummaryOperation[] sm_dnetSummaryOperations = new SummaryOperation[]
		{
			SummaryOperation.Sum,
			SummaryOperation.Average,
			SummaryOperation.SampleVariance,
			SummaryOperation.SampleStandardDeviation,
			SummaryOperation.Maximum,
			SummaryOperation.Minimum,
			SummaryOperation.Count,
			SummaryOperation.PopVariance,
			SummaryOperation.PopStandardDeviation,
			SummaryOperation.DistinctCount,
			SummaryOperation.Correlation,
			SummaryOperation.Covariance,
			SummaryOperation.WeightedAvg,
			SummaryOperation.Median,
			SummaryOperation.Percentile,
			SummaryOperation.NthLargest,
			SummaryOperation.NthSmallest,
			SummaryOperation.Mode,
			SummaryOperation.NthMostFrequent,
			SummaryOperation.Percentage
		};

		// Token: 0x040001C6 RID: 454
		private static CrRunningTotalConditionEnum[] sm_eromRunningTotalConditions = new CrRunningTotalConditionEnum[]
		{
			default(CrRunningTotalConditionEnum),
			1,
			2,
			3
		};

		// Token: 0x040001C7 RID: 455
		private static RunningTotalCondition[] sm_dnetRunningTotalConditions = new RunningTotalCondition[]
		{
			RunningTotalCondition.NoCondition,
			RunningTotalCondition.OnChangeOfField,
			RunningTotalCondition.OnChangeOfGroup,
			RunningTotalCondition.OnFormula
		};
	}
}
