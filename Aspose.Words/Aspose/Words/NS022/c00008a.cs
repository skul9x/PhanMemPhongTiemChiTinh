using System;
using System.IO;

namespace Aspose.Words.NS022
{
	// Token: 0x020002A1 RID: 673
	internal class c00008a
	{
		// Token: 0x06001721 RID: 5921 RVA: 0x00064AEC File Offset: 0x00062CEC
		internal c00008a(byte[] dummyParam)
		{
			for (int i = 0; i < dummyParam.Length; i++)
			{
				if (dummyParam[i] > 128 && dummyParam[i] < 192)
				{
					this.f0001d3 = true;
					break;
				}
			}
			this.f0001da = dummyParam;
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x00064B34 File Offset: 0x00062D34
		internal void m000181(int p0, int p1, bool p2)
		{
			if (this.f0001da.Length < 16)
			{
				return;
			}
			if ((int)this.f0001da[3] == p0)
			{
				this.f0001da[15] = (byte)this.m000182(p1);
			}
			for (int i = 0; i < 10; i++)
			{
				this.f0001da[i] = (p2 ? 3 : 54);
			}
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x00064B88 File Offset: 0x00062D88
		internal int m000182(int p0)
		{
			return p0 * p0 + 10;
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x00064B90 File Offset: 0x00062D90
		internal bool m000183(MemoryStream p0, byte[] p1, int p2)
		{
			if (p2 > 100)
			{
				this.f0001d3 = !this.f0001d3;
			}
			if (p0 != null && p0.CanWrite)
			{
				p0.Write(p1, 0, p1.Length);
			}
			this.f0001db = new int[p1.Length];
			for (int i = 0; i < p1.Length; i++)
			{
				this.f0001db[i] = (int)p1[i];
			}
			if (c000088.p00004b == 48)
			{
				c000088.p00004b = 255;
			}
			return p1.Length == 65535;
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001725 RID: 5925 RVA: 0x00064C0C File Offset: 0x00062E0C
		// (set) Token: 0x06001726 RID: 5926 RVA: 0x00064C14 File Offset: 0x00062E14
		internal bool p00004e
		{
			get
			{
				return this.f0001d3;
			}
			set
			{
				this.f0001d3 = value;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x00064C20 File Offset: 0x00062E20
		internal byte[] p00004f
		{
			get
			{
				return this.f0001da;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x00064C28 File Offset: 0x00062E28
		// (set) Token: 0x06001729 RID: 5929 RVA: 0x00064C30 File Offset: 0x00062E30
		internal int[] p000050
		{
			get
			{
				return this.f0001db;
			}
			set
			{
				this.f0001db = value;
			}
		}

		// Token: 0x04001626 RID: 5670
		private bool f0001d3;

		// Token: 0x04001627 RID: 5671
		private byte[] f0001da;

		// Token: 0x04001628 RID: 5672
		private int[] f0001db;
	}
}
