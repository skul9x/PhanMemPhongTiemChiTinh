using System;
using System.Text;

namespace System.Data.SqlClient
{
	// Token: 0x020001F8 RID: 504
	internal sealed class SqlUnicodeEncoding : UnicodeEncoding
	{
		// Token: 0x06001F4F RID: 8015 RVA: 0x000D8C0C File Offset: 0x000D800C
		private SqlUnicodeEncoding() : base(false, false, false)
		{
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000D8C24 File Offset: 0x000D8024
		public override Decoder GetDecoder()
		{
			return new SqlUnicodeEncoding.SqlUnicodeDecoder();
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000D8C38 File Offset: 0x000D8038
		public override int GetMaxByteCount(int charCount)
		{
			return charCount * 2;
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x000D8C48 File Offset: 0x000D8048
		public static Encoding SqlUnicodeEncodingInstance
		{
			get
			{
				return SqlUnicodeEncoding._singletonEncoding;
			}
		}

		// Token: 0x040011AF RID: 4527
		private static SqlUnicodeEncoding _singletonEncoding = new SqlUnicodeEncoding();

		// Token: 0x020003D4 RID: 980
		private sealed class SqlUnicodeDecoder : Decoder
		{
			// Token: 0x06003550 RID: 13648 RVA: 0x00144C7C File Offset: 0x0014407C
			public override int GetCharCount(byte[] bytes, int index, int count)
			{
				return count / 2;
			}

			// Token: 0x06003551 RID: 13649 RVA: 0x00144C8C File Offset: 0x0014408C
			public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex)
			{
				int num;
				int result;
				bool flag;
				this.Convert(bytes, byteIndex, byteCount, chars, charIndex, chars.Length - charIndex, true, out num, out result, out flag);
				return result;
			}

			// Token: 0x06003552 RID: 13650 RVA: 0x00144CB8 File Offset: 0x001440B8
			public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed)
			{
				charsUsed = Math.Min(charCount, byteCount / 2);
				bytesUsed = charsUsed * 2;
				completed = (bytesUsed == byteCount);
				Buffer.BlockCopy(bytes, byteIndex, chars, charIndex * 2, bytesUsed);
			}
		}
	}
}
