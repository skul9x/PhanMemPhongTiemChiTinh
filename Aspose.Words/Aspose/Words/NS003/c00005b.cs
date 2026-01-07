using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS003
{
	// Token: 0x0200009D RID: 157
	internal class c00005b
	{
		// Token: 0x060007BF RID: 1983 RVA: 0x00018F80 File Offset: 0x00017180
		internal c00005b(i0001af sink, BinaryReader dataStreamReader)
		{
			Stream stream = new MemoryStream();
			stream.SetLength(1024L);
			this.f000053 = new BinaryReader(stream);
			this.f0000d6 = sink;
			this.f0000d7 = dataStreamReader;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00018FE0 File Offset: 0x000171E0
		internal void m00001a(byte[] p0)
		{
			if (p0 == null)
			{
				return;
			}
			Stream baseStream = this.f000053.BaseStream;
			baseStream.Position = 0L;
			baseStream.Write(p0, 0, p0.Length);
			baseStream.Position = 0L;
			while (baseStream.Position < (long)p0.Length)
			{
				int num = (int)baseStream.Position;
				enum000097 @enum = (enum000097)this.f000053.ReadUInt16();
				int num2 = c00005b.m0000d3(this.f000053, @enum);
				enum000053 p = (enum000053)((@enum & (enum000097)7168) >> 10);
				if (@enum == enum000097.f0002c9 || @enum == enum000097.f0002ca)
				{
					int p2 = this.f000053.ReadInt32();
					c000094 c = c0000a3.m0012b3(this.f0000d7, p2);
					if (this.f0000d8 == null)
					{
						this.f0000d8 = new c00005b(this.f0000d6, this.f0000d7);
					}
					this.f0000d8.m00001a(c.p00005d);
				}
				else
				{
					int num3 = (int)baseStream.Position;
					int num4 = num3 + num2;
					if (!this.f0000d6.m0005dc(@enum, p, num2, this.f000053) && c00005b.f0000da)
					{
						int p3 = num4 - num;
						string.Format(string.Intern("Found undocumented SPRM:{0:X} parameter length:{1}, sprm: {2}."), (int)@enum, num2, c00026d.m0007f0(p0, num, p3));
					}
					if (baseStream.Position != (long)num4)
					{
						if (baseStream.Position == (long)num3)
						{
							baseStream.Position = (long)num4;
						}
						else if (@enum != enum000097.f000325 && @enum != enum000097.f000338 && @enum != enum000097.f000303)
						{
							throw new InvalidOperationException(string.Format(string.Intern("Incorrectly read SPRM:{0:X}. Expected {1}, but read {2} bytes."), (int)@enum, num2, baseStream.Position - (long)num3));
						}
					}
				}
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x00019180 File Offset: 0x00017380
		internal static int m0000d2(enum000097 p0)
		{
			int num = (int)((p0 & (enum000097)57344) >> 13);
			return (int)c00005b.f0000d9[num];
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x000191A0 File Offset: 0x000173A0
		private static int m0000d3(BinaryReader p0, enum000097 p1)
		{
			int num = c00005b.m0000d2(p1);
			if (num == 0)
			{
				if (p1 != enum000097.f000304)
				{
					switch (p1)
					{
					case enum000097.f000321:
					case enum000097.f000322:
						return (int)(p0.ReadUInt16() - 1);
					}
					num = (int)p0.ReadByte();
				}
				else
				{
					int num2 = (int)p0.ReadByte();
					if (num2 == 255)
					{
						throw new InvalidOperationException(string.Intern("Complex custom tab stops with tolerance encountered."));
					}
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x0400046C RID: 1132
		private readonly BinaryReader f000053;

		// Token: 0x0400046D RID: 1133
		private readonly i0001af f0000d6;

		// Token: 0x0400046E RID: 1134
		private readonly BinaryReader f0000d7;

		// Token: 0x0400046F RID: 1135
		private c00005b f0000d8;

		// Token: 0x04000470 RID: 1136
		private static readonly byte[] f0000d9 = new byte[]
		{
			1,
			1,
			2,
			4,
			2,
			2,
			0,
			3
		};

		// Token: 0x04000471 RID: 1137
		internal static bool f0000da = false;
	}
}
