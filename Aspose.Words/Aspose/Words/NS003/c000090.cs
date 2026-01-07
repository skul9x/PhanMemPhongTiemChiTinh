using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x020000A1 RID: 161
	internal class c000090 : c000092
	{
		// Token: 0x060007CE RID: 1998 RVA: 0x00019308 File Offset: 0x00017508
		internal c000090(int itemSize)
		{
			this.f000bcb = itemSize;
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x00019318 File Offset: 0x00017518
		internal int p00013c
		{
			get
			{
				return base.p000059 * 4 + base.p00005a * this.f000bcb;
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x00019330 File Offset: 0x00017530
		internal int p00056b
		{
			get
			{
				return this.f000bcb;
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00019338 File Offset: 0x00017538
		internal int p00056c
		{
			get
			{
				return this.f000bcb + ((base.p00005a == 0) ? 8 : 4);
			}
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00019350 File Offset: 0x00017550
		internal void m00001a(BinaryReader p0, int p1, int p2)
		{
			p0.BaseStream.Position = (long)p1;
			c00008e.m00001a(p0, p2, this.f000bcb, new c00008f(this.m001293), base.GetType().Name);
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00019384 File Offset: 0x00017584
		protected virtual object DoReadItem(BinaryReader reader)
		{
			int num = this.f000bcb;
			if (num == 0)
			{
				return null;
			}
			if (num == 4)
			{
				return reader.ReadInt32();
			}
			throw new InvalidOperationException(string.Intern("You need to override this method to read PLCF data."));
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x000193C0 File Offset: 0x000175C0
		private void m001293(BinaryReader p0, int p1, int p2)
		{
			if (base.p000059 == 0)
			{
				base.m000063(p1);
			}
			base.m000063(p2, this.DoReadItem(p0));
		}

		// Token: 0x060007D5 RID: 2005 RVA: 0x000193E0 File Offset: 0x000175E0
		internal virtual int m000006(BinaryWriter p0)
		{
			if (base.p00005a == 0)
			{
				return 0;
			}
			for (int i = 0; i < base.p000059; i++)
			{
				p0.Write(base.m00018e(i));
			}
			for (int j = 0; j < base.p00005a; j++)
			{
				if (base.m000190(j) != null)
				{
					if (base.m000190(j) is int)
					{
						p0.Write((int)base.m000190(j));
					}
					else
					{
						if (!(base.m000190(j) is i0001ad))
						{
							throw new InvalidOperationException(string.Intern("Cannot write PLCF item because it does not expose IWritable interface."));
						}
						i0001ad i0001ad = (i0001ad)base.m000190(j);
						i0001ad.m000006(p0);
					}
				}
			}
			return this.p00013c;
		}

		// Token: 0x060007D6 RID: 2006 RVA: 0x00019490 File Offset: 0x00017690
		internal void m001294(int p0)
		{
			for (int i = 0; i < base.p000059; i++)
			{
				base.m00018f(i, p0 + base.m00018e(i) * 2);
			}
		}

		// Token: 0x0400047B RID: 1147
		private const int f001e31 = 4;

		// Token: 0x0400047C RID: 1148
		private readonly int f000bcb;
	}
}
