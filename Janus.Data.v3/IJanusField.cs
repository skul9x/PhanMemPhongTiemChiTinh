using System;
using System.Collections;
using System.Drawing;

namespace Janus.Data
{
	// Token: 0x0200001A RID: 26
	public interface IJanusField
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000225 RID: 549
		// (set) Token: 0x06000226 RID: 550
		string Key { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000227 RID: 551
		// (set) Token: 0x06000228 RID: 552
		TypeCode DataTypeCode { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000229 RID: 553
		// (set) Token: 0x0600022A RID: 554
		bool CompareIgnoreCase { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600022B RID: 555
		// (set) Token: 0x0600022C RID: 556
		string DataMember { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600022D RID: 557
		// (set) Token: 0x0600022E RID: 558
		CompareTarget CompareTarget { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600022F RID: 559
		// (set) Token: 0x06000230 RID: 560
		bool MultipleValues { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000231 RID: 561
		IJanusTable Table { get; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000232 RID: 562
		// (set) Token: 0x06000233 RID: 563
		string MultipleValuesDataMember { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000234 RID: 564
		// (set) Token: 0x06000235 RID: 565
		string DisplayName { get; set; }

		// Token: 0x06000236 RID: 566
		Image GetDisplayImage();

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000237 RID: 567
		// (set) Token: 0x06000238 RID: 568
		ColumnBoundMode BoundMode { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000239 RID: 569
		// (set) Token: 0x0600023A RID: 570
		GroupInterval GroupInterval { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600023B RID: 571
		// (set) Token: 0x0600023C RID: 572
		IComparer SortComparer { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600023D RID: 573
		// (set) Token: 0x0600023E RID: 574
		FormatMode FormatMode { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600023F RID: 575
		// (set) Token: 0x06000240 RID: 576
		string FormatString { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000241 RID: 577
		// (set) Token: 0x06000242 RID: 578
		string NullText { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000243 RID: 579
		// (set) Token: 0x06000244 RID: 580
		string Mask { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000245 RID: 581
		// (set) Token: 0x06000246 RID: 582
		IComparer GroupComparer { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000247 RID: 583
		// (set) Token: 0x06000248 RID: 584
		string GroupEmptyString { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000249 RID: 585
		// (set) Token: 0x0600024A RID: 586
		string GroupFormatString { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600024B RID: 587
		// (set) Token: 0x0600024C RID: 588
		FormatMode GroupFormatMode { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600024D RID: 589
		// (set) Token: 0x0600024E RID: 590
		IJanusCustomGroup CustomGroup { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600024F RID: 591
		// (set) Token: 0x06000250 RID: 592
		FilterEditType FilterEditType { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000251 RID: 593
		FilterEditType DefaultFilterEditType { get; }

		// Token: 0x06000252 RID: 594
		IJanusValueItemCollection GetFilterValueList();

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000253 RID: 595
		IJanusValueItemCollection ValueList { get; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000254 RID: 596
		// (set) Token: 0x06000255 RID: 597
		bool HasValueList { get; set; }
	}
}
