using System;
using System.IO;
using System.Text;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x0200000C RID: 12
	internal class \u009F\u008E\u0004
	{
		// Token: 0x0600008C RID: 140 RVA: 0x00008180 File Offset: 0x00004980
		static \u009F\u008E\u0004()
		{
			try
			{
				\u009F\u008E\u0004.\u0007 = Encoding.GetEncoding(1252);
			}
			catch
			{
				\u009F\u008E\u0004.\u0007 = Encoding.Default;
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000081BC File Offset: 0x000049BC
		internal \u009F\u008E\u0004(Stream stream)
		{
			this.\u0002 = stream;
			this.\u0001 = stream;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000081E0 File Offset: 0x000049E0
		internal \u009F\u008E\u0004(Stream stream, \u0007\u008F\u0004 code)
		{
			this.\u0002 = stream;
			this.\u0003 = (ushort)code;
			this.\u0004 = (short)stream.Length;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00008204 File Offset: 0x00004A04
		internal \u009F\u008E\u0004(Stream stream, \u008A\u008F\u0004 opaqueTable)
		{
			this.\u0002 = stream;
			this.\u0006 = opaqueTable;
			this.\u0003 = (ushort)opaqueTable.CurrentRecord.\u0001;
			this.\u0004 = (short)stream.Length;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00008238 File Offset: 0x00004A38
		internal void Read()
		{
			if (this.\u0006 != null)
			{
				\u008B\u008F\u0004 u008B_u008F_u = this.\u0006.\u0011\u009B\u0004();
				this.\u0003 = (ushort)u008B_u008F_u.\u0001;
				if (this.\u0003 == 2150)
				{
					this.\u0004 = (short)(u008B_u008F_u.\u0002.Length - 14);
					this.\u0005 = new byte[(int)this.\u0004];
					Array.Copy(u008B_u008F_u.\u0002, 14, this.\u0005, 0, (int)this.\u0004);
				}
				else
				{
					this.\u0005 = u008B_u008F_u.\u0002;
					this.\u0004 = (short)this.\u0005.Length;
				}
				this.\u0002 = new MemoryStream(this.\u0005, 0, (int)this.\u0004);
				return;
			}
			this.\u0003 = (ushort)(this.\u0001.ReadByte() + (this.\u0001.ReadByte() << 8));
			this.\u0004 = (short)(this.\u0001.ReadByte() + (this.\u0001.ReadByte() << 8));
			if (this.\u0004 > 0)
			{
				if (this.\u0005 == null || this.\u0005.Length < (int)this.\u0004)
				{
					this.\u0005 = new byte[(int)this.\u0004];
				}
				this.\u0001.Read(this.\u0005, 0, (int)this.\u0004);
				this.\u0002 = new MemoryStream(this.\u0005, 0, (int)this.\u0004);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000838C File Offset: 0x00004B8C
		internal byte[] \u009C\u0097\u0004()
		{
			byte[] array = new byte[(int)this.\u0004];
			Array.Copy(this.\u0005, array, array.Length);
			return array;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000083B8 File Offset: 0x00004BB8
		internal \u0007\u008F\u0004 \u009D\u0097\u0004()
		{
			if (this.\u0006 == null)
			{
				\u0007\u008F\u0004 result = (\u0007\u008F\u0004)(this.\u0001.ReadByte() + (this.\u0001.ReadByte() << 8));
				this.\u0001.Position -= 2L;
				return result;
			}
			int u = this.\u0006.\u0002;
			\u008B\u008F\u0004 u008B_u008F_u = this.\u0006.\u0011\u009B\u0004();
			this.\u0006.\u0002 = u;
			if (u008B_u008F_u == null)
			{
				return \u0007\u008F\u0004.\u0001;
			}
			return u008B_u008F_u.\u0001;
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00008434 File Offset: 0x00004C34
		internal \u0007\u008F\u0004 Code
		{
			get
			{
				return (\u0007\u008F\u0004)this.\u0003;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0000843C File Offset: 0x00004C3C
		internal short Size
		{
			get
			{
				return this.\u0004;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00008444 File Offset: 0x00004C44
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00008454 File Offset: 0x00004C54
		internal long Position
		{
			get
			{
				return this.\u0002.Position;
			}
			set
			{
				this.\u0002.Position = value;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00008464 File Offset: 0x00004C64
		internal byte ReadByte()
		{
			if ((long)this.Size - this.Position < 1L)
			{
				this.Read();
			}
			return (byte)this.\u0002.ReadByte();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0000848C File Offset: 0x00004C8C
		internal byte[] \u001D\u001E\u0004(int count)
		{
			return this.\u001D\u001E\u0004(count, true);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00008498 File Offset: 0x00004C98
		internal byte[] \u001D\u001E\u0004(int count, bool readContinue)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(count))
			{
				byte[] buffer = new byte[Math.Min(count, 8224)];
				for (;;)
				{
					int num = Math.Min(count, (int)this.\u0004 - (int)this.Position);
					this.\u0002.Read(buffer, 0, num);
					memoryStream.Write(buffer, 0, num);
					count -= num;
					if (count <= 0 || !readContinue)
					{
						break;
					}
					this.Read();
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00008524 File Offset: 0x00004D24
		internal short \u009F\u0097\u0004()
		{
			short result;
			using (MemoryStream memoryStream = new MemoryStream(this.\u001D\u001E\u0004(2)))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					result = binaryReader.ReadInt16();
				}
			}
			return result;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00008580 File Offset: 0x00004D80
		internal int \u0001\u0098\u0004()
		{
			int result;
			using (MemoryStream memoryStream = new MemoryStream(this.\u001D\u001E\u0004(4)))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					result = binaryReader.ReadInt32();
				}
			}
			return result;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000085DC File Offset: 0x00004DDC
		internal ushort \u0002\u0098\u0004()
		{
			ushort result;
			using (MemoryStream memoryStream = new MemoryStream(this.\u001D\u001E\u0004(2)))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					result = binaryReader.ReadUInt16();
				}
			}
			return result;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00008638 File Offset: 0x00004E38
		internal uint \u0003\u0098\u0004()
		{
			uint result;
			using (MemoryStream memoryStream = new MemoryStream(this.\u001D\u001E\u0004(4)))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					result = binaryReader.ReadUInt32();
				}
			}
			return result;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00008694 File Offset: 0x00004E94
		internal double \u0083\u001E\u0004()
		{
			double result;
			using (MemoryStream memoryStream = new MemoryStream(this.\u001D\u001E\u0004(8)))
			{
				using (BinaryReader binaryReader = new BinaryReader(memoryStream))
				{
					result = binaryReader.ReadDouble();
				}
			}
			return result;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000086F0 File Offset: 0x00004EF0
		internal double \u0004\u0098\u0004()
		{
			return \u009F\u008E\u0004.\u0007\u0098\u0004(this.\u0001\u0098\u0004());
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00008700 File Offset: 0x00004F00
		internal string \u001D\u0005\u0002()
		{
			return this.\u001D\u0005\u0002(null, false, -1);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000870C File Offset: 0x00004F0C
		internal string \u001D\u0005\u0002(bool byteLength)
		{
			return this.\u001D\u0005\u0002(null, true, -1);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00008718 File Offset: 0x00004F18
		internal string \u001D\u0005\u0002(int len)
		{
			return this.\u001D\u0005\u0002(null, false, len);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00008724 File Offset: 0x00004F24
		internal string \u001D\u0005\u0002(C1XLBook book)
		{
			return this.\u001D\u0005\u0002(book, false, -1);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00008730 File Offset: 0x00004F30
		internal ushort \u0005\u0098\u0004()
		{
			return this.\u0002\u0098\u0004();
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00008738 File Offset: 0x00004F38
		private string \u001D\u0005\u0002(C1XLBook book, bool bytesNeeded, int len)
		{
			if (this.\u0004 == 0)
			{
				return string.Empty;
			}
			if (len < 0)
			{
				len = (int)(bytesNeeded ? ((short)this.ReadByte()) : this.\u009F\u0097\u0004());
			}
			byte b = this.ReadByte();
			bool unicode = (b & 1) != 0;
			bool flag = (b & 4) != 0;
			int num = (int)(((b & 8) != 0) ? this.\u009F\u0097\u0004() : 0);
			int num2 = flag ? this.\u0001\u0098\u0004() : 0;
			string text = this.\u0006\u0098\u0004(unicode, len);
			if (text.Length < len)
			{
				this.Read();
				text += this.\u001D\u0005\u0002(book, bytesNeeded, len - text.Length);
			}
			if (num > 0)
			{
			}
			if (num2 > 0)
			{
				this.\u001D\u001E\u0004(num2);
			}
			return text;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000087F8 File Offset: 0x00004FF8
		internal string \u0006\u0098\u0004(bool unicode, int len)
		{
			byte[] bytes = this.\u001D\u001E\u0004(unicode ? (2 * len) : len, false);
			if (!unicode)
			{
				return \u009F\u008E\u0004.\u0007.GetString(bytes);
			}
			return Encoding.Unicode.GetString(bytes);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00008830 File Offset: 0x00005030
		internal static double \u0007\u0098\u0004(int rk)
		{
			double num;
			if ((rk & 2) != 0)
			{
				num = (double)(rk >> 2);
			}
			else
			{
				MemoryStream memoryStream = new MemoryStream();
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				binaryWriter.Write(0);
				binaryWriter.Write((int)((long)rk & (long)((ulong)-4)));
				memoryStream.Position = 0L;
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				num = binaryReader.ReadDouble();
			}
			if ((rk & 1) != 0)
			{
				num /= 100.0;
			}
			return num;
		}

		// Token: 0x0400002D RID: 45
		internal Stream \u0001;

		// Token: 0x0400002E RID: 46
		internal Stream \u0002;

		// Token: 0x0400002F RID: 47
		internal ushort \u0003;

		// Token: 0x04000030 RID: 48
		internal short \u0004;

		// Token: 0x04000031 RID: 49
		internal byte[] \u0005;

		// Token: 0x04000032 RID: 50
		internal \u008A\u008F\u0004 \u0006;

		// Token: 0x04000033 RID: 51
		private static Encoding \u0007;
	}
}
