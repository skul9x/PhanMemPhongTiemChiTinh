using System;
using System.IO;
using System.Text;
using Aspose.Words.Fields;
using Aspose.Words.NS003;
using Aspose.Words.NS008;
using Aspose.Words.NS055;

namespace Aspose.Words.NS016
{
	// Token: 0x0200025A RID: 602
	internal class c000231
	{
		// Token: 0x0600142C RID: 5164 RVA: 0x00052D7C File Offset: 0x00050F7C
		internal static c0004d2 m000759(BinaryReader p0)
		{
			c0004d2 c0004d = new c0004d2();
			long position = p0.BaseStream.Position;
			c00022e c00022e = new c00022e(p0);
			if (c00022e.f000b22 == c00022e.f000b23)
			{
				return c0004d;
			}
			c000231.m0006c4(p0, c0004d);
			p0.BaseStream.Position = position + (long)c00022e.f000b22;
			return c0004d;
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00052DD0 File Offset: 0x00050FD0
		internal static void m00075a(FormField p0, BinaryWriter p1)
		{
			long position = p1.BaseStream.Position;
			c00022e c00022e = new c00022e();
			c00022e.m000006(p1);
			c000231.m00075d(p0.p000358, p0.p0006d6, p1);
			long position2 = p1.BaseStream.Position;
			c00022e.f000b22 = Convert.ToInt32(position2 - position);
			p1.BaseStream.Seek(position, SeekOrigin.Begin);
			c00022e.m000006(p1);
			p1.BaseStream.Seek(position2, SeekOrigin.Begin);
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x00052E48 File Offset: 0x00051048
		internal static c0004d2 m00075b(byte[] p0)
		{
			c0004d2 c0004d = new c0004d2();
			MemoryStream input = new MemoryStream(p0);
			BinaryReader p = new BinaryReader(input, Encoding.Unicode);
			c000231.m0006c4(p, c0004d);
			return c0004d;
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x00052E78 File Offset: 0x00051078
		internal static MemoryStream m00075c(FormField p0)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter p = new BinaryWriter(memoryStream, Encoding.Unicode);
			c000231.m00075d(p0.p000358, p0.p0006d6, p);
			return memoryStream;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x00052EAC File Offset: 0x000510AC
		private static void m0006c4(BinaryReader p0, c0004d2 p1)
		{
			uint num = p0.ReadUInt32();
			bool flag = num == uint.MaxValue;
			if (!flag)
			{
				p0.BaseStream.Seek(-4L, SeekOrigin.Current);
			}
			int num2 = (int)p0.ReadUInt16();
			enum0004ce enum0004ce = (enum0004ce)(num2 & 3);
			int num3 = (num2 & 124) >> 2;
			switch (enum0004ce)
			{
			case enum0004ce.f001732:
				if (num3 != 25)
				{
					p1.p000374 = (num3 != 0);
				}
				break;
			case enum0004ce.f001733:
				if (num3 != 25)
				{
					p1.p000377 = num3;
				}
				break;
			}
			p1.p000369 = ((num2 & 128) != 0);
			p1.p00036b = ((num2 & 256) != 0);
			p1.p000365 = ((num2 & 512) == 0);
			p1.p000371 = ((num2 & 1024) == 0);
			p1.p00036e = (TextFormFieldType)((num2 & 14336) >> 11);
			p1.p000366 = ((num2 & 16384) != 0);
			p1.p00036d = (int)p0.ReadUInt16();
			p1.p000372 = (int)p0.ReadUInt16();
			if (!flag)
			{
				p0.ReadUInt16();
			}
			p1.p0000a1 = c00002c.m00004f(p0, flag, true);
			switch (enum0004ce)
			{
			case enum0004ce.f001731:
			{
				string p00036f = c00002c.m00004f(p0, flag, true);
				if (num3 != 25)
				{
					p1.p00036f = p00036f;
				}
				break;
			}
			case enum0004ce.f001732:
				p1.p000373 = (p0.ReadUInt16() != 0);
				break;
			case enum0004ce.f001733:
				p1.p000376 = (int)p0.ReadUInt16();
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unsupported form field type."));
			}
			p1.p000370 = c00002c.m00004f(p0, flag, true);
			p1.p00036a = c00002c.m00004f(p0, flag, true);
			p1.p00036c = c00002c.m00004f(p0, flag, true);
			p1.p000367 = c00002c.m00004f(p0, flag, true);
			p1.p000368 = c00002c.m00004f(p0, flag, true);
			if (enum0004ce == enum0004ce.f001733)
			{
				p0.ReadInt16();
				int num4;
				if (!flag)
				{
					num4 = (int)p0.ReadInt16();
					p0.ReadInt16();
					p0.ReadInt16();
					p0.ReadInt16();
					p0.ReadBytes(num4 * 2);
				}
				else
				{
					num4 = p0.ReadInt32();
				}
				for (int i = 0; i < num4; i++)
				{
					p1.p000379.Add(c00002c.m00004f(p0, flag, false));
				}
			}
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x000530D0 File Offset: 0x000512D0
		private static void m00075d(c0004d2 p0, enum0004ce p1, BinaryWriter p2)
		{
			p2.Write(uint.MaxValue);
			int num = 0;
			num |= (int)p1;
			num |= c000231.m00075e(p0, p1) << 2;
			num |= (p0.p000369 ? 128 : 0);
			num |= (p0.p00036b ? 256 : 0);
			num |= ((!p0.p000365) ? 512 : 0);
			num |= ((!p0.p000371) ? 1024 : 0);
			num |= (int)((int)p0.p00036e << 11);
			num |= (p0.p000366 ? 16384 : 0);
			num |= ((p1 == enum0004ce.f001733) ? 32768 : 0);
			p2.Write((ushort)num);
			p2.Write((ushort)p0.p00036d);
			p2.Write((ushort)p0.p000372);
			c00002c.m000050(p0.p0000a1, p2, true, true);
			switch (p1)
			{
			case enum0004ce.f001731:
				c00002c.m000050(p0.p00036f, p2, true, true);
				break;
			case enum0004ce.f001732:
				p2.Write(p0.p000373 ? 1 : 0);
				break;
			case enum0004ce.f001733:
				p2.Write((ushort)p0.p000376);
				break;
			default:
				throw new InvalidOperationException(string.Intern("Unknown form field type."));
			}
			c00002c.m000050(p0.p000370, p2, true, true);
			c00002c.m000050(p0.p00036a, p2, true, true);
			c00002c.m000050(p0.p00036c, p2, true, true);
			c00002c.m000050(p0.p000367, p2, true, true);
			c00002c.m000050(p0.p000368, p2, true, true);
			if (p1 == enum0004ce.f001733)
			{
				p2.Write(ushort.MaxValue);
				p2.Write((uint)p0.p000379.Count);
				for (int i = 0; i < p0.p000379.Count; i++)
				{
					c00002c.m000050(p0.p000379[i], p2, true, false);
				}
			}
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x00053294 File Offset: 0x00051494
		internal static int m00075e(c0004d2 p0, enum0004ce p1)
		{
			switch (p1)
			{
			case enum0004ce.f001732:
				if (!p0.p000375)
				{
					return 25;
				}
				if (!p0.p000374)
				{
					return 0;
				}
				return 1;
			case enum0004ce.f001733:
				if (p0.p000378)
				{
					return p0.p000377;
				}
				return 25;
			default:
				return 0;
			}
		}

		// Token: 0x040014E8 RID: 5352
		internal const int f000b4b = 25;
	}
}
