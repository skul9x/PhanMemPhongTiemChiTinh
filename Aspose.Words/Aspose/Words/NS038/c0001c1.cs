using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS039;

namespace Aspose.Words.NS038
{
	// Token: 0x02000359 RID: 857
	internal class c0001c1
	{
		// Token: 0x06001E5E RID: 7774 RVA: 0x000A485C File Offset: 0x000A2A5C
		private c0001c1()
		{
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x000A4870 File Offset: 0x000A2A70
		public static enum0002b8 m000607(string p0)
		{
			enum0002b8 result;
			using (Stream stream = c0001c4.m000676(p0))
			{
				result = c0001c1.m000607(stream);
			}
			return result;
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x000A48A8 File Offset: 0x000A2AA8
		public static enum0002b8 m000607(Stream p0)
		{
			p0.Position = 0L;
			return c0001c1.m000607(c0001c3.m000645(p0, 512));
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x000A48C4 File Offset: 0x000A2AC4
		public static enum0002b8 m000607(byte[] p0)
		{
			if (p0 == null || p0.Length == 0)
			{
				return enum0002b8.f00078f;
			}
			if (c0001c1.m000616(p0))
			{
				return enum0002b8.f000741;
			}
			if (c0001c1.m000617(p0))
			{
				return enum0002b8.f000741;
			}
			if (c0001c1.m000619(p0))
			{
				return enum0002b8.f000b99;
			}
			if (c0001c1.m000610(p0))
			{
				return enum0002b8.f000b9c;
			}
			if (c0001c1.m000611(p0))
			{
				return enum0002b8.f000b9b;
			}
			if (c0001c1.m000612(p0))
			{
				return enum0002b8.f000b9e;
			}
			if (c0001c1.m000614(p0))
			{
				return enum0002b8.f000b9a;
			}
			if (c0001c1.m000613(p0))
			{
				return enum0002b8.f000eae;
			}
			if (c0001c1.m00060f(p0))
			{
				return enum0002b8.f000eaf;
			}
			return enum0002b8.f00078f;
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x000A4938 File Offset: 0x000A2B38
		public static string m000608(ImageFormat p0)
		{
			return c0001c1.m00060a(c0001c1.m00060c(p0));
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x000A4948 File Offset: 0x000A2B48
		public static ImageFormat m000609(string p0)
		{
			return c0001c1.m00060d(c0001c1.m00060b(p0));
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x000A4958 File Offset: 0x000A2B58
		public static string m00060a(enum0002b8 p0)
		{
			switch (p0)
			{
			case enum0002b8.f000b99:
				return "emf";
			case enum0002b8.f000741:
				return "wmf";
			case enum0002b8.f000b9a:
				return "pict";
			case enum0002b8.f000b9c:
				return "jpeg";
			case enum0002b8.f000b9b:
				return "png";
			case enum0002b8.f000b9e:
				return "bmp";
			case enum0002b8.f000eae:
				return "gif";
			case enum0002b8.f000eaf:
				return "tif";
			default:
				throw new InvalidOperationException(string.Intern("Cannot convert image type to string."));
			}
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x000A49D4 File Offset: 0x000A2BD4
		public static enum0002b8 m00060b(string p0)
		{
			string key;
			switch (key = p0.ToLower())
			{
			case "bmp":
				return enum0002b8.f000b9e;
			case "emf":
				return enum0002b8.f000b99;
			case "jpg":
			case "jpeg":
				return enum0002b8.f000b9c;
			case "png":
				return enum0002b8.f000b9b;
			case "wmf":
				return enum0002b8.f000741;
			case "pict":
				return enum0002b8.f000b9a;
			case "gif":
				return enum0002b8.f000eae;
			case "tif":
			case "tiff":
				return enum0002b8.f000eaf;
			}
			return enum0002b8.f00078f;
		}

		// Token: 0x06001E67 RID: 7783 RVA: 0x000A4AD4 File Offset: 0x000A2CD4
		public static enum0002b8 m00060c(ImageFormat p0)
		{
			if (p0.Equals(ImageFormat.Jpeg))
			{
				return enum0002b8.f000b9c;
			}
			if (p0.Equals(ImageFormat.Png))
			{
				return enum0002b8.f000b9b;
			}
			if (p0.Equals(ImageFormat.Emf))
			{
				return enum0002b8.f000b99;
			}
			if (p0.Equals(ImageFormat.Wmf))
			{
				return enum0002b8.f000741;
			}
			if (p0.Equals(ImageFormat.Bmp))
			{
				return enum0002b8.f000b9e;
			}
			if (p0.Equals(ImageFormat.Gif))
			{
				return enum0002b8.f000eae;
			}
			if (p0.Equals(ImageFormat.Tiff))
			{
				return enum0002b8.f000eaf;
			}
			return enum0002b8.f00078f;
		}

		// Token: 0x06001E68 RID: 7784 RVA: 0x000A4B4C File Offset: 0x000A2D4C
		public static ImageFormat m00060d(enum0002b8 p0)
		{
			switch (p0)
			{
			case enum0002b8.f000b99:
				return ImageFormat.Emf;
			case enum0002b8.f000741:
				return ImageFormat.Wmf;
			case enum0002b8.f000b9c:
				return ImageFormat.Jpeg;
			case enum0002b8.f000b9b:
				return ImageFormat.Png;
			case enum0002b8.f000b9e:
				return ImageFormat.Bmp;
			case enum0002b8.f000eae:
				return ImageFormat.Gif;
			case enum0002b8.f000eaf:
				return ImageFormat.Tiff;
			}
			throw new InvalidOperationException(string.Intern("Unexpected image type."));
		}

		// Token: 0x06001E69 RID: 7785 RVA: 0x000A4BC0 File Offset: 0x000A2DC0
		public static c000202 m00060e(string p0)
		{
			c000202 result;
			using (Stream stream = File.OpenRead(p0))
			{
				result = c0001c1.m00060e(c0001c3.m000647(stream));
			}
			return result;
		}

		// Token: 0x06001E6A RID: 7786 RVA: 0x000A4C00 File Offset: 0x000A2E00
		public static c000202 m00060e(byte[] p0)
		{
			return c0001c1.m00060e(p0, c0001c1.m000607(p0));
		}

		// Token: 0x06001E6B RID: 7787 RVA: 0x000A4C10 File Offset: 0x000A2E10
		public static c000202 m00060e(byte[] p0, enum0002b8 p1)
		{
			switch (p1)
			{
			case enum0002b8.f000b99:
				return c0001c1.m00062c(p0);
			case enum0002b8.f000741:
				return c0001c1.m00062a(p0);
			case enum0002b8.f000b9a:
				return c0001c1.m00062d(p0);
			case enum0002b8.f000b9c:
				return c0001c1.m000622(p0);
			case enum0002b8.f000b9b:
				return c0001c1.m000621(p0);
			case enum0002b8.f000b9e:
				return c0001c1.m00061f(p0);
			case enum0002b8.f000eae:
				return c0001c1.m000620(p0);
			case enum0002b8.f000eaf:
				return c0001c1.m000627(p0);
			default:
				return c000202.m0006d4(100, 100, (double)c0001c1.f000939, (double)c0001c1.f000939);
			}
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000A4C98 File Offset: 0x000A2E98
		public static bool m00060f(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				int num = (int)binaryReader.ReadInt16();
				result = (num == 18761 || num == 19789);
			}
			return result;
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x000A4CEC File Offset: 0x000A2EEC
		public static bool m000610(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				uint num = (uint)binaryReader.ReadUInt16();
				if (num != 55551U)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000A4D3C File Offset: 0x000A2F3C
		public static bool m000611(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				uint num = binaryReader.ReadUInt32();
				if (num != 1196314761U)
				{
					result = false;
				}
				else
				{
					uint num2 = binaryReader.ReadUInt32();
					if (num2 != 169478669U)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000A4DA0 File Offset: 0x000A2FA0
		public static bool m000612(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				uint num = (uint)binaryReader.ReadUInt16();
				if (num != 19778U)
				{
					result = false;
				}
				else
				{
					uint num2 = binaryReader.ReadUInt32();
					binaryReader.ReadUInt32();
					uint num3 = binaryReader.ReadUInt32();
					if (num2 != 0U && num3 > num2)
					{
						result = false;
					}
					else
					{
						uint num4 = binaryReader.ReadUInt32();
						bool flag = num4 == 12U;
						if (!flag && num4 < 16U)
						{
							result = false;
						}
						else
						{
							if (flag)
							{
								binaryReader.ReadUInt32();
							}
							else
							{
								binaryReader.ReadInt32();
								binaryReader.ReadInt32();
							}
							uint num5 = (uint)binaryReader.ReadUInt16();
							if (num5 != 1U)
							{
								result = false;
							}
							else
							{
								uint num6 = (uint)binaryReader.ReadUInt16();
								if (num6 != 1U && num6 != 4U && num6 != 8U && num6 != 16U && num6 != 24U && num6 != 32U)
								{
									result = false;
								}
								else
								{
									result = true;
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x000A4E94 File Offset: 0x000A3094
		public static bool m000613(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				int num = binaryReader.ReadInt32() & 16777215;
				result = (num == 4606279);
			}
			return result;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x000A4EE4 File Offset: 0x000A30E4
		public static bool m000614(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				binaryReader.ReadUInt16();
				binaryReader.ReadUInt16();
				binaryReader.ReadUInt16();
				binaryReader.ReadUInt16();
				binaryReader.ReadUInt16();
				int num = (int)c0001c3.m000639(binaryReader.ReadUInt16());
				if (num == 273)
				{
					result = true;
				}
				else
				{
					if (num == 17)
					{
						int num2 = (int)c0001c3.m000639(binaryReader.ReadUInt16());
						if (num2 == 767)
						{
							return true;
						}
					}
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000A4F78 File Offset: 0x000A3178
		public static bool m000615(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				uint num = (uint)binaryReader.ReadUInt16();
				if (num != 40U)
				{
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000A4FC4 File Offset: 0x000A31C4
		public static bool m000616(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				int num = (int)binaryReader.ReadInt16();
				if (num != 0 && num != 1)
				{
					result = false;
				}
				else
				{
					int num2 = (int)binaryReader.ReadInt16();
					if (num2 != 9)
					{
						result = false;
					}
					else
					{
						binaryReader.ReadInt16();
						binaryReader.ReadInt32();
						binaryReader.ReadInt16();
						binaryReader.ReadInt32();
						int num3 = (int)binaryReader.ReadInt16();
						if (num3 != 0)
						{
							result = false;
						}
						else
						{
							result = true;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x000A5050 File Offset: 0x000A3250
		public static bool m000617(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				uint num = binaryReader.ReadUInt32();
				if (num != 2596720087U)
				{
					result = false;
				}
				else
				{
					int num2 = (int)binaryReader.ReadInt16();
					if (num2 != 0)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x000A50B0 File Offset: 0x000A32B0
		public static bool m000618(byte[] p0)
		{
			return c0001c1.m000616(p0) || c0001c1.m000617(p0);
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x000A50C4 File Offset: 0x000A32C4
		public static bool m000619(byte[] p0)
		{
			bool result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				uint num = binaryReader.ReadUInt32();
				if (num != 1U)
				{
					result = false;
				}
				else
				{
					binaryReader.BaseStream.Position = 40L;
					uint num2 = binaryReader.ReadUInt32();
					if (num2 != 1179469088U)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			return result;
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x000A5130 File Offset: 0x000A3330
		public static enum00017a m00061a(byte[] p0)
		{
			if (c0001c1.m000619(p0))
			{
				using (MemoryStream memoryStream = new MemoryStream(p0))
				{
					BinaryReader binaryReader = new BinaryReader(memoryStream);
					binaryReader.ReadUInt32();
					uint num = binaryReader.ReadUInt32();
					binaryReader.BaseStream.Position = (long)((ulong)num);
					uint num2 = binaryReader.ReadUInt32();
					if (num2 != 70U)
					{
						return enum00017a.f000743;
					}
					binaryReader.ReadInt32();
					binaryReader.ReadInt32();
					int num3 = binaryReader.ReadInt32();
					if (num3 != 726027589)
					{
						return enum00017a.f000743;
					}
					int num4 = (int)binaryReader.ReadUInt16();
					if (num4 != 16385)
					{
						return enum00017a.f000743;
					}
					int num5 = (int)binaryReader.ReadUInt16();
					if ((num5 & 1) == 1)
					{
						return enum00017a.f000745;
					}
					return enum00017a.f000744;
				}
				return enum00017a.f000740;
			}
			return enum00017a.f000740;
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x000A51F4 File Offset: 0x000A33F4
		public static enum00017a m00061b(byte[] p0)
		{
			if (c0001c1.m000616(p0))
			{
				return enum00017a.f000741;
			}
			if (c0001c1.m000617(p0))
			{
				return enum00017a.f000742;
			}
			return c0001c1.m00061a(p0);
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x000A5210 File Offset: 0x000A3410
		public static enum00017a m00061b(Stream p0)
		{
			p0.Position = 0L;
			return c0001c1.m00061b(c0001c3.m000645(p0, 512));
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000A522C File Offset: 0x000A342C
		public static byte[] m00061c(BinaryReader p0, int p1)
		{
			int num = (int)p0.BaseStream.Position;
			c000280 c = new c000280();
			c.m00001a(p0);
			p0.BaseStream.Position = (long)num;
			byte[] array = new byte[14 + p1];
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				new c0001fc
				{
					f000a80 = (uint)(14 + p1),
					f000abe = (uint)(54 + c.p0001cb)
				}.m000006(binaryWriter);
				binaryWriter.Flush();
				p0.Read(array, 14, p1);
				result = array;
			}
			return result;
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x000A52D8 File Offset: 0x000A34D8
		public static byte[] m00061c(BinaryReader p0, int p1, int p2)
		{
			int num = (int)p0.BaseStream.Position;
			c000280 c = new c000280();
			c.m00001a(p0);
			int num2 = 40 + c.p0001cb;
			byte[] buffer = p0.ReadBytes(c.p0001cb);
			p0.BaseStream.Position = (long)(num + p1);
			byte[] array = new byte[14 + num2 + p2];
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				new c0001fc
				{
					f000a80 = (uint)(14 + num2 + p2),
					f000abe = (uint)(14 + num2)
				}.m000006(binaryWriter);
				c.m000006(binaryWriter);
				binaryWriter.Write(buffer);
				binaryWriter.Flush();
				p0.Read(array, 14 + num2, p2);
				result = array;
			}
			return result;
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x000A53B8 File Offset: 0x000A35B8
		public static Bitmap m00061d(BinaryReader p0, int p1)
		{
			MemoryStream stream = new MemoryStream(c0001c1.m00061c(p0, p1));
			return (Bitmap)Image.FromStream(stream);
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x000A53E0 File Offset: 0x000A35E0
		public static Bitmap m00061d(BinaryReader p0, int p1, int p2)
		{
			MemoryStream stream = new MemoryStream(c0001c1.m00061c(p0, p1, p2));
			return (Bitmap)Image.FromStream(stream);
		}

		// Token: 0x06001E7E RID: 7806 RVA: 0x000A5408 File Offset: 0x000A3608
		public static byte[] m00061e(int p0, int p1, int p2, int p3, int p4, int p5, int p6, byte[] p7)
		{
			if (p4 != 1)
			{
				throw new InvalidOperationException(string.Intern("Expected 1 plane only here."));
			}
			if (p5 != 1)
			{
				throw new InvalidOperationException(string.Intern("Expected 1 bit per pixel only here."));
			}
			int num = 62 + p7.Length * 2;
			byte[] array = new byte[num];
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				c0001fc c0001fc = new c0001fc();
				c0001fc.f000a80 = (uint)num;
				c0001fc.f000abe = 62U;
				c0001fc.m000006(binaryWriter);
				new c000280
				{
					f000a46 = p0,
					f000c1c = p1,
					f000c1d = (ushort)p4,
					f000c1e = (ushort)p5,
					f000c21 = p2,
					f000c22 = p3
				}.m000006(binaryWriter);
				binaryWriter.Write(0);
				binaryWriter.Write(16777215);
				binaryWriter.Flush();
				int num2 = c0001c3.m000641((long)p6, 4);
				int num3 = num2 - p6;
				int num4 = (int)c0001fc.f000abe;
				for (int i = p1 - 1; i >= 0; i--)
				{
					for (int j = 0; j < p6; j++)
					{
						int num5 = i * p6 + j;
						array[num4] = p7[num5];
						num4++;
					}
					for (int k = 0; k < num3; k++)
					{
						array[num4] = 0;
						num4++;
					}
				}
			}
			return array;
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000A5570 File Offset: 0x000A3770
		public static c000202 m00061f(byte[] p0)
		{
			c000202 result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				memoryStream.Position = 14L;
				BinaryReader p = new BinaryReader(memoryStream);
				c000280 c = new c000280();
				c.m00001a(p);
				c000202 c2 = c000202.m0006d4(c.f000a46, Math.Abs(c.f000c1c), (double)c.f000c21 / 39.37007874015748, (double)c.f000c22 / 39.37007874015748);
				if (c2.p0000f4 == 0.0)
				{
					c2.p0000f4 = (double)c0001c1.f000939;
				}
				if (c2.p0000f5 == 0.0)
				{
					c2.p0000f5 = (double)c0001c1.f000939;
				}
				result = c2;
			}
			return result;
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x000A5638 File Offset: 0x000A3838
		public static c000202 m000620(byte[] p0)
		{
			c000202 result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				memoryStream.Position = 6L;
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				ushort p = binaryReader.ReadUInt16();
				ushort p2 = binaryReader.ReadUInt16();
				result = c000202.m0006d4((int)p, (int)p2, (double)c0001c1.f000939, (double)c0001c1.f000939);
			}
			return result;
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x000A569C File Offset: 0x000A389C
		public static c000202 m000621(byte[] p0)
		{
			c000202 c = c000202.m0006d3();
			c000202 result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				c000194 c2 = new c000194(memoryStream);
				memoryStream.Position = 8L;
				bool flag = false;
				while (!flag && memoryStream.Position < memoryStream.Length)
				{
					uint num = c2.m00053e();
					string text = new string(c2.m000543(4));
					string a;
					if ((a = text) != null)
					{
						if (!(a == "IHDR"))
						{
							if (!(a == "pHYs"))
							{
								if (a == "IEND")
								{
									flag = true;
								}
							}
							else
							{
								uint num2 = c2.m00053e();
								uint num3 = c2.m00053e();
								byte b = c2.m000541();
								if (b == 1)
								{
									c.p0000f4 = num2 / 39.37007874015748;
									c.p0000f5 = num3 / 39.37007874015748;
								}
								flag = true;
							}
						}
						else
						{
							c.p0000e9 = c2.m00053d();
							c.p0000b3 = c2.m00053d();
							memoryStream.Seek(-8L, SeekOrigin.Current);
						}
					}
					memoryStream.Seek((long)((ulong)(num + 4U)), SeekOrigin.Current);
				}
				result = c;
			}
			return result;
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x000A57CC File Offset: 0x000A39CC
		public static c000202 m000622(byte[] p0)
		{
			c000202 result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				c000202 c = c000202.m0006d3();
				c000194 c2 = new c000194(memoryStream);
				c2.m000540();
				ushort num = c2.m000540();
				while ((num & 65520) != 65472 || num == 65476 || num == 65484)
				{
					if (!c0001c1.m000623(num, c2, c))
					{
						ushort num2 = c2.m000540();
						memoryStream.Seek((long)(num2 - 2), SeekOrigin.Current);
					}
					num = c2.m000540();
				}
				memoryStream.Seek(3L, SeekOrigin.Current);
				c.p0000b3 = (int)c2.m000540();
				c.p0000e9 = (int)c2.m000540();
				result = c;
			}
			return result;
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x000A5884 File Offset: 0x000A3A84
		private static bool m000623(ushort p0, c000194 p1, c000202 p2)
		{
			if (p0 == 65504)
			{
				c0001c1.m000624(p1, p2);
				return true;
			}
			if (p0 == 65505)
			{
				c0001c1.m000625(p1, p2);
				return true;
			}
			return false;
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x000A58AC File Offset: 0x000A3AAC
		private static void m000624(c000194 p0, c000202 p1)
		{
			ushort num = p0.m000540();
			p0.p000110.Seek(7L, SeekOrigin.Current);
			byte b = p0.m000541();
			ushort num2 = p0.m000540();
			ushort num3 = p0.m000540();
			switch (b)
			{
			case 1:
				p1.p0000f4 = (double)num2;
				p1.p0000f5 = (double)num3;
				break;
			case 2:
				p1.p0000f4 = (double)num2 * 2.54;
				p1.p0000f5 = (double)num3 * 2.54;
				break;
			}
			p0.p000110.Seek((long)(num - 14), SeekOrigin.Current);
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x000A5944 File Offset: 0x000A3B44
		private static void m000625(c000194 p0, c000202 p1)
		{
			long position = p0.p000110.Position;
			ushort num = p0.m000540();
			if (p1.p0000f4 <= 0.0)
			{
				p1.p0000f4 = (double)c0001c1.f000939;
			}
			if (p1.p0000f5 <= 0.0)
			{
				p1.p0000f5 = (double)c0001c1.f000939;
			}
			string text = new string(p0.m000543(6));
			if (text.StartsWith("Exif"))
			{
				long position2 = p0.p000110.Position;
				short num2 = p0.m00053f();
				bool flag = num2 == 19789;
				c0001c1.m000628(p0, flag);
				uint num3 = c0001c1.m000629(p0, flag);
				p0.p000110.Seek((long)((ulong)(num3 - 8U)), SeekOrigin.Current);
				ushort num4 = c0001c1.m000628(p0, flag);
				for (int i = 0; i < (int)num4; i++)
				{
					ushort num5 = c0001c1.m000628(p0, flag);
					c0001c1.m000628(p0, flag);
					c0001c1.m000629(p0, flag);
					uint num6 = c0001c1.m000629(p0, flag);
					if (num5 == 282)
					{
						p1.p0000f4 = c0001c1.m000626(p0, position2 + (long)((ulong)num6), flag);
					}
					if (num5 == 283)
					{
						p1.p0000f5 = c0001c1.m000626(p0, position2 + (long)((ulong)num6), flag);
					}
				}
			}
			p0.p000110.Position = position + (long)((ulong)num);
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x000A5A88 File Offset: 0x000A3C88
		private static double m000626(c000194 p0, long p1, bool p2)
		{
			long position = p0.p000110.Position;
			p0.p000110.Position = p1;
			uint num = c0001c1.m000629(p0, p2);
			uint num2 = c0001c1.m000629(p0, p2);
			p0.p000110.Position = position;
			return num / num2;
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000A5AD0 File Offset: 0x000A3CD0
		public static c000202 m000627(byte[] p0)
		{
			c000202 result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				c000194 c = new c000194(memoryStream);
				short num = c.m00053f();
				bool p = false;
				if (num == 19789)
				{
					p = true;
				}
				ushort num2 = c0001c1.m000628(c, p);
				if (num2 != 42)
				{
					result = c000202.m0006d4(100, 100, 96.0, 96.0);
				}
				else
				{
					uint num3 = c0001c1.m000629(c, p);
					c.p000110.Position = (long)((ulong)num3);
					ushort num4 = c0001c1.m000628(c, p);
					uint p2 = 0U;
					uint p3 = 0U;
					uint num5 = 0U;
					uint num6 = 0U;
					long num7 = c.p000110.Position;
					for (int i = 0; i < (int)num4; i++)
					{
						c.p000110.Position = num7;
						num7 += 12L;
						ushort num8 = c0001c1.m000628(c, p);
						ushort num9 = c0001c1.m000628(c, p);
						c0001c1.m000629(c, p);
						ushort num10 = num8;
						switch (num10)
						{
						case 256:
							if (num9 == 3)
							{
								p2 = (uint)c0001c1.m000628(c, p);
							}
							else if (num9 == 4)
							{
								p2 = c0001c1.m000629(c, p);
							}
							break;
						case 257:
							if (num9 == 3)
							{
								p3 = (uint)c0001c1.m000628(c, p);
							}
							else if (num9 == 4)
							{
								p3 = c0001c1.m000629(c, p);
							}
							break;
						default:
							switch (num10)
							{
							case 282:
								num5 = c0001c1.m000629(c, p);
								break;
							case 283:
								num6 = c0001c1.m000629(c, p);
								break;
							}
							break;
						}
					}
					c.p000110.Position = (long)((ulong)num5);
					double p4 = c0001c1.m000629(c, p) / c0001c1.m000629(c, p);
					c.p000110.Position = (long)((ulong)num6);
					double p5 = c0001c1.m000629(c, p) / c0001c1.m000629(c, p);
					result = c000202.m0006d4((int)p2, (int)p3, p4, p5);
				}
			}
			return result;
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x000A5CB0 File Offset: 0x000A3EB0
		private static ushort m000628(c000194 p0, bool p1)
		{
			ushort num = p0.m000540();
			if (!p1)
			{
				num = c0001c3.m000639(num);
			}
			return num;
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x000A5CD0 File Offset: 0x000A3ED0
		private static uint m000629(c000194 p0, bool p1)
		{
			uint num = p0.m00053e();
			if (!p1)
			{
				num = c0001c3.m000637(num);
			}
			return num;
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x000A5CF0 File Offset: 0x000A3EF0
		public static c000202 m00062a(byte[] p0)
		{
			if (c0001c1.m000616(p0))
			{
				return c0001c1.m00062b(p0);
			}
			if (c0001c1.m000617(p0))
			{
				using (MemoryStream memoryStream = new MemoryStream(p0))
				{
					BinaryReader p = new BinaryReader(memoryStream);
					c0001bc c0001bc = new c0001bc();
					c0001bc.m00001a(p);
					c000202 c = c000202.m0006d4(c0001bc.p000132.Left, c0001bc.p000132.Top, c0001bc.p000132.Right, c0001bc.p000132.Bottom, (double)c0001bc.p000133, (double)c0001bc.p000133);
					if (c.p0000e9 > 0 || c.p0000b3 > 0)
					{
						return c;
					}
					return c0001c1.m00062b(p0);
				}
			}
			throw new InvalidOperationException(string.Intern("Unexpected image type."));
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x000A5DD4 File Offset: 0x000A3FD4
		private static c000202 m00062b(byte[] p0)
		{
			c000179 c = new c000179(p0);
			return c000202.m0006d4((int)c.p0000f7.Width, (int)c.p0000f7.Height, (double)c.p0000f4, (double)c.p0000f5);
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000A5E1C File Offset: 0x000A401C
		public static c000202 m00062c(byte[] p0)
		{
			c000202 result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader p = new BinaryReader(memoryStream);
				c00017b c00017b = new c00017b();
				c00017b.m00001a(p);
				Rectangle p0000f = c00017b.p0000f6;
				result = c000202.m0006d4(p0000f.Left, p0000f.Top, p0000f.Right, p0000f.Bottom, (double)c00017b.p0000f4, (double)c00017b.p0000f5);
			}
			return result;
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000A5E9C File Offset: 0x000A409C
		public static c000202 m00062d(byte[] p0)
		{
			c000202 result;
			using (MemoryStream memoryStream = new MemoryStream(p0))
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				binaryReader.ReadUInt16();
				int num = (int)c0001c3.m000639(binaryReader.ReadUInt16());
				int num2 = (int)c0001c3.m000639(binaryReader.ReadUInt16());
				int num3 = (int)c0001c3.m000639(binaryReader.ReadUInt16());
				int num4 = (int)c0001c3.m000639(binaryReader.ReadUInt16());
				int p = c00026e.m00080c((double)(num4 - num2));
				int p2 = c00026e.m00080c((double)(num3 - num));
				result = c000202.m0006d5(num2, num, num4, num3, p, p2);
			}
			return result;
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x000A5F38 File Offset: 0x000A4138
		public static byte[] m00062e(byte[] p0, c000202 p1)
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream, Encoding.Unicode);
				int num = 0;
				binaryWriter.Write(52695);
				num ^= 52695;
				binaryWriter.Write(39622);
				num ^= 39622;
				binaryWriter.Write(0);
				num = num;
				binaryWriter.Write((short)p1.p000171);
				num ^= p1.p000171;
				binaryWriter.Write((short)p1.p000172);
				num ^= p1.p000172;
				binaryWriter.Write((short)p1.p000173);
				num ^= p1.p000173;
				binaryWriter.Write((short)p1.p000174);
				num ^= p1.p000174;
				binaryWriter.Write((short)p1.p0000f4);
				num ^= (int)p1.p0000f4;
				binaryWriter.Write(0);
				num = num;
				binaryWriter.Write(0);
				num = num;
				binaryWriter.Write((ushort)num);
				binaryWriter.Write(p0);
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x000A603C File Offset: 0x000A423C
		public static byte[] m00062f(byte[] p0)
		{
			if (c0001c1.m000617(p0))
			{
				byte[] array = new byte[p0.Length - 22];
				Array.Copy(p0, 22, array, 0, array.Length);
				return array;
			}
			return p0;
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x000A6070 File Offset: 0x000A4270
		public static void m000630(Metafile p0, Stream p1)
		{
			using (Bitmap bitmap = c0001c1.m000633(1, 1))
			{
				bitmap.SetResolution(p0.HorizontalResolution, p0.VerticalResolution);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					IntPtr hdc = graphics.GetHdc();
					try
					{
						using (Metafile metafile = new Metafile(p1, hdc, EmfType.EmfPlusDual))
						{
							using (Graphics graphics2 = Graphics.FromImage(metafile))
							{
								Rectangle bounds = p0.GetMetafileHeader().Bounds;
								graphics2.DrawImageUnscaled(p0, bounds);
							}
							p1.Flush();
						}
					}
					finally
					{
						graphics.ReleaseHdc(hdc);
					}
				}
			}
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x000A6150 File Offset: 0x000A4350
		public static byte[] m000631(byte[] p0)
		{
			MemoryStream memoryStream = new MemoryStream(p0);
			BinaryReader p = new BinaryReader(memoryStream);
			c0001fc c0001fc = new c0001fc();
			c0001fc.m00001a(p);
			c000280 c = new c000280();
			c.m00001a(p);
			memoryStream.Seek(-40L, SeekOrigin.Current);
			byte[] array = new byte[p0.Length - 14];
			memoryStream.Read(array, 0, array.Length);
			int num = (array.Length + 26 + 1) / 2;
			MemoryStream memoryStream2 = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream2);
			binaryWriter.Write(1);
			binaryWriter.Write(9);
			binaryWriter.Write(768);
			binaryWriter.Write((uint)(30 + num + 4 + 3));
			binaryWriter.Write(0);
			binaryWriter.Write((uint)num);
			binaryWriter.Write(0);
			binaryWriter.Write(4U);
			binaryWriter.Write(259);
			binaryWriter.Write(8);
			binaryWriter.Write(5U);
			binaryWriter.Write(523);
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			binaryWriter.Write(5U);
			binaryWriter.Write(524);
			binaryWriter.Write((ushort)(c.f000c1c + 1));
			binaryWriter.Write((ushort)(c.f000a46 + 1));
			binaryWriter.Write(3U);
			binaryWriter.Write(30);
			binaryWriter.Write(4U);
			binaryWriter.Write(263);
			binaryWriter.Write(4);
			binaryWriter.Write((uint)num);
			binaryWriter.Write(2881);
			binaryWriter.Write(13369376U);
			binaryWriter.Write((ushort)c.f000c1c);
			binaryWriter.Write((ushort)c.f000a46);
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			binaryWriter.Write((ushort)c.f000c1c);
			binaryWriter.Write((ushort)c.f000a46);
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			binaryWriter.Write(array);
			if (c0001c3.m00063f((long)array.Length))
			{
				binaryWriter.Write(0);
			}
			binaryWriter.Write(4U);
			binaryWriter.Write(295);
			binaryWriter.Write(ushort.MaxValue);
			binaryWriter.Write(3U);
			binaryWriter.Write(0);
			binaryWriter.Close();
			return memoryStream2.ToArray();
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x000A6388 File Offset: 0x000A4588
		public static byte[] m000632(int p0, int p1)
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(1);
			binaryWriter.Write(9);
			binaryWriter.Write(768);
			binaryWriter.Write(26U);
			binaryWriter.Write(0);
			binaryWriter.Write(5U);
			binaryWriter.Write(0);
			binaryWriter.Write(4U);
			binaryWriter.Write(259);
			binaryWriter.Write(8);
			binaryWriter.Write(5U);
			binaryWriter.Write(523);
			binaryWriter.Write(0);
			binaryWriter.Write(0);
			binaryWriter.Write(5U);
			binaryWriter.Write(524);
			binaryWriter.Write((ushort)(p0 + 1));
			binaryWriter.Write((ushort)(p1 + 1));
			binaryWriter.Write(3U);
			binaryWriter.Write(0);
			binaryWriter.Close();
			return memoryStream.ToArray();
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x000A6454 File Offset: 0x000A4654
		public static Bitmap m000633(int p0, int p1)
		{
			Bitmap bitmap = new Bitmap(p0, p1, PixelFormat.Format32bppArgb);
			bitmap.SetResolution(c0001c1.f000939, c0001c1.f000939);
			return bitmap;
		}

		// Token: 0x040019C2 RID: 6594
		private const double f000938 = 39.37007874015748;

		// Token: 0x040019C3 RID: 6595
		public static float f000939 = 96f;
	}
}
