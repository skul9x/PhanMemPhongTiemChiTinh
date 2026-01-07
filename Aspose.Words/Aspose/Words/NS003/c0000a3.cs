using System;
using System.IO;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x020000AD RID: 173
	internal class c0000a3 : c000094, i0001b0
	{
		// Token: 0x0600081F RID: 2079 RVA: 0x00019EE4 File Offset: 0x000180E4
		internal c0000a3()
		{
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00019EEC File Offset: 0x000180EC
		internal c0000a3(BinaryReader reader, bool isInFKP)
		{
			int num;
			if (isInFKP)
			{
				byte b = reader.ReadByte();
				if (b == 0)
				{
					bool flag = c0000a3.f00000d;
					b = reader.ReadByte();
					num = (int)(b * 2);
				}
				else
				{
					num = (int)(b * 2 - 1);
				}
			}
			else
			{
				num = (int)reader.ReadInt16();
			}
			int num2;
			if (num > 0)
			{
				this.f001e52 = (int)reader.ReadInt16();
				num2 = num - 2;
			}
			else
			{
				num2 = 0;
			}
			if (num2 > 0)
			{
				base.p00005d = reader.ReadBytes(num2);
				return;
			}
			base.p00005d = new byte[0];
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00019F64 File Offset: 0x00018164
		internal c0000a3(int istd, byte[] data)
		{
			this.f001e52 = istd;
			base.p00005d = data;
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00019F7C File Offset: 0x0001817C
		public override int GetHashCode()
		{
			return base.GetHashCode() ^ this.f001e52;
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x00019F8C File Offset: 0x0001818C
		internal bool Equals(c0000a3 rhs)
		{
			return base.Equals(rhs) && this.f001e52 == rhs.f001e52;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00019FA8 File Offset: 0x000181A8
		internal new string ToString()
		{
			return string.Format(string.Intern("PAPX, istd:{0}, {1}"), this.f001e52, base.ToString());
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x00019FCC File Offset: 0x000181CC
		internal void m0001d8(c000094 p0)
		{
			byte[] array = new byte[base.p00005d.Length + p0.p00005d.Length];
			base.p00005d.CopyTo(array, 0);
			p0.p00005d.CopyTo(array, base.p00005d.Length);
			base.p00005d = array;
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x0001A018 File Offset: 0x00018218
		internal int p0002ee
		{
			get
			{
				return this.f001e52;
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001A020 File Offset: 0x00018220
		internal static c000094 m0012b3(BinaryReader p0, int p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("reader");
			}
			p0.BaseStream.Seek((long)p1, SeekOrigin.Begin);
			int grpprlSize = (int)p0.ReadInt16();
			c000094 result = new c000094(p0, grpprlSize);
			bool flag = c0000a3.f00000d;
			return result;
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001A060 File Offset: 0x00018260
		internal static bool m0012b4(c0000a3 p0)
		{
			return p0.p00005d.Length > 485;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001A074 File Offset: 0x00018274
		internal static c0000a3 m0012b5(Stream p0, c0000a3 p1)
		{
			int p2 = (int)p0.Position;
			BinaryWriter binaryWriter = new BinaryWriter(p0, Encoding.Unicode);
			binaryWriter.Write((short)p1.p00005d.Length);
			binaryWriter.Write(p1.p00005d);
			MemoryStream memoryStream = new MemoryStream();
			c00009b c00009b = new c00009b(memoryStream);
			c00009b.m000195(enum000097.f0002ca, p2);
			return new c0000a3(p1.p0002ee, memoryStream.ToArray());
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001A0DC File Offset: 0x000182DC
		public void m000006(BinaryWriter p0, bool p1)
		{
			if (p1)
			{
				if (c0001c3.m00063f((long)base.p00005d.Length))
				{
					int num = (3 + base.p00005d.Length) / 2;
					p0.Write((byte)num);
				}
				else
				{
					p0.Write(0);
					int num2 = (2 + base.p00005d.Length) / 2;
					p0.Write((byte)num2);
				}
			}
			else
			{
				int num3 = 2 + base.p00005d.Length;
				p0.Write((short)num3);
			}
			p0.Write((short)this.f001e52);
			p0.Write(base.p00005d);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0001A160 File Offset: 0x00018360
		public int m000031(bool p0)
		{
			if (p0)
			{
				int num = 3 + base.p00005d.Length;
				if (c0001c3.m00063f((long)num))
				{
					num++;
				}
				return num;
			}
			return 4 + base.p00005d.Length;
		}

		// Token: 0x04000492 RID: 1170
		private const int f001e4f = 1;

		// Token: 0x04000493 RID: 1171
		private const int f001e50 = 2;

		// Token: 0x04000494 RID: 1172
		private const int f001e51 = 485;

		// Token: 0x04000495 RID: 1173
		private int f001e52;

		// Token: 0x04000496 RID: 1174
		internal static bool f00000d;
	}
}
