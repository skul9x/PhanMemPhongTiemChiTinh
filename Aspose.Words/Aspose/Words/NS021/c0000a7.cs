using System;
using System.Collections;
using System.IO;
using System.Text;
using Aspose.Words.NS003;
using Aspose.Words.NS013;

namespace Aspose.Words.NS021
{
	// Token: 0x02000294 RID: 660
	internal abstract class c0000a7
	{
		// Token: 0x060016BB RID: 5819 RVA: 0x0006385C File Offset: 0x00061A5C
		internal c0000a7(int plcfStructureSize)
		{
			this.f00034b = new Hashtable();
			this.f00034c = new c000090(plcfStructureSize);
			this.f00034d = new MemoryStream(512);
			this.f00034e = new BinaryWriter(this.f00034d, Encoding.Unicode);
			this.f00034f = 510;
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x000638B8 File Offset: 0x00061AB8
		internal bool m000063(int p0, int p1, i0001b0 p2)
		{
			int num = 0;
			int hashCode = p2.GetHashCode();
			if (this.f00034b.Contains(hashCode))
			{
				if (!this.m00019b(0))
				{
					return false;
				}
				num = (int)this.f00034b[hashCode];
			}
			else
			{
				int num2 = p2.m000031(true);
				if (c0001c3.m00063f((long)num2))
				{
					num2++;
				}
				if (!this.m00019b(num2))
				{
					return false;
				}
				if (num2 > 0)
				{
					this.f00034f -= num2;
					this.f00034d.Seek((long)this.f00034f, SeekOrigin.Begin);
					p2.m000006(this.f00034e, true);
					num = this.f00034f / 2;
					this.f00034b[hashCode] = num;
				}
			}
			this.f00034c.m000063(p0, p1, this.NewStructure(Convert.ToByte(num)));
			return true;
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00063994 File Offset: 0x00061B94
		internal c0000a6 m00019a()
		{
			this.f00034d.Seek(0L, SeekOrigin.Begin);
			this.f00034c.m000006(this.f00034e);
			this.f00034d.Seek(511L, SeekOrigin.Begin);
			this.f00034e.Write((byte)this.f00034c.p00005a);
			return new c0000a6(this.f00034c.p000057, this.f00034c.p000058, this.f00034d.ToArray());
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x00063A14 File Offset: 0x00061C14
		internal int p00005f
		{
			get
			{
				return this.f00034f - this.f00034c.p00013c;
			}
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x00063A28 File Offset: 0x00061C28
		private bool m00019b(int p0)
		{
			return this.p00005f >= this.f00034c.p00056c + p0;
		}

		// Token: 0x060016C0 RID: 5824
		protected abstract object NewStructure(byte lastPXWordOffset);

		// Token: 0x04001604 RID: 5636
		private const int f00034a = 512;

		// Token: 0x04001605 RID: 5637
		private Hashtable f00034b;

		// Token: 0x04001606 RID: 5638
		private c000090 f00034c;

		// Token: 0x04001607 RID: 5639
		private MemoryStream f00034d;

		// Token: 0x04001608 RID: 5640
		private BinaryWriter f00034e;

		// Token: 0x04001609 RID: 5641
		private int f00034f;
	}
}
