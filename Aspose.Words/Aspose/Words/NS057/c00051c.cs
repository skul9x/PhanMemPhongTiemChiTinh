using System;
using System.Collections;
using System.IO;

namespace Aspose.Words.NS057
{
	// Token: 0x020004A2 RID: 1186
	internal class c00051c : IEnumerable
	{
		// Token: 0x06002ADC RID: 10972 RVA: 0x000F1208 File Offset: 0x000EF408
		public c00051c(string name) : this(File.OpenRead(name))
		{
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x000F1218 File Offset: 0x000EF418
		public c00051c(FileStream file)
		{
			this.f0018a1 = file;
			this.f001834 = file.Name;
			this.m000d94();
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000F123C File Offset: 0x000EF43C
		public c00051c(Stream baseStream)
		{
			this.f0018a1 = baseStream;
			this.f001834 = null;
			this.m000d94();
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x000F1258 File Offset: 0x000EF458
		private int m000d64()
		{
			return this.f0018a1.ReadByte() | this.f0018a1.ReadByte() << 8;
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000F1274 File Offset: 0x000EF474
		private int m000d65()
		{
			return this.m000d64() | this.m000d64() << 16;
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x000F1288 File Offset: 0x000EF488
		private void m000d94()
		{
			long num = this.f0018a1.Length - 22L;
			while (num >= 0L)
			{
				Stream stream = this.f0018a1;
				long num2 = num;
				num = num2 - 1L;
				stream.Seek(num2, SeekOrigin.Begin);
				if (this.m000d65() == 101010256)
				{
					long position = this.f0018a1.Position;
					this.f0018a1.Position += 6L;
					if (this.f0018a1.Position - position != 6L)
					{
						throw new EndOfStreamException();
					}
					int num3 = this.m000d64();
					position = this.f0018a1.Position;
					this.f0018a1.Position += 4L;
					if (this.f0018a1.Position - position != 4L)
					{
						throw new EndOfStreamException();
					}
					int num4 = this.m000d65();
					int num5 = this.m000d64();
					byte[] array = new byte[num5];
					this.f0018a1.Read(array, 0, array.Length);
					this.f00183c = c00050b.m000d5e(array);
					this.f0018a2 = new c00050d[num3];
					this.f0018a1.Seek((long)num4, SeekOrigin.Begin);
					for (int i = 0; i < num3; i++)
					{
						if (this.m000d65() != 33639248)
						{
							throw new c00050e(string.Intern("Wrong Central Directory signature"));
						}
						position = this.f0018a1.Position;
						this.f0018a1.Position += 6L;
						if (this.f0018a1.Position - position != 6L)
						{
							throw new EndOfStreamException();
						}
						int p0003a = this.m000d64();
						int num6 = this.m000d65();
						int num7 = this.m000d65();
						int num8 = this.m000d65();
						int num9 = this.m000d65();
						int num10 = this.m000d64();
						int num11 = this.m000d64();
						int num12 = this.m000d64();
						position = this.f0018a1.Position;
						this.f0018a1.Position += 8L;
						if (this.f0018a1.Position - position != 8L)
						{
							throw new EndOfStreamException();
						}
						int p = this.m000d65();
						byte[] array2 = new byte[Math.Max(num10, num12)];
						this.f0018a1.Read(array2, 0, num10);
						string name = c00050b.m000d5e(array2);
						c00050d c00050d = new c00050d(name);
						c00050d.p0003a4 = (enum00050a)p0003a;
						c00050d.p0003a3 = ((long)num7 & (long)((ulong)-1));
						c00050d.p00013c = ((long)num9 & (long)((ulong)-1));
						c00050d.p0003a2 = ((long)num8 & (long)((ulong)-1));
						c00050d.p0003a0 = (long)((ulong)num6);
						if (num11 > 0)
						{
							byte[] array3 = new byte[num11];
							this.f0018a1.Read(array3, 0, num11);
							c00050d.p0003a5 = array3;
						}
						if (num12 > 0)
						{
							this.f0018a1.Read(array2, 0, num12);
							c00050d.p0002c2 = c00050b.m000d5e(array2);
						}
						c00050d.p00039f = i;
						c00050d.p000193 = p;
						this.f0018a2[i] = c00050d;
					}
					return;
				}
			}
			throw new c00050e(string.Intern("central directory not found, probably not a zip file"));
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x000F1568 File Offset: 0x000EF768
		public void m000011()
		{
			this.f0018a2 = null;
			lock (this.f0018a1)
			{
				this.f0018a1.Close();
			}
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x000F15B0 File Offset: 0x000EF7B0
		public IEnumerator GetEnumerator()
		{
			if (this.f0018a2 == null)
			{
				throw new InvalidOperationException(string.Intern("ZipFile has closed"));
			}
			return new c00051c.c00051d(this.f0018a2);
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x000F15D8 File Offset: 0x000EF7D8
		private int m000d95(string p0)
		{
			for (int i = 0; i < this.f0018a2.Length; i++)
			{
				if (p0.Equals(this.f0018a2[i].p0000a1))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x000F1610 File Offset: 0x000EF810
		public c00050d m000d96(string p0)
		{
			if (this.f0018a2 == null)
			{
				throw new InvalidOperationException(string.Intern("ZipFile has closed"));
			}
			int num = this.m000d95(p0);
			if (num < 0)
			{
				return null;
			}
			return this.f0018a2[num].m0000f3();
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x000F1654 File Offset: 0x000EF854
		private long m000d97(c00050d p0)
		{
			long result;
			lock (this.f0018a1)
			{
				this.f0018a1.Seek((long)p0.p000193, SeekOrigin.Begin);
				if (this.m000d65() != 67324752)
				{
					throw new c00050e(string.Intern("Wrong Local header signature"));
				}
				long position = this.f0018a1.Position;
				this.f0018a1.Position += 4L;
				if (this.f0018a1.Position - position != 4L)
				{
					throw new EndOfStreamException();
				}
				if (p0.p0003a4 != (enum00050a)this.m000d64())
				{
					throw new c00050e(string.Intern("Compression method mismatch"));
				}
				position = this.f0018a1.Position;
				this.f0018a1.Position += 16L;
				if (this.f0018a1.Position - position != 16L)
				{
					throw new EndOfStreamException();
				}
				if (p0.p0000a1.Length != this.m000d64())
				{
					throw new c00050e(string.Intern("file name length mismatch"));
				}
				int num = p0.p0000a1.Length + this.m000d64();
				result = (long)(p0.p000193 + 30 + num);
			}
			return result;
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x000F179C File Offset: 0x000EF99C
		public Stream m000d98(c00050d p0)
		{
			if (this.f0018a2 == null)
			{
				throw new InvalidOperationException(string.Intern("ZipFile has closed"));
			}
			int num = p0.p00039f;
			if (num < 0 || num >= this.f0018a2.Length || this.f0018a2[num].p0000a1 != p0.p0000a1)
			{
				num = this.m000d95(p0.p0000a1);
				if (num < 0)
				{
					throw new IndexOutOfRangeException();
				}
			}
			long start = this.m000d97(this.f0018a2[num]);
			enum00050a p0003a = this.f0018a2[num].p0003a4;
			Stream stream = new c00051c.c00051e(this.f0018a1, start, this.f0018a2[num].p0003a2);
			enum00050a enum00050a = p0003a;
			if (enum00050a == enum00050a.f0017ff)
			{
				return stream;
			}
			if (enum00050a != enum00050a.f001800)
			{
				throw new c00050e(string.Intern("Unknown compression method ") + p0003a);
			}
			return new c000505(stream, new c000517(true));
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06002AE8 RID: 10984 RVA: 0x000F187C File Offset: 0x000EFA7C
		public string p0003ad
		{
			get
			{
				return this.f00183c;
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x000F1884 File Offset: 0x000EFA84
		public string p0000a1
		{
			get
			{
				return this.f001834;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06002AEA RID: 10986 RVA: 0x000F188C File Offset: 0x000EFA8C
		public int p00013c
		{
			get
			{
				int result;
				try
				{
					result = this.f0018a2.Length;
				}
				catch (Exception)
				{
					throw new InvalidOperationException(string.Intern("ZipFile has closed"));
				}
				return result;
			}
		}

		// Token: 0x0400229C RID: 8860
		private string f001834;

		// Token: 0x0400229D RID: 8861
		private string f00183c;

		// Token: 0x0400229E RID: 8862
		private Stream f0018a1;

		// Token: 0x0400229F RID: 8863
		private c00050d[] f0018a2;

		// Token: 0x020004A3 RID: 1187
		internal class c00051d : IEnumerator
		{
			// Token: 0x06002AEB RID: 10987 RVA: 0x000F18C8 File Offset: 0x000EFAC8
			public c00051d(c00050d[] arr)
			{
				this.f0018a3 = arr;
			}

			// Token: 0x1700092C RID: 2348
			// (get) Token: 0x06002AEC RID: 10988 RVA: 0x000F18E0 File Offset: 0x000EFAE0
			public object Current
			{
				get
				{
					return this.f0018a3[this.f00189a];
				}
			}

			// Token: 0x06002AED RID: 10989 RVA: 0x000F18F0 File Offset: 0x000EFAF0
			public void Reset()
			{
				this.f00189a = -1;
			}

			// Token: 0x06002AEE RID: 10990 RVA: 0x000F18FC File Offset: 0x000EFAFC
			public bool MoveNext()
			{
				return ++this.f00189a < this.f0018a3.Length;
			}

			// Token: 0x040022A0 RID: 8864
			private c00050d[] f0018a3;

			// Token: 0x040022A1 RID: 8865
			private int f00189a = -1;
		}

		// Token: 0x020004A4 RID: 1188
		internal class c00051e : c000505
		{
			// Token: 0x06002AEF RID: 10991 RVA: 0x000F1924 File Offset: 0x000EFB24
			public c00051e(Stream baseStream, long start, long len) : base(baseStream)
			{
				this.f0018a1 = baseStream;
				this.f0018a4 = start;
				this.f0001ea = start + len;
			}

			// Token: 0x1700092D RID: 2349
			// (get) Token: 0x06002AF0 RID: 10992 RVA: 0x000F1944 File Offset: 0x000EFB44
			public override int Available
			{
				get
				{
					long num = this.f0001ea - this.f0018a4;
					if (num > 2147483647L)
					{
						return int.MaxValue;
					}
					return (int)num;
				}
			}

			// Token: 0x06002AF1 RID: 10993 RVA: 0x000F1970 File Offset: 0x000EFB70
			public override int ReadByte()
			{
				if (this.f0018a4 == this.f0001ea)
				{
					return -1;
				}
				int result;
				lock (this.f0018a1)
				{
					Stream stream = this.f0018a1;
					long offset;
					this.f0018a4 = (offset = this.f0018a4) + 1L;
					stream.Seek(offset, SeekOrigin.Begin);
					result = this.f0018a1.ReadByte();
				}
				return result;
			}

			// Token: 0x06002AF2 RID: 10994 RVA: 0x000F19E0 File Offset: 0x000EFBE0
			public override int Read(byte[] b, int off, int len)
			{
				if ((long)len > this.f0001ea - this.f0018a4)
				{
					len = (int)(this.f0001ea - this.f0018a4);
					if (len == 0)
					{
						return 0;
					}
				}
				int result;
				lock (this.f0018a1)
				{
					this.f0018a1.Seek(this.f0018a4, SeekOrigin.Begin);
					int num = this.f0018a1.Read(b, off, len);
					if (num > 0)
					{
						this.f0018a4 += (long)len;
					}
					result = num;
				}
				return result;
			}

			// Token: 0x06002AF3 RID: 10995 RVA: 0x000F1A74 File Offset: 0x000EFC74
			public long m000d99(long p0)
			{
				if (p0 < 0L)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (p0 > this.f0001ea - this.f0018a4)
				{
					p0 = this.f0001ea - this.f0018a4;
				}
				this.f0018a4 += p0;
				return p0;
			}

			// Token: 0x040022A2 RID: 8866
			private Stream f0018a1;

			// Token: 0x040022A3 RID: 8867
			private long f0018a4;

			// Token: 0x040022A4 RID: 8868
			private long f0001ea;
		}
	}
}
