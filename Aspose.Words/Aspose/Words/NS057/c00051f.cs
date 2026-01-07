using System;
using System.IO;

namespace Aspose.Words.NS057
{
	// Token: 0x020004A5 RID: 1189
	internal class c00051f : c000505
	{
		// Token: 0x06002AF4 RID: 10996 RVA: 0x000F1AB0 File Offset: 0x000EFCB0
		public c00051f(Stream baseInputStream) : this(baseInputStream, 4096)
		{
		}

		// Token: 0x06002AF5 RID: 10997 RVA: 0x000F1AC0 File Offset: 0x000EFCC0
		public c00051f(Stream baseInputStream, int size) : base(baseInputStream, new c000517(true), size)
		{
		}

		// Token: 0x06002AF6 RID: 10998 RVA: 0x000F1ADC File Offset: 0x000EFCDC
		public override int Read(byte[] buf, int offset, int len)
		{
			if (!this.f0018a6)
			{
				this.m000d9a();
			}
			if (this.f0018a5)
			{
				return 0;
			}
			int num = base.Read(buf, offset, len);
			if (num > 0)
			{
				this.f001837.m000024(buf, offset, num);
			}
			if (this.f0017b0.p00039c)
			{
				this.m000d9b();
			}
			return num;
		}

		// Token: 0x06002AF7 RID: 10999 RVA: 0x000F1B34 File Offset: 0x000EFD34
		private void m000d9a()
		{
			c00050f c00050f = new c00050f();
			int num = this.f0017b3.ReadByte();
			if (num < 0)
			{
				this.f0018a5 = true;
				return;
			}
			c00050f.m000024(num);
			if (num != c00051b.f0018a0 >> 8)
			{
				throw new IOException(string.Intern("Error baseInputStream GZIP header, first byte doesn't match"));
			}
			num = this.f0017b3.ReadByte();
			if (num != (c00051b.f0018a0 & 255))
			{
				throw new IOException(string.Intern("Error baseInputStream GZIP header,  second byte doesn't match"));
			}
			c00050f.m000024(num);
			int num2 = this.f0017b3.ReadByte();
			if (num2 != 8)
			{
				throw new IOException(string.Intern("Error baseInputStream GZIP header, data not baseInputStream deflate format"));
			}
			c00050f.m000024(num2);
			int num3 = this.f0017b3.ReadByte();
			if (num3 < 0)
			{
				throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
			}
			c00050f.m000024(num3);
			if ((num3 & 208) != 0)
			{
				throw new IOException(string.Intern("Reserved flag bits baseInputStream GZIP header != 0"));
			}
			for (int i = 0; i < 6; i++)
			{
				int num4 = this.f0017b3.ReadByte();
				if (num4 < 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
				}
				c00050f.m000024(num4);
			}
			if ((num3 & 4) != 0)
			{
				for (int j = 0; j < 2; j++)
				{
					int num5 = this.f0017b3.ReadByte();
					if (num5 < 0)
					{
						throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
					}
					c00050f.m000024(num5);
				}
				if (this.f0017b3.ReadByte() < 0 || this.f0017b3.ReadByte() < 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
				}
				int num6 = this.f0017b3.ReadByte();
				int num7 = this.f0017b3.ReadByte();
				if (num6 < 0 || num7 < 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
				}
				c00050f.m000024(num6);
				c00050f.m000024(num7);
				int num8 = num6 << 8 | num7;
				for (int k = 0; k < num8; k++)
				{
					int num9 = this.f0017b3.ReadByte();
					if (num9 < 0)
					{
						throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
					}
					c00050f.m000024(num9);
				}
			}
			if ((num3 & 8) != 0)
			{
				int num10;
				while ((num10 = this.f0017b3.ReadByte()) > 0)
				{
					c00050f.m000024(num10);
				}
				if (num10 < 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP file name"));
				}
				c00050f.m000024(num10);
			}
			if ((num3 & 16) != 0)
			{
				int num11;
				while ((num11 = this.f0017b3.ReadByte()) > 0)
				{
					c00050f.m000024(num11);
				}
				if (num11 < 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP comment"));
				}
				c00050f.m000024(num11);
			}
			if ((num3 & 2) != 0)
			{
				int num12 = this.f0017b3.ReadByte();
				if (num12 < 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
				}
				int num13 = this.f0017b3.ReadByte();
				if (num13 < 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP header"));
				}
				num12 = (num12 << 8 | num13);
				if (num12 != ((int)c00050f.p000158 & 65535))
				{
					throw new IOException(string.Intern("Header CRC value mismatch"));
				}
			}
			this.f0018a6 = true;
		}

		// Token: 0x06002AF8 RID: 11000 RVA: 0x000F1E60 File Offset: 0x000F0060
		private void m000d9b()
		{
			byte[] array = new byte[8];
			int num = this.f0017b0.p0003aa;
			if (num > 8)
			{
				num = 8;
			}
			Array.Copy(this.f0017ad, this.f0017b1 - this.f0017b0.p0003aa, array, 0, num);
			int num2;
			for (int i = 8 - num; i > 0; i -= num2)
			{
				num2 = this.f0017b3.Read(array, 8 - i, i);
				if (num2 <= 0)
				{
					throw new InvalidOperationException(string.Intern("Early EOF baseInputStream GZIP footer"));
				}
			}
			int num3 = (int)(array[0] & byte.MaxValue) | (int)(array[1] & byte.MaxValue) << 8 | (int)(array[2] & byte.MaxValue) << 16 | (int)array[3] << 24;
			if (num3 != (int)this.f001837.p000158)
			{
				throw new IOException(string.Concat(new object[]
				{
					string.Intern("GZIP crc sum mismatch, theirs \""),
					num3,
					"\" and ours \"",
					(int)this.f001837.p000158
				}));
			}
			int num4 = (int)(array[4] & byte.MaxValue) | (int)(array[5] & byte.MaxValue) << 8 | (int)(array[6] & byte.MaxValue) << 16 | (int)array[7] << 24;
			if (num4 != this.f0017b0.p00039b)
			{
				throw new IOException(string.Intern("Number of bytes mismatch"));
			}
			this.f0018a5 = true;
		}

		// Token: 0x040022A5 RID: 8869
		protected c00050f f001837 = new c00050f();

		// Token: 0x040022A6 RID: 8870
		protected bool f0018a5;

		// Token: 0x040022A7 RID: 8871
		private bool f0018a6;
	}
}
