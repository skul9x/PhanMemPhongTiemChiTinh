using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x020000A8 RID: 168
	internal class c00009c : c000094, i0001b0
	{
		// Token: 0x060007FB RID: 2043 RVA: 0x00019AA8 File Offset: 0x00017CA8
		internal c00009c()
		{
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00019AB0 File Offset: 0x00017CB0
		internal c00009c(BinaryReader reader, bool isInFKP)
		{
			int count;
			if (isInFKP)
			{
				count = (int)reader.ReadByte();
			}
			else
			{
				count = (int)reader.ReadInt16();
			}
			base.p00005d = reader.ReadBytes(count);
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00019AE4 File Offset: 0x00017CE4
		internal c00009c(byte[] data) : base(data)
		{
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00019AF0 File Offset: 0x00017CF0
		public void m000006(BinaryWriter p0, bool p1)
		{
			if (p1)
			{
				p0.Write((byte)base.p00005d.Length);
			}
			else
			{
				p0.Write((short)base.p00005d.Length);
			}
			p0.Write(base.p00005d);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00019B24 File Offset: 0x00017D24
		public int m000031(bool p0)
		{
			if (!p0)
			{
				return 2 + base.p00005d.Length;
			}
			if (base.p00005d.Length == 0)
			{
				return 0;
			}
			return 1 + base.p00005d.Length;
		}
	}
}
