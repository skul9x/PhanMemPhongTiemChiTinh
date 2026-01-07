using System;
using \u0080\u0083\u0002;

namespace \u008C\u0083\u0002
{
	// Token: 0x020000BC RID: 188
	internal class \u008D\u0083\u0002 : \u008B\u0083\u0002
	{
		// Token: 0x060007B3 RID: 1971 RVA: 0x00039EC8 File Offset: 0x000366C8
		public long \u0092\u0093\u0002(long value, byte[] buf, int index, int len)
		{
			if (value == 1L || buf == null)
			{
				this.\u0015\u0010\u0002();
			}
			if (buf != null)
			{
				this.\u0096\u001E(buf, index, len);
			}
			return this.\u0093\u0093\u0002();
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00039EEC File Offset: 0x000366EC
		private void \u0015\u0010\u0002()
		{
			this.\u0003 = 1L;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00039EF8 File Offset: 0x000366F8
		private long \u0093\u0093\u0002()
		{
			return this.\u0003;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00039F00 File Offset: 0x00036700
		private void \u0096\u001E(byte[] b, int off, int len)
		{
			if (b == null || off < 0 || len < 0 || off + len > b.Length)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Bad parameters in call to Adler.update.");
				throw new ArgumentException(message);
			}
			long num = this.\u0003 & 65535L;
			long num2 = this.\u0003 >> 16 & 65535L;
			while (len > 0)
			{
				int i = (len < 5552) ? len : 5552;
				len -= i;
				while (i >= 16)
				{
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					i -= 16;
				}
				while (i != 0)
				{
					num2 += (num += (long)(b[off] & byte.MaxValue));
					off++;
					i--;
				}
				num %= 65521L;
				num2 %= 65521L;
			}
			this.\u0003 = (num2 << 16 | num);
		}

		// Token: 0x040006A3 RID: 1699
		private const int \u0001 = 65521;

		// Token: 0x040006A4 RID: 1700
		private const int \u0002 = 5552;

		// Token: 0x040006A5 RID: 1701
		private long \u0003 = 1L;
	}
}
