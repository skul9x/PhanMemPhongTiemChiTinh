using System;
using System.IO;
using Aspose.Words.NS013;

namespace Aspose.Words.NS072
{
	// Token: 0x020005DF RID: 1503
	internal class c00065f
	{
		// Token: 0x06003A0D RID: 14861 RVA: 0x00136EEC File Offset: 0x001350EC
		internal void m0011c3(BinaryReader p0)
		{
			this.f001afe = (int)p0.ReadInt16();
			this.f001c98 = (int)p0.ReadInt16();
			this.f001c99 = p0.ReadInt32();
			this.f000fa7 = p0.ReadInt32();
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x00136F20 File Offset: 0x00135120
		internal void m0011c4(c000194 p0)
		{
			this.f001afe = (int)p0.m00053f();
			this.f001c98 = (int)p0.m00053f();
			this.f001c99 = p0.m00053d();
			this.f000fa7 = p0.m00053d();
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06003A0F RID: 14863 RVA: 0x00136F54 File Offset: 0x00135154
		internal int p000193
		{
			get
			{
				return this.f000fa7;
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06003A10 RID: 14864 RVA: 0x00136F5C File Offset: 0x0013515C
		internal int p000525
		{
			get
			{
				return this.f001c99;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06003A11 RID: 14865 RVA: 0x00136F64 File Offset: 0x00135164
		internal enum000660 p00048d
		{
			get
			{
				int num = this.f001afe;
				enum000660 result;
				if (num != 257)
				{
					if (num != 273)
					{
						switch (num)
						{
						case 278:
							result = enum000660.f001c9c;
							break;
						case 279:
							result = enum000660.f001c9e;
							break;
						default:
							result = enum000660.f00078f;
							break;
						}
					}
					else
					{
						result = enum000660.f001c9d;
					}
				}
				else
				{
					result = enum000660.f001c9b;
				}
				return result;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06003A12 RID: 14866 RVA: 0x00136FB4 File Offset: 0x001351B4
		internal enum000661 p00005d
		{
			get
			{
				if (this.f001c98 < 1 | this.f001c98 > 5)
				{
					throw new ArgumentException("");
				}
				return (enum000661)this.f001c98;
			}
		}

		// Token: 0x0400298D RID: 10637
		private int f001afe = c00065f.f001c9a;

		// Token: 0x0400298E RID: 10638
		private int f001c98 = c00065f.f001c9a;

		// Token: 0x0400298F RID: 10639
		private int f001c99 = c00065f.f001c9a;

		// Token: 0x04002990 RID: 10640
		private int f000fa7 = c00065f.f001c9a;

		// Token: 0x04002991 RID: 10641
		private static readonly int f001c9a = -1;
	}
}
