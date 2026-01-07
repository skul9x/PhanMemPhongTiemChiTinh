using System;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000547 RID: 1351
	internal class c0005c9 : IComparable
	{
		// Token: 0x060033CE RID: 13262 RVA: 0x0011DB70 File Offset: 0x0011BD70
		internal c0005c9(c0005c1 cellLayout, int columnIndex, int rowIndex)
		{
			c00057b p00022b = cellLayout.p00022b;
			this.f001adb = columnIndex;
			this.f0017ab = rowIndex;
			this.f001138 = p00022b.p00034e;
			this.f001ad2 = p00022b.p000671;
			this.f001adc = (null != cellLayout.p00045d);
			this.f0011c7 = (int)c000603.m00109d(p00022b.p00066d);
			this.f0011da = (int)c000603.m00109d(p00022b.p00066f);
			this.f001add = (int)c000603.m00109d(p00022b.p000452.get_p000013(BorderType.Left).p0000e9) / 2;
			this.f001ade = (int)c000603.m00109d(p00022b.p000452.get_p000013(BorderType.Right).p0000e9) / 2;
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x060033CF RID: 13263 RVA: 0x0011DC30 File Offset: 0x0011BE30
		internal int p000468
		{
			get
			{
				return this.f001adb + this.f001138;
			}
		}

		// Token: 0x060033D0 RID: 13264 RVA: 0x0011DC40 File Offset: 0x0011BE40
		public int CompareTo(object obj)
		{
			c0005c9 c0005c = obj as c0005c9;
			if (c0005c == null)
			{
				return -1;
			}
			if (this.f001138 != c0005c.f001138)
			{
				return this.f001138.CompareTo(c0005c.f001138);
			}
			if (this.f0017ab != c0005c.f0017ab)
			{
				return this.f0017ab.CompareTo(c0005c.f0017ab);
			}
			return this.f001adb.CompareTo(c0005c.f001adb);
		}

		// Token: 0x040026CC RID: 9932
		internal readonly int f001adb;

		// Token: 0x040026CD RID: 9933
		internal readonly int f0017ab;

		// Token: 0x040026CE RID: 9934
		internal readonly int f001138;

		// Token: 0x040026CF RID: 9935
		internal c000602 f001ad2 = c000602.p00049f;

		// Token: 0x040026D0 RID: 9936
		internal readonly bool f001adc;

		// Token: 0x040026D1 RID: 9937
		internal int f001ad5;

		// Token: 0x040026D2 RID: 9938
		internal int f001ad4;

		// Token: 0x040026D3 RID: 9939
		internal int f000a46;

		// Token: 0x040026D4 RID: 9940
		internal readonly int f001add;

		// Token: 0x040026D5 RID: 9941
		internal readonly int f001ade;

		// Token: 0x040026D6 RID: 9942
		internal readonly int f0011c7;

		// Token: 0x040026D7 RID: 9943
		internal readonly int f0011da;
	}
}
