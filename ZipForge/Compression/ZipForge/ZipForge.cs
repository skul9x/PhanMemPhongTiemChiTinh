using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using ComponentAce.Compression.Archiver;

namespace ComponentAce.Compression.ZipForge
{
	// Token: 0x02000089 RID: 137
	[ToolboxItem(true)]
	[ToolboxBitmap(typeof(ZipForge), "ZipForge.bmp")]
	public class ZipForge : BaseArchiver
	{
		// Token: 0x060004E7 RID: 1255 RVA: 0x0001DBE0 File Offset: 0x0001CBE0
		protected internal override void SetCompMethod()
		{
			if (this.compressionMode == 0)
			{
				this.compressionMethod = 0;
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001DBF4 File Offset: 0x0001CBF4
		public ZipForge()
		{
			this.Zip64Mode = Zip64Mode.Auto;
			this.UnicodeFilenames = true;
			this.StoreNTFSTimeStamps = false;
			this.b = 0L;
			this.a = new byte[0];
			this.d = 0L;
			this.c = new byte[0];
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0001DC44 File Offset: 0x0001CC44
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0001DC4C File Offset: 0x0001CC4C
		[Description("Specifies whether to use Zip64 format to create archives over 4GB.")]
		public Zip64Mode Zip64Mode
		{
			get
			{
				return this.zip64Mode;
			}
			set
			{
				this.zip64Mode = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0001DC55 File Offset: 0x0001CC55
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0001DC5D File Offset: 0x0001CC5D
		[Description("Specifies whether unicode file names are saved addition to filenames in standard OEM encoding.")]
		public bool UnicodeFilenames
		{
			get
			{
				return this.unicodeFilenames;
			}
			set
			{
				this.unicodeFilenames = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0001DC66 File Offset: 0x0001CC66
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0001DC6E File Offset: 0x0001CC6E
		[Description("Specifies whether file modification, last access and creation times are saved.")]
		public bool StoreNTFSTimeStamps
		{
			get
			{
				return this.storeNTFSTimeStamps;
			}
			set
			{
				this.storeNTFSTimeStamps = value;
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001DC77 File Offset: 0x0001CC77
		internal override BaseArchiver CreateArchiver()
		{
			return new ZipForge();
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001DC80 File Offset: 0x0001CC80
		internal void a(Stream A_0, int A_1, long A_2, ref uint A_3)
		{
			int num = 0;
			while ((long)num < A_2)
			{
				long num2 = A_2 - (long)num;
				int num3 = (int)((num2 > (long)A_1) ? ((long)A_1) : num2);
				if (A_0.Read(this.a, 0, num3) != num3)
				{
					return;
				}
				n.a(this.a, (uint)num3, ref A_3);
				num += num3;
			}
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001DCCC File Offset: 0x0001CCCC
		internal override void DoCompress(bool isEncrypted, z DirectoryItem, int blockSize, Stream rfs, Stream wfs, ref long processedBytesCount, ref long compSize, ref uint fcrc32)
		{
			long num = 0L;
			int num2 = 0;
			long length = rfs.Length;
			bb bb = null;
			if (this.b != (long)blockSize || this.a == null)
			{
				this.a = new byte[blockSize];
				this.b = (long)blockSize;
			}
			if (this.d != (long)blockSize || this.c == null)
			{
				this.c = new byte[(long)(1.1 * (double)blockSize)];
				this.d = (long)blockSize;
			}
			bm bm = bg.a((CompressionMethod)DirectoryItem.i(), DirectoryItem.c());
			bm.a(j.a, DirectoryItem.c());
			if (isEncrypted)
			{
				if (b5.a(DirectoryItem.ap()))
				{
					DirectoryItem.b(0U);
				}
				bb = b5.a(DirectoryItem.ap(), DirectoryItem);
				uint maxValue = uint.MaxValue;
				this.a(rfs, blockSize, length, ref maxValue);
				DirectoryItem.b(~maxValue);
				if (isEncrypted)
				{
					bb.a(au.a, DirectoryItem);
				}
				bb.a(DirectoryItem.t());
				compSize += (long)bb.b();
				wfs.Write(bb.d(), 0, bb.b());
			}
			rfs.Seek(0L, SeekOrigin.Begin);
			while (processedBytesCount < length)
			{
				long num3 = length - processedBytesCount;
				long num4 = (num3 > (long)blockSize) ? ((long)blockSize) : num3;
				this.at += num4;
				if (this.am)
				{
					DateTime now = DateTime.Now;
					TimeSpan timeLeft = new TimeSpan(0L);
					if (processedBytesCount != 0L)
					{
						timeLeft = new TimeSpan(length * (now.Ticks - this.ay.Ticks) / processedBytesCount) - (now - this.ay);
					}
					this.DoOnFileProgress(DirectoryItem.o(), (double)(processedBytesCount / length) * 100.0, now - this.ay, timeLeft, DirectoryItem.k(), ProgressPhase.Process, ref this.al);
					if (this.al)
					{
						break;
					}
					TimeSpan timeLeft2 = new TimeSpan(0L);
					if (this.at != 0L)
					{
						timeLeft2 = new TimeSpan(this.@as * (now.Ticks - this.ax.Ticks) / this.at) - (now - this.ax);
					}
					this.DoOnOverallProgress((double)(this.at / this.@as) * 100.0, now - this.ax, timeLeft2, DirectoryItem.k(), ProgressPhase.Process, ref this.al);
					if (this.al)
					{
						break;
					}
				}
				if ((long)rfs.Read(this.a, 0, (int)num4) == num4)
				{
					try
					{
						n.a(this.a, (uint)num4, ref fcrc32);
						if (!bm.a((uint)blockSize, num4, processedBytesCount + num4 >= length, this.a, ref num, ref this.c))
						{
							throw b2.a(18);
						}
						processedBytesCount += num4;
						if (isEncrypted)
						{
							bb.a(this.c, num2, (int)num, this.c, num2);
						}
					}
					catch
					{
						bm.a();
						return;
					}
					if (!base.WriteToStreamWithOnDiskFull(this.c, num2, (int)num, wfs))
					{
						processedBytesCount -= num4;
						break;
					}
					compSize += num;
					continue;
				}
				break;
			}
			if (isEncrypted)
			{
				base.WriteToStreamWithOnDiskFull(bb.e(), 0, bb.f(), wfs);
				compSize += (long)bb.f();
			}
			DirectoryItem.c(compSize);
			DirectoryItem.d(length);
			DirectoryItem.b(~fcrc32);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001E038 File Offset: 0x0001D038
		internal override uint GetFileHeaderSignature()
		{
			return 67324752U;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001E03F File Offset: 0x0001D03F
		internal override uint GetCentralDirSignature()
		{
			return 33639248U;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001E046 File Offset: 0x0001D046
		internal override uint GetCentralDirEndSignature()
		{
			return 101010256U;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001E04D File Offset: 0x0001D04D
		internal override bool FXCEncryptBuffer(int cryptoAlg, ref byte[] inBuf, int length, string password)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001E054 File Offset: 0x0001D054
		internal override bool FXCDecryptBuffer(int cryptoAlg, ref byte[] inBuf, long length, string password)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001E05B File Offset: 0x0001D05B
		internal override bool FXCEncryptFilename(ref byte[] inBuf, int length, string Password)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001E062 File Offset: 0x0001D062
		internal override bool FXCDecryptFilename(ref byte[] inBuf, int length, string Password)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001E069 File Offset: 0x0001D069
		internal override bool FXCDecompress(bool FEncrypted, ref long count, ref long decompSize, ref Stream rfs, ref Stream wfs, ref int volumeNumber, int lastVolumeNumber, ref uint fcrc32, z d)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001E070 File Offset: 0x0001D070
		internal override bool IsFlexCompress()
		{
			return false;
		}

		// Token: 0x04000407 RID: 1031
		private new byte[] a;

		// Token: 0x04000408 RID: 1032
		private new long b;

		// Token: 0x04000409 RID: 1033
		private byte[] c;

		// Token: 0x0400040A RID: 1034
		private long d;
	}
}
