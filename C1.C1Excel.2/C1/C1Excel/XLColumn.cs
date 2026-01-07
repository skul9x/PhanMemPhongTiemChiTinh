using System;

namespace C1.C1Excel
{
	// Token: 0x0200004E RID: 78
	public class XLColumn : ICloneable
	{
		// Token: 0x060003E3 RID: 995 RVA: 0x00027EE8 File Offset: 0x000246E8
		public XLColumn()
		{
			this.\u0002 = -1;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00027EF8 File Offset: 0x000246F8
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00027F00 File Offset: 0x00024700
		public XLColumn Clone()
		{
			XLColumn xlcolumn = (XLColumn)base.MemberwiseClone();
			xlcolumn.\u0001 = null;
			return xlcolumn;
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00027F24 File Offset: 0x00024724
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00027F30 File Offset: 0x00024730
		public bool Visible
		{
			get
			{
				return !this.\u0003;
			}
			set
			{
				if (value && this.\u0002 == 0)
				{
					this.\u0002 = -1;
				}
				this.\u0003 = !value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00027F50 File Offset: 0x00024750
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x00027F58 File Offset: 0x00024758
		public bool PageBreak
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00027F64 File Offset: 0x00024764
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00027F9C File Offset: 0x0002479C
		public int Width
		{
			get
			{
				if (this.\u0002 >= 0 && this.Book != null)
				{
					return (int)Math.Round((double)((float)(this.\u0002 * this.Book.TwipsPerChar) / 256f), 0);
				}
				return -1;
			}
			set
			{
				this.\u0002 = ((value < 0 || this.Book == null) ? -1 : ((int)Math.Round((double)((float)value * 256f / (float)this.Book.TwipsPerChar), 0)));
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x00027FD0 File Offset: 0x000247D0
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00027FD8 File Offset: 0x000247D8
		public XLStyle Style
		{
			get
			{
				return this.\u0006;
			}
			set
			{
				this.\u0006 = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x00027FE4 File Offset: 0x000247E4
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00027FEC File Offset: 0x000247EC
		public C1XLBook Book
		{
			get
			{
				if (this.\u0001 == null)
				{
					return null;
				}
				return this.\u0001.Book;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00028004 File Offset: 0x00024804
		public bool IsSubtotal
		{
			get
			{
				return this.\u0008 > 0;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00028010 File Offset: 0x00024810
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00028018 File Offset: 0x00024818
		public int OutlineLevel
		{
			get
			{
				return this.\u0008;
			}
			set
			{
				this.\u0008 = value;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00028024 File Offset: 0x00024824
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x0002802C File Offset: 0x0002482C
		public bool Collapsed
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x04000352 RID: 850
		internal XLSheet \u0001;

		// Token: 0x04000353 RID: 851
		internal int \u0002;

		// Token: 0x04000354 RID: 852
		internal bool \u0003;

		// Token: 0x04000355 RID: 853
		internal bool \u0004;

		// Token: 0x04000356 RID: 854
		internal bool \u0005;

		// Token: 0x04000357 RID: 855
		internal XLStyle \u0006;

		// Token: 0x04000358 RID: 856
		internal int \u0007;

		// Token: 0x04000359 RID: 857
		internal int \u0008;
	}
}
