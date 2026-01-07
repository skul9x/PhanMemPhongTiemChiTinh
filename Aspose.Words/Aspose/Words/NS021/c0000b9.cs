using System;
using System.IO;
using System.Text;
using Aspose.Words.NS002;
using Aspose.Words.NS003;
using Aspose.Words.NS009;

namespace Aspose.Words.NS021
{
	// Token: 0x0200029B RID: 667
	internal class c0000b9
	{
		// Token: 0x060016E1 RID: 5857 RVA: 0x00064240 File Offset: 0x00062440
		internal c0000b9(enum0000b5 subDocType)
		{
			this.f00003a = subDocType;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000642A0 File Offset: 0x000624A0
		internal void m0001cf()
		{
			this.f000500++;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000642B0 File Offset: 0x000624B0
		internal void m0001d0()
		{
			this.f000500--;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x000642C0 File Offset: 0x000624C0
		internal void m0001d1(int p0)
		{
			this.f0004be.m000063(this.f0004ff.Length);
			this.f0004fc.m000063(p0);
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x000642E4 File Offset: 0x000624E4
		internal int m000006(BinaryWriter p0)
		{
			char[] chars = this.f0004ff.ToString().ToCharArray();
			p0.Write(chars);
			return this.f0004ff.Length;
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x060016E6 RID: 5862 RVA: 0x00064314 File Offset: 0x00062514
		internal enum0000b5 p000078
		{
			get
			{
				return this.f00003a;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x060016E7 RID: 5863 RVA: 0x0006431C File Offset: 0x0006251C
		internal c0000a4 p000071
		{
			get
			{
				return this.f0004be;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x060016E8 RID: 5864 RVA: 0x00064324 File Offset: 0x00062524
		internal c00009a p000072
		{
			get
			{
				return this.f0004bf;
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060016E9 RID: 5865 RVA: 0x0006432C File Offset: 0x0006252C
		internal c000090 p000079
		{
			get
			{
				return this.f0004fc;
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060016EA RID: 5866 RVA: 0x00064334 File Offset: 0x00062534
		internal c00001d p00007a
		{
			get
			{
				return this.f0004fd;
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x0006433C File Offset: 0x0006253C
		internal c000004 p00007b
		{
			get
			{
				return this.f0004fe;
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060016EC RID: 5868 RVA: 0x00064344 File Offset: 0x00062544
		internal StringBuilder p00007c
		{
			get
			{
				return this.f0004ff;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x0006434C File Offset: 0x0006254C
		internal int p00001b
		{
			get
			{
				return this.f0004ff.Length;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060016EE RID: 5870 RVA: 0x0006435C File Offset: 0x0006255C
		internal int p00007d
		{
			get
			{
				return this.f000500;
			}
		}

		// Token: 0x04001612 RID: 5650
		private readonly enum0000b5 f00003a;

		// Token: 0x04001613 RID: 5651
		private readonly c0000a4 f0004be = new c0000a4();

		// Token: 0x04001614 RID: 5652
		private readonly c00009a f0004bf = new c00009a();

		// Token: 0x04001615 RID: 5653
		private readonly c000090 f0004fc = new c000090(2);

		// Token: 0x04001616 RID: 5654
		private readonly c00001d f0004fd = new c00001d();

		// Token: 0x04001617 RID: 5655
		private readonly c000004 f0004fe = new c000004();

		// Token: 0x04001618 RID: 5656
		private readonly StringBuilder f0004ff = new StringBuilder();

		// Token: 0x04001619 RID: 5657
		private int f000500;
	}
}
