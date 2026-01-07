using System;
using Aspose.Words.NS026;

namespace Aspose.Words.Lists
{
	// Token: 0x02000068 RID: 104
	public class List
	{
		// Token: 0x060005DC RID: 1500 RVA: 0x0000DE94 File Offset: 0x0000C094
		internal List(DocumentBase document, int listId)
		{
			this.f0000cf = document;
			this.f0015d2 = listId;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0000DEB8 File Offset: 0x0000C0B8
		internal List m0000f3(DocumentBase p0, int p1)
		{
			List list = (List)base.MemberwiseClone();
			list.f0000cf = p0;
			list.f0015d2 = p1;
			list.f0015d3 = null;
			list.f0015d4 = new c000235();
			foreach (object obj in this.f0015d4)
			{
				c000237 c = (c000237)obj;
				list.f0015d4.Add(c.m0000f3());
			}
			return list;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0000DF4C File Offset: 0x0000C14C
		internal void m000c0f(int p0)
		{
			this.f0015d2 = p0;
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x0000DF58 File Offset: 0x0000C158
		internal c000235 p0002f3
		{
			get
			{
				return this.f0015d4;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0000DF60 File Offset: 0x0000C160
		public int ListId
		{
			get
			{
				return this.f0015d2;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0000DF68 File Offset: 0x0000C168
		public DocumentBase Document
		{
			get
			{
				return this.f0000cf;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0000DF70 File Offset: 0x0000C170
		public bool IsMultiLevel
		{
			get
			{
				return this.p0002f4.p0001a1;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0000DF80 File Offset: 0x0000C180
		public ListLevelCollection ListLevels
		{
			get
			{
				return this.p0002f4.p0001a0;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0000DF90 File Offset: 0x0000C190
		internal c000236 p0002f4
		{
			get
			{
				if (this.f0015d3 == null)
				{
					this.f0015d3 = this.f0000cf.Lists.m000c1b(this.f000b4c);
				}
				return this.f0015d3;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0000DFBC File Offset: 0x0000C1BC
		public bool IsListStyleDefinition
		{
			get
			{
				return this.p0002f4.p00019d;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0000DFCC File Offset: 0x0000C1CC
		public bool IsListStyleReference
		{
			get
			{
				return this.p0002f4.p00019e;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0000DFDC File Offset: 0x0000C1DC
		public Style Style
		{
			get
			{
				if (this.p0002f4.p00019f != 12)
				{
					return this.p0002f4.p0000ce;
				}
				return null;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000DFFC File Offset: 0x0000C1FC
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x0000E004 File Offset: 0x0000C204
		internal int p00019a
		{
			get
			{
				return this.f000b4c;
			}
			set
			{
				this.f000b4c = value;
			}
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0000E010 File Offset: 0x0000C210
		internal bool m000c10(int p0)
		{
			foreach (object obj in this.p0002f3)
			{
				c000237 c = (c000237)obj;
				if (c.p000093.p0002fb == p0 && c.f000b52)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0000E080 File Offset: 0x0000C280
		internal int m000c11(int p0)
		{
			if (!this.m000c10(p0))
			{
				return this.p0002f4.p0001a0.m000c1e(p0).StartAt;
			}
			return this.p0002f3.get_p000013(p0).p0001a2;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0000E0B4 File Offset: 0x0000C2B4
		internal bool m000c12(int p0)
		{
			foreach (object obj in this.p0002f3)
			{
				c000237 c = (c000237)obj;
				if (c.p000093.p0002fb == p0 && c.f000b53)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0000E124 File Offset: 0x0000C324
		internal ListLevel m000c13(int p0)
		{
			if (!this.m000c12(p0))
			{
				return this.p0002f4.p0001a0.m000c1e(p0);
			}
			return this.p0002f3.get_p000013(p0).p000093;
		}

		// Token: 0x0400037D RID: 893
		private DocumentBase f0000cf;

		// Token: 0x0400037E RID: 894
		private int f0015d2;

		// Token: 0x0400037F RID: 895
		private int f000b4c;

		// Token: 0x04000380 RID: 896
		private c000236 f0015d3;

		// Token: 0x04000381 RID: 897
		private c000235 f0015d4 = new c000235();
	}
}
