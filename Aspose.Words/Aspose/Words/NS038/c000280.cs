using System;
using System.IO;

namespace Aspose.Words.NS038
{
	// Token: 0x0200035C RID: 860
	internal class c000280
	{
		// Token: 0x06001EB2 RID: 7858 RVA: 0x000A673C File Offset: 0x000A493C
		internal c000280()
		{
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x000A674C File Offset: 0x000A494C
		internal void m00001a(BinaryReader p0)
		{
			this.f000a80 = p0.ReadUInt32();
			this.f000a46 = p0.ReadInt32();
			this.f000c1c = p0.ReadInt32();
			this.f000c1d = p0.ReadUInt16();
			this.f000c1e = p0.ReadUInt16();
			this.f000c1f = p0.ReadUInt32();
			this.f000c20 = p0.ReadUInt32();
			this.f000c21 = p0.ReadInt32();
			this.f000c22 = p0.ReadInt32();
			this.f000c23 = p0.ReadUInt32();
			this.f000c24 = p0.ReadUInt32();
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000A67E0 File Offset: 0x000A49E0
		internal void m000006(BinaryWriter p0)
		{
			p0.Write(this.f000a80);
			p0.Write(this.f000a46);
			p0.Write(this.f000c1c);
			p0.Write(this.f000c1d);
			p0.Write(this.f000c1e);
			p0.Write(this.f000c1f);
			p0.Write(this.f000c20);
			p0.Write(this.f000c21);
			p0.Write(this.f000c22);
			p0.Write(this.f000c23);
			p0.Write(this.f000c24);
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001EB5 RID: 7861 RVA: 0x000A6874 File Offset: 0x000A4A74
		internal int p0001cb
		{
			get
			{
				if (this.f000c1e == 32)
				{
					if (this.f000c1f == 3U)
					{
						return 12;
					}
					return 0;
				}
				else
				{
					if (this.f000c1e == 24)
					{
						return 0;
					}
					int num = (int)((this.f000c23 != 0U) ? this.f000c23 : (1U << (int)this.f000c1e));
					return num * 4;
				}
			}
		}

		// Token: 0x040019D0 RID: 6608
		internal const int f0000d5 = 40;

		// Token: 0x040019D1 RID: 6609
		internal uint f000a80 = 40U;

		// Token: 0x040019D2 RID: 6610
		internal int f000a46;

		// Token: 0x040019D3 RID: 6611
		internal int f000c1c;

		// Token: 0x040019D4 RID: 6612
		internal ushort f000c1d;

		// Token: 0x040019D5 RID: 6613
		internal ushort f000c1e;

		// Token: 0x040019D6 RID: 6614
		internal uint f000c1f;

		// Token: 0x040019D7 RID: 6615
		internal uint f000c20;

		// Token: 0x040019D8 RID: 6616
		internal int f000c21;

		// Token: 0x040019D9 RID: 6617
		internal int f000c22;

		// Token: 0x040019DA RID: 6618
		internal uint f000c23;

		// Token: 0x040019DB RID: 6619
		internal uint f000c24;
	}
}
