using System;
using System.Collections;
using System.IO;
using System.Reflection;

namespace Aspose.Words.NS003
{
	// Token: 0x020000B0 RID: 176
	internal class c0000b4
	{
		// Token: 0x06000838 RID: 2104 RVA: 0x0001C4FC File Offset: 0x0001A6FC
		internal c0000b4()
		{
		}

		// Token: 0x06000839 RID: 2105 RVA: 0x0001C51C File Offset: 0x0001A71C
		internal c0000b4(c0000b1 fib, BinaryReader tableStreamReader)
		{
			if (fib.f0003ea > 0)
			{
				this.f0004d4 = tableStreamReader;
				tableStreamReader.BaseStream.Seek((long)fib.f0003e9, SeekOrigin.Begin);
				for (;;)
				{
					switch (tableStreamReader.ReadByte())
					{
					case 1:
					{
						int grpprlSize = (int)tableStreamReader.ReadInt16();
						this.f0004d2.Add(new c000094(tableStreamReader, grpprlSize));
						continue;
					}
					case 2:
						goto IL_77;
					}
					break;
				}
				throw new InvalidOperationException(string.Intern("Unknown format of the piece table."));
				IL_77:
				this.m0001b3();
				return;
			}
			c000098 value = new c000098(0, fib.f000393, fib.f000387, false);
			this.f0004d3.Add(value);
		}

		// Token: 0x0600083A RID: 2106 RVA: 0x0001C5DC File Offset: 0x0001A7DC
		internal void m000006(BinaryWriter p0)
		{
			c000090 c = new c000090(c000098.f0000d5);
			foreach (object obj in this.f0004d3)
			{
				c000098 c2 = (c000098)obj;
				c.m000063(c2.p00056e.p00005b, c2.p00056e.p00005c, c2);
			}
			p0.Write(2);
			p0.Write((uint)c.p00013c);
			c.m000006(p0);
		}

		// Token: 0x0600083B RID: 2107 RVA: 0x0001C674 File Offset: 0x0001A874
		internal int m0001b2(int p0)
		{
			for (int i = 0; i < this.f0004d3.Count; i++)
			{
				c000098 c = this.f0004d3.get_p000013(i);
				if (c.p00056e.m000066(p0))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x0001C6B8 File Offset: 0x0001A8B8
		internal c0000b4.c00020b p000074
		{
			get
			{
				return this.f0004d3;
			}
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x0001C6C0 File Offset: 0x0001A8C0
		private void m0001b3()
		{
			int p = this.f0004d4.ReadInt32();
			c00008e.m00001a(this.f0004d4, p, c000098.f0000d5, new c00008f(this.m0001b4), "PlcfPcd");
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x0001C6FC File Offset: 0x0001A8FC
		private void m0001b4(BinaryReader p0, int p1, int p2)
		{
			c000098 value = new c000098(p0, p1, p2, this.f0004d2);
			this.f0004d3.Add(value);
			bool flag = c0000b4.f00000d;
		}

		// Token: 0x040005E9 RID: 1513
		private readonly c000095 f0004d2 = new c000095();

		// Token: 0x040005EA RID: 1514
		private readonly c0000b4.c00020b f0004d3 = new c0000b4.c00020b();

		// Token: 0x040005EB RID: 1515
		private readonly BinaryReader f0004d4;

		// Token: 0x040005EC RID: 1516
		internal static bool f00000d;

		// Token: 0x020000B1 RID: 177
		[DefaultMember("Item")]
		internal class c00020b : ArrayList
		{
			// Token: 0x170002AE RID: 686
			// (get) Token: 0x06000840 RID: 2112 RVA: 0x0001C734 File Offset: 0x0001A934
			// (set) Token: 0x06000841 RID: 2113 RVA: 0x0001C744 File Offset: 0x0001A944
			internal c000098 p000013
			{
				get
				{
					return base[p0] as c000098;
				}
				set
				{
					base[p0] = value;
				}
			}
		}
	}
}
