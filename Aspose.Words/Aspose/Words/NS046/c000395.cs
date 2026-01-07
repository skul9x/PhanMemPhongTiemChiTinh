using System;
using System.Collections;
using Aspose.Words.Fonts;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS048;
using Aspose.Words.NS054;

namespace Aspose.Words.NS046
{
	// Token: 0x020003ED RID: 1005
	internal class c000395 : i0004c5
	{
		// Token: 0x060023AA RID: 9130 RVA: 0x000C1530 File Offset: 0x000BF730
		internal c000395(Document doc)
		{
			this.f0000cf = doc;
			this.f00178b = new c0003bc(false);
			this.f00178c = new c0003be(false);
			this.f00012d = new c00039a(this);
			this.f0013b7 = new c000380(this);
			this.f00003e = new c0003a3();
			this.f001eca = new c0003a4(this.f00003e.p000290);
			this.m00133d(true);
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000C15DC File Offset: 0x000BF7DC
		internal void m000e87(c000212 p0, int p1)
		{
			this.f000116 = new Border();
			p0.SetAttr(p1, this.f000116);
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x000C15F8 File Offset: 0x000BF7F8
		internal void m00133d(bool p0)
		{
			c00039b obj = new c00039b(p0 ? null : this.p000289);
			if (p0)
			{
				this.f001ed2 = 0;
			}
			this.f001ed1.Push(obj);
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x000C1630 File Offset: 0x000BF830
		internal void m00133e()
		{
			this.f001ed1.Pop();
			this.f001ed2 = this.p000289.p00028d;
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x000C1650 File Offset: 0x000BF850
		internal int m00133f()
		{
			return ++this.f001ed3;
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x000C1670 File Offset: 0x000BF870
		internal string m001340(int p0)
		{
			return this.f001eca.m000acb(p0);
		}

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x060023B0 RID: 9136 RVA: 0x000C1680 File Offset: 0x000BF880
		internal Document p00001f
		{
			get
			{
				return this.f0000cf;
			}
		}

		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x000C1688 File Offset: 0x000BF888
		internal c0003bc p00038c
		{
			get
			{
				return this.f00178b;
			}
		}

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x060023B2 RID: 9138 RVA: 0x000C1690 File Offset: 0x000BF890
		internal c0003be p00038d
		{
			get
			{
				return this.f00178c;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x000C1698 File Offset: 0x000BF898
		internal c0003a4 p000602
		{
			get
			{
				return this.f001eca;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x000C16A0 File Offset: 0x000BF8A0
		internal c00039a p000277
		{
			get
			{
				return this.f00012d;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x000C16A8 File Offset: 0x000BF8A8
		internal c000380 p000287
		{
			get
			{
				return this.f0013b7;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x060023B6 RID: 9142 RVA: 0x000C16B0 File Offset: 0x000BF8B0
		// (set) Token: 0x060023B7 RID: 9143 RVA: 0x000C16B8 File Offset: 0x000BF8B8
		internal Border p0005b3
		{
			get
			{
				return this.f000116;
			}
			set
			{
				this.f000116 = value;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x000C16C4 File Offset: 0x000BF8C4
		internal c0003a3 p000017
		{
			get
			{
				return this.f00003e;
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x000C16CC File Offset: 0x000BF8CC
		// (set) Token: 0x060023BA RID: 9146 RVA: 0x000C16D4 File Offset: 0x000BF8D4
		internal string p000603
		{
			get
			{
				return this.f001ecb;
			}
			set
			{
				this.f001ecb = value;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x060023BB RID: 9147 RVA: 0x000C16E0 File Offset: 0x000BF8E0
		// (set) Token: 0x060023BC RID: 9148 RVA: 0x000C16E8 File Offset: 0x000BF8E8
		internal string p000604
		{
			get
			{
				return this.f001ecc;
			}
			set
			{
				this.f001ecc = value;
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x060023BD RID: 9149 RVA: 0x000C16F4 File Offset: 0x000BF8F4
		// (set) Token: 0x060023BE RID: 9150 RVA: 0x000C16FC File Offset: 0x000BF8FC
		internal object p000444
		{
			get
			{
				return this.f001913;
			}
			set
			{
				this.f001913 = value;
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060023BF RID: 9151 RVA: 0x000C1708 File Offset: 0x000BF908
		// (set) Token: 0x060023C0 RID: 9152 RVA: 0x000C1710 File Offset: 0x000BF910
		internal object p000445
		{
			get
			{
				return this.f001914;
			}
			set
			{
				this.f001914 = value;
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x060023C1 RID: 9153 RVA: 0x000C171C File Offset: 0x000BF91C
		// (set) Token: 0x060023C2 RID: 9154 RVA: 0x000C1724 File Offset: 0x000BF924
		internal object p000605
		{
			get
			{
				return this.f001ecd;
			}
			set
			{
				this.f001ecd = value;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x060023C3 RID: 9155 RVA: 0x000C1730 File Offset: 0x000BF930
		// (set) Token: 0x060023C4 RID: 9156 RVA: 0x000C1738 File Offset: 0x000BF938
		internal object p000606
		{
			get
			{
				return this.f001ece;
			}
			set
			{
				this.f001ece = value;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x060023C5 RID: 9157 RVA: 0x000C1744 File Offset: 0x000BF944
		// (set) Token: 0x060023C6 RID: 9158 RVA: 0x000C174C File Offset: 0x000BF94C
		internal object p000607
		{
			get
			{
				return this.f001ecf;
			}
			set
			{
				this.f001ecf = value;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x060023C7 RID: 9159 RVA: 0x000C1758 File Offset: 0x000BF958
		// (set) Token: 0x060023C8 RID: 9160 RVA: 0x000C1760 File Offset: 0x000BF960
		internal object p000608
		{
			get
			{
				return this.f001ed0;
			}
			set
			{
				this.f001ed0 = value;
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x060023C9 RID: 9161 RVA: 0x000C176C File Offset: 0x000BF96C
		internal c00039b p000289
		{
			get
			{
				return (c00039b)this.f001ed1.Peek();
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x060023CA RID: 9162 RVA: 0x000C1780 File Offset: 0x000BF980
		internal bool p00028b
		{
			get
			{
				return this.p000609 > 0;
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x060023CB RID: 9163 RVA: 0x000C178C File Offset: 0x000BF98C
		internal bool p00028c
		{
			get
			{
				return this.p000609 > 1;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x060023CC RID: 9164 RVA: 0x000C1798 File Offset: 0x000BF998
		// (set) Token: 0x060023CD RID: 9165 RVA: 0x000C17A0 File Offset: 0x000BF9A0
		internal int p000609
		{
			get
			{
				return this.f001ed2;
			}
			set
			{
				this.f001ed2 = value;
			}
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000C17AC File Offset: 0x000BF9AC
		public int m000c90(object p0, int p1)
		{
			object obj = this.f001ed4[p0];
			if (obj == null)
			{
				return p1;
			}
			return (int)obj;
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000C17D4 File Offset: 0x000BF9D4
		public void m000c91(object p0, int p1)
		{
			this.f001ed4[p0] = p1;
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000C17E8 File Offset: 0x000BF9E8
		internal void m001341(int p0, string p1)
		{
			this.f001ed5[p0] = p1;
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000C17FC File Offset: 0x000BF9FC
		internal string m001342(int p0)
		{
			object obj = this.f001ed5[p0];
			if (obj == null)
			{
				return "";
			}
			return (string)obj;
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000C182C File Offset: 0x000BFA2C
		internal int m001343()
		{
			int p00060c = this.p000287.p000261.p00060c;
			if (p00060c < 0)
			{
				return this.p000017.p000295;
			}
			FontInfo fontInfo = this.f001eca.m000aca(p00060c);
			return c000287.m000865(fontInfo.Charset, this.p000017.p000295);
		}

		// Token: 0x04001E19 RID: 7705
		private readonly Document f0000cf;

		// Token: 0x04001E1A RID: 7706
		private readonly c0003bc f00178b;

		// Token: 0x04001E1B RID: 7707
		private readonly c0003be f00178c;

		// Token: 0x04001E1C RID: 7708
		private readonly c00039a f00012d;

		// Token: 0x04001E1D RID: 7709
		private readonly c000380 f0013b7;

		// Token: 0x04001E1E RID: 7710
		private readonly c0003a3 f00003e;

		// Token: 0x04001E1F RID: 7711
		private readonly c0003a4 f001eca;

		// Token: 0x04001E20 RID: 7712
		private Border f000116;

		// Token: 0x04001E21 RID: 7713
		private string f001ecb = "";

		// Token: 0x04001E22 RID: 7714
		private string f001ecc = "";

		// Token: 0x04001E23 RID: 7715
		private object f001913;

		// Token: 0x04001E24 RID: 7716
		private object f001914;

		// Token: 0x04001E25 RID: 7717
		private object f001ecd;

		// Token: 0x04001E26 RID: 7718
		private object f001ece;

		// Token: 0x04001E27 RID: 7719
		private object f001ecf;

		// Token: 0x04001E28 RID: 7720
		private object f001ed0;

		// Token: 0x04001E29 RID: 7721
		private readonly Stack f001ed1 = new Stack();

		// Token: 0x04001E2A RID: 7722
		private int f001ed2;

		// Token: 0x04001E2B RID: 7723
		private int f001ed3;

		// Token: 0x04001E2C RID: 7724
		private readonly Hashtable f001ed4 = new Hashtable();

		// Token: 0x04001E2D RID: 7725
		private readonly Hashtable f001ed5 = new Hashtable();
	}
}
