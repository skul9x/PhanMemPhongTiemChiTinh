using System;
using System.Collections.Generic;

namespace C1.C1Excel
{
	// Token: 0x0200004D RID: 77
	public class XLRow : ICloneable
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x00027D58 File Offset: 0x00024558
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00027D60 File Offset: 0x00024560
		public XLRow Clone()
		{
			XLRow xlrow = this.Clone(this.\u0001);
			xlrow.\u0001 = null;
			return xlrow;
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00027D84 File Offset: 0x00024584
		internal XLRow Clone(XLSheet sheet)
		{
			XLRow xlrow = (XLRow)base.MemberwiseClone();
			xlrow.\u0001 = sheet;
			if (this.\u000E != null)
			{
				xlrow.\u000E = new List<XLCell>();
				foreach (XLCell xlcell in this.\u000E)
				{
					if (xlcell == null)
					{
						xlrow.\u000E.Add(null);
					}
					else
					{
						XLCell item = xlcell.Clone(sheet);
						xlrow.\u000E.Add(item);
					}
				}
			}
			return xlrow;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00027E1C File Offset: 0x0002461C
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00027E28 File Offset: 0x00024628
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

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00027E48 File Offset: 0x00024648
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00027E50 File Offset: 0x00024650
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

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00027E5C File Offset: 0x0002465C
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00027E70 File Offset: 0x00024670
		public int Height
		{
			get
			{
				if (this.\u0002 >= 0)
				{
					return this.\u0002;
				}
				return -1;
			}
			set
			{
				this.\u0002 = ((value < 0) ? -1 : value);
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00027E80 File Offset: 0x00024680
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00027E88 File Offset: 0x00024688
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

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00027E94 File Offset: 0x00024694
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003DD RID: 989 RVA: 0x00027E9C File Offset: 0x0002469C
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00027EB4 File Offset: 0x000246B4
		public bool IsSubtotal
		{
			get
			{
				return this.\u0008 > 0;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00027EC0 File Offset: 0x000246C0
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00027EC8 File Offset: 0x000246C8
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

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00027ED4 File Offset: 0x000246D4
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x00027EDC File Offset: 0x000246DC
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

		// Token: 0x04000349 RID: 841
		internal XLSheet \u0001;

		// Token: 0x0400034A RID: 842
		internal int \u0002 = -1;

		// Token: 0x0400034B RID: 843
		internal bool \u0003;

		// Token: 0x0400034C RID: 844
		internal bool \u0004;

		// Token: 0x0400034D RID: 845
		internal bool \u0005;

		// Token: 0x0400034E RID: 846
		internal XLStyle \u0006;

		// Token: 0x0400034F RID: 847
		internal int \u0007;

		// Token: 0x04000350 RID: 848
		internal int \u0008;

		// Token: 0x04000351 RID: 849
		internal List<XLCell> \u000E;
	}
}
