using System;
using System.IO;
using System.Text;
using Aspose.Words.NS003;
using Aspose.Words.NS013;

namespace Aspose.Words.NS011
{
	// Token: 0x02000102 RID: 258
	internal class c00023c : c000269
	{
		// Token: 0x06000A9D RID: 2717 RVA: 0x00029FD0 File Offset: 0x000281D0
		internal c00023c(int id, int dataLength) : base(id, dataLength)
		{
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00029FDC File Offset: 0x000281DC
		internal c00023c(int id, string address, string subAddress, string target) : base(id, 0)
		{
			this.f001745 = address;
			this.f001746 = subAddress;
			this.f00094a = target;
			base.p0001ca = this.m0012f8();
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x0002A05C File Offset: 0x0002825C
		private int m0012f8()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter p = new BinaryWriter(memoryStream);
			this.m00075d(p);
			return (int)memoryStream.Position;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x0002A084 File Offset: 0x00028284
		internal override void m0006c4(BinaryReader p0)
		{
			int num = (int)p0.BaseStream.Position;
			if (base.p0001ca == 0)
			{
				return;
			}
			p0.ReadBytes(16);
			p0.ReadInt32();
			enum00023f enum00023f = (enum00023f)p0.ReadInt32();
			if ((enum00023f & enum00023f.f000b67) != (enum00023f)0)
			{
				c00002c.m000055(p0);
			}
			if ((enum00023f & enum00023f.f000b6a) != (enum00023f)0)
			{
				this.f00094a = c00002c.m000055(p0);
			}
			if ((enum00023f & enum00023f.f000b63) != (enum00023f)0)
			{
				if ((enum00023f & enum00023f.f000b6b) != (enum00023f)0)
				{
					this.f001745 = c00002c.m000055(p0);
				}
				else
				{
					byte[] array = p0.ReadBytes(16);
					if (c00026d.m0007ef(array, c00023c.f001e7e))
					{
						this.f001745 = c00023c.m0012f9(p0);
					}
					else
					{
						if (!c00026d.m0007ef(array, c00023c.f001e7f))
						{
							throw new InvalidOperationException(string.Format(string.Intern("Unknown hyperlink format. Moniker GUID is {0}."), new Guid(array).ToString()));
						}
						this.f001745 = c00023c.m0012fa(p0);
					}
				}
			}
			if ((enum00023f & enum00023f.f000b66) != (enum00023f)0)
			{
				this.f001746 = c00002c.m000055(p0);
			}
			if ((enum00023f & enum00023f.f000b68) != (enum00023f)0)
			{
				p0.ReadBytes(16);
			}
			if ((enum00023f & enum00023f.f000b69) != (enum00023f)0)
			{
				p0.ReadBytes(8);
			}
			int num2 = num + base.p0001ca;
			p0.BaseStream.Position = (long)num2;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x0002A1B0 File Offset: 0x000283B0
		private static string m0012f9(BinaryReader p0)
		{
			string text = c00002c.m000054(p0);
			int num = text.IndexOf('\0');
			if (num >= 0)
			{
				return text.Substring(0, num);
			}
			return text;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x0002A1DC File Offset: 0x000283DC
		private static string m0012fa(BinaryReader p0)
		{
			p0.ReadUInt16();
			string result = c00002c.m00005c(p0);
			p0.ReadUInt16();
			p0.ReadUInt16();
			for (int i = 0; i < 5; i++)
			{
				p0.ReadInt32();
			}
			int num = p0.ReadInt32();
			if (num > 0)
			{
				int count = p0.ReadInt32();
				p0.ReadInt16();
				byte[] bytes = p0.ReadBytes(count);
				return Encoding.Unicode.GetString(bytes);
			}
			return result;
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x0002A24C File Offset: 0x0002844C
		internal override void m00075d(BinaryWriter p0)
		{
			p0.Write(c00023c.f001e7d);
			p0.Write(2);
			int num = (int)p0.BaseStream.Position;
			int num2 = 0;
			p0.Write(num2);
			if (c0001c3.m00064e(this.f00094a))
			{
				c00002c.m000057(this.f00094a, p0);
				num2 |= 128;
			}
			if (c0001c3.m00064e(this.f001745))
			{
				p0.Write(c00023c.f001e7e);
				c00002c.m000058(this.f001745, p0);
				num2 |= 1;
				num2 |= 2;
			}
			if (c0001c3.m00064e(this.f001746))
			{
				c00002c.m000057(this.f001746, p0);
				num2 |= 8;
			}
			int num3 = (int)p0.BaseStream.Position;
			p0.BaseStream.Position = (long)num;
			p0.Write(num2);
			p0.BaseStream.Position = (long)num3;
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x0002A31C File Offset: 0x0002851C
		internal string p00037e
		{
			get
			{
				return this.f001745;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x0002A324 File Offset: 0x00028524
		internal string p00037f
		{
			get
			{
				return this.f001746;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x0002A32C File Offset: 0x0002852C
		internal string p000138
		{
			get
			{
				return this.f00094a;
			}
		}

		// Token: 0x040008B5 RID: 2229
		private string f001745;

		// Token: 0x040008B6 RID: 2230
		private string f001746;

		// Token: 0x040008B7 RID: 2231
		private string f00094a;

		// Token: 0x040008B8 RID: 2232
		private static readonly byte[] f001e7d = new byte[]
		{
			208,
			201,
			234,
			121,
			249,
			186,
			206,
			17,
			140,
			130,
			0,
			170,
			0,
			75,
			169,
			11
		};

		// Token: 0x040008B9 RID: 2233
		private static readonly byte[] f001e7e = new byte[]
		{
			224,
			201,
			234,
			121,
			249,
			186,
			206,
			17,
			140,
			130,
			0,
			170,
			0,
			75,
			169,
			11
		};

		// Token: 0x040008BA RID: 2234
		private static readonly byte[] f001e7f = new byte[]
		{
			3,
			3,
			0,
			0,
			0,
			0,
			0,
			0,
			192,
			0,
			0,
			0,
			0,
			0,
			0,
			70
		};
	}
}
