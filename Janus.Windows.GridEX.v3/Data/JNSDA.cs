using System;
using System.ComponentModel;
using Janus.Data;

namespace Janus.Windows.GridEX.Data
{
	// Token: 0x02000080 RID: 128
	internal class JNSDA
	{
		// Token: 0x0600118D RID: 4493 RVA: 0x0006F770 File Offset: 0x0006D970
		internal static CustomGroupType a(CustomGroupType A_0)
		{
			switch (A_0)
			{
			case CustomGroupType.ConditionalGroupRows:
				return CustomGroupType.ConditionalGroupRows;
			case CustomGroupType.CompositeColumns:
				return CustomGroupType.CompositeColumns;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x0006F798 File Offset: 0x0006D998
		internal static CustomGroupType a(CustomGroupType A_0)
		{
			switch (A_0)
			{
			case CustomGroupType.ConditionalGroupRows:
				return CustomGroupType.ConditionalGroupRows;
			case CustomGroupType.CompositeColumns:
				return CustomGroupType.CompositeColumns;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x0006F7C0 File Offset: 0x0006D9C0
		internal static RowCheckState a(CheckedState A_0)
		{
			switch (A_0)
			{
			case CheckedState.Checked:
				return RowCheckState.Checked;
			case CheckedState.Unchecked:
				return RowCheckState.Unchecked;
			case CheckedState.Mixed:
				return RowCheckState.Mixed;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x0006F7F0 File Offset: 0x0006D9F0
		internal static CheckedState a(RowCheckState A_0)
		{
			switch (A_0)
			{
			case RowCheckState.Checked:
				return CheckedState.Checked;
			case RowCheckState.Unchecked:
				return CheckedState.Unchecked;
			case RowCheckState.Mixed:
				return CheckedState.Mixed;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x0006F820 File Offset: 0x0006DA20
		internal static RowCheckStateBehavior a(CheckedBehavior A_0)
		{
			switch (A_0)
			{
			case CheckedBehavior.CheckIndividualRows:
				return RowCheckStateBehavior.CheckIndividualRows;
			case CheckedBehavior.CheckChildRows:
				return RowCheckStateBehavior.CheckStateDependsOnChild;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x0006F848 File Offset: 0x0006DA48
		internal static CheckedBehavior a(RowCheckStateBehavior A_0)
		{
			switch (A_0)
			{
			case RowCheckStateBehavior.CheckIndividualRows:
				return CheckedBehavior.CheckIndividualRows;
			case RowCheckStateBehavior.CheckStateDependsOnChild:
				return CheckedBehavior.CheckChildRows;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x0006F870 File Offset: 0x0006DA70
		internal static BoundMode a(BoundMode A_0)
		{
			switch (A_0)
			{
			case BoundMode.Bound:
				return BoundMode.Bound;
			case BoundMode.Unbound:
				return BoundMode.Unbound;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x0006F898 File Offset: 0x0006DA98
		internal static BoundMode a(BoundMode A_0)
		{
			switch (A_0)
			{
			case BoundMode.Bound:
				return BoundMode.Bound;
			case BoundMode.Unbound:
				return BoundMode.Unbound;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x0006F8C0 File Offset: 0x0006DAC0
		internal static ColumnBoundMode a(ColumnBoundMode A_0)
		{
			switch (A_0)
			{
			case ColumnBoundMode.Bound:
				return ColumnBoundMode.Bound;
			case ColumnBoundMode.UnboundFetch:
				return ColumnBoundMode.UnboundFetch;
			case ColumnBoundMode.UnboundKeepValues:
				return ColumnBoundMode.Unbound;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x0006F8F0 File Offset: 0x0006DAF0
		internal static ColumnBoundMode a(ColumnBoundMode A_0)
		{
			switch (A_0)
			{
			case ColumnBoundMode.Bound:
				return ColumnBoundMode.Bound;
			case ColumnBoundMode.UnboundFetch:
				return ColumnBoundMode.UnboundFetch;
			case ColumnBoundMode.Unbound:
				return ColumnBoundMode.UnboundKeepValues;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0006F920 File Offset: 0x0006DB20
		internal static ColumnCompareTarget a(CompareTarget A_0)
		{
			switch (A_0)
			{
			case CompareTarget.Value:
				return ColumnCompareTarget.Value;
			case CompareTarget.Text:
				return ColumnCompareTarget.Text;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x0006F948 File Offset: 0x0006DB48
		internal static CompareTarget a(ColumnCompareTarget A_0)
		{
			switch (A_0)
			{
			case ColumnCompareTarget.Value:
				return CompareTarget.Value;
			case ColumnCompareTarget.Text:
				return CompareTarget.Text;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x0006F970 File Offset: 0x0006DB70
		internal static InheritableBoolean a(InheritableBoolean A_0)
		{
			switch (A_0)
			{
			case InheritableBoolean.True:
				return InheritableBoolean.True;
			case InheritableBoolean.False:
				return InheritableBoolean.False;
			default:
				return InheritableBoolean.Default;
			}
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0006F998 File Offset: 0x0006DB98
		internal static InheritableBoolean a(InheritableBoolean A_0)
		{
			switch (A_0)
			{
			case InheritableBoolean.True:
				return InheritableBoolean.True;
			case InheritableBoolean.False:
				return InheritableBoolean.False;
			default:
				return InheritableBoolean.Default;
			}
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0006F9C0 File Offset: 0x0006DBC0
		internal static GroupTotals a(GroupTotals A_0)
		{
			switch (A_0)
			{
			case GroupTotals.Never:
				return GroupTotals.Never;
			case GroupTotals.Always:
				return GroupTotals.Always;
			case GroupTotals.ExpandedRow:
				return GroupTotals.ExpandedGroup;
			default:
				return GroupTotals.Default;
			}
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0006F9EC File Offset: 0x0006DBEC
		internal static GroupTotals a(GroupTotals A_0)
		{
			switch (A_0)
			{
			case GroupTotals.Never:
				return GroupTotals.Never;
			case GroupTotals.Always:
				return GroupTotals.Always;
			case GroupTotals.ExpandedGroup:
				return GroupTotals.ExpandedRow;
			default:
				return GroupTotals.Default;
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x0006FA18 File Offset: 0x0006DC18
		internal static NewRowPosition a(NewRowPosition A_0)
		{
			switch (A_0)
			{
			case NewRowPosition.TopRow:
				return NewRowPosition.TopRow;
			case NewRowPosition.BottomRow:
				return NewRowPosition.BottomRow;
			default:
				return NewRowPosition.Default;
			}
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0006FA40 File Offset: 0x0006DC40
		internal static NewRowPosition a(NewRowPosition A_0)
		{
			switch (A_0)
			{
			case NewRowPosition.TopRow:
				return NewRowPosition.TopRow;
			case NewRowPosition.BottomRow:
				return NewRowPosition.BottomRow;
			default:
				return NewRowPosition.Default;
			}
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x0006FA68 File Offset: 0x0006DC68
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

		// Token: 0x060011A0 RID: 4512 RVA: 0x0006FA90 File Offset: 0x0006DC90
		internal static SortOrder a(SortOrder A_0)
		{
			switch (A_0)
			{
			case SortOrder.Ascending:
				return SortOrder.Ascending;
			case SortOrder.Descending:
				return SortOrder.Descending;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0006FABC File Offset: 0x0006DCBC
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

		// Token: 0x060011A2 RID: 4514 RVA: 0x0006FB50 File Offset: 0x0006DD50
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
				throw new NotImplementedException();
			}
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0006FBE4 File Offset: 0x0006DDE4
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
				throw new NotImplementedException();
			}
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0006FC18 File Offset: 0x0006DE18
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
				throw new NotImplementedException();
			}
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x0006FC4C File Offset: 0x0006DE4C
		internal static bool a(InheritableBoolean A_0, bool A_1)
		{
			switch (A_0)
			{
			case InheritableBoolean.True:
				return true;
			case InheritableBoolean.False:
				return false;
			default:
				return A_1;
			}
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x0006FC72 File Offset: 0x0006DE72
		internal static InheritableBoolean a(bool A_0)
		{
			if (A_0)
			{
				return InheritableBoolean.True;
			}
			return InheritableBoolean.False;
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0006FC7C File Offset: 0x0006DE7C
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

		// Token: 0x060011A8 RID: 4520 RVA: 0x0006FCC8 File Offset: 0x0006DEC8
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

		// Token: 0x060011A9 RID: 4521 RVA: 0x0006FD14 File Offset: 0x0006DF14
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
			case GroupInterval.OutlookDates:
				return GroupInterval.OutlookDates;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011AA RID: 4522 RVA: 0x0006FD7C File Offset: 0x0006DF7C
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
			case GroupInterval.OutlookDates:
				return GroupInterval.OutlookDates;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011AB RID: 4523 RVA: 0x0006FDE4 File Offset: 0x0006DFE4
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
			case FormatMode.UseInputMask:
				return FormatMode.UseInputMask;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011AC RID: 4524 RVA: 0x0006FE18 File Offset: 0x0006E018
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
			case FormatMode.UseInputMask:
				return FormatMode.UseInputMask;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011AD RID: 4525 RVA: 0x0006FE4C File Offset: 0x0006E04C
		internal static GroupMode a(GroupMode A_0)
		{
			switch (A_0)
			{
			case GroupMode.Default:
				return GroupMode.Default;
			case GroupMode.Expanded:
				return GroupMode.Expanded;
			case GroupMode.Collapsed:
				return GroupMode.Collapsed;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011AE RID: 4526 RVA: 0x0006FE7C File Offset: 0x0006E07C
		internal static GroupMode a(GroupMode A_0)
		{
			switch (A_0)
			{
			case GroupMode.Default:
				return GroupMode.Default;
			case GroupMode.Expanded:
				return GroupMode.Expanded;
			case GroupMode.Collapsed:
				return GroupMode.Collapsed;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011AF RID: 4527 RVA: 0x0006FEAC File Offset: 0x0006E0AC
		internal static SelfReferencingAggregationMode a(SelfReferencingAggregationMode A_0)
		{
			switch (A_0)
			{
			case SelfReferencingAggregationMode.AllRows:
				return SelfReferencingAggregationMode.AllRows;
			case SelfReferencingAggregationMode.RootRows:
				return SelfReferencingAggregationMode.RootRows;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x0006FED4 File Offset: 0x0006E0D4
		internal static SelfReferencingAggregationMode a(SelfReferencingAggregationMode A_0)
		{
			switch (A_0)
			{
			case SelfReferencingAggregationMode.AllRows:
				return SelfReferencingAggregationMode.AllRows;
			case SelfReferencingAggregationMode.RootRows:
				return SelfReferencingAggregationMode.RootRows;
			default:
				throw new NotImplementedException();
			}
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x0006FEFC File Offset: 0x0006E0FC
		internal static HierarchicalGroupMode a(HierarchicalGroupMode A_0)
		{
			switch (A_0)
			{
			case HierarchicalGroupMode.ParentRows:
				return HierarchicalGroupMode.ParentRows;
			case HierarchicalGroupMode.AllRows:
				return HierarchicalGroupMode.AllRows;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0006FF24 File Offset: 0x0006E124
		internal static HierarchicalGroupMode a(HierarchicalGroupMode A_0)
		{
			switch (A_0)
			{
			case HierarchicalGroupMode.ParentRows:
				return HierarchicalGroupMode.ParentRows;
			case HierarchicalGroupMode.AllRows:
				return HierarchicalGroupMode.AllRows;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x0006FF4C File Offset: 0x0006E14C
		internal static HierarchicalMode a(HierarchicalMode A_0)
		{
			switch (A_0)
			{
			case HierarchicalMode.UseChildTables:
				return HierarchicalMode.UseChildTables;
			case HierarchicalMode.SelfReferencing:
				return HierarchicalMode.SelfReferencing;
			case HierarchicalMode.SelfReferencingChildList:
				return HierarchicalMode.SelfReferencingChildList;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0006FF7C File Offset: 0x0006E17C
		internal static HierarchicalMode a(HierarchicalMode A_0)
		{
			switch (A_0)
			{
			case HierarchicalMode.UseChildTables:
				return HierarchicalMode.UseChildTables;
			case HierarchicalMode.SelfReferencing:
				return HierarchicalMode.SelfReferencing;
			case HierarchicalMode.SelfReferencingChildList:
				return HierarchicalMode.SelfReferencingChildList;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0006FFAC File Offset: 0x0006E1AC
		internal static ParentRootMode a(ParentRootMode A_0)
		{
			switch (A_0)
			{
			case ParentRootMode.NullValue:
				return ParentRootMode.NullValue;
			case ParentRootMode.SelfReferencingNode:
				return ParentRootMode.SelfReferencingNode;
			case ParentRootMode.UseParentRootValue:
				return ParentRootMode.UseParentRootValue;
			default:
				throw new InvalidEnumArgumentException();
			}
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0006FFDC File Offset: 0x0006E1DC
		internal static ParentRootMode a(ParentRootMode A_0)
		{
			switch (A_0)
			{
			case ParentRootMode.NullValue:
				return ParentRootMode.NullValue;
			case ParentRootMode.SelfReferencingNode:
				return ParentRootMode.SelfReferencingNode;
			case ParentRootMode.UseParentRootValue:
				return ParentRootMode.UseParentRootValue;
			default:
				throw new InvalidEnumArgumentException();
			}
		}
	}
}
