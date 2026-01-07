using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS053
{
	// Token: 0x02000445 RID: 1093
	internal class c0004bd
	{
		// Token: 0x06002749 RID: 10057 RVA: 0x000DAFF0 File Offset: 0x000D91F0
		private c0004bd(Guid fmtId)
		{
			this.f00170b = fmtId;
			this.f000bc6 = new c0004b8();
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x000DB00C File Offset: 0x000D920C
		public c0004bd(Guid fmtId, int codePage) : this(fmtId)
		{
			if (codePage <= 0)
			{
				throw new ArgumentOutOfRangeException("codePage");
			}
			this.f0013d4 = codePage;
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x000DB02C File Offset: 0x000D922C
		public c0004bd(Guid fmtId, BinaryReader reader) : this(fmtId)
		{
			long position = reader.BaseStream.Position;
			reader.ReadInt32();
			int num = reader.ReadInt32();
			c0004b9 c0004b = new c0004b9();
			for (int i = 0; i < num; i++)
			{
				c0004b.Add(new c0004b7(reader));
			}
			this.f0013d4 = 1252;
			int num2 = c0004b.m000c7d(1);
			if (num2 != -1)
			{
				reader.BaseStream.Position = position + (long)num2;
				object obj = c0004bd.m000c81(reader, 0);
				if (obj is short)
				{
					this.f0013d4 = (int)((ushort)((short)obj));
				}
			}
			Hashtable hashtable = new Hashtable();
			int num3 = c0004b.m000c7d(0);
			if (num3 != -1)
			{
				reader.BaseStream.Position = position + (long)num3;
				c0004bd.m000c7f(reader, hashtable, this.f0013d4);
			}
			for (int j = 0; j < c0004b.Count; j++)
			{
				int f = c0004b.get_p000013(j).f000012;
				if (f >= 2 && f <= 2147483647)
				{
					reader.BaseStream.Position = position + (long)c0004b.get_p000013(j).f0000e0;
					object obj2 = c0004bd.m000c81(reader, this.f0013d4);
					if (obj2 != null)
					{
						string name = (string)hashtable[f];
						this.f000bc6.Add(new c0004b6(f, name, obj2));
					}
				}
			}
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x000DB1B8 File Offset: 0x000D93B8
		public byte[] m000c7e()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			int num = 16 + 8 * this.f000bc6.Count;
			bool flag = this.f000bc6.p000351 || this.f00170b.Equals(c0004bd.f00170e);
			if (flag)
			{
				num += 8;
			}
			memoryStream.Position = (long)num;
			c0004b9 c0004b = new c0004b9();
			if (flag)
			{
				c0004b.Add(new c0004b7(0, (int)memoryStream.Position));
				c0004bd.m000c80(binaryWriter, this.f000bc6, this.f0013d4);
			}
			c0004b.Add(new c0004b7(1, (int)memoryStream.Position));
			c0004bd.m000c82(binaryWriter, (short)this.f0013d4, this.f0013d4, true);
			for (int i = 0; i < this.f000bc6.Count; i++)
			{
				c0004b6 c0004b2 = this.f000bc6.get_p000013(i);
				c0004b.Add(new c0004b7(c0004b2.f000012, (int)memoryStream.Position));
				c0004bd.m000c82(binaryWriter, c0004b2.f00075f, this.f0013d4, true);
			}
			memoryStream.Position = 0L;
			binaryWriter.Write((int)memoryStream.Length);
			binaryWriter.Write(c0004b.Count);
			for (int j = 0; j < c0004b.Count; j++)
			{
				c0004b.get_p000013(j).m000006(binaryWriter);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x0600274E RID: 10062 RVA: 0x000DB318 File Offset: 0x000D9518
		public c0004b8 p0001c7
		{
			get
			{
				return this.f000bc6;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x0600274F RID: 10063 RVA: 0x000DB320 File Offset: 0x000D9520
		public Guid p000354
		{
			get
			{
				return this.f00170b;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002750 RID: 10064 RVA: 0x000DB328 File Offset: 0x000D9528
		public int p000295
		{
			get
			{
				return this.f0013d4;
			}
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x000DB330 File Offset: 0x000D9530
		private static void m000c7f(BinaryReader p0, Hashtable p1, int p2)
		{
			int num = p0.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				int num2 = p0.ReadInt32();
				string value = c0004bd.m000545(p0, p2);
				p1.Add(num2, value);
			}
		}

		// Token: 0x06002752 RID: 10066 RVA: 0x000DB36C File Offset: 0x000D956C
		private static void m000c80(BinaryWriter p0, c0004b8 p1, int p2)
		{
			p0.Write(p1.p000352);
			for (int i = 0; i < p1.Count; i++)
			{
				c0004b6 c0004b = p1.get_p000013(i);
				if (c0004b.p000350)
				{
					p0.Write(c0004b.f000012);
					c0004bd.m00070f(p0, c0004b.f000353, p2);
				}
			}
		}

		// Token: 0x06002753 RID: 10067 RVA: 0x000DB3C0 File Offset: 0x000D95C0
		private static object m000c81(BinaryReader p0, int p1)
		{
			VarEnum varEnum = (VarEnum)p0.ReadInt32();
			VarEnum varEnum2 = varEnum;
			if (varEnum2 <= VarEnum.VT_UI4)
			{
				switch (varEnum2)
				{
				case VarEnum.VT_I2:
					return p0.ReadInt16();
				case VarEnum.VT_I4:
					return p0.ReadInt32();
				case VarEnum.VT_R4:
					break;
				case VarEnum.VT_R8:
					return p0.ReadDouble();
				default:
					if (varEnum2 == VarEnum.VT_BOOL)
					{
						return p0.ReadInt16() != 0;
					}
					if (varEnum2 == VarEnum.VT_UI4)
					{
						return p0.ReadUInt32();
					}
					break;
				}
			}
			else if (varEnum2 <= VarEnum.VT_BLOB)
			{
				switch (varEnum2)
				{
				case VarEnum.VT_LPSTR:
					return c0004bd.m000c83(p0, p1);
				case VarEnum.VT_LPWSTR:
				{
					string result = c0004bd.m000c85(p0);
					c0001c3.m000642(p0.BaseStream, 4);
					return result;
				}
				default:
					switch (varEnum2)
					{
					case VarEnum.VT_FILETIME:
					{
						long num = p0.ReadInt64();
						if (num <= DateTime.MinValue.Ticks || num > DateTime.MaxValue.Ticks)
						{
							return DateTime.MinValue;
						}
						return c0001c3.m00064b(num);
					}
					case VarEnum.VT_BLOB:
					{
						int count = p0.ReadInt32();
						return p0.ReadBytes(count);
					}
					}
					break;
				}
			}
			else
			{
				if (varEnum2 == (VarEnum)4108)
				{
					int num2 = p0.ReadInt32();
					object[] array = new object[num2];
					for (int i = 0; i < num2; i++)
					{
						array[i] = c0004bd.m000c81(p0, p1);
					}
					return array;
				}
				switch (varEnum2)
				{
				case (VarEnum)4126:
				{
					int p2 = (p1 != 1200) ? p1 : 1252;
					return c0004bd.m0002a4(p0, p2);
				}
				case (VarEnum)4127:
					return c0004bd.m0002a4(p0, p1);
				}
			}
			return null;
		}

		// Token: 0x06002754 RID: 10068 RVA: 0x000DB564 File Offset: 0x000D9764
		private static string[] m0002a4(BinaryReader p0, int p1)
		{
			int num = p0.ReadInt32();
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = c0004bd.m000545(p0, p1);
			}
			return array;
		}

		// Token: 0x06002755 RID: 10069 RVA: 0x000DB598 File Offset: 0x000D9798
		private static void m000c82(BinaryWriter p0, object p1, int p2, bool p3)
		{
			if (p1 is string)
			{
				if (p2 == 1200)
				{
					p0.Write(31);
				}
				else
				{
					p0.Write(30);
				}
				c0004bd.m00070f(p0, Convert.ToString(p1), p2);
			}
			else if (p1 is short)
			{
				p0.Write(2);
				p0.Write(Convert.ToInt16(p1));
			}
			else if (p1 is int)
			{
				p0.Write(3);
				p0.Write(Convert.ToInt32(p1));
			}
			else if (p1 is uint)
			{
				p0.Write(19);
				p0.Write(Convert.ToUInt32(p1));
			}
			else if (p1 is double)
			{
				p0.Write(5);
				p0.Write(Convert.ToDouble(p1));
			}
			else if (p1 is bool)
			{
				p0.Write(11);
				p0.Write(((bool)p1) ? -1 : 0);
			}
			else if (p1 is DateTime)
			{
				p0.Write(64);
				DateTime dateTime = Convert.ToDateTime(p1);
				if (dateTime != DateTime.MinValue)
				{
					p0.Write(c0001c3.m00064c(dateTime));
				}
				else
				{
					p0.Write(0L);
				}
			}
			else if (p1 is byte[])
			{
				p0.Write(65);
				byte[] array = (byte[])p1;
				p0.Write(array.Length);
				p0.Write(array);
			}
			else if (p1 is string[])
			{
				if (p2 == 1200)
				{
					p0.Write(4127);
				}
				else
				{
					p0.Write(4126);
				}
				string[] array2 = (string[])p1;
				p0.Write(array2.Length);
				foreach (string p4 in array2)
				{
					c0004bd.m00070f(p0, p4, p2);
				}
			}
			else
			{
				if (!(p1 is object[]))
				{
					throw new NotSupportedException(string.Intern("Do not know how to write a property value of this type."));
				}
				p0.Write(4108);
				object[] array4 = (object[])p1;
				p0.Write(array4.Length);
				foreach (object p5 in array4)
				{
					c0004bd.m000c82(p0, p5, p2, false);
				}
			}
			if (p3)
			{
				c0001c3.m000642(p0.BaseStream, 4);
			}
		}

		// Token: 0x06002756 RID: 10070 RVA: 0x000DB7C4 File Offset: 0x000D99C4
		private static string m000c83(BinaryReader p0, int p1)
		{
			int count = p0.ReadInt32();
			byte[] bytes = p0.ReadBytes(count);
			string @string = Encoding.GetEncoding(p1).GetString(bytes, 0, count);
			string text = @string;
			char[] trimChars = new char[1];
			return text.TrimEnd(trimChars);
		}

		// Token: 0x06002757 RID: 10071 RVA: 0x000DB800 File Offset: 0x000D9A00
		private static void m000c84(BinaryWriter p0, string p1, int p2)
		{
			p1 += "\0";
			byte[] bytes = Encoding.GetEncoding(p2).GetBytes(p1);
			p0.Write(bytes.Length);
			p0.Write(bytes);
		}

		// Token: 0x06002758 RID: 10072 RVA: 0x000DB838 File Offset: 0x000D9A38
		private static string m000c85(BinaryReader p0)
		{
			int num = p0.ReadInt32() * 2;
			byte[] bytes = p0.ReadBytes(num);
			return Encoding.Unicode.GetString(bytes, 0, num - 2);
		}

		// Token: 0x06002759 RID: 10073 RVA: 0x000DB868 File Offset: 0x000D9A68
		private static void m000c86(BinaryWriter p0, string p1)
		{
			p0.Write(p1.Length + 1);
			p0.Write(Encoding.Unicode.GetBytes(p1));
			p0.Write(0);
		}

		// Token: 0x0600275A RID: 10074 RVA: 0x000DB890 File Offset: 0x000D9A90
		private static string m000545(BinaryReader p0, int p1)
		{
			string result;
			if (p1 == 1200)
			{
				result = c0004bd.m000c85(p0);
				c0001c3.m000642(p0.BaseStream, 4);
			}
			else
			{
				result = c0004bd.m000c83(p0, p1);
			}
			return result;
		}

		// Token: 0x0600275B RID: 10075 RVA: 0x000DB8C4 File Offset: 0x000D9AC4
		private static void m00070f(BinaryWriter p0, string p1, int p2)
		{
			if (p2 == 1200)
			{
				c0004bd.m000c86(p0, p1);
				c0001c3.m000642(p0.BaseStream, 4);
				return;
			}
			c0004bd.m000c84(p0, p1, p2);
		}

		// Token: 0x0400205A RID: 8282
		private const short f001704 = 1252;

		// Token: 0x0400205B RID: 8283
		private const short f000b6f = 1200;

		// Token: 0x0400205C RID: 8284
		private const int f001705 = 4;

		// Token: 0x0400205D RID: 8285
		private const int f001706 = 0;

		// Token: 0x0400205E RID: 8286
		private const int f001707 = 1;

		// Token: 0x0400205F RID: 8287
		private const int f0015fe = 2;

		// Token: 0x04002060 RID: 8288
		private const int f001708 = 2147483647;

		// Token: 0x04002061 RID: 8289
		private const uint f001709 = 2147483648U;

		// Token: 0x04002062 RID: 8290
		private const uint f00170a = 2147483651U;

		// Token: 0x04002063 RID: 8291
		private Guid f00170b;

		// Token: 0x04002064 RID: 8292
		private readonly c0004b8 f000bc6;

		// Token: 0x04002065 RID: 8293
		private readonly int f0013d4;

		// Token: 0x04002066 RID: 8294
		public static Guid f00170c = new Guid("F29F85E0-4FF9-1068-AB91-08002B27B3D9");

		// Token: 0x04002067 RID: 8295
		public static Guid f00170d = new Guid("D5CDD502-2E9C-101B-9397-08002B2CF9AE");

		// Token: 0x04002068 RID: 8296
		public static Guid f00170e = new Guid("D5CDD505-2E9C-101B-9397-08002B2CF9AE");
	}
}
