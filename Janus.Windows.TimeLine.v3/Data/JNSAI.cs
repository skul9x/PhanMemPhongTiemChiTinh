using System;
using System.ComponentModel;
using Janus.Data;

namespace Janus.Windows.TimeLine.Data
{
	// Token: 0x0200002F RID: 47
	internal class JNSAI
	{
		// Token: 0x060005D6 RID: 1494 RVA: 0x00027668 File Offset: 0x00025868
		internal static SortOrder a(SortOrder A_0)
		{
			switch (A_0)
			{
			case SortOrder.Ascending:
				return SortOrder.Ascending;
			case SortOrder.Descending:
				return SortOrder.Descending;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00027690 File Offset: 0x00025890
		internal static SortOrder a(SortOrder A_0)
		{
			switch (A_0)
			{
			case SortOrder.Ascending:
				return SortOrder.Ascending;
			case SortOrder.Descending:
				return SortOrder.Descending;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000276B8 File Offset: 0x000258B8
		internal static FormatMode a(FormatMode A_0)
		{
			switch (A_0)
			{
			case FormatMode.UseDefault:
				return FormatMode.UseDefault;
			case FormatMode.UseIFormattable:
				return FormatMode.UseIFormattable;
			case FormatMode.UseStringFormat:
			case FormatMode.UseInputMask:
				return FormatMode.UseStringFormat;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x000276EC File Offset: 0x000258EC
		internal static FormatMode a(FormatMode A_0)
		{
			switch (A_0)
			{
			case FormatMode.UseDefault:
				return FormatMode.UseDefault;
			case FormatMode.UseIFormattable:
				return FormatMode.UseIFormattable;
			case FormatMode.UseStringFormat:
				return FormatMode.UseStringFormat;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0002771C File Offset: 0x0002591C
		internal static GroupInterval a(GroupInterval A_0)
		{
			switch (A_0)
			{
			case GroupInterval.Default:
				return GroupInterval.Default;
			case GroupInterval.Value:
				return GroupInterval.Value;
			case GroupInterval.Text:
				return GroupInterval.Text;
			case GroupInterval.Alphabetical:
				return GroupInterval.Alphabetical;
			case GroupInterval.Date:
				return GroupInterval.Date;
			case GroupInterval.Month:
				return GroupInterval.Month;
			case GroupInterval.Quarter:
				return GroupInterval.Quarter;
			case GroupInterval.Year:
				return GroupInterval.Year;
			case GroupInterval.Hour:
				return GroupInterval.Hour;
			case GroupInterval.Minute:
				return GroupInterval.Minute;
			case GroupInterval.Second:
				return GroupInterval.Second;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0002777C File Offset: 0x0002597C
		internal static GroupInterval a(GroupInterval A_0)
		{
			switch (A_0)
			{
			case GroupInterval.Default:
				return GroupInterval.Default;
			case GroupInterval.Value:
				return GroupInterval.Value;
			case GroupInterval.Text:
				return GroupInterval.Text;
			case GroupInterval.Alphabetical:
				return GroupInterval.Alphabetical;
			case GroupInterval.Date:
				return GroupInterval.Date;
			case GroupInterval.Month:
				return GroupInterval.Month;
			case GroupInterval.Quarter:
				return GroupInterval.Quarter;
			case GroupInterval.Year:
				return GroupInterval.Year;
			case GroupInterval.Hour:
				return GroupInterval.Hour;
			case GroupInterval.Minute:
				return GroupInterval.Minute;
			case GroupInterval.Second:
				return GroupInterval.Second;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x000277DC File Offset: 0x000259DC
		internal static ConditionOperator a(ConditionOperator A_0)
		{
			switch (A_0)
			{
			case ConditionOperator.Equal:
				return ConditionOperator.Equal;
			case ConditionOperator.NotEqual:
				return ConditionOperator.NotEqual;
			case ConditionOperator.GreaterThan:
				return ConditionOperator.GreaterThan;
			case ConditionOperator.LessThan:
				return ConditionOperator.LessThan;
			case ConditionOperator.GreaterThanOrEqualTo:
				return ConditionOperator.GreaterThanOrEqualTo;
			case ConditionOperator.LessThanOrEqualTo:
				return ConditionOperator.LessThanOrEqualTo;
			case ConditionOperator.Between:
				return ConditionOperator.Between;
			case ConditionOperator.NotBetween:
				return ConditionOperator.NotBetween;
			case ConditionOperator.Contains:
				return ConditionOperator.Contains;
			case ConditionOperator.NotContains:
				return ConditionOperator.NotContains;
			case ConditionOperator.BeginsWith:
				return ConditionOperator.BeginsWith;
			case ConditionOperator.EndsWith:
				return ConditionOperator.EndsWith;
			case ConditionOperator.IsNull:
				return ConditionOperator.IsNull;
			case ConditionOperator.NotIsNull:
				return ConditionOperator.NotIsNull;
			case ConditionOperator.IsEmpty:
				return ConditionOperator.IsEmpty;
			case ConditionOperator.NotIsEmpty:
				return ConditionOperator.NotIsEmpty;
			case ConditionOperator.In:
				return ConditionOperator.In;
			case ConditionOperator.NotIn:
				return ConditionOperator.NotIn;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x00027870 File Offset: 0x00025A70
		internal static ConditionOperator a(ConditionOperator A_0)
		{
			switch (A_0)
			{
			case ConditionOperator.Equal:
				return ConditionOperator.Equal;
			case ConditionOperator.NotEqual:
				return ConditionOperator.NotEqual;
			case ConditionOperator.GreaterThan:
				return ConditionOperator.GreaterThan;
			case ConditionOperator.LessThan:
				return ConditionOperator.LessThan;
			case ConditionOperator.GreaterThanOrEqualTo:
				return ConditionOperator.GreaterThanOrEqualTo;
			case ConditionOperator.LessThanOrEqualTo:
				return ConditionOperator.LessThanOrEqualTo;
			case ConditionOperator.Between:
				return ConditionOperator.Between;
			case ConditionOperator.NotBetween:
				return ConditionOperator.NotBetween;
			case ConditionOperator.Contains:
				return ConditionOperator.Contains;
			case ConditionOperator.NotContains:
				return ConditionOperator.NotContains;
			case ConditionOperator.BeginsWith:
				return ConditionOperator.BeginsWith;
			case ConditionOperator.EndsWith:
				return ConditionOperator.EndsWith;
			case ConditionOperator.IsNull:
				return ConditionOperator.IsNull;
			case ConditionOperator.NotIsNull:
				return ConditionOperator.NotIsNull;
			case ConditionOperator.IsEmpty:
				return ConditionOperator.IsEmpty;
			case ConditionOperator.NotIsEmpty:
				return ConditionOperator.NotIsEmpty;
			case ConditionOperator.In:
				return ConditionOperator.In;
			case ConditionOperator.NotIn:
				return ConditionOperator.NotIn;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00027904 File Offset: 0x00025B04
		internal static LogicalOperator a(LogicalOperator A_0)
		{
			switch (A_0)
			{
			case LogicalOperator.None:
				return LogicalOperator.None;
			case LogicalOperator.And:
				return LogicalOperator.And;
			case LogicalOperator.Or:
				return LogicalOperator.Or;
			case LogicalOperator.Xor:
				return LogicalOperator.Xor;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00027938 File Offset: 0x00025B38
		internal static LogicalOperator a(LogicalOperator A_0)
		{
			switch (A_0)
			{
			case LogicalOperator.None:
				return LogicalOperator.None;
			case LogicalOperator.And:
				return LogicalOperator.And;
			case LogicalOperator.Or:
				return LogicalOperator.Or;
			case LogicalOperator.Xor:
				return LogicalOperator.Xor;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0002796C File Offset: 0x00025B6C
		internal static AggregateFunction a(AggregateFunction A_0)
		{
			switch (A_0)
			{
			case AggregateFunction.None:
				return AggregateFunction.None;
			case AggregateFunction.Count:
				return AggregateFunction.Count;
			case AggregateFunction.Sum:
				return AggregateFunction.Sum;
			case AggregateFunction.Average:
				return AggregateFunction.Average;
			case AggregateFunction.Min:
				return AggregateFunction.Min;
			case AggregateFunction.Max:
				return AggregateFunction.Max;
			case AggregateFunction.StdDeviation:
				return AggregateFunction.StdDeviation;
			case AggregateFunction.ValueCount:
				return AggregateFunction.ValueCount;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x000279B8 File Offset: 0x00025BB8
		internal static AggregateFunction a(AggregateFunction A_0)
		{
			switch (A_0)
			{
			case AggregateFunction.None:
				return AggregateFunction.None;
			case AggregateFunction.Count:
				return AggregateFunction.Count;
			case AggregateFunction.Sum:
				return AggregateFunction.Sum;
			case AggregateFunction.Average:
				return AggregateFunction.Average;
			case AggregateFunction.Min:
				return AggregateFunction.Min;
			case AggregateFunction.Max:
				return AggregateFunction.Max;
			case AggregateFunction.StdDeviation:
				return AggregateFunction.StdDeviation;
			case AggregateFunction.ValueCount:
				return AggregateFunction.ValueCount;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00027A04 File Offset: 0x00025C04
		internal static FieldCompareTarget a(CompareTarget A_0)
		{
			switch (A_0)
			{
			case CompareTarget.Value:
				return FieldCompareTarget.Value;
			case CompareTarget.Text:
				return FieldCompareTarget.Text;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00027A2C File Offset: 0x00025C2C
		internal static CompareTarget a(FieldCompareTarget A_0)
		{
			switch (A_0)
			{
			case FieldCompareTarget.Value:
				return CompareTarget.Value;
			case FieldCompareTarget.Text:
				return CompareTarget.Text;
			default:
				throw new InvalidEnumArgumentException();
			}
		}
	}
}
