using System;
using System.IO;

namespace Aspose.Words.NS013
{
	// Token: 0x020001B0 RID: 432
	internal class c000194
	{
		// Token: 0x06000FA2 RID: 4002 RVA: 0x0003BFF8 File Offset: 0x0003A1F8
		private c000194()
		{
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0003C000 File Offset: 0x0003A200
		public c000194(Stream stream)
		{
			this.f000053 = new BinaryReader(stream);
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0003C014 File Offset: 0x0003A214
		public Stream p000110
		{
			get
			{
				return this.f000053.BaseStream;
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0003C024 File Offset: 0x0003A224
		public int m00053d()
		{
			return c0001c3.m000636(this.f000053.ReadInt32());
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0003C038 File Offset: 0x0003A238
		public uint m00053e()
		{
			return c0001c3.m000637(this.f000053.ReadUInt32());
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0003C04C File Offset: 0x0003A24C
		public short m00053f()
		{
			return c0001c3.m000638(this.f000053.ReadInt16());
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0003C060 File Offset: 0x0003A260
		public ushort m000540()
		{
			return c0001c3.m000639(this.f000053.ReadUInt16());
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0003C074 File Offset: 0x0003A274
		public byte m000541()
		{
			return this.f000053.ReadByte();
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0003C084 File Offset: 0x0003A284
		public byte[] m000542(int p0)
		{
			return this.f000053.ReadBytes(p0);
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0003C094 File Offset: 0x0003A294
		public char[] m000543(int p0)
		{
			char[] array = new char[p0];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (char)this.f000053.ReadByte();
			}
			return array;
		}

		// Token: 0x04000ECD RID: 3789
		private BinaryReader f000053;
	}
}
