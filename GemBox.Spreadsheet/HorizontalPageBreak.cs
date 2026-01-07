using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000188 RID: 392
	public sealed class HorizontalPageBreak : PageBreak
	{
		// Token: 0x06000CB7 RID: 3255 RVA: 0x00048BE3 File Offset: 0x00047BE3
		internal HorizontalPageBreak(int A_0, int A_1, int A_2) : base(A_0, A_1, A_2)
		{
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x00048BEE File Offset: 0x00047BEE
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x00048BF6 File Offset: 0x00047BF6
		public int Row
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

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x00048BFF File Offset: 0x00047BFF
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x00048C07 File Offset: 0x00047C07
		public int FirstColumn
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

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00048C10 File Offset: 0x00047C10
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x00048C18 File Offset: 0x00047C18
		public int LastColumn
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

		// Token: 0x06000CBE RID: 3262 RVA: 0x00048C21 File Offset: 0x00047C21
		internal new bool a(int A_0, int A_1)
		{
			if (this.a >= A_0)
			{
				this.a = Math.Min(Math.Max(this.a + A_1, A_0), 1048575);
				if (this.a < A_0)
				{
					return false;
				}
			}
			return true;
		}
	}
}
