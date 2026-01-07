using System;
using System.IO;
using System.Reflection;

namespace Aspose.Words.NS003
{
	// Token: 0x020000AB RID: 171
	[DefaultMember("Item")]
	internal class c0000a1 : c000090
	{
		// Token: 0x06000816 RID: 2070 RVA: 0x00019D94 File Offset: 0x00017F94
		internal c0000a1() : base(12)
		{
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00019DA0 File Offset: 0x00017FA0
		internal c0000a1(c0000b1 fib, BinaryReader docStreamReader, BinaryReader tableStreamReader) : this()
		{
			bool flag = c0000a1.f00000d;
			this.f001e4e = docStreamReader;
			base.m00001a(tableStreamReader, fib.f0003b3, fib.f0003b4);
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x00019DC8 File Offset: 0x00017FC8
		internal c0000a0 p000013
		{
			get
			{
				return (c0000a0)base.m000190(p0);
			}
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00019DD8 File Offset: 0x00017FD8
		protected override object DoReadItem(BinaryReader reader)
		{
			c0000a0 c0000a = new c0000a0(reader);
			if (c0000a.f001e4a != 4294967295U)
			{
				this.f001e4e.BaseStream.Seek((long)((ulong)c0000a.f001e4a), SeekOrigin.Begin);
				c0000a.f001e4d = new c0000a2(this.f001e4e);
			}
			return c0000a;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00019E20 File Offset: 0x00018020
		internal void m0012b2(BinaryWriter p0)
		{
			for (int i = 0; i < base.p00005a; i++)
			{
				c0000a0 c0000a = this.get_p000013(i);
				c0000a.f001e4c = uint.MaxValue;
				if (c0000a.f001e4d.p00005d.Length > 0)
				{
					c0000a.f001e4a = Convert.ToUInt32(p0.BaseStream.Position);
					c0000a.f001e4d.m000006(p0);
				}
				else
				{
					c0000a.f001e4a = uint.MaxValue;
				}
			}
		}

		// Token: 0x04000490 RID: 1168
		private readonly BinaryReader f001e4e;

		// Token: 0x04000491 RID: 1169
		internal static bool f00000d;
	}
}
