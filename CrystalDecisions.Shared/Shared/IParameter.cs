using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000D4 RID: 212
	[CLSCompliant(true)]
	public interface IParameter
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600024C RID: 588
		// (set) Token: 0x0600024D RID: 589
		string Name { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600024E RID: 590
		// (set) Token: 0x0600024F RID: 591
		string PromptText { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000250 RID: 592
		// (set) Token: 0x06000251 RID: 593
		string ReportName { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000252 RID: 594
		// (set) Token: 0x06000253 RID: 595
		string EditMask { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000254 RID: 596
		// (set) Token: 0x06000255 RID: 597
		bool AllowCustomValues { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000256 RID: 598
		// (set) Token: 0x06000257 RID: 599
		bool AllowMultipleValues { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000258 RID: 600
		// (set) Token: 0x06000259 RID: 601
		bool AllowNullValue { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600025A RID: 602
		// (set) Token: 0x0600025B RID: 603
		ParameterType ReportParameterType { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600025C RID: 604
		// (set) Token: 0x0600025D RID: 605
		ParameterValueKind ParameterValueType { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600025E RID: 606
		// (set) Token: 0x0600025F RID: 607
		DiscreteOrRangeKind PromptingType { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000260 RID: 608
		// (set) Token: 0x06000261 RID: 609
		DefaultValueDisplayType DefaultValueDisplayType { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000262 RID: 610
		// (set) Token: 0x06000263 RID: 611
		DefaultValueSortOrder DefaultValueSortOrder { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000264 RID: 612
		// (set) Token: 0x06000265 RID: 613
		DefaultValueSortMethod DefaultValueSortMethod { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000266 RID: 614
		// (set) Token: 0x06000267 RID: 615
		object MaximumValue { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000268 RID: 616
		// (set) Token: 0x06000269 RID: 617
		object MinimumValue { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600026A RID: 618
		// (set) Token: 0x0600026B RID: 619
		ParameterValues CurrentValues { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600026C RID: 620
		// (set) Token: 0x0600026D RID: 621
		ParameterValues DefaultValues { get; set; }
	}
}
