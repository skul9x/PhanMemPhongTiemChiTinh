using System;
using System.Runtime.CompilerServices;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000129 RID: 297
	public sealed class ExcelPrintOptions
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0003FCDD File Offset: 0x0003ECDD
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x0003FCE5 File Offset: 0x0003ECE5
		public bool VerticalCentered { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0003FCEE File Offset: 0x0003ECEE
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x0003FCF6 File Offset: 0x0003ECF6
		public bool HorizontalCentered { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0003FCFF File Offset: 0x0003ECFF
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0003FD07 File Offset: 0x0003ED07
		public bool PrintHeadings { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0003FD10 File Offset: 0x0003ED10
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0003FD18 File Offset: 0x0003ED18
		public bool PrintGridlines { get; set; }

		// Token: 0x06000994 RID: 2452 RVA: 0x0003FD24 File Offset: 0x0003ED24
		internal ExcelPrintOptions()
		{
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x0003FDB0 File Offset: 0x0003EDB0
		internal ExcelPrintOptions(ExcelPrintOptions A_0)
		{
			this.a = A_0.a;
			this.b = A_0.b;
			this.c = A_0.c;
			this.d = A_0.d;
			this.e = A_0.e;
			this.f = A_0.f;
			this.g = A_0.g;
			this.h = A_0.h;
			this.i = A_0.i;
			this.j = A_0.j;
			this.k = A_0.k;
			this.l = A_0.l;
			this.m = A_0.m;
			this.n = A_0.n;
			this.o = A_0.o;
			this.PrintGridlines = A_0.PrintGridlines;
			this.PrintHeadings = A_0.PrintHeadings;
			this.VerticalCentered = A_0.VerticalCentered;
			this.HorizontalCentered = A_0.HorizontalCentered;
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0003FF1E File Offset: 0x0003EF1E
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x0003FF28 File Offset: 0x0003EF28
		public int AutomaticPageBreakScalingFactor
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value < 10 || value > 400)
				{
					throw new ArgumentOutOfRangeException("value", value, "AutomaticPageBreakScalingFactor must be in range from 10 to 400.");
				}
				this.c = value;
				this.a = (dd)cj.a((ushort)this.a, 4, false);
				this.FitToPage = false;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0003FF79 File Offset: 0x0003EF79
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x0003FF81 File Offset: 0x0003EF81
		public bool FitToPage
		{
			get
			{
				return this.p;
			}
			set
			{
				this.p = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0003FF8A File Offset: 0x0003EF8A
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0003FF92 File Offset: 0x0003EF92
		public int PaperSize
		{
			get
			{
				return (int)this.b;
			}
			set
			{
				this.b = (ushort)value;
				this.a = (dd)cj.a((ushort)this.a, 4, false);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0003FFAF File Offset: 0x0003EFAF
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x0003FFB7 File Offset: 0x0003EFB7
		public int StartPageNumber
		{
			get
			{
				return (int)this.d;
			}
			set
			{
				this.d = (ushort)value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0003FFC1 File Offset: 0x0003EFC1
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x0003FFC9 File Offset: 0x0003EFC9
		public int FitWorksheetWidthToPages
		{
			get
			{
				return (int)this.e;
			}
			set
			{
				this.e = (ushort)value;
				this.FitToPage = true;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0003FFDA File Offset: 0x0003EFDA
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0003FFE2 File Offset: 0x0003EFE2
		public int FitWorksheetHeightToPages
		{
			get
			{
				return (int)this.f;
			}
			set
			{
				this.f = (ushort)value;
				this.FitToPage = true;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0003FFF3 File Offset: 0x0003EFF3
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00040001 File Offset: 0x0003F001
		public bool PrintPagesInRows
		{
			get
			{
				return cj.a((ushort)this.a, 1);
			}
			set
			{
				this.a = (dd)cj.a((ushort)this.a, 1, value);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00040016 File Offset: 0x0003F016
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00040024 File Offset: 0x0003F024
		public bool Portrait
		{
			get
			{
				return cj.a((ushort)this.a, 2);
			}
			set
			{
				this.a = (dd)cj.a((ushort)this.a, 2, value);
				this.a = (dd)cj.a((ushort)this.a, 4, false);
				this.a = (dd)cj.a((ushort)this.a, 64, false);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00040060 File Offset: 0x0003F060
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x0004006E File Offset: 0x0003F06E
		public bool PrintBlackWhite
		{
			get
			{
				return cj.a((ushort)this.a, 8);
			}
			set
			{
				this.a = (dd)cj.a((ushort)this.a, 8, value);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00040083 File Offset: 0x0003F083
		// (set) Token: 0x060009A9 RID: 2473 RVA: 0x00040092 File Offset: 0x0003F092
		public bool DraftQuality
		{
			get
			{
				return cj.a((ushort)this.a, 16);
			}
			set
			{
				this.a = (dd)cj.a((ushort)this.a, 16, value);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060009AA RID: 2474 RVA: 0x000400A8 File Offset: 0x0003F0A8
		// (set) Token: 0x060009AB RID: 2475 RVA: 0x000400B7 File Offset: 0x0003F0B7
		public bool PrintCellNotes
		{
			get
			{
				return cj.a((ushort)this.a, 32);
			}
			set
			{
				this.a = (dd)cj.a((ushort)this.a, 32, value);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060009AC RID: 2476 RVA: 0x000400CD File Offset: 0x0003F0CD
		// (set) Token: 0x060009AD RID: 2477 RVA: 0x000400DF File Offset: 0x0003F0DF
		public bool UseStartPageNumber
		{
			get
			{
				return cj.a((ushort)this.a, 128);
			}
			set
			{
				this.a = (dd)cj.a((ushort)this.a, 128, value);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x000400F8 File Offset: 0x0003F0F8
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x0004010A File Offset: 0x0003F10A
		public bool PrintNotesSheetEnd
		{
			get
			{
				return cj.a((ushort)this.a, 512);
			}
			set
			{
				this.a = (dd)cj.a((ushort)this.a, 512, value);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00040123 File Offset: 0x0003F123
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0004012B File Offset: 0x0003F12B
		public int PrintResolution
		{
			get
			{
				return (int)this.g;
			}
			set
			{
				this.g = (ushort)value;
				this.a = (dd)cj.a((ushort)this.a, 4, false);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00040148 File Offset: 0x0003F148
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x00040150 File Offset: 0x0003F150
		public int VerticalPrintResolution
		{
			get
			{
				return (int)this.h;
			}
			set
			{
				this.h = (ushort)value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0004015A File Offset: 0x0003F15A
		// (set) Token: 0x060009B5 RID: 2485 RVA: 0x00040162 File Offset: 0x0003F162
		public double HeaderMargin
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x0004016B File Offset: 0x0003F16B
		// (set) Token: 0x060009B7 RID: 2487 RVA: 0x00040173 File Offset: 0x0003F173
		public double FooterMargin
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0004017C File Offset: 0x0003F17C
		// (set) Token: 0x060009B9 RID: 2489 RVA: 0x00040184 File Offset: 0x0003F184
		public double TopMargin
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0004018D File Offset: 0x0003F18D
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x00040195 File Offset: 0x0003F195
		public double BottomMargin
		{
			get
			{
				return this.m;
			}
			set
			{
				this.m = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0004019E File Offset: 0x0003F19E
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x000401A6 File Offset: 0x0003F1A6
		public double LeftMargin
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x000401AF File Offset: 0x0003F1AF
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x000401B7 File Offset: 0x0003F1B7
		public double RightMargin
		{
			get
			{
				return this.o;
			}
			set
			{
				this.o = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x000401C0 File Offset: 0x0003F1C0
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x000401C8 File Offset: 0x0003F1C8
		public int NumberOfCopies
		{
			get
			{
				return (int)this.k;
			}
			set
			{
				this.k = (ushort)value;
				this.a = (dd)cj.a((ushort)this.a, 4, false);
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x000401E8 File Offset: 0x0003F1E8
		public override int GetHashCode()
		{
			return this.m.GetHashCode() ^ this.p.GetHashCode() ^ this.f.GetHashCode() ^ this.e.GetHashCode() ^ this.j.GetHashCode() ^ this.i.GetHashCode() ^ this.n.GetHashCode() ^ this.k.GetHashCode() ^ this.b.GetHashCode() ^ this.g.GetHashCode() ^ this.o.GetHashCode() ^ this.c ^ this.a.GetHashCode() ^ this.d.GetHashCode() ^ this.l.GetHashCode() ^ this.h.GetHashCode() ^ this.PrintGridlines.GetHashCode() ^ this.PrintHeadings.GetHashCode() ^ this.VerticalCentered.GetHashCode() ^ this.HorizontalCentered.GetHashCode();
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x000402F0 File Offset: 0x0003F2F0
		public override bool Equals(object obj)
		{
			ExcelPrintOptions excelPrintOptions = obj as ExcelPrintOptions;
			return obj != null && this.m == excelPrintOptions.m && this.p == excelPrintOptions.p && this.f == excelPrintOptions.f && this.e == excelPrintOptions.e && this.j == excelPrintOptions.j && this.i == excelPrintOptions.i && this.n == excelPrintOptions.n && this.k == excelPrintOptions.k && this.b == excelPrintOptions.b && this.g == excelPrintOptions.g && this.o == excelPrintOptions.o && this.c == excelPrintOptions.c && this.a == excelPrintOptions.a && this.d == excelPrintOptions.d && this.l == excelPrintOptions.l && this.h == excelPrintOptions.h && this.PrintGridlines == excelPrintOptions.PrintGridlines && this.PrintHeadings == excelPrintOptions.PrintHeadings && this.VerticalCentered == excelPrintOptions.VerticalCentered && this.HorizontalCentered == excelPrintOptions.HorizontalCentered;
		}

		// Token: 0x04000679 RID: 1657
		internal dd a = dd.b;

		// Token: 0x0400067A RID: 1658
		internal ushort b;

		// Token: 0x0400067B RID: 1659
		internal int c = 100;

		// Token: 0x0400067C RID: 1660
		internal ushort d = 1;

		// Token: 0x0400067D RID: 1661
		internal ushort e;

		// Token: 0x0400067E RID: 1662
		internal ushort f;

		// Token: 0x0400067F RID: 1663
		internal ushort g;

		// Token: 0x04000680 RID: 1664
		internal ushort h;

		// Token: 0x04000681 RID: 1665
		internal double i = 0.5;

		// Token: 0x04000682 RID: 1666
		internal double j = 0.5;

		// Token: 0x04000683 RID: 1667
		internal ushort k = 1;

		// Token: 0x04000684 RID: 1668
		internal double l = 1.9;

		// Token: 0x04000685 RID: 1669
		internal double m = 1.9;

		// Token: 0x04000686 RID: 1670
		internal double n = 1.8;

		// Token: 0x04000687 RID: 1671
		internal double o = 1.8;

		// Token: 0x04000688 RID: 1672
		internal bool p;

		// Token: 0x04000689 RID: 1673
		[CompilerGenerated]
		private bool q;

		// Token: 0x0400068A RID: 1674
		[CompilerGenerated]
		private bool r;

		// Token: 0x0400068B RID: 1675
		[CompilerGenerated]
		private bool s;

		// Token: 0x0400068C RID: 1676
		[CompilerGenerated]
		private bool t;
	}
}
