using System;
using System.IO;
using System.Text;

namespace Aspose.Words.NS022
{
	// Token: 0x020002A3 RID: 675
	internal class c00008c
	{
		// Token: 0x0600172E RID: 5934 RVA: 0x00064D14 File Offset: 0x00062F14
		internal c00008c(c00008a dummyParam1, byte[] buffer2, bool dummyParam2, bool dummyParam3)
		{
			if (dummyParam2 != dummyParam3)
			{
				this.f0001d3 = buffer2[0];
				this.f0001da = buffer2[1];
			}
			this.f0001dd.Write(buffer2, 0, buffer2.Length);
			if (this.m000181(buffer2))
			{
				this.f0001df = 10;
			}
			if (!dummyParam1.p00004e)
			{
				dummyParam1.m000182(0);
			}
			this.f0001e1 = dummyParam1;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x00064D98 File Offset: 0x00062F98
		internal bool m000181(byte[] p0)
		{
			this.f0001de = new byte[p0.Length];
			for (int i = 0; i < p0.Length; i++)
			{
				this.f0001de[i] = (p0[i] & 128);
				byte[] array = this.f0001de;
				int num = i;
				array[num] |= 2;
			}
			return (this.f0001de[0] & 8) == 8;
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x00064DF4 File Offset: 0x00062FF4
		internal bool m000182(byte[] p0, string p1)
		{
			p0 = Encoding.Unicode.GetBytes(p1);
			this.f0001e0.Write(p0, 0, p0.Length);
			this.m000188();
			return this.f0001e0.Length < 16L;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00064E2C File Offset: 0x0006302C
		internal c00008a m000185(int[] p0, c00008a p1)
		{
			this.f0001e2 = p1;
			return this.f0001e1;
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x00064E3C File Offset: 0x0006303C
		internal void m000186(bool p0)
		{
			if (p0)
			{
				this.f0001d3 = 0;
			}
			if (this.f0001dd.Length > 0L)
			{
				int num = (int)this.f0001dd.Length / 2 + 1;
				byte[] array = this.f0001dd.ToArray();
				if (c000088.p00004b == 255)
				{
					c000088.p00004b = 128;
				}
				int num2 = array.Length - 1;
				for (int i = 0; i < num; i++)
				{
					if (array[num2] == 255)
					{
						this.f0001df++;
					}
					if (array[num2] != (byte)this.f0001e2.p000050[num2])
					{
						c000088.p00004a = 128;
					}
					num2--;
				}
			}
		}

		// Token: 0x06001733 RID: 5939 RVA: 0x00064EE4 File Offset: 0x000630E4
		internal void m000187(string p0, bool p1)
		{
			c00008b c00008b = new c00008b(this);
			int[] array = c00008b.m000184(5U, 5U);
			if (array.Length >= 10)
			{
				this.f0001da = (byte)array[9];
			}
		}

		// Token: 0x06001734 RID: 5940 RVA: 0x00064F14 File Offset: 0x00063114
		private void m000188()
		{
			if (this.f0001df != 10)
			{
				this.f0001df += 5;
			}
			this.f0001d3 -= 1;
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x00064F40 File Offset: 0x00063140
		internal MemoryStream p000052
		{
			get
			{
				return this.f0001dd;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x00064F48 File Offset: 0x00063148
		internal byte p00004d
		{
			get
			{
				return this.f0001d3;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x00064F50 File Offset: 0x00063150
		internal byte p000053
		{
			get
			{
				return this.f0001da;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x00064F58 File Offset: 0x00063158
		internal MemoryStream p000054
		{
			get
			{
				return this.f0001e0;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x00064F60 File Offset: 0x00063160
		internal c00008a p000055
		{
			get
			{
				return this.f0001e1;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600173A RID: 5946 RVA: 0x00064F68 File Offset: 0x00063168
		internal c00008a p000056
		{
			get
			{
				return this.f0001e2;
			}
		}

		// Token: 0x0400162A RID: 5674
		private MemoryStream f0001dd = new MemoryStream();

		// Token: 0x0400162B RID: 5675
		private byte f0001d3;

		// Token: 0x0400162C RID: 5676
		private byte f0001da = byte.MaxValue;

		// Token: 0x0400162D RID: 5677
		private byte[] f0001de;

		// Token: 0x0400162E RID: 5678
		private int f0001df;

		// Token: 0x0400162F RID: 5679
		private MemoryStream f0001e0 = new MemoryStream();

		// Token: 0x04001630 RID: 5680
		private c00008a f0001e1;

		// Token: 0x04001631 RID: 5681
		private c00008a f0001e2;
	}
}
