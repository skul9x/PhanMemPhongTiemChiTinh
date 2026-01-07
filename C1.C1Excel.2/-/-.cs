using System;
using System.IO;
using \u008C\u0083\u0002;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B0 RID: 176
	internal class \u007F\u0083\u0002 : Stream
	{
		// Token: 0x060006E4 RID: 1764 RVA: 0x00036C98 File Offset: 0x00033498
		internal \u007F\u0083\u0002(\u0081\u0083\u0002 ze, Stream baseStream)
		{
			this.\u0006 = new uint[3];
			this.\u0002 = baseStream;
			this.\u0004 = ze;
			this.\u0003 = ze.\u0005;
			this.\u0005 = this.\u0003.\u0015;
			this.\u0008 = new \u008E\u0083\u0002();
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00036CF0 File Offset: 0x000334F0
		public override bool CanRead
		{
			get
			{
				return this.\u0002.CanRead;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00036D00 File Offset: 0x00033500
		public override bool CanWrite
		{
			get
			{
				return this.\u0002.CanWrite;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00036D10 File Offset: 0x00033510
		public override bool CanSeek
		{
			get
			{
				return this.\u0002.CanSeek;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x00036D20 File Offset: 0x00033520
		public override long Length
		{
			get
			{
				return this.\u0002.Length;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00036D30 File Offset: 0x00033530
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x00036D40 File Offset: 0x00033540
		public override long Position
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

		// Token: 0x060006EB RID: 1771 RVA: 0x00036D50 File Offset: 0x00033550
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.\u0002.Seek(offset, origin);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00036D60 File Offset: 0x00033560
		public override void SetLength(long value)
		{
			this.\u0002.SetLength(value);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00036D70 File Offset: 0x00033570
		public override void Flush()
		{
			this.\u0002.Flush();
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00036D80 File Offset: 0x00033580
		public override void Close()
		{
			this.\u0002.Close();
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00036D90 File Offset: 0x00033590
		public override int Read(byte[] buf, int offset, int count)
		{
			count = this.\u0002.Read(buf, offset, count);
			this.\u0081\u0092\u0002(buf, count);
			return count;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00036DAC File Offset: 0x000335AC
		public override void Write(byte[] buf, int offset, int count)
		{
			this.\u0083\u0092\u0002(buf, offset, count);
			this.\u0007 = this.\u0008.\u0092\u0093\u0002(this.\u0007, buf, offset, count);
			this.\u0002.Write(buf, offset, count);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00036DE0 File Offset: 0x000335E0
		internal bool \u0080\u0092\u0002()
		{
			this.\u0086\u0092\u0002();
			return this.\u0089\u0092\u0002();
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00036DF0 File Offset: 0x000335F0
		internal void \u0081\u0092\u0002(byte[] buf, int count)
		{
			for (int i = 0; i < count; i++)
			{
				buf[i] = this.\u008B\u0092\u0002(buf[i]);
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00036E18 File Offset: 0x00033618
		internal byte \u0082\u0092\u0002(byte b)
		{
			byte b2 = this.\u008A\u0092\u0002();
			this.\u0087\u0092\u0002((char)b);
			b ^= b2;
			return b;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00036E3C File Offset: 0x0003363C
		internal void \u0083\u0092\u0002(byte[] buf, int offset, int count)
		{
			for (int i = 0; i < count; i++)
			{
				buf[offset + i] = this.\u0082\u0092\u0002(buf[offset + i]);
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00036E68 File Offset: 0x00033668
		internal void \u0084\u0092\u0002(long crc, byte[] buf)
		{
			this.\u0086\u0092\u0002();
			Random random = new Random(DateTime.Now.Millisecond);
			byte b;
			for (int i = 0; i < 10; i++)
			{
				int num = random.Next();
				b = (byte)(num >> 6);
				if (b == 0)
				{
					b = (byte)num;
				}
				buf[i] = this.\u0082\u0092\u0002(b);
			}
			b = (byte)(crc >> 16 & 255L);
			buf[10] = this.\u0082\u0092\u0002(b);
			b = (byte)(crc >> 24 & 255L);
			buf[11] = this.\u0082\u0092\u0002(b);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00036EE8 File Offset: 0x000336E8
		private void \u0086\u0092\u0002()
		{
			this.\u0006[0] = 305419896U;
			this.\u0006[1] = 591751049U;
			this.\u0006[2] = 878082192U;
			for (int i = 0; i < this.\u0005.Length; i++)
			{
				this.\u0087\u0092\u0002(this.\u0005[i]);
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00036F44 File Offset: 0x00033744
		private void \u0087\u0092\u0002(char c)
		{
			this.\u0006[0] = \u007F\u0083\u0002.\u0088\u0092\u0002(this.\u0006[0], c);
			this.\u0006[1] += (this.\u0006[0] & 255U);
			this.\u0006[1] = this.\u0006[1] * 134775813U + 1U;
			c = (char)(this.\u0006[1] >> 24);
			this.\u0006[2] = \u007F\u0083\u0002.\u0088\u0092\u0002(this.\u0006[2], c);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00036FCC File Offset: 0x000337CC
		private static uint \u0088\u0092\u0002(uint l, char c)
		{
			return \u008E\u0083\u0002.\u0002[(int)((UIntPtr)((l ^ (uint)c) & 255U))] ^ l >> 8;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00036FE4 File Offset: 0x000337E4
		private bool \u0089\u0092\u0002()
		{
			byte b = 0;
			byte[] array = new byte[32768];
			this.\u0002.Read(array, 0, 12);
			for (int i = 0; i < 12; i++)
			{
				b = this.\u008B\u0092\u0002(array[i]);
			}
			if (!this.\u0004.HasDataDescriptor)
			{
				return (byte)(this.\u0004.\u0011 >> 24) == b;
			}
			return (byte)(this.\u0004.\u000F >> 8) == b;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00037058 File Offset: 0x00033858
		private byte \u008A\u0092\u0002()
		{
			uint num = (this.\u0006[2] & 65535U) | 2U;
			return (byte)(num * (num ^ 1U) >> 8 & 255U);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00037084 File Offset: 0x00033884
		private byte \u008B\u0092\u0002(byte b)
		{
			b ^= this.\u008A\u0092\u0002();
			this.\u0087\u0092\u0002((char)b);
			return b;
		}

		// Token: 0x0400064C RID: 1612
		internal const int \u0001 = 12;

		// Token: 0x0400064D RID: 1613
		private Stream \u0002;

		// Token: 0x0400064E RID: 1614
		private \u0083\u0083\u0002 \u0003;

		// Token: 0x0400064F RID: 1615
		private \u0081\u0083\u0002 \u0004;

		// Token: 0x04000650 RID: 1616
		private string \u0005;

		// Token: 0x04000651 RID: 1617
		private uint[] \u0006;

		// Token: 0x04000652 RID: 1618
		private long \u0007;

		// Token: 0x04000653 RID: 1619
		private \u008B\u0083\u0002 \u0008;
	}
}
