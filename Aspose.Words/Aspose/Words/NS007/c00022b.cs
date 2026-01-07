using System;

namespace Aspose.Words.NS007
{
	// Token: 0x020000DC RID: 220
	internal class c00022b
	{
		// Token: 0x0600094D RID: 2381 RVA: 0x00024CC4 File Offset: 0x00022EC4
		internal c00022b(char[] chars, c00022c complexPosition, int startFC)
		{
			this.f000b1b = chars;
			this.f000b1c = complexPosition;
			this.f000b1d = startFC;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00024CE4 File Offset: 0x00022EE4
		internal c00022b(c00022b chunk, int startIdx, int endIdx)
		{
			int num = endIdx - startIdx;
			this.f000b1b = new char[num];
			Array.Copy(chunk.f000b1b, startIdx, this.f000b1b, 0, num);
			this.f000b1c = new c00022c(chunk.p00018c.p000192, chunk.p00018c.p000193 + startIdx);
			this.f000b1d = chunk.p00018d + startIdx * (chunk.p00018c.p000192.f001e42 ? 2 : 1);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x00024D64 File Offset: 0x00022F64
		internal int m000739(int p0)
		{
			return this.f000b1c.p000192.p00056e.p00005b + this.f000b1c.p000193 + p0;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x00024D8C File Offset: 0x00022F8C
		internal int m00073a(int p0)
		{
			return this.f000b1d + p0 * (this.f000b1c.p000192.f001e42 ? 2 : 1);
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00024DB0 File Offset: 0x00022FB0
		internal char[] p00018b
		{
			get
			{
				return this.f000b1b;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00024DB8 File Offset: 0x00022FB8
		internal c00022c p00018c
		{
			get
			{
				return this.f000b1c;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x00024DC0 File Offset: 0x00022FC0
		internal int p00018d
		{
			get
			{
				return this.f000b1d;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00024DC8 File Offset: 0x00022FC8
		internal int p00018e
		{
			get
			{
				return this.m00073a(this.f000b1b.Length);
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00024DD8 File Offset: 0x00022FD8
		internal int p00018f
		{
			get
			{
				return this.m000739(0);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00024DE4 File Offset: 0x00022FE4
		internal bool p000190
		{
			get
			{
				return this.f000b1c.p000192.f001e42;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00024DF8 File Offset: 0x00022FF8
		internal char p000191
		{
			get
			{
				return this.f000b1b[this.f000b1b.Length - 1];
			}
		}

		// Token: 0x0400081C RID: 2076
		private readonly char[] f000b1b;

		// Token: 0x0400081D RID: 2077
		private readonly c00022c f000b1c;

		// Token: 0x0400081E RID: 2078
		private readonly int f000b1d;
	}
}
