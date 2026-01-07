using System;
using System.IO;

namespace Aspose.Words.NS057
{
	// Token: 0x02000498 RID: 1176
	internal class c000511 : Stream
	{
		// Token: 0x06002A6C RID: 10860 RVA: 0x000EE6EC File Offset: 0x000EC8EC
		public c000511(Stream baseOutputStream) : this(baseOutputStream, new c000509(), 512)
		{
		}

		// Token: 0x06002A6D RID: 10861 RVA: 0x000EE700 File Offset: 0x000EC900
		public c000511(Stream baseOutputStream, c000509 defl) : this(baseOutputStream, defl, 512)
		{
		}

		// Token: 0x06002A6E RID: 10862 RVA: 0x000EE710 File Offset: 0x000EC910
		public c000511(Stream baseOutputStream, c000509 defl, int bufsize)
		{
			this.f001844 = baseOutputStream;
			if (bufsize <= 0)
			{
				throw new InvalidOperationException(string.Intern("bufsize <= 0"));
			}
			this.f0017ad = new byte[bufsize];
			this.f001843 = defl;
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06002A6F RID: 10863 RVA: 0x000EE748 File Offset: 0x000EC948
		public override bool CanRead
		{
			get
			{
				return this.f001844.CanRead;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x000EE758 File Offset: 0x000EC958
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06002A71 RID: 10865 RVA: 0x000EE75C File Offset: 0x000EC95C
		public override bool CanWrite
		{
			get
			{
				return this.f001844.CanWrite;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06002A72 RID: 10866 RVA: 0x000EE76C File Offset: 0x000EC96C
		public override long Length
		{
			get
			{
				return this.f001844.Length;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06002A73 RID: 10867 RVA: 0x000EE77C File Offset: 0x000EC97C
		// (set) Token: 0x06002A74 RID: 10868 RVA: 0x000EE78C File Offset: 0x000EC98C
		public override long Position
		{
			get
			{
				return this.f001844.Position;
			}
			set
			{
				this.f001844.Position = value;
			}
		}

		// Token: 0x06002A75 RID: 10869 RVA: 0x000EE79C File Offset: 0x000EC99C
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(string.Intern("Seek not supported"));
		}

		// Token: 0x06002A76 RID: 10870 RVA: 0x000EE7B0 File Offset: 0x000EC9B0
		public override void SetLength(long val)
		{
			this.f001844.SetLength(val);
		}

		// Token: 0x06002A77 RID: 10871 RVA: 0x000EE7C0 File Offset: 0x000EC9C0
		public override int ReadByte()
		{
			return this.f001844.ReadByte();
		}

		// Token: 0x06002A78 RID: 10872 RVA: 0x000EE7D0 File Offset: 0x000EC9D0
		public override int Read(byte[] b, int off, int len)
		{
			return this.f001844.Read(b, off, len);
		}

		// Token: 0x06002A79 RID: 10873 RVA: 0x000EE7E0 File Offset: 0x000EC9E0
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(string.Intern("Asynch read not currently supported"));
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x000EE7F4 File Offset: 0x000EC9F4
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(string.Intern("Asynch write not currently supported"));
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x000EE808 File Offset: 0x000ECA08
		protected void m0007a7()
		{
			while (!this.f001843.p00039d)
			{
				int num = this.f001843.m0007a7(this.f0017ad, 0, this.f0017ad.Length);
				if (num <= 0)
				{
					break;
				}
				this.f001844.Write(this.f0017ad, 0, num);
			}
			if (!this.f001843.p00039d)
			{
				throw new InvalidOperationException(string.Intern("Can't deflate all input?"));
			}
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x000EE878 File Offset: 0x000ECA78
		public override void Flush()
		{
			this.f001843.m00019d();
			this.m0007a7();
			this.f001844.Flush();
		}

		// Token: 0x06002A7D RID: 10877 RVA: 0x000EE898 File Offset: 0x000ECA98
		public virtual void Finish()
		{
			this.f001843.m000d5c();
			while (!this.f001843.p00039c)
			{
				int num = this.f001843.m0007a7(this.f0017ad, 0, this.f0017ad.Length);
				if (num <= 0)
				{
					break;
				}
				if (this.p0003a8 != null)
				{
					this.m000d6b(this.f0017ad, 0, num);
				}
				this.f001844.Write(this.f0017ad, 0, num);
			}
			if (!this.f001843.p00039c)
			{
				throw new InvalidOperationException(string.Intern("Can't deflate all input?"));
			}
			this.f001844.Flush();
		}

		// Token: 0x06002A7E RID: 10878 RVA: 0x000EE934 File Offset: 0x000ECB34
		public override void Close()
		{
			this.Finish();
		}

		// Token: 0x06002A7F RID: 10879 RVA: 0x000EE93C File Offset: 0x000ECB3C
		public override void WriteByte(byte bval)
		{
			this.Write(new byte[]
			{
				bval
			}, 0, 1);
		}

		// Token: 0x06002A80 RID: 10880 RVA: 0x000EE960 File Offset: 0x000ECB60
		public override void Write(byte[] abuf, int off, int len)
		{
			this.f001843.m000d5a(abuf, off, len);
			this.m0007a7();
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000EE978 File Offset: 0x000ECB78
		// (set) Token: 0x06002A82 RID: 10882 RVA: 0x000EE980 File Offset: 0x000ECB80
		public string p0003a8
		{
			get
			{
				return this.f001842;
			}
			set
			{
				this.f001842 = value;
			}
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x000EE98C File Offset: 0x000ECB8C
		protected byte m000d6a()
		{
			uint num = (this.f000050[2] & 65535U) | 2U;
			return (byte)(num * (num ^ 1U) >> 8);
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x000EE9B4 File Offset: 0x000ECBB4
		protected void m000d6b(byte[] p0, int p1, int p2)
		{
			for (int i = p1; i < p1 + p2; i++)
			{
				byte p3 = p0[i];
				int num = i;
				p0[num] ^= this.m000d6a();
				this.m000d4f(p3);
			}
		}

		// Token: 0x06002A85 RID: 10885 RVA: 0x000EE9EC File Offset: 0x000ECBEC
		protected void m000d4e(string p0)
		{
			this.f000050 = new uint[]
			{
				305419896U,
				591751049U,
				878082192U
			};
			for (int i = 0; i < p0.Length; i++)
			{
				this.m000d4f((byte)p0[i]);
			}
		}

		// Token: 0x06002A86 RID: 10886 RVA: 0x000EEA30 File Offset: 0x000ECC30
		protected void m000d4f(byte p0)
		{
			this.f000050[0] = c00050f.m0013b4(this.f000050[0], p0);
			this.f000050[1] = this.f000050[1] + (uint)((byte)this.f000050[0]);
			this.f000050[1] = this.f000050[1] * 134775813U + 1U;
			this.f000050[2] = c00050f.m0013b4(this.f000050[2], (byte)(this.f000050[1] >> 24));
		}

		// Token: 0x0400222F RID: 8751
		protected byte[] f0017ad;

		// Token: 0x04002230 RID: 8752
		protected c000509 f001843;

		// Token: 0x04002231 RID: 8753
		protected Stream f001844;

		// Token: 0x04002232 RID: 8754
		private string f001842;

		// Token: 0x04002233 RID: 8755
		private uint[] f000050;
	}
}
