using System;
using Aspose.Words.Lists;

namespace Aspose.Words.NS026
{
	// Token: 0x020002C7 RID: 711
	internal class c000221
	{
		// Token: 0x060018FA RID: 6394 RVA: 0x000754C0 File Offset: 0x000736C0
		internal c000221(List list, int level)
		{
			this.f000af4 = list.p0002f4;
			this.f000af5 = list;
			this.f000af7 = new int[this.f000af4.p0001a0.Count];
			this.f000af6 = this.f000af4.p0001a0.m000c2e(level);
			for (int i = 0; i < this.f000af7.Length; i++)
			{
				this.f000af7[i] = list.m000c11(i);
			}
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x0007553C File Offset: 0x0007373C
		internal void m00071c(List p0, int p1)
		{
			p1 = this.f000af4.p0001a0.m000c2e(p1);
			if (p1 > this.f000af6)
			{
				while (p1 > this.f000af6)
				{
					this.f000af6++;
					ListLevel listLevel = this.m00071e(this.f000af6);
					if (listLevel.RestartAfterLevel < this.f000af6)
					{
						this.f000af7[this.f000af6] = p0.m000c11(this.f000af6);
					}
				}
				return;
			}
			this.f000af6 = p1;
			if (p0 != this.f000af5 && p0.m000c10(this.f000af6))
			{
				this.f000af7[this.f000af6] = p0.m000c11(this.f000af6);
			}
			else
			{
				this.f000af7[this.f000af6]++;
			}
			this.f000af5 = p0;
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x0007560C File Offset: 0x0007380C
		internal int m00071d(int p0)
		{
			return this.f000af7[this.f000af4.p0001a0.m000c2e(p0)];
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x00075628 File Offset: 0x00073828
		internal void m000718(int p0, int p1)
		{
			this.f000af7[this.f000af4.p0001a0.m000c2e(p0)] = p1;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x00075644 File Offset: 0x00073844
		internal ListLevel m00071e(int p0)
		{
			return this.f000af5.m000c13(p0);
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x060018FF RID: 6399 RVA: 0x00075654 File Offset: 0x00073854
		internal ListLevel p000188
		{
			get
			{
				return this.m00071e(this.f000af6);
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x00075664 File Offset: 0x00073864
		internal int p000189
		{
			get
			{
				return this.f000af6;
			}
		}

		// Token: 0x0400179B RID: 6043
		private readonly c000236 f000af4;

		// Token: 0x0400179C RID: 6044
		private List f000af5;

		// Token: 0x0400179D RID: 6045
		private int f000af6;

		// Token: 0x0400179E RID: 6046
		private readonly int[] f000af7;
	}
}
