using System;
using System.IO;
using C1.C1Zip.ZLib;
using \u008C\u0083\u0002;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B6 RID: 182
	internal class \u0087\u0083\u0002 : Stream
	{
		// Token: 0x06000771 RID: 1905 RVA: 0x000390F0 File Offset: 0x000358F0
		internal \u0087\u0083\u0002()
		{
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00039104 File Offset: 0x00035904
		public \u0087\u0083\u0002(Stream baseStream)
		{
			this.\u0016\u001E(baseStream, true, false);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00039124 File Offset: 0x00035924
		public \u0087\u0083\u0002(Stream baseStream, bool zip, int sizeCompressed)
		{
			bool header = !zip;
			this.\u0016\u001E(baseStream, header, zip);
			this.\u0006 = (long)sizeCompressed;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0003915C File Offset: 0x0003595C
		public \u0087\u0083\u0002(Stream baseStream, bool zip)
		{
			bool header = !zip;
			this.\u0016\u001E(baseStream, header, zip);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0003918C File Offset: 0x0003598C
		public \u0087\u0083\u0002(Stream baseStream, bool header, bool crc32)
		{
			this.\u0016\u001E(baseStream, header, crc32);
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x000391AC File Offset: 0x000359AC
		public \u0087\u0083\u0002(Stream baseStream, bool zip, int sizeCompressed, int method)
		{
			bool header = !zip;
			this.\u0016\u001E(baseStream, header, zip);
			this.\u0006 = (long)sizeCompressed;
			this.\u000E = (method == 0);
			if (method != 0 && method != 8)
			{
				string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Compression method not supported by C1Zip.");
				throw new ZStreamException(msg);
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x0003920C File Offset: 0x00035A0C
		internal void \u0016\u001E(Stream baseStream, bool header, bool crc32)
		{
			if (baseStream == null || !baseStream.CanRead)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("C1ZStreamReader needs a readable stream.");
				throw new ArgumentException(message);
			}
			this.\u0005 = false;
			this.\u0004 = new byte[32768];
			this.\u0002 = baseStream;
			this.\u0007 = 0L;
			this.\u0006 = -1L;
			this.\u000E = false;
			try
			{
				this.\u0007 = baseStream.Position;
			}
			catch
			{
			}
			this.\u0003 = new \u0096\u0083\u0002(crc32);
			this.\u0003.\u0082 = 0;
			this.\u0003.\u0083 = 0;
			this.\u0003.\u0081 = this.\u0004;
			int num = this.\u0003.\u0083\u0094\u0002(header ? 15 : -15);
			if (num != 0)
			{
				string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Failed to initialize compressed stream.");
				throw new ZStreamException(msg);
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x000392EC File Offset: 0x00035AEC
		public Stream BaseStream
		{
			get
			{
				return this.\u0002;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x000392F4 File Offset: 0x00035AF4
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x000392FC File Offset: 0x00035AFC
		public bool OwnsBaseStream
		{
			get
			{
				return this.\u0008;
			}
			set
			{
				this.\u0008 = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00039308 File Offset: 0x00035B08
		public int SizeCompressed
		{
			get
			{
				return (int)this.\u0003.\u0084;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x00039318 File Offset: 0x00035B18
		public int SizeUncompressed
		{
			get
			{
				return (int)this.\u0003.\u0089;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00039328 File Offset: 0x00035B28
		internal \u0096\u0083\u0002 ZStream
		{
			get
			{
				return this.\u0003;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00039330 File Offset: 0x00035B30
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00039334 File Offset: 0x00035B34
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00039338 File Offset: 0x00035B38
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0003933C File Offset: 0x00035B3C
		public override long Length
		{
			get
			{
				if (this.\u0006 >= 0L)
				{
					return this.\u0006;
				}
				return 0L;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x00039354 File Offset: 0x00035B54
		// (set) Token: 0x06000783 RID: 1923 RVA: 0x00039368 File Offset: 0x00035B68
		public override long Position
		{
			get
			{
				return this.\u0002.Position - this.\u0007;
			}
			set
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Seek not supported.");
				throw new NotSupportedException(message);
			}
		}

		// Token: 0x06000784 RID: 1924 RVA: 0x00039388 File Offset: 0x00035B88
		public override long Seek(long offset, SeekOrigin origin)
		{
			string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Seek not supported.");
			throw new NotSupportedException(message);
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x000393A8 File Offset: 0x00035BA8
		public override void SetLength(long value)
		{
			this.\u0006 = value;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x000393B4 File Offset: 0x00035BB4
		public override int Read(byte[] buf, int offset, int count)
		{
			return this.\u008B\u008B(buf, offset, count);
		}

		// Token: 0x06000787 RID: 1927 RVA: 0x000393C0 File Offset: 0x00035BC0
		public override void Write(byte[] buf, int offset, int count)
		{
			string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Write not supported.");
			throw new NotSupportedException(message);
		}

		// Token: 0x06000788 RID: 1928 RVA: 0x000393E0 File Offset: 0x00035BE0
		public override void Flush()
		{
			this.\u0002.Flush();
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x000393F0 File Offset: 0x00035BF0
		public override void Close()
		{
			if (this.\u0008)
			{
				this.\u0002.Close();
			}
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x00039408 File Offset: 0x00035C08
		public override int ReadByte()
		{
			if (this.\u008B\u008B(this.\u000F, 0, 1) != 0)
			{
				return (int)this.\u000F[0];
			}
			return -1;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x00039424 File Offset: 0x00035C24
		private int \u008B\u008B(byte[] b, int offset, int len)
		{
			int num = 0;
			while (len > 0)
			{
				int num2 = this.\u008A\u0093\u0002(b, offset, len);
				if (num2 == 0)
				{
					break;
				}
				num += num2;
				offset += num2;
				len -= num2;
			}
			return num;
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x00039458 File Offset: 0x00035C58
		private int \u008A\u0093\u0002(byte[] b, int off, int len)
		{
			if (len == 0)
			{
				return 0;
			}
			this.\u0003.\u0086 = b;
			this.\u0003.\u0087 = off;
			this.\u0003.\u0088 = len;
			for (;;)
			{
				if (this.\u0003.\u0083 == 0 && !this.\u0005)
				{
					int num = this.\u0004.Length;
					if (this.\u0006 >= 0L)
					{
						num = (int)Math.Min((long)num, this.\u0006 - this.Position);
					}
					if (num > 0)
					{
						this.\u0003.\u0082 = 0;
						this.\u0003.\u0083 = this.\u0002.Read(this.\u0004, 0, num);
						this.\u0005 = (this.\u0003.\u0083 < num);
					}
					else
					{
						this.\u0005 = true;
					}
				}
				if (!this.\u000E)
				{
					int num2 = this.\u0003.\u0093\u0083\u0002(0);
					int num3 = num2;
					if (num3 != -5)
					{
						if (num3 == 1)
						{
							num2 = 0;
							this.\u0005 = true;
						}
					}
					else if (this.\u0005)
					{
						num2 = 0;
					}
					if (num2 != 0)
					{
						break;
					}
				}
				else
				{
					int num4 = Math.Min(this.\u0003.\u0083, this.\u0003.\u0088);
					for (int i = 0; i < num4; i++)
					{
						this.\u0003.\u0086[this.\u0003.\u0087 + i] = this.\u0003.\u0081[this.\u0003.\u0082 + i];
					}
					this.\u0003.\u0087 += num4;
					this.\u0003.\u0082 += num4;
					this.\u0003.\u0083 -= num4;
					this.\u0003.\u0088 -= num4;
				}
				int num5 = len - this.\u0003.\u0088;
				if (num5 > 0 || this.\u0005)
				{
					return num5;
				}
			}
			string str = \u0088\u0004\u0002.\u0086\u0005\u0002("Error inflating: ");
			throw new ZStreamException(str + this.\u0003.\u008A);
		}

		// Token: 0x04000688 RID: 1672
		private const int \u0001 = 32768;

		// Token: 0x04000689 RID: 1673
		private Stream \u0002;

		// Token: 0x0400068A RID: 1674
		private \u0096\u0083\u0002 \u0003;

		// Token: 0x0400068B RID: 1675
		private byte[] \u0004;

		// Token: 0x0400068C RID: 1676
		private bool \u0005;

		// Token: 0x0400068D RID: 1677
		private long \u0006;

		// Token: 0x0400068E RID: 1678
		private long \u0007;

		// Token: 0x0400068F RID: 1679
		private bool \u0008;

		// Token: 0x04000690 RID: 1680
		private bool \u000E;

		// Token: 0x04000691 RID: 1681
		private byte[] \u000F = new byte[1];
	}
}
