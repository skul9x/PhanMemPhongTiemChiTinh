using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000189 RID: 393
	public sealed class VerticalPageBreak : PageBreak
	{
		// Token: 0x06000CBF RID: 3263 RVA: 0x00048C56 File Offset: 0x00047C56
		internal VerticalPageBreak(int A_0, int A_1, int A_2) : base(A_0, A_1, A_2)
		{
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x00048C61 File Offset: 0x00047C61
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x00048C69 File Offset: 0x00047C69
		public int Column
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

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x00048C72 File Offset: 0x00047C72
		// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x00048C7A File Offset: 0x00047C7A
		public int FirstRow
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

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x00048C83 File Offset: 0x00047C83
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x00048C8B File Offset: 0x00047C8B
		public int LastRow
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

		// Token: 0x06000CC6 RID: 3270 RVA: 0x00048C94 File Offset: 0x00047C94
		internal new bool a(int A_0, int A_1)
		{
			if (this.a >= A_0)
			{
				this.a = Math.Min(Math.Max(this.a + A_1, A_0), 16383);
				if (this.a < A_0)
				{
					return false;
				}
			}
			return true;
		}
	}
}
