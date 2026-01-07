using System;
using System.IO;

namespace Aspose.Words.NS003
{
	// Token: 0x020000A5 RID: 165
	internal class c000098 : i0001ad
	{
		// Token: 0x060007EC RID: 2028 RVA: 0x00019638 File Offset: 0x00017838
		internal c000098(BinaryReader reader, int cp, int cpNext, c000095 grpprls)
		{
			this.f001e45 = new c000093(cp, cpNext);
			int num = (int)reader.ReadInt16();
			this.f001e43 = ((num & 1) != 0);
			int num2 = reader.ReadInt32();
			this.f001e42 = ((num2 & 1073741824) == 0);
			this.f001e41 = (this.f001e42 ? num2 : ((num2 & 1073741823) / 2));
			int num3 = (int)reader.ReadInt16();
			bool flag = (num3 & 1) == 0;
			if (flag)
			{
				int num4 = (num3 & 254) >> 1;
				int num5 = (int)c000098.f001e44[num4];
				byte b = Convert.ToByte(num5 & 255);
				byte b2 = Convert.ToByte((num5 & 65280) >> 8);
				byte b3 = Convert.ToByte((num3 & 65280) >> 8);
				this.f001e46 = new c000094(new byte[]
				{
					b,
					b2,
					b3
				});
				return;
			}
			int p = (num3 & 65534) >> 1;
			this.f001e46 = grpprls.get_p000013(p);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00019738 File Offset: 0x00017938
		internal c000098(int startCP, int endCP, int startFC, bool isUnicode)
		{
			this.f001e45 = new c000093(startCP, endCP);
			this.f001e41 = startFC;
			this.f001e42 = isUnicode;
			this.f001e43 = false;
			this.f001e46 = new c000094();
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00019770 File Offset: 0x00017970
		// Note: this type is marked as 'beforefieldinit'.
		static c000098()
		{
			enum000097[] array = new enum000097[127];
			array[4] = enum000097.f000229;
			array[5] = enum000097.f000206;
			array[6] = enum000097.f000207;
			array[7] = enum000097.f000208;
			array[8] = enum000097.f000209;
			array[9] = enum000097.f00020a;
			array[10] = enum000097.f00020b;
			array[11] = enum000097.f00020c;
			array[12] = enum000097.f00022a;
			array[14] = enum000097.f00020d;
			array[24] = enum000097.f00020e;
			array[25] = enum000097.f00020f;
			array[29] = enum000097.f00022b;
			array[37] = enum000097.f000210;
			array[44] = enum000097.f000211;
			array[50] = enum000097.f000212;
			array[51] = enum000097.f000213;
			array[53] = enum000097.f000214;
			array[54] = enum000097.f000215;
			array[55] = enum000097.f000216;
			array[56] = enum000097.f000217;
			array[57] = enum000097.f000218;
			array[58] = enum000097.f000219;
			array[61] = enum000097.f00021a;
			array[65] = enum000097.f0001f5;
			array[66] = enum000097.f0001ee;
			array[67] = enum000097.f0001ef;
			array[71] = enum000097.f0001f0;
			array[75] = enum000097.f0001f1;
			array[77] = enum000097.f000231;
			array[78] = enum000097.f0001fe;
			array[79] = enum000097.f00022e;
			array[83] = enum000097.f000234;
			array[85] = enum000097.f0001f3;
			array[86] = enum000097.f0001f4;
			array[87] = enum000097.f0001f5;
			array[88] = enum000097.f0001f6;
			array[89] = enum000097.f0001f7;
			array[90] = enum000097.f0001f8;
			array[91] = enum000097.f0001f9;
			array[92] = enum000097.f0001fa;
			array[94] = enum000097.f000236;
			array[98] = enum000097.f000237;
			array[100] = enum000097.f000238;
			array[102] = enum000097.f000239;
			array[104] = enum000097.f00023a;
			array[115] = enum000097.f00023b;
			array[116] = enum000097.f0001fb;
			array[117] = enum000097.f0001fc;
			array[118] = enum000097.f0001fd;
			array[119] = enum000097.f00023e;
			array[120] = enum000097.f00022c;
			c000098.f001e44 = array;
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00019960 File Offset: 0x00017B60
		void i0001ad.m000006(BinaryWriter p0)
		{
			ushort value = 0;
			p0.Write(value);
			if (this.f001e42)
			{
				p0.Write(this.f001e41);
			}
			else
			{
				int value2 = this.f001e41 * 2 | 1073741824;
				p0.Write(value2);
			}
			ushort value3 = 0;
			p0.Write(value3);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x000199AC File Offset: 0x00017BAC
		internal new string ToString()
		{
			return string.Format(string.Intern("Piece, StartFC:{0}, RangeCP:{1}, IsUnicode:{2}, IsNoPara:{3}, Grpprl:{4}"), new object[]
			{
				this.f001e41,
				this.f001e45.ToString(),
				this.f001e42,
				this.f001e43,
				this.f001e46.ToString()
			});
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00019A18 File Offset: 0x00017C18
		internal c000093 p00056e
		{
			get
			{
				return this.f001e45;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x00019A20 File Offset: 0x00017C20
		internal c000094 p00056f
		{
			get
			{
				return this.f001e46;
			}
		}

		// Token: 0x04000480 RID: 1152
		internal readonly int f001e41;

		// Token: 0x04000481 RID: 1153
		internal readonly bool f001e42;

		// Token: 0x04000482 RID: 1154
		internal readonly bool f001e43;

		// Token: 0x04000483 RID: 1155
		internal static int f0000d5 = 8;

		// Token: 0x04000484 RID: 1156
		private static readonly enum000097[] f001e44;

		// Token: 0x04000485 RID: 1157
		private readonly c000093 f001e45;

		// Token: 0x04000486 RID: 1158
		private readonly c000094 f001e46;
	}
}
