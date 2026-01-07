using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200012A RID: 298
	public sealed class ExcelViewOptions
	{
		// Token: 0x060009C4 RID: 2500 RVA: 0x00040442 File Offset: 0x0003F442
		internal ExcelViewOptions(ExcelWorksheet A_0)
		{
			this.a = A_0;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00040451 File Offset: 0x0003F451
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x0004045E File Offset: 0x0003F45E
		public int FirstVisibleRow
		{
			get
			{
				return this.a.j;
			}
			set
			{
				this.a.j = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x0004046C File Offset: 0x0003F46C
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00040479 File Offset: 0x0003F479
		public int FirstVisibleColumn
		{
			get
			{
				return this.a.k;
			}
			set
			{
				this.a.k = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00040487 File Offset: 0x0003F487
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x00040494 File Offset: 0x0003F494
		public int Zoom
		{
			get
			{
				return this.a.m;
			}
			set
			{
				if (value < 10 || value > 400)
				{
					throw new ArgumentOutOfRangeException("value", value, "Zoom must be in range from 10 to 400.");
				}
				this.a.m = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x000404C5 File Offset: 0x0003F4C5
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x000404D2 File Offset: 0x0003F4D2
		public int PageBreakViewZoom
		{
			get
			{
				return this.a.l;
			}
			set
			{
				if (value < 10 || value > 400)
				{
					throw new ArgumentOutOfRangeException("value", value, "PageBreakViewZoom must be in range from 10 to 400.");
				}
				this.a.l = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x00040503 File Offset: 0x0003F503
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x00040511 File Offset: 0x0003F511
		public bool ShowFormulas
		{
			get
			{
				return this.a.a(WorksheetWindowOptions.ShowFormulas);
			}
			set
			{
				this.a.a(value, WorksheetWindowOptions.ShowFormulas);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x00040520 File Offset: 0x0003F520
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x0004052E File Offset: 0x0003F52E
		public bool ShowGridLines
		{
			get
			{
				return this.a.a(WorksheetWindowOptions.ShowGridLines);
			}
			set
			{
				this.a.a(value, WorksheetWindowOptions.ShowGridLines);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x0004053D File Offset: 0x0003F53D
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x0004054B File Offset: 0x0003F54B
		public bool ShowSheetHeaders
		{
			get
			{
				return this.a.a(WorksheetWindowOptions.ShowSheetHeaders);
			}
			set
			{
				this.a.a(value, WorksheetWindowOptions.ShowSheetHeaders);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x0004055A File Offset: 0x0003F55A
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00040569 File Offset: 0x0003F569
		public bool ShowZeroValues
		{
			get
			{
				return this.a.a(WorksheetWindowOptions.ShowZeroValues);
			}
			set
			{
				this.a.a(value, WorksheetWindowOptions.ShowZeroValues);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00040579 File Offset: 0x0003F579
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x00040588 File Offset: 0x0003F588
		public bool ShowColumnsFromRightToLeft
		{
			get
			{
				return this.a.a(WorksheetWindowOptions.ColumnsFromRightToLeft);
			}
			set
			{
				this.a.a(value, WorksheetWindowOptions.ColumnsFromRightToLeft);
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00040598 File Offset: 0x0003F598
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x000405AA File Offset: 0x0003F5AA
		public bool ShowOutlineSymbols
		{
			get
			{
				return this.a.a(WorksheetWindowOptions.ShowOutlineSymbols);
			}
			set
			{
				this.a.a(value, WorksheetWindowOptions.ShowOutlineSymbols);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x000405BD File Offset: 0x0003F5BD
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x000405CF File Offset: 0x0003F5CF
		public bool ShowInPageBreakPreview
		{
			get
			{
				return this.a.a(WorksheetWindowOptions.ShowInPageBreakPreview);
			}
			set
			{
				this.a.a(value, WorksheetWindowOptions.ShowInPageBreakPreview);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x000405E2 File Offset: 0x0003F5E2
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x000405F1 File Offset: 0x0003F5F1
		public bool OutlineRowButtonsBelow
		{
			get
			{
				return this.a.a(fa.d);
			}
			set
			{
				this.a.a(value, fa.d);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00040601 File Offset: 0x0003F601
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x00040613 File Offset: 0x0003F613
		public bool OutlineColumnButtonsRight
		{
			get
			{
				return this.a.a(fa.e);
			}
			set
			{
				this.a.a(value, fa.e);
			}
		}

		// Token: 0x0400068D RID: 1677
		private ExcelWorksheet a;
	}
}
