using System;
using System.IO;
using Aspose.Words.NS014;
using Aspose.Words.NS016;

namespace Aspose.Words.NS011
{
	// Token: 0x02000125 RID: 293
	internal class c00026a : c000269
	{
		// Token: 0x06000BAF RID: 2991 RVA: 0x000304D8 File Offset: 0x0002E6D8
		internal c00026a(int id, int dataLength) : base(id, dataLength)
		{
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x000304E4 File Offset: 0x0002E6E4
		private c00026a(int id, int itemCount, int itemSize) : base(id, c00026a.m0007de(itemCount, itemSize))
		{
			this.f000bc9 = itemCount;
			this.f000bca = itemCount;
			this.f000bcb = itemSize;
			this.f0001e8 = new byte[this.f000bcb * this.f000bc9];
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00030524 File Offset: 0x0002E724
		internal c00026a(int id, c0002a4[] colors) : this(id, colors.Length, 8)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				for (int i = 0; i < colors.Length; i++)
				{
					binaryWriter.Write(c00004d.m00009c(colors[i].f0008dd));
					binaryWriter.Write(colors[i].f000cde);
				}
			}
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x000305A4 File Offset: 0x0002E7A4
		internal c00026a(int id, c0001c6[] values) : this(id, values.Length, 12)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				for (int i = 0; i < values.Length; i++)
				{
					binaryWriter.Write(values[i].f000944);
					binaryWriter.Write(values[i].f000945);
					binaryWriter.Write(values[i].f000946);
				}
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00030630 File Offset: 0x0002E830
		internal c00026a(int id, c0002a3[] values) : this(id, values.Length, 8)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				for (int i = 0; i < values.Length; i++)
				{
					binaryWriter.Write(c00026a.m0007e5(values[i].f000cdc));
					binaryWriter.Write(c00026a.m0007e5(values[i].f000cdd));
				}
			}
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x000306B4 File Offset: 0x0002E8B4
		internal c00026a(int id, c000193[] values) : this(id, values.Length, 8)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				for (int i = 0; i < values.Length; i++)
				{
					binaryWriter.Write((byte)values[i].f000897);
					binaryWriter.Write((byte)values[i].f000088);
					binaryWriter.Write((short)values[i].f000898);
					binaryWriter.Write((short)values[i].f000899);
					binaryWriter.Write((short)values[i].f00089a);
				}
			}
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00030768 File Offset: 0x0002E968
		internal c00026a(int id, c000191[] values) : this(id, values.Length, 36)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				for (int i = 0; i < values.Length; i++)
				{
					binaryWriter.Write(values[i].m00053b());
					binaryWriter.Write(values[i].f0007dc.f00075f);
					binaryWriter.Write(values[i].f0007dd.f00075f);
					binaryWriter.Write(values[i].f0007de.f00075f);
					binaryWriter.Write(values[i].f0007df.f00075f);
					binaryWriter.Write(values[i].f0007e0.f00075f);
					binaryWriter.Write(values[i].f0007e1.f00075f);
					binaryWriter.Write(values[i].f0007e2.f00075f);
					binaryWriter.Write(values[i].f0007e3.f00075f);
				}
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x00030890 File Offset: 0x0002EA90
		internal c00026a(int id, c000190 rect) : this(id, 1, 16)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(c00026a.m0007e5(rect.f0007d2));
				binaryWriter.Write(c00026a.m0007e5(rect.f000098));
				binaryWriter.Write(c00026a.m0007e5(rect.f0007d3));
				binaryWriter.Write(c00026a.m0007e5(rect.f0007d4));
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00030920 File Offset: 0x0002EB20
		internal c00026a(int id, int[] values) : this(id, values.Length, 4)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				for (int i = 0; i < values.Length; i++)
				{
					binaryWriter.Write(values[i]);
				}
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00030980 File Offset: 0x0002EB80
		internal c00026a(int id, c0002a2[] values) : this(id, values.Length, 2)
		{
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				for (int i = 0; i < values.Length; i++)
				{
					int num = c00026b.m0007ee(values[i]);
					binaryWriter.Write((ushort)num);
				}
			}
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x000309F0 File Offset: 0x0002EBF0
		private static int m0007de(int p0, int p1)
		{
			return 6 + p0 * p1;
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x000309F8 File Offset: 0x0002EBF8
		internal override void m0006c4(BinaryReader p0)
		{
			if (base.p0001ca == 0)
			{
				return;
			}
			this.f000bc9 = (int)p0.ReadUInt16();
			this.f000bca = (int)p0.ReadUInt16();
			this.f000bcb = (int)p0.ReadUInt16();
			if (this.f000bcb == 65520)
			{
				this.f000bcb = 4;
			}
			this.f0001e8 = p0.ReadBytes(this.f000bc9 * this.f000bcb);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x00030A60 File Offset: 0x0002EC60
		internal override void m00075d(BinaryWriter p0)
		{
			p0.Write((short)this.f000bc9);
			p0.Write((short)this.f000bca);
			p0.Write((short)this.f000bcb);
			p0.Write(this.f0001e8);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x00030A98 File Offset: 0x0002EC98
		internal c0002a4[] m0007df()
		{
			if (this.f000bc9 == 0)
			{
				return new c0002a4[0];
			}
			c0002a4[] result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				c0002a4[] array = new c0002a4[this.f000bc9];
				for (int i = 0; i < array.Length; i++)
				{
					array[i].f0008dd = c00004d.m00009d(binaryReader.ReadInt32());
					array[i].f000cde = binaryReader.ReadInt32();
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x00030B2C File Offset: 0x0002ED2C
		internal c0001c6[] m0007e0()
		{
			if (this.f000bc9 == 0)
			{
				return new c0001c6[0];
			}
			c0001c6[] result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				c0001c6[] array = new c0001c6[this.f000bc9];
				for (int i = 0; i < array.Length; i++)
				{
					array[i].f000944 = binaryReader.ReadInt32();
					array[i].f000945 = binaryReader.ReadInt32();
					array[i].f000946 = binaryReader.ReadInt32();
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x00030BCC File Offset: 0x0002EDCC
		internal c0002a3[] m0007e1()
		{
			if (this.f000bc9 == 0)
			{
				return new c0002a3[0];
			}
			c0002a3[] result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				c0002a3[] array = new c0002a3[this.f000bc9];
				int num = this.f000bcb;
				if (num != 4)
				{
					if (num != 8)
					{
						throw new InvalidOperationException(string.Intern("Unknown format for shape path."));
					}
					for (int i = 0; i < array.Length; i++)
					{
						array[i].f000cdc = c00026a.m0007e6(binaryReader.ReadInt32());
						array[i].f000cdd = c00026a.m0007e6(binaryReader.ReadInt32());
					}
				}
				else
				{
					for (int j = 0; j < array.Length; j++)
					{
						array[j].f000cdc.f00075f = (int)binaryReader.ReadInt16();
						array[j].f000cdd.f00075f = (int)binaryReader.ReadInt16();
					}
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x00030CD8 File Offset: 0x0002EED8
		internal c000191[] m0007e2()
		{
			if (this.f000bc9 == 0)
			{
				return new c000191[0];
			}
			c000191[] result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				c000191[] array = new c000191[this.f000bc9];
				for (int i = 0; i < array.Length; i++)
				{
					int num = binaryReader.ReadInt32();
					array[i].f0007d5 = ((num & 8192) != 0);
					array[i].f0007d6 = ((num & 32) != 0);
					array[i].f0007d7 = ((num & 16) != 0);
					array[i].f0007d8 = ((num & 8) != 0);
					array[i].f0007d9 = ((num & 4) != 0);
					array[i].f0007db = ((num & 2) != 0);
					array[i].f0007da = ((num & 1) != 0);
					array[i].f0007dc = c00026a.m0007e3(binaryReader, true);
					array[i].f0007dd = c00026a.m0007e3(binaryReader, true);
					array[i].f0007de = c00026a.m0007e3(binaryReader, (num & 2048) != 0);
					array[i].f0007df = c00026a.m0007e3(binaryReader, (num & 4096) != 0);
					array[i].f0007e0 = c00026a.m0007e3(binaryReader, (num & 128) != 0);
					array[i].f0007e1 = c00026a.m0007e3(binaryReader, (num & 256) != 0);
					array[i].f0007e2 = c00026a.m0007e3(binaryReader, (num & 512) != 0);
					array[i].f0007e3 = c00026a.m0007e3(binaryReader, (num & 1024) != 0);
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x00030EE4 File Offset: 0x0002F0E4
		private static c000182 m0007e3(BinaryReader p0, bool p1)
		{
			return new c000182
			{
				f00075f = p0.ReadInt32(),
				f00075e = p1
			};
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x00030F10 File Offset: 0x0002F110
		internal c000190 m0007e4()
		{
			if (this.f000bcb == 0)
			{
				return default(c000190);
			}
			c000190 result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				c000190 c;
				c.f0007d2 = c00026a.m0007e6(binaryReader.ReadInt32());
				c.f000098 = c00026a.m0007e6(binaryReader.ReadInt32());
				c.f0007d3 = c00026a.m0007e6(binaryReader.ReadInt32());
				c.f0007d4 = c00026a.m0007e6(binaryReader.ReadInt32());
				result = c;
			}
			return result;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x00030FAC File Offset: 0x0002F1AC
		internal static int m0007e5(c000182 p0)
		{
			int num = p0.f00075f;
			if (p0.f00075e && c00026a.m0007e7(num))
			{
				num |= int.MinValue;
			}
			return num;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x00030FDC File Offset: 0x0002F1DC
		internal static c000182 m0007e6(int p0)
		{
			if ((p0 & -2147483648) != 0)
			{
				int num = p0 & int.MaxValue;
				if (c00026a.m0007e7(num))
				{
					return new c000182(num, true);
				}
			}
			return new c000182(p0, false);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00031014 File Offset: 0x0002F214
		private static bool m0007e7(int p0)
		{
			return p0 >= 0 && p0 <= 127;
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00031024 File Offset: 0x0002F224
		internal c000193[] m0007e8()
		{
			if (this.f000bc9 == 0)
			{
				return new c000193[0];
			}
			c000193[] result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				c000193[] array = new c000193[this.f000bc9];
				for (int i = 0; i < array.Length; i++)
				{
					array[i].f000897 = (enum000189)binaryReader.ReadByte();
					array[i].f000088 = (int)binaryReader.ReadByte();
					array[i].f000898 = (int)binaryReader.ReadInt16();
					array[i].f000899 = (int)binaryReader.ReadInt16();
					array[i].f00089a = (int)binaryReader.ReadInt16();
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x000310E8 File Offset: 0x0002F2E8
		internal c0002a2[] m0007e9()
		{
			if (this.f000bc9 == 0)
			{
				return new c0002a2[0];
			}
			c0002a2[] result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				c0002a2[] array = new c0002a2[this.f000bc9];
				for (int i = 0; i < array.Length; i++)
				{
					int p = (int)binaryReader.ReadUInt16();
					array[i] = c00026b.m0007ed(p);
				}
				result = array;
			}
			return result;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00031170 File Offset: 0x0002F370
		internal int[] m0007ea()
		{
			if (this.f000bc9 == 0)
			{
				return new int[0];
			}
			int[] result;
			using (MemoryStream memoryStream = new MemoryStream(this.f0001e8))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				int[] array = new int[this.f000bc9];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = binaryReader.ReadInt32();
				}
				result = array;
			}
			return result;
		}

		// Token: 0x0400091A RID: 2330
		private const int f000bc8 = -2147483648;

		// Token: 0x0400091B RID: 2331
		private int f000bc9;

		// Token: 0x0400091C RID: 2332
		private int f000bca;

		// Token: 0x0400091D RID: 2333
		private int f000bcb;

		// Token: 0x0400091E RID: 2334
		private byte[] f0001e8;
	}
}
