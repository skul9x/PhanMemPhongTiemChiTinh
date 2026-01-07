using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000126 RID: 294
	public class NamedRange
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000981 RID: 2433 RVA: 0x0003FC35 File Offset: 0x0003EC35
		public bool GlobalName
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x0003FC3D File Offset: 0x0003EC3D
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x0003FC45 File Offset: 0x0003EC45
		public CellRange Range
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

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0003FC4E File Offset: 0x0003EC4E
		public string Name
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0003FC56 File Offset: 0x0003EC56
		internal object[] Options
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x0003FC5E File Offset: 0x0003EC5E
		internal NamedRange(NamedRangeCollection A_0, int A_1, object[] A_2, string A_3, CellRange A_4, bool A_5)
		{
			this.a = A_5;
			this.d = A_0;
			this.e = A_1;
			this.f = A_2;
			this.c = A_3;
			this.b = A_4;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x0003FC93 File Offset: 0x0003EC93
		public void Delete()
		{
			this.d.a(this.e);
		}

		// Token: 0x04000671 RID: 1649
		private bool a;

		// Token: 0x04000672 RID: 1650
		private CellRange b;

		// Token: 0x04000673 RID: 1651
		private string c;

		// Token: 0x04000674 RID: 1652
		private NamedRangeCollection d;

		// Token: 0x04000675 RID: 1653
		internal int e;

		// Token: 0x04000676 RID: 1654
		private object[] f;
	}
}
