using System;
using System.Collections;
using System.IO;
using Aspose.Words.NS003;

namespace Aspose.Words.NS007
{
	// Token: 0x020000D9 RID: 217
	internal class c00009e
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x00023F14 File Offset: 0x00022114
		internal c00009e(c0000b1 fib, BinaryReader tableStreamReader)
		{
			this.f000343 = tableStreamReader;
			this.m00001a(enum0000b5.f000044, fib.f0003c7, fib.f0003c8, "PlcfFldMom");
			this.m00001a(enum0000b5.f000045, fib.f0003c9, fib.f0003ca, "PlcfFldHdr");
			this.m00001a(enum0000b5.f0004d5, fib.f0003cb, fib.f0003cc, "PlcfFldFtn");
			this.m00001a(enum0000b5.f00008f, fib.f0003cd, fib.f0003ce, "PlcfFldAtn");
			this.m00001a(enum0000b5.f0004d6, fib.f000407, fib.f000408, "PlcfFldEdn");
			this.m00001a(enum0000b5.f0004d7, fib.f000419, fib.f00041a, "PlcfFldTxbx");
			this.m00001a(enum0000b5.f0004d8, fib.f00041d, fib.f00041e, "PlcfFldHdrTxtbx");
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00023FE4 File Offset: 0x000221E4
		internal c00009d m000198(enum0000b5 p0, int p1)
		{
			Hashtable hashtable = this.f000345[p0] as Hashtable;
			return (c00009d)hashtable[p1];
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0002401C File Offset: 0x0002221C
		private void m000199(BinaryReader p0, int p1, int p2)
		{
			c00009d value = new c00009d(p0);
			this.f000344[p1] = value;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x00024044 File Offset: 0x00022244
		private void m00001a(enum0000b5 p0, int p1, int p2, string p3)
		{
			this.f000344 = new Hashtable();
			this.f000345[p0] = this.f000344;
			this.f000343.BaseStream.Seek((long)p1, SeekOrigin.Begin);
			c00008e.m00001a(this.f000343, p2, 2, new c00008f(this.m000199), p3);
		}

		// Token: 0x040007FF RID: 2047
		private BinaryReader f000343;

		// Token: 0x04000800 RID: 2048
		private Hashtable f000344;

		// Token: 0x04000801 RID: 2049
		private Hashtable f000345 = new Hashtable();
	}
}
