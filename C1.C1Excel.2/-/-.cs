using System;
using System.IO;
using C1.C1Zip.ZLib;
using \u008C\u0083\u0002;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B8 RID: 184
	internal class \u0089\u0083\u0002 : Stream
	{
		// Token: 0x0600078D RID: 1933 RVA: 0x00039644 File Offset: 0x00035E44
		internal \u0089\u0083\u0002()
		{
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x00039658 File Offset: 0x00035E58
		public \u0089\u0083\u0002(Stream baseStream) : this(baseStream, \u0088\u0083\u0002.\u0004, true, false)
		{
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x00039664 File Offset: 0x00035E64
		public \u0089\u0083\u0002(Stream baseStream, bool zip) : this(baseStream, \u0088\u0083\u0002.\u0004, !zip, zip)
		{
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x00039674 File Offset: 0x00035E74
		public \u0089\u0083\u0002(Stream baseStream, bool header, bool crc32) : this(baseStream, \u0088\u0083\u0002.\u0004, header, crc32)
		{
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00039680 File Offset: 0x00035E80
		public \u0089\u0083\u0002(Stream baseStream, \u0088\u0083\u0002 level) : this(baseStream, level, true, false)
		{
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0003968C File Offset: 0x00035E8C
		public \u0089\u0083\u0002(Stream baseStream, \u0088\u0083\u0002 level, bool zip) : this(baseStream, level, !zip, zip)
		{
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0003969C File Offset: 0x00035E9C
		public \u0089\u0083\u0002(Stream baseStream, \u0088\u0083\u0002 level, bool header, bool crc32)
		{
			this.\u008B\u0093\u0002(baseStream, level, header, crc32);
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x000396BC File Offset: 0x00035EBC
		internal void \u008B\u0093\u0002(Stream baseStream, \u0088\u0083\u0002 level, bool header, bool crc32)
		{
			if (baseStream == null || !baseStream.CanWrite)
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("baseStream must be writable stream.");
				throw new ArgumentException(message);
			}
			this.\u0003 = new byte[16384];
			this.\u0001 = baseStream;
			this.\u0005 = true;
			this.\u0002 = new \u0096\u0083\u0002(crc32);
			this.\u0002.\u0086 = this.\u0003;
			this.\u0002.\u0088 = this.\u0003.Length;
			this.\u0002.\u0087 = 0;
			int num = header ? this.\u0002.\u0017\u0094\u0002((int)level) : this.\u0002.\u0017\u0094\u0002((int)level, -15);
			if (num != 0)
			{
				string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Failed to initialize compressed stream.");
				throw new ZStreamException(msg);
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00039778 File Offset: 0x00035F78
		public Stream BaseStream
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x00039780 File Offset: 0x00035F80
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x00039788 File Offset: 0x00035F88
		public bool OwnsBaseStream
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x00039794 File Offset: 0x00035F94
		public int Checksum
		{
			get
			{
				return (int)this.\u0002.\u008B;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x000397A4 File Offset: 0x00035FA4
		public int SizeCompressed
		{
			get
			{
				return (int)this.\u0002.\u0089;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x000397B4 File Offset: 0x00035FB4
		public int SizeUncompressed
		{
			get
			{
				return (int)this.\u0002.\u0084;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x000397C4 File Offset: 0x00035FC4
		public \u0096\u0083\u0002 ZStream
		{
			get
			{
				return this.\u0002;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x000397CC File Offset: 0x00035FCC
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x000397D0 File Offset: 0x00035FD0
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x000397D4 File Offset: 0x00035FD4
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x000397D8 File Offset: 0x00035FD8
		public override long Length
		{
			get
			{
				return this.\u0001.Length;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x000397E8 File Offset: 0x00035FE8
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x000397F8 File Offset: 0x00035FF8
		public override long Position
		{
			get
			{
				return this.\u0001.Position;
			}
			set
			{
				string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Seek not supported.");
				throw new NotSupportedException(message);
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00039818 File Offset: 0x00036018
		public override long Seek(long offset, SeekOrigin origin)
		{
			string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Seek not supported.");
			throw new NotSupportedException(message);
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x00039838 File Offset: 0x00036038
		public override void SetLength(long value)
		{
			string message = \u0088\u0004\u0002.\u0086\u0005\u0002("SetLength not supported.");
			throw new NotSupportedException(message);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00039858 File Offset: 0x00036058
		public override int Read(byte[] buf, int offset, int count)
		{
			string message = \u0088\u0004\u0002.\u0086\u0005\u0002("Read not supported.");
			throw new NotSupportedException(message);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00039878 File Offset: 0x00036078
		public override void Write(byte[] buf, int offset, int count)
		{
			this.\u008D\u0093\u0002(buf, offset, count);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00039884 File Offset: 0x00036084
		public override void Flush()
		{
			this.\u008E\u0093\u0002();
			this.\u0001.Flush();
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00039898 File Offset: 0x00036098
		public override void Close()
		{
			this.\u008F\u0093\u0002();
			if (this.\u0005)
			{
				this.\u0001.Close();
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x000398B4 File Offset: 0x000360B4
		public override void WriteByte(byte value)
		{
			this.\u0007[0] = value;
			this.\u008D\u0093\u0002(this.\u0007, 0, 1);
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x000398D0 File Offset: 0x000360D0
		internal void \u008D\u0093\u0002(byte[] b, int off, int len)
		{
			if (len == 0)
			{
				return;
			}
			if (this.\u0004)
			{
				string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Can't write data after call to Finish().");
				throw new ZStreamException(msg);
			}
			this.\u0002.\u0081 = b;
			this.\u0002.\u0082 = off;
			this.\u0002.\u0083 = len;
			for (;;)
			{
				int flush = 0;
				if (this.\u0002.\u0084 - this.\u0006 > 512000L)
				{
					flush = 2;
					this.\u0006 = this.\u0002.\u0084;
				}
				int num = this.\u0002.\u008F\u0083\u0002(flush);
				if (num != 0)
				{
					break;
				}
				int num2 = this.\u0003.Length - this.\u0002.\u0088;
				if (num2 > 0)
				{
					this.\u0001.Write(this.\u0003, 0, num2);
					this.\u0002.\u0088 = this.\u0003.Length;
					this.\u0002.\u0086 = this.\u0003;
					this.\u0002.\u0087 = 0;
				}
				if (this.\u0002.\u0083 <= 0)
				{
					return;
				}
			}
			string str = \u0088\u0004\u0002.\u0086\u0005\u0002("Error deflating: ");
			throw new ZStreamException(str + this.\u0002.\u008A);
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x000399F0 File Offset: 0x000361F0
		internal void \u008E\u0093\u0002()
		{
			if (this.\u0004)
			{
				return;
			}
			for (;;)
			{
				int num = this.\u0002.\u008F\u0083\u0002(2);
				if (num == 1)
				{
					break;
				}
				if (num != 0)
				{
					goto Block_3;
				}
				int num2 = this.\u0003.Length - this.\u0002.\u0088;
				if (num2 > 0)
				{
					this.\u0001.Write(this.\u0003, 0, num2);
					this.\u0002.\u0088 = this.\u0003.Length;
					this.\u0002.\u0086 = this.\u0003;
					this.\u0002.\u0087 = 0;
				}
			}
			return;
			Block_3:
			string str = \u0088\u0004\u0002.\u0086\u0005\u0002("Error deflating: ");
			throw new ZStreamException(str + this.\u0002.\u008A);
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00039AA0 File Offset: 0x000362A0
		internal void \u008F\u0093\u0002()
		{
			if (this.\u0004)
			{
				return;
			}
			int num;
			int num2;
			for (;;)
			{
				num = this.\u0002.\u008F\u0083\u0002(4);
				if (num == 1)
				{
					goto IL_A3;
				}
				if (num != 0)
				{
					break;
				}
				num2 = this.\u0003.Length - this.\u0002.\u0088;
				if (num2 > 0)
				{
					this.\u0001.Write(this.\u0003, 0, num2);
					this.\u0002.\u0088 = this.\u0003.Length;
					this.\u0002.\u0086 = this.\u0003;
					this.\u0002.\u0087 = 0;
				}
			}
			string str = \u0088\u0004\u0002.\u0086\u0005\u0002("Error deflating: ");
			throw new ZStreamException(str + this.\u0002.\u008A);
			IL_A3:
			num = this.\u0002.\u001A\u0094\u0002();
			if (num != 0)
			{
				string str2 = \u0088\u0004\u0002.\u0086\u0005\u0002("Error deflating: ");
				throw new ZStreamException(str2 + this.\u0002.\u008A);
			}
			num2 = this.\u0003.Length - this.\u0002.\u0088;
			if (num2 > 0)
			{
				this.\u0001.Write(this.\u0003, 0, num2);
			}
			this.\u0004 = true;
		}

		// Token: 0x04000697 RID: 1687
		private Stream \u0001;

		// Token: 0x04000698 RID: 1688
		private \u0096\u0083\u0002 \u0002;

		// Token: 0x04000699 RID: 1689
		private byte[] \u0003;

		// Token: 0x0400069A RID: 1690
		private bool \u0004;

		// Token: 0x0400069B RID: 1691
		private bool \u0005;

		// Token: 0x0400069C RID: 1692
		private long \u0006;

		// Token: 0x0400069D RID: 1693
		private byte[] \u0007 = new byte[1];
	}
}
