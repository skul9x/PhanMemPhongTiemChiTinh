using System;
using Aspose.Words.Lists;

namespace Aspose.Words.NS026
{
	// Token: 0x020002C9 RID: 713
	internal class c000236
	{
		// Token: 0x06001904 RID: 6404 RVA: 0x00075690 File Offset: 0x00073890
		internal c000236(DocumentBase document)
		{
			this.f0000cf = document;
			this.f000b4f = new ListLevelCollection();
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x000756BC File Offset: 0x000738BC
		internal c000236(DocumentBase document, int listDefId, enum0001cf listType, int templateCode)
		{
			this.f0000cf = document;
			this.f000b4c = listDefId;
			this.f000b4d = listType;
			this.f000b4e = templateCode;
			this.f000b4f = new ListLevelCollection(document, listType);
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x00075708 File Offset: 0x00073908
		internal c000236 m0000f3(DocumentBase p0, int p1)
		{
			c000236 c = (c000236)base.MemberwiseClone();
			c.f0000cf = p0;
			c.f000b4c = p1;
			c.f000b4f = this.f000b4f.m0000f3(p0);
			return c;
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x00075744 File Offset: 0x00073944
		internal void m000761(int p0)
		{
			this.f000b4c = p0;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x00075750 File Offset: 0x00073950
		internal void m000762(enum0001cf p0)
		{
			this.f000b4d = p0;
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0007575C File Offset: 0x0007395C
		internal void m000763(int p0)
		{
			this.f000b4e = p0;
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x00075768 File Offset: 0x00073968
		internal int p00019a
		{
			get
			{
				return this.f000b4c;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x00075770 File Offset: 0x00073970
		internal enum0001cf p00019b
		{
			get
			{
				return this.f000b4d;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x00075778 File Offset: 0x00073978
		internal int p00019c
		{
			get
			{
				return this.f000b4e;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x00075780 File Offset: 0x00073980
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x00075788 File Offset: 0x00073988
		internal string p0000a1
		{
			get
			{
				return this.f00055e;
			}
			set
			{
				this.f00055e = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x00075794 File Offset: 0x00073994
		internal bool p00019d
		{
			get
			{
				Style p0000ce = this.p0000ce;
				return p0000ce != null && p0000ce.List.p0002f4 == this;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x000757BC File Offset: 0x000739BC
		internal bool p00019e
		{
			get
			{
				Style p0000ce = this.p0000ce;
				return p0000ce != null && p0000ce.List.p0002f4 != this;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x000757E8 File Offset: 0x000739E8
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x000757F0 File Offset: 0x000739F0
		internal int p00019f
		{
			get
			{
				return this.f000b50;
			}
			set
			{
				this.f000b50 = value;
				if (this.f000b50 == 4095)
				{
					this.f000b50 = 12;
				}
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x00075810 File Offset: 0x00073A10
		internal Style p0000ce
		{
			get
			{
				if (this.f000b50 == 4095 || this.f000b50 == 12)
				{
					return null;
				}
				Style style = this.f0000cf.Styles.m000c6b(this.f000b50, true);
				if (style.Type == StyleType.List)
				{
					return style;
				}
				return null;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x0007585C File Offset: 0x00073A5C
		internal ListLevelCollection p0001a0
		{
			get
			{
				return this.f000b4f;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x00075864 File Offset: 0x00073A64
		internal bool p0001a1
		{
			get
			{
				return this.f000b4d != enum0001cf.f00098d;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x00075874 File Offset: 0x00073A74
		internal DocumentBase p00001f
		{
			get
			{
				return this.f0000cf;
			}
		}

		// Token: 0x0400179F RID: 6047
		private DocumentBase f0000cf;

		// Token: 0x040017A0 RID: 6048
		private int f000b4c;

		// Token: 0x040017A1 RID: 6049
		private enum0001cf f000b4d = enum0001cf.f00098e;

		// Token: 0x040017A2 RID: 6050
		private int f000b4e;

		// Token: 0x040017A3 RID: 6051
		private string f00055e;

		// Token: 0x040017A4 RID: 6052
		private ListLevelCollection f000b4f;

		// Token: 0x040017A5 RID: 6053
		private int f000b50 = 12;
	}
}
