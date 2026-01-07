using System;
using System.Collections;
using Aspose.Words.NS003;
using Aspose.Words.NS012;
using Aspose.Words.NS019;

namespace Aspose.Words.NS007
{
	// Token: 0x020000DE RID: 222
	internal class c00022d
	{
		// Token: 0x0600095B RID: 2395 RVA: 0x00024E34 File Offset: 0x00023034
		internal c00022d(i0001ae listener)
		{
			this.f0004da = listener;
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x00024E50 File Offset: 0x00023050
		// (set) Token: 0x0600095D RID: 2397 RVA: 0x00024E80 File Offset: 0x00023080
		internal enum000144 p000194
		{
			get
			{
				if (this.f000b20.Count > 0)
				{
					return (enum000144)this.f000b20[this.f000b20.Count - 1];
				}
				return enum000144.f0000e3;
			}
			set
			{
				this.f000b20[this.f000b20.Count - 1] = value;
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00024EA0 File Offset: 0x000230A0
		internal void m00073b(c000055 p0)
		{
			if (p0.f0000cc > this.f000500)
			{
				this.m00073d(p0);
				return;
			}
			if (p0.f0000cc < this.f000500)
			{
				this.m00073e(p0);
				return;
			}
			if (p0.f0000cc > 0 && !p0.p00001d)
			{
				this.m000741();
			}
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00024EF0 File Offset: 0x000230F0
		internal void m00073c(c000055 p0, c000066 p1, char p2)
		{
			if (p0.p00001d)
			{
				this.m00073f(p1);
				return;
			}
			if (p2 == '\a' || p0.f0000cb)
			{
				this.m000740();
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00024F14 File Offset: 0x00023114
		private void m00073d(c000055 p0)
		{
			if (this.f000500 > 0)
			{
				this.m000741();
			}
			while (this.f000500 < p0.f0000cc)
			{
				this.f0004da.m0005d4();
				this.m000152(enum000144.f0006ba);
				this.m000741();
				this.f000500++;
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00024F68 File Offset: 0x00023168
		private void m00073e(c000055 p0)
		{
			if (this.p000194 == enum000144.f0006bc)
			{
				p0.f0000cc = this.f000500;
				return;
			}
			if (this.p000194 == enum000144.f0006bb)
			{
				this.m000741();
				p0.f0000cc = this.f000500;
				return;
			}
			if (p0.f0000cc + 1 != this.f000500)
			{
				throw new InvalidOperationException(string.Intern("Tabled end is at an incorrect nesting level."));
			}
			if (this.p000194 != enum000144.f0006ba)
			{
				throw new InvalidOperationException(string.Intern("Table seem to be badly formed."));
			}
			this.f0004da.m0005d5();
			this.m000742();
			this.f000500--;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00025004 File Offset: 0x00023204
		private void m00073f(c000066 p0)
		{
			if (this.p000194 == enum000144.f0006bc)
			{
				this.m000740();
			}
			if (this.p000194 == enum000144.f0006ba)
			{
				return;
			}
			this.f0004da.m0005d7(p0);
			this.p000194 = enum000144.f0006ba;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00025034 File Offset: 0x00023234
		private void m000740()
		{
			if (this.p000194 == enum000144.f0000e3)
			{
				return;
			}
			if (this.p000194 != enum000144.f0006bc)
			{
				throw new InvalidOperationException(string.Intern("Unexpected table state at the end of the cell."));
			}
			this.f0004da.m0005d9();
			this.p000194 = enum000144.f0006bb;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0002506C File Offset: 0x0002326C
		private void m000741()
		{
			if (this.p000194 == enum000144.f0006ba)
			{
				this.f0004da.m0005d6();
				this.p000194 = enum000144.f0006bb;
			}
			if (this.p000194 == enum000144.f0006bb)
			{
				this.f0004da.m0005d8();
				this.p000194 = enum000144.f0006bc;
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x000250A4 File Offset: 0x000232A4
		private void m000152(enum000144 p0)
		{
			this.f000b20.Add(p0);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000250B8 File Offset: 0x000232B8
		private void m000742()
		{
			this.f000b20.RemoveAt(this.f000b20.Count - 1);
		}

		// Token: 0x04000821 RID: 2081
		private readonly i0001ae f0004da;

		// Token: 0x04000822 RID: 2082
		private int f000500;

		// Token: 0x04000823 RID: 2083
		private readonly ArrayList f000b20 = new ArrayList();
	}
}
