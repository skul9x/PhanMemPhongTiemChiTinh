using System;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000133 RID: 307
	public sealed class WorksheetProtection
	{
		// Token: 0x06000A0D RID: 2573 RVA: 0x000409E4 File Offset: 0x0003F9E4
		internal WorksheetProtection()
		{
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x000409FC File Offset: 0x0003F9FC
		internal WorksheetProtection(WorksheetProtection A_0)
		{
			this.AllowDeletingColumns = A_0.AllowDeletingColumns;
			this.AllowDeletingRows = A_0.AllowDeletingRows;
			this.AllowEditingObjects = A_0.AllowEditingObjects;
			this.AllowEditingScenarios = A_0.AllowEditingScenarios;
			this.AllowFormattingCells = A_0.AllowFormattingCells;
			this.AllowFormattingColumns = A_0.AllowFormattingColumns;
			this.AllowFormattingRows = A_0.AllowFormattingRows;
			this.AllowInsertingColumns = A_0.AllowInsertingColumns;
			this.AllowInsertingHyperlinks = A_0.AllowInsertingHyperlinks;
			this.AllowInsertingRows = A_0.AllowInsertingRows;
			this.AllowSelectingLockedCells = A_0.AllowSelectingLockedCells;
			this.AllowSelectingUnlockedCells = A_0.AllowSelectingUnlockedCells;
			this.AllowSorting = A_0.AllowSorting;
			this.AllowUsingAutoFilter = A_0.AllowUsingAutoFilter;
			this.AllowUsingPivotTableReports = A_0.AllowUsingPivotTableReports;
			this.a = A_0.a;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x00040ADD File Offset: 0x0003FADD
		// (set) Token: 0x06000A10 RID: 2576 RVA: 0x00040AE5 File Offset: 0x0003FAE5
		public int PasswordHash
		{
			get
			{
				return (int)this.a;
			}
			set
			{
				if (value != (int)((ushort)value))
				{
					throw new ArgumentException("Password hash needs to be set to value of type ushort (property is of type int because ushort is not cls compliant).");
				}
				this.a = (ushort)value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x00040AFF File Offset: 0x0003FAFF
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x00040B07 File Offset: 0x0003FB07
		public bool AllowSelectingLockedCells
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x00040B10 File Offset: 0x0003FB10
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x00040B18 File Offset: 0x0003FB18
		public bool AllowSelectingUnlockedCells
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x00040B21 File Offset: 0x0003FB21
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x00040B29 File Offset: 0x0003FB29
		public bool AllowFormattingCells { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00040B32 File Offset: 0x0003FB32
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x00040B3A File Offset: 0x0003FB3A
		public bool AllowFormattingColumns { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00040B43 File Offset: 0x0003FB43
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x00040B4B File Offset: 0x0003FB4B
		public bool AllowFormattingRows { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00040B54 File Offset: 0x0003FB54
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x00040B5C File Offset: 0x0003FB5C
		public bool AllowInsertingColumns { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x00040B65 File Offset: 0x0003FB65
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x00040B6D File Offset: 0x0003FB6D
		public bool AllowInsertingRows { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x00040B76 File Offset: 0x0003FB76
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x00040B7E File Offset: 0x0003FB7E
		public bool AllowInsertingHyperlinks { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x00040B87 File Offset: 0x0003FB87
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x00040B8F File Offset: 0x0003FB8F
		public bool AllowDeletingColumns { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00040B98 File Offset: 0x0003FB98
		// (set) Token: 0x06000A24 RID: 2596 RVA: 0x00040BA0 File Offset: 0x0003FBA0
		public bool AllowDeletingRows { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x00040BA9 File Offset: 0x0003FBA9
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x00040BB1 File Offset: 0x0003FBB1
		public bool AllowSorting { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x00040BBA File Offset: 0x0003FBBA
		// (set) Token: 0x06000A28 RID: 2600 RVA: 0x00040BC2 File Offset: 0x0003FBC2
		public bool AllowUsingAutoFilter { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x00040BCB File Offset: 0x0003FBCB
		// (set) Token: 0x06000A2A RID: 2602 RVA: 0x00040BD3 File Offset: 0x0003FBD3
		public bool AllowUsingPivotTableReports { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x00040BDC File Offset: 0x0003FBDC
		// (set) Token: 0x06000A2C RID: 2604 RVA: 0x00040BE4 File Offset: 0x0003FBE4
		public bool AllowEditingObjects { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00040BED File Offset: 0x0003FBED
		// (set) Token: 0x06000A2E RID: 2606 RVA: 0x00040BF5 File Offset: 0x0003FBF5
		public bool AllowEditingScenarios { get; set; }

		// Token: 0x040006B9 RID: 1721
		private ushort a;

		// Token: 0x040006BA RID: 1722
		private bool b = true;

		// Token: 0x040006BB RID: 1723
		private bool c = true;

		// Token: 0x040006BC RID: 1724
		[CompilerGenerated]
		private bool d;

		// Token: 0x040006BD RID: 1725
		[CompilerGenerated]
		private bool e;

		// Token: 0x040006BE RID: 1726
		[CompilerGenerated]
		private bool f;

		// Token: 0x040006BF RID: 1727
		[CompilerGenerated]
		private bool g;

		// Token: 0x040006C0 RID: 1728
		[CompilerGenerated]
		private bool h;

		// Token: 0x040006C1 RID: 1729
		[CompilerGenerated]
		private bool i;

		// Token: 0x040006C2 RID: 1730
		[CompilerGenerated]
		private bool j;

		// Token: 0x040006C3 RID: 1731
		[CompilerGenerated]
		private bool k;

		// Token: 0x040006C4 RID: 1732
		[CompilerGenerated]
		private bool l;

		// Token: 0x040006C5 RID: 1733
		[CompilerGenerated]
		private bool m;

		// Token: 0x040006C6 RID: 1734
		[CompilerGenerated]
		private bool n;

		// Token: 0x040006C7 RID: 1735
		[CompilerGenerated]
		private bool o;

		// Token: 0x040006C8 RID: 1736
		[CompilerGenerated]
		private bool p;
	}
}
