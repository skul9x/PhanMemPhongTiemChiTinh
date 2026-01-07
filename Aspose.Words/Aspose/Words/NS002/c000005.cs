using System;
using System.IO;
using Aspose.Words.Markup;
using Aspose.Words.NS003;
using Aspose.Words.NS007;

namespace Aspose.Words.NS002
{
	// Token: 0x02000083 RID: 131
	internal class c000005 : i0001ad, i0001b1
	{
		// Token: 0x060006EB RID: 1771 RVA: 0x00011004 File Offset: 0x0000F204
		internal c000005()
		{
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001100C File Offset: 0x0000F20C
		internal c000005(BinaryReader reader)
		{
			this.f001ded = (int)reader.ReadUInt16();
			this.f00183f = (int)reader.ReadUInt16();
			this.f001dee = (int)reader.ReadInt16();
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00011038 File Offset: 0x0000F238
		void i0001ad.m000006(BinaryWriter p0)
		{
			p0.Write((ushort)this.f001ded);
			p0.Write((ushort)this.f00183f);
			p0.Write((short)this.f001dee);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00011064 File Offset: 0x0000F264
		void i0001b1.m0005dd(c0000b6 p0, int p1)
		{
			c000004 p2 = p0.p000073;
			SmartTag smartTag = p0.p000076.m0005da();
			c00000d c00000d = p2.m000015(p1);
			c000015 c = p2.m000016(c00000d.f000012);
			smartTag.Element = c.f000034;
			smartTag.Uri = c.f000033;
			for (int i = 0; i < c00000d.f000013.Length; i++)
			{
				string name = p2.m000017(c00000d.f000013[i]);
				string value = p2.m000017(c00000d.f000014[i]);
				smartTag.Properties.m000c2f(new CustomXmlProperty(name, "", value));
			}
		}

		// Token: 0x0400041F RID: 1055
		internal const int f0000d5 = 6;

		// Token: 0x04000420 RID: 1056
		internal int f001ded;

		// Token: 0x04000421 RID: 1057
		internal int f00183f;

		// Token: 0x04000422 RID: 1058
		internal int f001dee;
	}
}
