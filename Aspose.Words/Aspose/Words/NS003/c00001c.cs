using System;
using System.Collections.Specialized;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x0200008B RID: 139
	internal class c00001c
	{
		// Token: 0x06000708 RID: 1800 RVA: 0x000115B8 File Offset: 0x0000F7B8
		private c00001c()
		{
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000115C0 File Offset: 0x0000F7C0
		internal static void m00001a(BinaryReader p0, int p1, StringCollection p2)
		{
			c00001c.m00001a(p0, p1, new c000024(new c00001c
			{
				f000008 = p2
			}.m000036));
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000115F0 File Offset: 0x0000F7F0
		internal static void m00001a(BinaryReader p0, int p1, c000024 p2)
		{
			if (p1 == 0)
			{
				return;
			}
			long position = p0.BaseStream.Position;
			int num = (int)p0.ReadUInt16();
			bool flag = num == 65535;
			int num2 = flag ? ((int)p0.ReadInt16()) : num;
			int num3 = (int)p0.ReadInt16();
			if (num2 == 0 && num3 > 0)
			{
				num2 = 1;
			}
			for (int i = 0; i < num2; i++)
			{
				int p3 = (int)(flag ? p0.ReadInt16() : ((short)p0.ReadByte()));
				string name = new string(c00002c.m00005d(p0, flag, p3));
				p2(name, p0, num3);
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00011678 File Offset: 0x0000F878
		internal static int m000006(BinaryWriter p0, StringCollection p1)
		{
			if (p1.Count == 0)
			{
				return 0;
			}
			long position = p0.BaseStream.Position;
			p0.Write(ushort.MaxValue);
			p0.Write((short)p1.Count);
			p0.Write(0);
			for (int i = 0; i < p1.Count; i++)
			{
				c00002c.m000050(p1[i], p0, true, false);
			}
			return (int)(p0.BaseStream.Position - position);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000116EC File Offset: 0x0000F8EC
		private void m000036(string p0, BinaryReader p1, int p2)
		{
			this.f000008.Add(p0);
		}

		// Token: 0x0400042E RID: 1070
		private StringCollection f000008;
	}
}
