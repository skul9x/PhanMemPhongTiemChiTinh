using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000D3 RID: 211
	[CLSCompliant(true)]
	public interface IParameterField
	{
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000234 RID: 564
		string ParameterFieldName { get; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000235 RID: 565
		// (set) Token: 0x06000236 RID: 566
		string PromptText { get; set; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000237 RID: 567
		string ReportName { get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000238 RID: 568
		// (set) Token: 0x06000239 RID: 569
		string EditMask { get; set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600023A RID: 570
		bool HasCurrentValue { get; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600023B RID: 571
		// (set) Token: 0x0600023C RID: 572
		bool EnableAllowEditingDefaultValue { get; set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600023D RID: 573
		// (set) Token: 0x0600023E RID: 574
		bool EnableAllowMultipleValue { get; set; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600023F RID: 575
		bool EnableNullValue { get; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000240 RID: 576
		ParameterType ParameterType { get; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000241 RID: 577
		ParameterValueKind ParameterValueKind { get; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000242 RID: 578
		// (set) Token: 0x06000243 RID: 579
		DiscreteOrRangeKind DiscreteOrRangeKind { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000244 RID: 580
		// (set) Token: 0x06000245 RID: 581
		DefaultValueSortOrder DefaultValueSortOrder { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000246 RID: 582
		// (set) Token: 0x06000247 RID: 583
		DefaultValueSortMethod DefaultValueSortMethod { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000248 RID: 584
		object MaximumValue { get; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000249 RID: 585
		object MinimumValue { get; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600024A RID: 586
		ParameterValues CurrentValues { get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600024B RID: 587
		ParameterValues DefaultValues { get; }
	}
}
