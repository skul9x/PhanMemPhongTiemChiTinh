using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200012F RID: 303
	public class SheetHeaderFooter
	{
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000406D2 File Offset: 0x0003F6D2
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x000406DA File Offset: 0x0003F6DA
		public bool AlignWithMargins
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x000406E3 File Offset: 0x0003F6E3
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x000406EB File Offset: 0x0003F6EB
		public bool DifferentFirst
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x000406F4 File Offset: 0x0003F6F4
		// (set) Token: 0x060009F0 RID: 2544 RVA: 0x000406FC File Offset: 0x0003F6FC
		public bool DifferentOddEven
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

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00040705 File Offset: 0x0003F705
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x0004070D File Offset: 0x0003F70D
		public bool ScaleWithDoc
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x00040716 File Offset: 0x0003F716
		// (set) Token: 0x060009F4 RID: 2548 RVA: 0x0004071E File Offset: 0x0003F71E
		public string EvenFooter
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00040727 File Offset: 0x0003F727
		// (set) Token: 0x060009F6 RID: 2550 RVA: 0x0004072F File Offset: 0x0003F72F
		public string EvenHeader
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00040738 File Offset: 0x0003F738
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x00040740 File Offset: 0x0003F740
		public string FirstFooter
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00040749 File Offset: 0x0003F749
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x00040751 File Offset: 0x0003F751
		public string FirstHeader
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0004075A File Offset: 0x0003F75A
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x00040762 File Offset: 0x0003F762
		public string Footer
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

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0004076B File Offset: 0x0003F76B
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x00040773 File Offset: 0x0003F773
		public string Header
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

		// Token: 0x060009FF RID: 2559 RVA: 0x0004077C File Offset: 0x0003F77C
		public override bool Equals(object obj)
		{
			SheetHeaderFooter sheetHeaderFooter = obj as SheetHeaderFooter;
			return sheetHeaderFooter != null && this.a == sheetHeaderFooter.a && this.b == sheetHeaderFooter.b && this.c == sheetHeaderFooter.c && this.e == sheetHeaderFooter.e && this.f == sheetHeaderFooter.f && this.g == sheetHeaderFooter.g && this.h == sheetHeaderFooter.h && this.i == sheetHeaderFooter.i && this.j == sheetHeaderFooter.j && this.d == sheetHeaderFooter.d;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0004084C File Offset: 0x0003F84C
		public override int GetHashCode()
		{
			return this.a.GetHashCode() ^ this.b.GetHashCode() ^ this.c.GetHashCode() ^ ((this.e == null) ? 0 : this.e.GetHashCode()) ^ ((this.f == null) ? 0 : this.f.GetHashCode()) ^ ((this.g == null) ? 0 : this.g.GetHashCode()) ^ ((this.h == null) ? 0 : this.h.GetHashCode()) ^ ((this.i == null) ? 0 : this.i.GetHashCode()) ^ ((this.j == null) ? 0 : this.j.GetHashCode()) ^ this.d.GetHashCode();
		}

		// Token: 0x040006A1 RID: 1697
		private bool a;

		// Token: 0x040006A2 RID: 1698
		private bool b;

		// Token: 0x040006A3 RID: 1699
		private bool c;

		// Token: 0x040006A4 RID: 1700
		private bool d;

		// Token: 0x040006A5 RID: 1701
		private string e;

		// Token: 0x040006A6 RID: 1702
		private string f;

		// Token: 0x040006A7 RID: 1703
		private string g;

		// Token: 0x040006A8 RID: 1704
		private string h;

		// Token: 0x040006A9 RID: 1705
		private string i;

		// Token: 0x040006AA RID: 1706
		private string j;
	}
}
