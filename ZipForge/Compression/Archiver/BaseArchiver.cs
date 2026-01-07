using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x02000003 RID: 3
	[ToolboxItem(false)]
	public abstract class BaseArchiver : Component, IEnumerable, IEnumerator
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000003 RID: 3 RVA: 0x000020FF File Offset: 0x000010FF
		// (remove) Token: 0x06000004 RID: 4 RVA: 0x00002118 File Offset: 0x00001118
		public event BaseArchiver.OnOverallProgressDelegate OnOverallProgress
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (BaseArchiver.OnOverallProgressDelegate)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (BaseArchiver.OnOverallProgressDelegate)Delegate.Remove(this.b, value);
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000005 RID: 5 RVA: 0x00002131 File Offset: 0x00001131
		// (remove) Token: 0x06000006 RID: 6 RVA: 0x0000214A File Offset: 0x0000114A
		public event BaseArchiver.OnFileProgressDelegate OnFileProgress
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.c = (BaseArchiver.OnFileProgressDelegate)Delegate.Combine(this.c, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.c = (BaseArchiver.OnFileProgressDelegate)Delegate.Remove(this.c, value);
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000007 RID: 7 RVA: 0x00002163 File Offset: 0x00001163
		// (remove) Token: 0x06000008 RID: 8 RVA: 0x0000217A File Offset: 0x0000117A
		public static event BaseArchiver.OnConfirmOverwriteDelegate OnConfirmOverwrite
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				BaseArchiver.d = (BaseArchiver.OnConfirmOverwriteDelegate)Delegate.Combine(BaseArchiver.d, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				BaseArchiver.d = (BaseArchiver.OnConfirmOverwriteDelegate)Delegate.Remove(BaseArchiver.d, value);
			}
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000009 RID: 9 RVA: 0x00002191 File Offset: 0x00001191
		// (remove) Token: 0x0600000A RID: 10 RVA: 0x000021AA File Offset: 0x000011AA
		public event BaseArchiver.OnConfirmProcessFileDelegate OnConfirmProcessFile
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.e = (BaseArchiver.OnConfirmProcessFileDelegate)Delegate.Combine(this.e, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.e = (BaseArchiver.OnConfirmProcessFileDelegate)Delegate.Remove(this.e, value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600000B RID: 11 RVA: 0x000021C3 File Offset: 0x000011C3
		// (remove) Token: 0x0600000C RID: 12 RVA: 0x000021DC File Offset: 0x000011DC
		public event BaseArchiver.OnAfterOpenDelegate OnAfterOpen
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f = (BaseArchiver.OnAfterOpenDelegate)Delegate.Combine(this.f, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f = (BaseArchiver.OnAfterOpenDelegate)Delegate.Remove(this.f, value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600000D RID: 13 RVA: 0x000021F5 File Offset: 0x000011F5
		// (remove) Token: 0x0600000E RID: 14 RVA: 0x0000220E File Offset: 0x0000120E
		public event BaseArchiver.OnPasswordDelegate OnPassword
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.g = (BaseArchiver.OnPasswordDelegate)Delegate.Combine(this.g, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.g = (BaseArchiver.OnPasswordDelegate)Delegate.Remove(this.g, value);
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600000F RID: 15 RVA: 0x00002227 File Offset: 0x00001227
		// (remove) Token: 0x06000010 RID: 16 RVA: 0x00002240 File Offset: 0x00001240
		public event BaseArchiver.OnProcessFileFailureDelegate OnProcessFileFailure
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.h = (BaseArchiver.OnProcessFileFailureDelegate)Delegate.Combine(this.h, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.h = (BaseArchiver.OnProcessFileFailureDelegate)Delegate.Remove(this.h, value);
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000011 RID: 17 RVA: 0x00002259 File Offset: 0x00001259
		// (remove) Token: 0x06000012 RID: 18 RVA: 0x00002272 File Offset: 0x00001272
		public event BaseArchiver.OnRequestBlankVolumeDelegate OnRequestBlankVolume
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.i = (BaseArchiver.OnRequestBlankVolumeDelegate)Delegate.Combine(this.i, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.i = (BaseArchiver.OnRequestBlankVolumeDelegate)Delegate.Remove(this.i, value);
			}
		}

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000013 RID: 19 RVA: 0x0000228B File Offset: 0x0000128B
		// (remove) Token: 0x06000014 RID: 20 RVA: 0x000022A2 File Offset: 0x000012A2
		public static event BaseArchiver.OnRequestFirstVolumeDelegate OnRequestFirstVolume
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				BaseArchiver.j = (BaseArchiver.OnRequestFirstVolumeDelegate)Delegate.Combine(BaseArchiver.j, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				BaseArchiver.j = (BaseArchiver.OnRequestFirstVolumeDelegate)Delegate.Remove(BaseArchiver.j, value);
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000015 RID: 21 RVA: 0x000022B9 File Offset: 0x000012B9
		// (remove) Token: 0x06000016 RID: 22 RVA: 0x000022D2 File Offset: 0x000012D2
		public event BaseArchiver.OnRequestLastVolumeDelegate OnRequestLastVolume
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.k = (BaseArchiver.OnRequestLastVolumeDelegate)Delegate.Combine(this.k, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.k = (BaseArchiver.OnRequestLastVolumeDelegate)Delegate.Remove(this.k, value);
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000017 RID: 23 RVA: 0x000022EB File Offset: 0x000012EB
		// (remove) Token: 0x06000018 RID: 24 RVA: 0x00002302 File Offset: 0x00001302
		public static event BaseArchiver.OnRequestMiddleVolumeDelegate OnRequestMiddleVolume
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				BaseArchiver.l = (BaseArchiver.OnRequestMiddleVolumeDelegate)Delegate.Combine(BaseArchiver.l, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				BaseArchiver.l = (BaseArchiver.OnRequestMiddleVolumeDelegate)Delegate.Remove(BaseArchiver.l, value);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000019 RID: 25 RVA: 0x00002319 File Offset: 0x00001319
		// (remove) Token: 0x0600001A RID: 26 RVA: 0x00002332 File Offset: 0x00001332
		public event BaseArchiver.OnDiskFullDelegate OnDiskFull
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.m = (BaseArchiver.OnDiskFullDelegate)Delegate.Combine(this.m, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.m = (BaseArchiver.OnDiskFullDelegate)Delegate.Remove(this.m, value);
			}
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600001B RID: 27 RVA: 0x0000234B File Offset: 0x0000134B
		// (remove) Token: 0x0600001C RID: 28 RVA: 0x00002364 File Offset: 0x00001364
		public event BaseArchiver.OnProcessVolumeFailureDelegate OnProcessVolumeFailure
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.n = (BaseArchiver.OnProcessVolumeFailureDelegate)Delegate.Combine(this.n, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.n = (BaseArchiver.OnProcessVolumeFailureDelegate)Delegate.Remove(this.n, value);
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600001D RID: 29 RVA: 0x0000237D File Offset: 0x0000137D
		// (remove) Token: 0x0600001E RID: 30 RVA: 0x00002396 File Offset: 0x00001396
		public event BaseArchiver.OnStoreFileDelegate OnStoreFile
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.o = (BaseArchiver.OnStoreFileDelegate)Delegate.Combine(this.o, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.o = (BaseArchiver.OnStoreFileDelegate)Delegate.Remove(this.o, value);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600001F RID: 31 RVA: 0x000023AF File Offset: 0x000013AF
		// (remove) Token: 0x06000020 RID: 32 RVA: 0x000023C8 File Offset: 0x000013C8
		public event BaseArchiver.OnExtractFileDelegate OnExtractFile
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.p = (BaseArchiver.OnExtractFileDelegate)Delegate.Combine(this.p, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.p = (BaseArchiver.OnExtractFileDelegate)Delegate.Remove(this.p, value);
			}
		}

		// Token: 0x06000021 RID: 33
		internal abstract uint GetFileHeaderSignature();

		// Token: 0x06000022 RID: 34
		internal abstract uint GetCentralDirSignature();

		// Token: 0x06000023 RID: 35
		internal abstract uint GetCentralDirEndSignature();

		// Token: 0x06000024 RID: 36
		internal abstract bool IsFlexCompress();

		// Token: 0x06000025 RID: 37 RVA: 0x000023E1 File Offset: 0x000013E1
		protected internal bool GetInUpdate()
		{
			return this.q > 0;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000023EC File Offset: 0x000013EC
		protected internal void SetInMemory(bool Value)
		{
			if (this.ai != Value && this.r)
			{
				if (this.ai)
				{
					if (this.t == "")
					{
						throw b2.a(5);
					}
					FileStream fileStream = new FileStream(this.t, FileMode.Create);
					try
					{
						this.compressedStream.Position = 0L;
						global::n.a(this.compressedStream, fileStream);
					}
					finally
					{
						fileStream.Close();
					}
					this.CloseArchive();
					this.ai = false;
					this.OpenArchive();
				}
				else
				{
					this.CloseArchive();
					this.ai = true;
					this.OpenArchive();
				}
			}
			this.ai = Value;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000249C File Offset: 0x0000149C
		protected internal string GetFileComment()
		{
			if (this.r)
			{
				return this.a0.j;
			}
			return "";
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000024B7 File Offset: 0x000014B7
		protected internal void SetFileComment(string Value)
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			this.a0.j = Value;
			if (!this.InUpdate && this.SpanningMode == SpanningMode.None)
			{
				this.a0.a(false);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000024ED File Offset: 0x000014ED
		protected internal void CheckInactive()
		{
			if (!this.r)
			{
				throw b2.a(7);
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000024FE File Offset: 0x000014FE
		protected internal void CheckInUpdate()
		{
			if (this.InUpdate)
			{
				throw b2.a(13);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002510 File Offset: 0x00001510
		protected internal void CheckModifySpanning()
		{
			if (!this.InUpdate && this.a0.i.h() > 0 && this.SpanningMode != SpanningMode.None)
			{
				throw b2.a(31);
			}
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000253D File Offset: 0x0000153D
		protected internal void SetActive(bool value)
		{
			if (value != this.r)
			{
				if (value)
				{
					this.OpenArchive();
					return;
				}
				this.CloseArchive();
			}
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002558 File Offset: 0x00001558
		protected internal bool GetEncrypted()
		{
			if (this.r && this.a0.i.f() > 0)
			{
				return this.a0.f();
			}
			return this.ab != "";
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002591 File Offset: 0x00001591
		protected internal bool GetExists()
		{
			return File.Exists(this.FileName);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000259E File Offset: 0x0000159E
		protected internal long GetArchiveSize()
		{
			this.CheckInactive();
			return this.compressedStream.Length;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000025B4 File Offset: 0x000015B4
		protected internal int GetFileCount()
		{
			ArchiveItem archiveItem = new ArchiveItem();
			this.CheckInactive();
			int num = 0;
			bool recurse = this.ae.Recurse;
			try
			{
				this.ae.Recurse = true;
				if (this.FindFirst("*.*", ref archiveItem, FileAttributes.Directory))
				{
					if ((archiveItem.ExternalFileAttributes & FileAttributes.Directory) != (FileAttributes)0)
					{
						num++;
					}
					while (this.FindNext(ref archiveItem))
					{
						if ((archiveItem.ExternalFileAttributes & FileAttributes.Directory) != (FileAttributes)0)
						{
							num++;
						}
					}
				}
				num = this.a0.i.f() - num;
			}
			finally
			{
				this.ae.Recurse = recurse;
			}
			return num;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002658 File Offset: 0x00001658
		protected internal void SetCompressionLevel(CompressionLevel newLevel)
		{
			this.compressionLevel = newLevel;
			this.compressionMode = global::n.a(newLevel);
			this.SetCompMethod();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002673 File Offset: 0x00001673
		protected internal void SetCompressionMode(byte newMode)
		{
			if (newMode > 9)
			{
				throw b2.a(2);
			}
			this.compressionMode = newMode;
			this.compressionLevel = global::n.a(newMode);
			this.SetCompMethod();
		}

		// Token: 0x06000033 RID: 51 RVA: 0x0000269A File Offset: 0x0000169A
		protected internal void SetSpanningMode(SpanningMode Value)
		{
			if (this.Active)
			{
				throw b2.a(20);
			}
			this.ao = Value;
		}

		// Token: 0x06000034 RID: 52
		internal abstract void DoCompress(bool FEncrypted, z DirectoryItem, int FBlockSize, Stream rfs, Stream wfs, ref long count, ref long compSize, ref uint fcrc32);

		// Token: 0x06000035 RID: 53 RVA: 0x000026B4 File Offset: 0x000016B4
		internal bool b(Stream A_0, Stream A_1, z A_2)
		{
			long length = A_0.Length;
			A_0.Position = 0L;
			long num = 0L;
			long num2 = 0L;
			uint maxValue = uint.MaxValue;
			int fblockSize = (int)global::n.b(A_2.c());
			bool fencrypted = A_2.t() != "";
			this.DoCompress(fencrypted, A_2, fblockSize, A_0, A_1, ref num, ref num2, ref maxValue);
			bool result;
			if (num == length)
			{
				result = true;
				if (this.zip64Mode == Zip64Mode.Always && A_2.ai().a() == null)
				{
					A_2.ai().a(new b6(), A_2);
				}
				if (A_2.s() && this.zip64Mode == Zip64Mode.Disabled)
				{
					throw b2.a(23, new object[]
					{
						A_2.g()
					});
				}
				if (length == 0L)
				{
					A_2.j(0);
				}
			}
			else
			{
				if (!this.al)
				{
					throw b2.a(18, new object[]
					{
						A_0.Length,
						num
					});
				}
				result = false;
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000027AC File Offset: 0x000017AC
		internal bool a(ref byte[] A_0, long A_1, ref Stream A_2, ref int A_3, int A_4)
		{
			long num;
			for (num = (long)A_2.Read(A_0, 0, (int)A_1); num < A_1; num += (long)A_2.Read(A_0, (int)num, (int)(A_1 - num)))
			{
				A_3++;
				this.OpenVolume(false, false, A_3, A_4);
				A_2 = this.compressedStream;
				A_2.Position = 0L;
			}
			return num == A_1;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x0000280C File Offset: 0x0000180C
		internal long a(z A_0, long A_1)
		{
			long num = A_0.aa();
			long num2 = A_0.e();
			double num3 = 1.0 / Math.Log(2.0);
			return (long)Math.Pow(2.0, Math.Round(Math.Log((double)((1L + num2 / num) * (A_1 + A_1 / 2L + 12L + 255L) & -256L)) * num3));
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002880 File Offset: 0x00001880
		internal bool a(bool A_0, ref int A_1, int A_2, out long A_3, ref Stream A_4, Stream A_5, out uint A_6, bb A_7, z A_8)
		{
			this.aw = A_8;
			this.a1 = A_5;
			byte[] array = null;
			bool result = false;
			this.an = false;
			long num = A_8.aa();
			if (A_0)
			{
				num -= (long)(A_7.b() + A_7.f());
				A_7.b(A_4, A_4.Position);
				int num2 = (int)A_4.Position;
				bool flag;
				do
				{
					A_4.Position = (long)num2;
					flag = !A_7.a(this.ab, A_8);
					if (flag)
					{
						this.DoOnPassword(A_8.o(), ref this.ab, ref this.an);
						if (A_7.k() != this.ab && !this.an)
						{
							A_7.a(this.ab);
						}
					}
				}
				while (flag && !this.an);
				if (this.an)
				{
					A_3 = A_8.e();
					A_6 = 0U;
					return result;
				}
			}
			array = new byte[1048578];
			bm bm = bg.a((CompressionMethod)A_8.i(), A_8.c());
			bm.a(global::j.b, A_8.c());
			bm.b(new bm.a(this.a));
			try
			{
				this.av = 0L;
				this.au = A_8.e();
				A_6 = 0U;
				this.a2 = uint.MaxValue;
				A_3 = 0L;
				long num4;
				for (long num3 = 0L; num3 < num; num3 += num4)
				{
					if (num - num3 > 1048576L)
					{
						num4 = 1048576L;
					}
					else
					{
						num4 = num - num3;
					}
					if (!this.a(ref array, num4, ref A_4, ref A_1, A_2))
					{
						return result;
					}
					if (A_0)
					{
						A_7.b(array, 0, (int)num4, array, 0);
					}
					long num5;
					if (!bm.a((int)num4, num3 + num4 >= num, array, out num5))
					{
						return result;
					}
					A_3 += num5;
				}
			}
			finally
			{
				bm.a();
			}
			A_6 = this.a2;
			if (A_0)
			{
				A_7.a(A_4, A_4.Position);
				return !A_8.a(~A_6, A_7);
			}
			return A_8.al() == ~A_6;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002AB4 File Offset: 0x00001AB4
		private void a(byte[] A_0, int A_1, out bool A_2)
		{
			TimeSpan timeElapsed = new TimeSpan(DateTime.Now.Ticks - this.ay.Ticks);
			double progress = (double)this.av / (double)this.au * 100.0;
			TimeSpan timeLeft;
			if (timeElapsed.TotalSeconds > 1.0)
			{
				double num = (double)this.av / (double)timeElapsed.Ticks;
				timeLeft = new TimeSpan((long)((double)(this.au - this.av) / num));
			}
			else
			{
				timeLeft = new TimeSpan(0L);
			}
			TimeSpan timeElapsed2 = new TimeSpan(DateTime.Now.Ticks - this.ax.Ticks);
			TimeSpan timeLeft2;
			if (timeElapsed2.TotalSeconds > 1.0)
			{
				double num2 = (double)this.at / (double)timeElapsed2.Ticks;
				timeLeft2 = new TimeSpan((long)((double)(this.@as - this.at) / num2));
			}
			else
			{
				timeLeft2 = new TimeSpan(0L);
			}
			double progress2 = (double)this.at / (double)this.@as * 100.0;
			A_2 = false;
			this.DoOnFileProgress(this.aw.o(), progress, timeElapsed, timeLeft, ProcessOperation.Extract, ProgressPhase.Process, ref A_2);
			this.DoOnOverallProgress(progress2, timeElapsed2, timeLeft2, ProcessOperation.Extract, ProgressPhase.Process, ref A_2);
			if (!A_2)
			{
				A_2 = !this.WriteToStreamWithOnDiskFull(A_0, 0, A_1, this.a1);
				global::n.a(A_0, (uint)A_1, ref this.a2);
			}
			this.at += (long)A_1;
			this.av += (long)A_1;
		}

		// Token: 0x0600003A RID: 58
		internal abstract bool FXCDecompress(bool FEncrypted, ref long count, ref long decompSize, ref Stream rfs, ref Stream wfs, ref int volumeNumber, int lastVolumeNumber, ref uint fcrc32, z d);

		// Token: 0x0600003B RID: 59 RVA: 0x00002C34 File Offset: 0x00001C34
		internal bool a(Stream A_0, Stream A_1, z A_2)
		{
			bb bb = null;
			bool flag = A_2.b(0);
			if (flag)
			{
				bb = b5.a(A_2.ap(), A_2);
				bb.a(global::au.b, A_2);
				bb.a(this.ab);
			}
			long num = 0L;
			A_2.aa();
			int num2;
			if (this.a0.o)
			{
				num2 = (int)(this.a0.k.f() - 1U);
			}
			else
			{
				num2 = (int)this.a0.m.d();
			}
			int num3 = (int)A_2.d();
			int num4 = A_2.ah();
			A_0.Seek((long)num4, SeekOrigin.Current);
			this.ay = DateTime.Now;
			long num5 = (long)((ulong)A_2.i());
			this.an = false;
			bool flag2;
			if (num5 < 255L)
			{
				uint maxValue;
				flag2 = this.a(flag, ref num3, num2, out num, ref A_0, A_1, out maxValue, bb, A_2);
			}
			else
			{
				long num6 = 0L;
				uint maxValue = uint.MaxValue;
				flag2 = this.FXCDecompress(flag, ref num6, ref num, ref A_0, ref A_1, ref num3, num2, ref maxValue, A_2);
			}
			if (this.an)
			{
				return true;
			}
			if (!flag2)
			{
				return flag2;
			}
			return num == A_2.e();
		}

		// Token: 0x0600003C RID: 60
		protected internal abstract void SetCompMethod();

		// Token: 0x0600003D RID: 61 RVA: 0x00002D44 File Offset: 0x00001D44
		internal int b()
		{
			int num;
			if (this.a0.h.f() < this.a0.i.f())
			{
				num = this.a0.h.f();
			}
			else
			{
				num = this.a0.i.f();
			}
			int result = num;
			for (int i = 0; i < num; i++)
			{
				if (this.a0.h.c(i).o() != this.a0.i.c(i).o() || this.a0.i.c(i).p())
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002DF8 File Offset: 0x00001DF8
		internal void a(int A_0, ref string A_1, ref Stream A_2)
		{
			A_1 = this.GetTempFileName();
			A_2 = new FileStream(A_1, FileMode.Create);
			long num = this.a0.h.c(A_0).m();
			this.compressedStream.Seek(num, SeekOrigin.Begin);
			global::n.a(this.compressedStream, A_2, this.compressedStream.Length - num);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002E56 File Offset: 0x00001E56
		internal void a(ref Stream A_0, string A_1)
		{
			if (A_0 != null)
			{
				A_0.Close();
				A_0 = null;
			}
			if (File.Exists(A_1))
			{
				File.Delete(A_1);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002E74 File Offset: 0x00001E74
		internal void a(int A_0, ref Stream A_1, long A_2, string A_3)
		{
			if (A_1 == null)
			{
				throw b2.a(3, new ArgumentNullException("bfs"));
			}
			this.compressedStream.Position = A_2;
			this.compressedStream.SetLength(this.compressedStream.Position);
			A_1.Position = 0L;
			global::n.a(A_1, this.compressedStream);
			this.a(ref A_1, A_3);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002ED8 File Offset: 0x00001ED8
		internal void a(int A_0, Stream A_1, long A_2)
		{
			int num = -1;
			for (int i = 0; i < this.a0.h.f(); i++)
			{
				if (this.a0.h.c(i).o() == this.a0.i.c(A_0).o() || (this.a0.i.c(A_0).k() == ProcessOperation.Rename && this.a0.h.c(i).o() == this.a0.i.c(A_0).ae()))
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				throw b2.a(1);
			}
			if (this.a0.i.c(A_0).k() == ProcessOperation.Update)
			{
				this.a0.i.a(A_0, this.a0.h.c(num));
			}
			long offset = this.a0.h.c(num).m() - A_2;
			this.a0.i.c(A_0).b(this.compressedStream.Position);
			A_1.Seek(offset, SeekOrigin.Begin);
			long num3;
			if (this.a0.i.c(A_0).p() && this.a0.i.c(A_0).k() == ProcessOperation.Rename)
			{
				A_1.Seek((long)this.a0.h.c(num).ah(), SeekOrigin.Current);
				string text = this.a0.i.c(A_0).o();
				ushort num2 = (ushort)text.Length;
				byte[] array = this.a0.i.c(A_0).ai().a(bj.a);
				this.a0.i.c(A_0).a(this.compressedStream, 0);
				byte[] buffer = new byte[(int)num2];
				buffer = global::n.a(text, this.oemCodePage);
				this.compressedStream.Write(buffer, 0, (int)num2);
				this.compressedStream.Write(array, 0, array.Length);
				num3 = (long)((ulong)this.a0.h.c(num).an());
				num3 += this.a0.h.c(num).aa();
				if (this.a0.h.c(num).ac() != null)
				{
					num3 += (long)this.a0.h.c(num).ac().b();
				}
				global::n.a(A_1, this.compressedStream, num3);
				return;
			}
			if (num < this.a0.h.f() - 1)
			{
				num3 = this.a0.h.c(num + 1).m() - A_1.Position - A_2;
			}
			else
			{
				num3 = this.a0.h.c(0).l() - A_1.Position - A_2;
			}
			global::n.a(A_1, this.compressedStream, num3);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000031E4 File Offset: 0x000021E4
		internal void a(int A_0, ref Stream A_1, long A_2)
		{
			if (this.a0.i.c(A_0).f() == null)
			{
				if (A_1 != null)
				{
					A_1.Close();
					A_1 = null;
					return;
				}
			}
			else
			{
				if (this.a0.i.c(A_0).r())
				{
					this.a0.i.c(A_0).f().Close();
					this.a0.i.c(A_0).a(null);
					return;
				}
				A_1.Position = A_2;
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000326C File Offset: 0x0000226C
		internal bool a(int A_0, ref FailureAction A_1)
		{
			Stream stream = null;
			long a_ = 0L;
			string text = "";
			bool result = false;
			this.SetCompMethod();
			z z = this.a0.i.c(A_0);
			this.ay = DateTime.Now;
			if (z.k() == ProcessOperation.Add || z.k() == ProcessOperation.Move)
			{
				this.DoOnFileProgress(z.g(), 0.0, new TimeSpan(0L), new TimeSpan(0L), z.k(), ProgressPhase.Start, ref this.al);
			}
			else
			{
				this.DoOnFileProgress(z.o(), 0.0, new TimeSpan(0L), new TimeSpan(0L), z.k(), ProgressPhase.Start, ref this.al);
			}
			if (this.al)
			{
				return result;
			}
			try
			{
				string text2 = z.o();
				ushort count = (ushort)text2.Length;
				z.a(false);
				a_ = 0L;
				if (z.f() == null)
				{
					if ((z.z() & FileAttributes.Directory) == (FileAttributes)0)
					{
						try
						{
							stream = new FileStream(z.g(), FileMode.Open, FileAccess.Read, this.ae.ShareMode);
							goto IL_159;
						}
						catch (Exception a_2)
						{
							throw b2.a(12, new object[]
							{
								this.a0.i.c(A_0).g()
							}, a_2);
						}
					}
					stream = null;
				}
				else
				{
					stream = z.f();
					a_ = stream.Position;
					stream.Position = (long)z.w();
				}
				IL_159:
				if (this.zip64Mode == Zip64Mode.Always && z.ai().a() == null)
				{
					z.ai().a(new b6(), z);
				}
				z.b(this.compressedStream.Position);
				if (z.s() || (stream != null && stream.Length >= (long)((ulong)-1)))
				{
					if (this.a0.m.c() == this.GetCentralDirEndSignature())
					{
						z.d(16685);
					}
					else
					{
						z.d(45);
					}
				}
				else if (this.IsFlexCompress())
				{
					z.d(16660);
				}
				else
				{
					z.d(20);
				}
				z.d((long)((ulong)((stream != null) ? ((uint)stream.Length) : 0U)));
				if (this.zip64Mode == Zip64Mode.Disabled && z.s())
				{
					this.a(A_0, ref stream, a_);
					throw b2.a(23);
				}
				Stream stream2;
				if (this.ao != SpanningMode.None)
				{
					text = this.GetTempFileName();
					stream2 = new FileStream(text, FileMode.Create);
				}
				else
				{
					stream2 = this.compressedStream;
				}
				try
				{
					if (this.unicodeFilenames)
					{
						z.ai().a(new cq(text2), z);
					}
					if (this.storeNTFSTimeStamps && z.ai().a(10) == null)
					{
						z.ai().a(new az(z.g()), z);
					}
					stream2.Seek((long)z.ah(), SeekOrigin.Current);
					if (stream != null && this.b(stream, stream2, z) && stream.Length == 0L)
					{
						z.g(0);
					}
					if (this.ao != SpanningMode.None)
					{
						stream2.Position = 0L;
					}
					else
					{
						stream2.Position = z.m();
					}
					z.a(stream2, 0);
					this.a4 = Encoding.GetEncoding(this.oemCodePage).GetBytes(text2);
					if (this.IsFlexCompress() && (this.a0.m.c() == this.GetCentralDirEndSignature() || z.u() == 16660) && z.b(0))
					{
						this.FXCEncryptFilename(ref this.a4, text2.Length, this.GetCentralDirEndSignature().ToString());
					}
					stream2.Write(this.a4, 0, (int)count);
					z.ai().a(stream2, 0L, bj.a);
					if (this.al)
					{
						result = false;
						this.a(A_0, ref stream, a_);
						return result;
					}
					stream2.Seek(0L, SeekOrigin.End);
					if (this.ao != SpanningMode.None)
					{
						stream2.Position = 0L;
						this.WriteToStream(stream2, ref this.compressedStream, ref this.v, (long)z.ah(), 0);
						z.c((uint)((ushort)this.v));
						z.b(this.compressedStream.Position - (long)z.ah());
						this.WriteToStream(stream2, ref this.compressedStream, ref this.v);
					}
				}
				finally
				{
					if (this.ao != SpanningMode.None)
					{
						stream2.Close();
					}
					if (!text.Equals(""))
					{
						File.Delete(text);
					}
				}
				this.a(A_0, ref stream, a_);
				if (z.k() == ProcessOperation.Add || z.k() == ProcessOperation.Move)
				{
					this.DoOnFileProgress(z.g(), 100.0, DateTime.Now - this.ay, new TimeSpan(0L), z.k(), ProgressPhase.End, ref this.al);
				}
				else
				{
					this.DoOnFileProgress(z.o(), 100.0, DateTime.Now - this.ay, new TimeSpan(0L), z.k(), ProgressPhase.End, ref this.al);
				}
				result = true;
			}
			catch (ArchiverException ex)
			{
				this.a(A_0, ref stream, a_);
				if (this.compressedStream == null)
				{
					A_1 = FailureAction.Abort;
				}
				else if (z.k() == ProcessOperation.Update)
				{
					this.DoOnProcessFileFailure(z.o(), z.k(), ex.ErrorCode, ex.Args, ex.Message, ex.InnerException, ref A_1);
				}
				else
				{
					this.DoOnProcessFileFailure(z.g(), z.k(), ex.ErrorCode, ex.Args, ex.Message, ex, ref A_1);
				}
			}
			catch (Exception ex2)
			{
				this.a(A_0, ref stream, a_);
				throw ex2;
			}
			return result;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003868 File Offset: 0x00002868
		internal void a(ref Stream A_0, int A_1, long A_2, string A_3)
		{
			this.a0.i = (bx)this.a0.h.i();
			if (this.compressedStream != null)
			{
				if (A_0 != null)
				{
					this.a(A_1, ref A_0, A_2, A_3);
					return;
				}
				this.compressedStream.SetLength(A_2);
				this.a0.a(true);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000038C8 File Offset: 0x000028C8
		protected internal void ForceUpdate()
		{
			if (this.q > 0)
			{
				this.q = 0;
				Stream a_ = null;
				this.aj = 0;
				this.ak = 0;
				this.al = false;
				this.am = true;
				int num = -1;
				for (int i = 0; i < this.a0.i.f(); i++)
				{
					z z = this.a0.i.c(i);
					if (z.p())
					{
						this.ak++;
						if (z.k() != ProcessOperation.Rename && z.k() != ProcessOperation.ChangeComment && z.k() != ProcessOperation.ChangeAttr)
						{
							this.@as += z.e();
						}
						if (num == -1)
						{
							num = i;
						}
					}
				}
				int num2 = this.b();
				ProcessOperation operation;
				if (num >= 0)
				{
					operation = this.a0.i.c(num).k();
				}
				else
				{
					operation = ProcessOperation.Delete;
				}
				this.ax = DateTime.Now;
				this.DoOnOverallProgress(0.0, new TimeSpan(0L), new TimeSpan(0L), operation, ProgressPhase.Start, ref this.al);
				if (this.al)
				{
					return;
				}
				string text = "";
				if (num2 < this.a0.h.f())
				{
					this.a(num2, ref text, ref a_);
				}
				long num3;
				if (num2 < this.a0.h.f())
				{
					num3 = this.a0.h.c(num2).m();
				}
				else if (this.a0.h.f() > 0)
				{
					num3 = (long)((ulong)this.a0.m.j());
				}
				else
				{
					num3 = (long)this.a0.n;
				}
				this.compressedStream.Seek(num3, SeekOrigin.Begin);
				this.compressedStream.SetLength(num3);
				FailureAction failureAction = FailureAction.Ignore;
				this.v = 0;
				try
				{
					int num4 = num2;
					while (num4 < this.a0.i.f() && !this.al)
					{
						bool flag;
						do
						{
							failureAction = FailureAction.Ignore;
							flag = true;
							z z2 = this.a0.i.c(num4);
							if (!z2.p() || z2.k() == ProcessOperation.Rename || z2.k() == ProcessOperation.ChangeComment || z2.k() == ProcessOperation.ChangeAttr)
							{
								this.a(num4, a_, num3);
							}
							else
							{
								flag = this.a(num4, ref failureAction);
							}
						}
						while (failureAction == FailureAction.Retry);
						if (failureAction == FailureAction.Abort || this.al)
						{
							break;
						}
						if (flag)
						{
							this.aj++;
							num4++;
						}
						else if (this.a0.i.c(num4).k() == ProcessOperation.Add)
						{
							this.a0.i.e(num4);
						}
						else
						{
							this.a(num4, a_, num3);
							num4++;
						}
					}
					if (!this.al && failureAction != FailureAction.Abort)
					{
						this.a0.a(true, this.compressedStream);
						this.a(ref a_, text);
					}
				}
				catch
				{
					this.a(ref a_, num2, num3, text);
					throw;
				}
				if (!this.al && failureAction != FailureAction.Abort && !this.a())
				{
					failureAction = FailureAction.Abort;
				}
				if (!this.al && failureAction != FailureAction.Abort)
				{
					this.DoOnOverallProgress(100.0, DateTime.Now - this.ax, new TimeSpan(0L), operation, ProgressPhase.End, ref this.al);
				}
				if (this.al || failureAction == FailureAction.Abort)
				{
					this.a(ref a_, num2, num3, text);
					return;
				}
				if (this.ae.FlushBuffers && this.compressedStream != null && this.compressedStream is FileStream)
				{
					this.compressedStream.Flush();
				}
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003C70 File Offset: 0x00002C70
		internal bool a()
		{
			FailureAction failureAction = FailureAction.Ignore;
			for (int i = 0; i < this.a0.i.f(); i++)
			{
				if (this.a0.i.c(i).p() && this.a0.i.c(i).k() == ProcessOperation.Move)
				{
					do
					{
						failureAction = FailureAction.Ignore;
						try
						{
							if ((this.a0.i.c(i).z() & FileAttributes.Directory) == (FileAttributes)0)
							{
								try
								{
									File.Delete(this.a0.i.c(i).g());
								}
								catch (Exception a_)
								{
									throw b2.a(14, new object[]
									{
										this.a0.i.c(i).g()
									}, a_);
								}
							}
						}
						catch (Exception ex)
						{
							if (ex is ArchiverException)
							{
								this.DoOnProcessFileFailure(this.a0.i.c(i).g(), this.a0.i.c(i).k(), (ex as ArchiverException).ErrorCode, (ex as ArchiverException).Args, ex.Message, ex.InnerException, ref failureAction);
							}
							else
							{
								this.DoOnProcessFileFailure(this.a0.i.c(i).g(), this.a0.i.c(i).k(), 0, null, ex.Message, ex, ref failureAction);
							}
						}
					}
					while (failureAction == FailureAction.Retry);
					if (failureAction == FailureAction.Abort)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003E10 File Offset: 0x00002E10
		protected internal void FillDirItem(int ItemNo, string FileName)
		{
			bool flag = global::ab.a(FileName);
			string a_ = global::ab.b(FileName);
			FileAttributes attr;
			if (File.Exists(FileName))
			{
				attr = global::ab.c(a_);
			}
			else if (flag)
			{
				attr = FileAttributes.Directory;
			}
			else
			{
				attr = FileAttributes.Archive;
			}
			string arcFileName = global::n.a(FileName, global::ab.a(), this.ae.StorePath);
			this.FillDirItem(ItemNo, FileName, arcFileName, flag, true, attr);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003E6C File Offset: 0x00002E6C
		protected internal void FillDirItem(int ItemNo, string FileName, string arcFileName, bool isDirectory, bool RetrieveFileDate, FileAttributes Attr)
		{
			if (arcFileName == "")
			{
				return;
			}
			string text = global::ab.b(FileName);
			uint num;
			if (RetrieveFileDate)
			{
				num = global::n.a(File.GetLastWriteTime(text));
				if (num == 4294967295U)
				{
					num = global::n.a(DateTime.Now);
				}
			}
			else
			{
				num = global::n.a(DateTime.Now);
			}
			int num2 = (int)(num >> 16);
			int num3 = (int)(num & 65535U);
			int length = arcFileName.Length;
			z z = new z(arcFileName);
			this.a0.i.a(ItemNo, z);
			z.c(true);
			z.c(this.ab);
			z.a(text);
			if (!isDirectory)
			{
				z.a(this.compressionMode);
			}
			else
			{
				z.a(0);
			}
			z.j(this.compressionMethod);
			z.a(this.GetCentralDirSignature());
			if (this.a0.m.c() == this.GetCentralDirEndSignature())
			{
				z.d(16660);
			}
			else
			{
				z.d(20);
			}
			z.e(20);
			if (this.ab != "")
			{
				z.c(0);
			}
			z.i((ushort)num3);
			z.b((ushort)num2);
			z.b(uint.MaxValue);
			z.c(0L);
			z.d(0L);
			z.a(Attr);
			z.b(0L);
			z.a(this.EncryptionAlgorithm);
			if (b5.a(this.EncryptionAlgorithm))
			{
				z.b(0U);
			}
			if (isDirectory)
			{
				z.j(0);
				z.b(0U);
				z.c(1);
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000400C File Offset: 0x0000300C
		protected internal void InitDirItem(int index, bool isDirectory)
		{
			z z = this.a0.i.c(index);
			z.j();
			z.c(true);
			z.c(this.ab);
			if (!isDirectory)
			{
				z.a(this.compressionMode);
			}
			else
			{
				z.a(0);
			}
			z.j(this.compressionMethod);
			z.a(this.GetCentralDirSignature());
			if (this.a0.m.c() == this.GetCentralDirEndSignature())
			{
				z.d(16660);
			}
			else
			{
				z.d(20);
			}
			z.e(20);
			if (this.ab != "")
			{
				z.c(0);
			}
			z.a(this.EncryptionAlgorithm);
			z.b(uint.MaxValue);
			if (b5.a(this.EncryptionAlgorithm))
			{
				z.b(0U);
			}
			if (isDirectory)
			{
				z.j(0);
				z.b(0U);
				z.c(1);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00004104 File Offset: 0x00003104
		protected internal void ExtractItem(int itemNo, Stream destStream)
		{
			if (itemNo < 0 || itemNo >= this.a0.i.f())
			{
				throw b2.a(1, new ArgumentOutOfRangeException("itemNo"));
			}
			uint lastVolumeNumber;
			if (this.a0.o)
			{
				lastVolumeNumber = this.a0.k.f() - 1U;
			}
			else
			{
				lastVolumeNumber = (uint)this.a0.m.d();
			}
			uint volumeNumber = this.a0.i.c(itemNo).d();
			this.OpenVolume(false, false, (int)volumeNumber, (int)lastVolumeNumber);
			this.compressedStream.Position = this.a0.i.c(itemNo).m();
			if (!this.a(this.compressedStream, destStream, this.a0.i.c(itemNo)) && !this.al && !this.aq && !this.an)
			{
				throw b2.a(4);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000041F0 File Offset: 0x000031F0
		protected internal void UpdateItem(int ItemNo, string SrcFileName)
		{
			if (ItemNo < 0 || ItemNo >= this.a0.i.f())
			{
				throw b2.a(1, new ArgumentOutOfRangeException("ItemNo"));
			}
			if (!this.InUpdate)
			{
				throw b2.a(11);
			}
			this.FillDirItem(ItemNo, SrcFileName);
			this.a0.i.c(ItemNo).a(ProcessOperation.Update);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00004254 File Offset: 0x00003254
		protected internal void DeleteItem(int ItemNo)
		{
			if (ItemNo < 0 || ItemNo >= this.a0.i.f())
			{
				throw b2.a(1, new ArgumentOutOfRangeException("ItemNo"));
			}
			if (!this.InUpdate)
			{
				throw b2.a(11);
			}
			this.a0.i.e(ItemNo);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000042AC File Offset: 0x000032AC
		protected internal bool CheckAttributesMatch(uint fileAttr, int searchAttr)
		{
			uint num = (uint)((long)(~(long)searchAttr) & 22L);
			return (fileAttr & num) == 0U;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000042C8 File Offset: 0x000032C8
		protected internal bool IsItemMatches(int ItemNo, ArchiveItem F)
		{
			bool result = false;
			if (F.g.f)
			{
				string text = this.a0.i.c(ItemNo).o().Replace('/', '\\');
				for (int i = 0; i < this.FileMasks.Count; i++)
				{
					string fileMask = this.FileMasks[i];
					if (this.IsInternalFileMatchMask(text, fileMask))
					{
						result = true;
						for (int j = 0; j < this.ExclusionMasks.Count; j++)
						{
							string fileMask2 = this.ExclusionMasks[j];
							if (this.IsInternalFileMatchMask(text, fileMask2))
							{
								return false;
							}
						}
					}
				}
			}
			else
			{
				string text = this.a0.i.c(ItemNo).o();
				if (text != "" && (text[text.Length - 1] == '\\' || text[text.Length - 1] == '/'))
				{
					text = text.Substring(0, text.Length - 1);
				}
				string fileMask = F.g.b;
				result = (this.IsInternalFileMatchMask(text, fileMask) || this.IsInternalFileMatchMask(Path.GetFileName(text.Replace('/', '\\')), fileMask));
			}
			return result;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00004400 File Offset: 0x00003400
		protected internal bool InternalFind(ref ArchiveItem F)
		{
			bool flag = false;
			int i = F.g.a;
			while (i < this.a0.i.f())
			{
				if (this.ae.Recurse)
				{
					goto IL_B1;
				}
				string text = this.a0.i.c(i).o();
				if (text.EndsWith("/"))
				{
					text = text.Substring(0, text.Length - 1);
				}
				if (F.g.b != null && !(F.g.b == "") && !(Path.GetDirectoryName(text.Replace('/', '\\')) != Path.GetDirectoryName(F.g.b.Replace('/', '\\'))))
				{
					goto IL_B1;
				}
				IL_EA:
				i++;
				continue;
				IL_B1:
				flag = this.IsItemMatches(i, F);
				if (!flag)
				{
					goto IL_EA;
				}
				if (!this.CheckAttributesMatch((uint)this.a0.i.c(i).z(), F.g.d))
				{
					flag = false;
					goto IL_EA;
				}
				break;
			}
			if (flag)
			{
				this.a0.i.c(i).a(ref F);
				F.g.a = i;
			}
			return flag;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00004539 File Offset: 0x00003539
		protected internal bool IsInternalFileMatchMask(string FileName, string FileMask)
		{
			return !(FileMask == "") && global::n.a(FileName, FileMask);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004554 File Offset: 0x00003554
		protected internal bool IsExternalFileMatchMask(string FileName, string FileMask, bool IsDir)
		{
			bool flag = false;
			string text = FileName;
			string text2 = FileMask;
			string text3 = FileMask;
			if (text3 == "*.*")
			{
				return true;
			}
			if (IsDir)
			{
				text = global::n.b(FileName);
				text2 = global::n.b(text2);
				if (text3 != "" && !text3.EndsWith("*"))
				{
					text3 = global::n.b(text3);
				}
			}
			string fullMask = this.GetFullMask(text3, global::ab.a(), ref flag);
			if (flag)
			{
				text = global::n.b(global::n.b(global::ab.a()), text);
				if (text2.IndexOf('/') == -1 && text2.IndexOf('\\') == -1)
				{
					text = Path.GetFileName(text);
				}
				if (!IsDir)
				{
					text3 = Path.GetFileName(fullMask);
				}
				else
				{
					text3 = global::n.b(global::n.b(global::ab.a()), fullMask);
				}
				return global::n.a(text, text3) || global::n.a(text, global::n.b(global::n.b(this.aa), text3));
			}
			text3 = fullMask;
			if (Path.GetDirectoryName(text).ToLower() == Path.GetDirectoryName(text3).ToLower())
			{
				return global::n.a(text, text3);
			}
			return Path.GetFileName(text3) == "*.*" && Path.GetDirectoryName(text).ToLower().Substring(0, text3.Length - 3) == Path.GetDirectoryName(text3).ToLower();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00004696 File Offset: 0x00003696
		protected internal string GetTempFileName()
		{
			return Path.GetTempFileName();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000046A0 File Offset: 0x000036A0
		protected internal virtual void TagFiles()
		{
			ArchiveItem archiveItem = new ArchiveItem();
			this.a0.i.e();
			if (this.FindFirst(ref archiveItem))
			{
				do
				{
					this.a0.i.c(archiveItem.g.a).d(true);
				}
				while (this.FindNext(ref archiveItem));
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000046F8 File Offset: 0x000036F8
		protected internal virtual void TagFiles(string FileMask, FileAttributes SearchAttr, string ExclusionMask)
		{
			ArchiveItem archiveItem = new ArchiveItem();
			archiveItem.Reset();
			this.a0.i.e();
			if (this.FindFirst(FileMask, ref archiveItem, SearchAttr, ExclusionMask))
			{
				do
				{
					this.a0.i.c(archiveItem.g.a).d(true);
				}
				while (this.FindNext(ref archiveItem));
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000475C File Offset: 0x0000375C
		protected internal void ProcessTaggedFiles(ProcessOperation Operation)
		{
			bool flag = true;
			lock (this)
			{
				this.aj = 0;
				this.ak = 0;
				this.al = false;
				this.am = true;
				this.ax = DateTime.Now;
				this.@as = 0L;
				for (int i = 0; i < this.a0.i.f(); i++)
				{
					if (this.a0.i.c(i).h())
					{
						this.ak++;
						this.@as += this.a0.i.c(i).e();
					}
				}
				if (Operation == ProcessOperation.Extract || Operation == ProcessOperation.Test)
				{
					this.DoOnOverallProgress(0.0, new TimeSpan(0L), new TimeSpan(0L), Operation, ProgressPhase.Start, ref this.al);
				}
				FailureAction failureAction = FailureAction.Ignore;
				if (!this.al)
				{
					int i = 0;
					bool flag2;
					while (i < this.a0.i.f())
					{
						if (this.a0.i.c(i).h())
						{
							failureAction = FailureAction.Ignore;
							do
							{
								string text = "";
								try
								{
									text = this.a0.i.c(i).o();
									text = text.Replace('/', '\\');
									this.DoOnConfirmProcessFile(text, Operation, ref flag);
									if (flag)
									{
										string path = global::n.b(this.BaseDir);
										if (Operation == ProcessOperation.Extract || Operation == ProcessOperation.Test)
										{
											this.DoOnFileProgress(this.a0.i.c(i).o(), 0.0, DateTime.Now - this.ax, new TimeSpan(0L), Operation, ProgressPhase.Start, ref this.al);
										}
										if (this.al)
										{
											break;
										}
										switch (Operation)
										{
										case ProcessOperation.Delete:
											this.DeleteTaggedFile(i);
											break;
										case ProcessOperation.Update:
											this.UpdateTaggedFile(i, text, path);
											break;
										case ProcessOperation.Extract:
											this.ExtractTaggedFile(i, text, path);
											break;
										case ProcessOperation.Test:
											this.TestTaggedFile(i, text);
											break;
										}
										flag2 = this.al;
										if (Operation == ProcessOperation.Extract || Operation == ProcessOperation.Test)
										{
											this.DoOnFileProgress(this.a0.i.c(i).o(), 100.0, DateTime.Now - this.ay, new TimeSpan(0L), Operation, ProgressPhase.End, ref this.al);
										}
										this.al = (this.al || flag2);
										if (this.al)
										{
											break;
										}
										this.aj++;
									}
								}
								catch (Exception ex)
								{
									if (ex is ArchiverException)
									{
										this.DoOnProcessFileFailure(text, Operation, (ex as ArchiverException).ErrorCode, (ex as ArchiverException).Args, ex.Message, ex.InnerException, ref failureAction);
									}
									else
									{
										this.DoOnProcessFileFailure(text, Operation, 0, null, ex.Message, ex, ref failureAction);
									}
								}
							}
							while (failureAction == FailureAction.Retry);
							if (failureAction == FailureAction.Abort || this.al)
							{
								break;
							}
							if (Operation != ProcessOperation.Delete)
							{
								i++;
							}
						}
						else
						{
							i++;
						}
					}
					flag2 = this.al;
					if (Operation == ProcessOperation.Extract || Operation == ProcessOperation.Test)
					{
						this.DoOnOverallProgress(100.0, DateTime.Now - this.ax, new TimeSpan(0L), Operation, ProgressPhase.End, ref this.al);
					}
					this.al = (this.al || flag2);
				}
				if (this.al || failureAction == FailureAction.Abort)
				{
					this.CancelUpdate();
				}
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004AFC File Offset: 0x00003AFC
		protected internal void DeleteTaggedFile(int ItemNo)
		{
			this.DeleteItem(ItemNo);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004B08 File Offset: 0x00003B08
		protected internal void UpdateTaggedFile(int ItemNo, string FileName, string Path)
		{
			if (this.a0.i.c(ItemNo).am())
			{
				return;
			}
			string text = global::n.c(Path, FileName);
			if (File.Exists(text))
			{
				if (!this.ae.ReplaceReadOnly && (this.a0.i.c(ItemNo).z() & FileAttributes.ReadOnly) != (FileAttributes)0)
				{
					return;
				}
				switch (this.ae.Overwrite)
				{
				case OverwriteMode.Prompt:
				{
					string text2 = FileName;
					bool flag = false;
					this.DoOnConfirmOverwrite(text, ref text2, ref flag);
					if (flag)
					{
						goto IL_108;
					}
					break;
				}
				case OverwriteMode.Always:
					goto IL_108;
				case OverwriteMode.Never:
					break;
				case OverwriteMode.IfNewer:
				case OverwriteMode.IfOlder:
				{
					uint a_ = (uint)((int)this.a0.i.c(ItemNo).ag() << 16 | (int)this.a0.i.c(ItemNo).at());
					DateTime t = global::n.a(a_);
					DateTime lastWriteTime = File.GetLastWriteTime(text);
					if ((t >= lastWriteTime && this.ae.Overwrite == OverwriteMode.IfNewer) || (t <= lastWriteTime && this.ae.Overwrite == OverwriteMode.IfOlder))
					{
						return;
					}
					goto IL_108;
				}
				default:
					goto IL_108;
				}
				return;
				IL_108:
				lock (typeof(ab))
				{
					string a_2 = global::ab.a();
					try
					{
						global::ab.e(global::n.c(this.aa, ""));
						this.UpdateItem(ItemNo, text);
					}
					finally
					{
						global::ab.e(a_2);
					}
				}
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004C84 File Offset: 0x00003C84
		protected internal void ExtractTaggedFile(int ItemNo, string FileName, string Path)
		{
			bool flag = true;
			ArchiveItem archiveItem = new ArchiveItem();
			this.a0.i.c(ItemNo).a(ref archiveItem);
			this.DoOnExtractFile(ref archiveItem);
			string text = archiveItem.FullName;
			if (text.IndexOf(":") > 0 || text.IndexOf("\\\\") > 0)
			{
				Path = "";
			}
			if (!this.ae.CreateDirs)
			{
				text = Path.GetFileName(text);
			}
			else if (this.ae.CreateDirs)
			{
				try
				{
					string text2 = Path + Path.GetDirectoryName(text);
					if (!global::ab.a(text2))
					{
						Directory.CreateDirectory(text2);
					}
				}
				catch (Exception a_)
				{
					throw b2.a(10, new object[]
					{
						Path + Path.GetDirectoryName(text)
					}, a_);
				}
			}
			if (this.a0.i.c(ItemNo).am())
			{
				return;
			}
			string text3 = Path + text;
			if (File.Exists(text3))
			{
				if (!this.ae.ReplaceReadOnly)
				{
					FileAttributes fileAttributes = global::ab.c(text3);
					if ((fileAttributes & FileAttributes.ReadOnly) != (FileAttributes)0)
					{
						return;
					}
				}
				switch (this.ae.Overwrite)
				{
				case OverwriteMode.Prompt:
					this.DoOnConfirmOverwrite(text, ref text3, ref flag);
					if (flag)
					{
						goto IL_1BD;
					}
					break;
				case OverwriteMode.Always:
					goto IL_1BD;
				case OverwriteMode.Never:
					break;
				case OverwriteMode.IfNewer:
				case OverwriteMode.IfOlder:
				{
					DateTime lastWriteTime = File.GetLastWriteTime(text3);
					uint a_2 = (uint)((int)this.a0.i.c(ItemNo).ag() << 16 | (int)this.a0.i.c(ItemNo).at());
					DateTime t = global::n.a(a_2);
					if ((lastWriteTime >= t && this.ae.Overwrite == OverwriteMode.IfNewer) || (lastWriteTime <= t && this.ae.Overwrite == OverwriteMode.IfOlder))
					{
						return;
					}
					goto IL_1BD;
				}
				default:
					goto IL_1BD;
				}
				return;
			}
			FileStream fileStream;
			try
			{
				IL_1BD:
				if (File.Exists(text3))
				{
					global::n.a(text3, (FileAttributes)0);
					File.Delete(text3);
				}
				fileStream = new FileStream(text3, FileMode.Create);
			}
			catch (Exception a_3)
			{
				throw b2.a(9, new object[]
				{
					text3
				}, a_3);
			}
			try
			{
				this.ExtractItem(ItemNo, fileStream);
			}
			finally
			{
				if (this.ae.FlushBuffers)
				{
					fileStream.Flush();
				}
				fileStream.Close();
				az az = this.a0.i.c(ItemNo).ai().a(10) as az;
				if (az != null)
				{
					if (az.e() != 0L)
					{
						FileInfo fileInfo = new FileInfo(fileStream.Name);
						fileInfo.LastWriteTime = DateTime.FromFileTime(az.e());
						fileInfo.LastAccessTime = DateTime.FromFileTime(az.f());
						fileInfo.CreationTime = DateTime.FromFileTime(az.h());
					}
				}
				else
				{
					uint a_2 = (uint)((int)this.a0.i.c(ItemNo).ag() << 16 | (int)this.a0.i.c(ItemNo).at());
					global::ab.a(fileStream.Name, global::n.a(a_2));
				}
				if (this.an || this.al)
				{
					File.Delete(text3);
				}
				else if (this.ae.SetAttributes)
				{
					global::n.a(text3, archiveItem.ExternalFileAttributes);
				}
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00004FFC File Offset: 0x00003FFC
		protected internal void TestTaggedFile(int ItemNo, string FileName)
		{
			if (this.a0.i.c(ItemNo).am())
			{
				return;
			}
			string tempFileName = this.GetTempFileName();
			FileStream fileStream;
			try
			{
				fileStream = new FileStream(tempFileName, FileMode.Open);
			}
			catch (Exception a_)
			{
				throw b2.a(9, new object[]
				{
					tempFileName
				}, a_);
			}
			try
			{
				this.ExtractItem(ItemNo, fileStream);
			}
			finally
			{
				fileStream.Close();
				File.Delete(tempFileName);
			}
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0000507C File Offset: 0x0000407C
		protected internal string GetFullMask(string Mask, string BaseDir, ref bool bRecurse)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Mask.Length > 0)
			{
				if (BaseDir == "\\" && Mask[0] == '\\')
				{
					return Mask;
				}
				if (Mask[0] == '\\' || Mask[0] == '/')
				{
					bRecurse = false;
					if (Mask.Length > 1)
					{
						if (Mask[1] != '\\' && Mask[1] != '/')
						{
							stringBuilder.Append(global::n.c(BaseDir, "") + Mask);
						}
						else
						{
							stringBuilder.Append(Mask);
						}
					}
					else
					{
						stringBuilder.Append(global::n.c(BaseDir, ""));
					}
				}
				else if (Mask.IndexOf(':') >= 0 || Mask.IndexOf("..\\") >= 0 || Mask.IndexOf("../") >= 0)
				{
					bRecurse = false;
					stringBuilder.Append(Mask);
				}
				else
				{
					bRecurse = true;
					stringBuilder.Append(global::n.c(BaseDir, ""));
					if (stringBuilder[stringBuilder.Length - 1] != '\\')
					{
						stringBuilder.Append('\\');
					}
					stringBuilder.Append(Mask);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000051A0 File Offset: 0x000041A0
		protected internal bool checkNameMatchInMaskList(string name, StringCollection maskList, bool bParam)
		{
			foreach (string fileMask in maskList)
			{
				if (this.IsExternalFileMatchMask(name, fileMask, bParam))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000051FC File Offset: 0x000041FC
		protected internal int AddFile(ArchiveItem item, bool move)
		{
			string fullName = item.FullName;
			bool flag = true;
			ProcessOperation operation;
			if (move)
			{
				operation = ProcessOperation.Move;
			}
			else
			{
				operation = ProcessOperation.Add;
			}
			this.DoOnConfirmProcessFile(fullName, operation, ref flag);
			if (!flag)
			{
				return -1;
			}
			int num = this.AddFileInit(item);
			if (num < 0)
			{
				return num;
			}
			if (move)
			{
				this.a0.i.c(num).a(ProcessOperation.Move);
			}
			bool flag2 = this.checkNameMatchInMaskList(fullName, this.NoCompressionMasks, (item.ExternalFileAttributes & FileAttributes.Directory) != (FileAttributes)0);
			if (flag2)
			{
				this.a0.i.c(num).a(0);
				if (this.compressionMethod < 255)
				{
					this.a0.i.c(num).j(0);
				}
				else
				{
					this.a0.i.c(num).j(255);
				}
			}
			return num;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000052D0 File Offset: 0x000042D0
		protected internal bool ProcessFile(string paramFileName, StringCollection ExclusionMasks, string StartDir, string BaseDir1, bool bMove, bool retrieveFileDate, bool retrieveAttributes)
		{
			string a_ = global::n.c(StartDir, "");
			string text;
			if (global::ab.a(paramFileName))
			{
				text = global::n.b(a_) + global::n.b(Path.GetFileName(paramFileName));
			}
			else
			{
				text = global::n.b(a_) + Path.GetFileName(paramFileName);
			}
			FileAttributes fileAttributes = global::ab.c(text);
			bool flag;
			if (ExclusionMasks.Count > 1)
			{
				flag = !this.checkNameMatchInMaskList(text, ExclusionMasks, (fileAttributes & FileAttributes.Directory) != (FileAttributes)0);
			}
			else
			{
				flag = (text != ExclusionMasks[0]);
			}
			if (flag)
			{
				ArchiveItem item = new ArchiveItem(text, BaseDir1, this.Options.StorePath);
				int num = this.AddFile(item, bMove);
				if (num >= 0 && File.Exists(this.a0.i.c(num).g()))
				{
					this.a0.i.c(num).d(new FileInfo(this.a0.i.c(num).g()).Length);
				}
			}
			return flag;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000053D4 File Offset: 0x000043D4
		protected internal void RecursiveProcess(string startDir, string baseDir1, string mask, StringCollection exclusionMasks, uint searchAttr, bool bRecurse, bool bMove, bool retrieveFileDate, bool retrieveAttributes)
		{
			bool flag = false;
			string fullMask = this.GetFullMask(mask, startDir, ref flag);
			string fileName = Path.GetFileName(fullMask);
			string text;
			if (fullMask.IndexOf("..\\") < 0)
			{
				text = Path.GetDirectoryName(fullMask);
			}
			else
			{
				text = this.BaseDir + "\\" + Path.GetDirectoryName(fullMask) + "\\";
			}
			if (mask == fullMask && mask.IndexOf('*') == -1 && mask.IndexOf('?') == -1 && File.Exists(fullMask))
			{
				this.ProcessFile(fileName, exclusionMasks, text, baseDir1, bMove, retrieveFileDate, retrieveAttributes);
				return;
			}
			bool flag2 = searchAttr == 32759U;
			uint num;
			if ((searchAttr & 16U) != 0U)
			{
				num = searchAttr - 16U;
			}
			else
			{
				num = searchAttr;
			}
			string[] array = new string[0];
			try
			{
				array = Directory.GetFiles(text, fileName);
			}
			catch (Exception)
			{
			}
			if (array.Length != 0)
			{
				foreach (string text2 in array)
				{
					if (!flag2)
					{
						FileAttributes fileAttributes = global::ab.c(text2);
						if ((fileAttributes & (FileAttributes)num) != (FileAttributes)0)
						{
							this.ProcessFile(Path.GetFileName(text2), exclusionMasks, text, baseDir1, bMove, retrieveFileDate, retrieveAttributes);
						}
					}
					else
					{
						this.ProcessFile(Path.GetFileName(text2), exclusionMasks, text, baseDir1, bMove, retrieveFileDate, retrieveAttributes);
					}
				}
			}
			if ((searchAttr & 16U) != 0U || bRecurse)
			{
				string text3 = Path.GetDirectoryName(fullMask);
				if (global::n.c(text3, "").IndexOf(startDir) == -1 && flag)
				{
					text3 = global::n.d(startDir);
				}
				string[] array3 = new string[0];
				try
				{
					array3 = Directory.GetDirectories(text3, "*");
				}
				catch (Exception)
				{
				}
				if (array3.Length != 0)
				{
					foreach (string text4 in array3)
					{
						if (!(text4 == ".") && !(text4 == ".."))
						{
							bool flag3 = !this.checkNameMatchInMaskList(text4, exclusionMasks, true);
							if (flag3)
							{
								if ((searchAttr & 16U) != 0U && (global::n.a(text4, fullMask) || global::n.a(text4 + '.', fullMask)))
								{
									if (this.ProcessFile(text4, exclusionMasks, text3, baseDir1, bMove, retrieveFileDate, retrieveAttributes))
									{
										this.RecursiveProcess(text4, baseDir1, "*.*", exclusionMasks, searchAttr, true, bMove, retrieveFileDate, retrieveAttributes);
									}
								}
								else if (bRecurse)
								{
									if (mask.IndexOf('/') >= 0 || mask.IndexOf('\\') >= 0)
									{
										if (mask.IndexOf('*') >= 0 || mask.IndexOf('?') >= 0)
										{
											this.RecursiveProcess(text4, baseDir1, Path.GetFileName(fullMask), exclusionMasks, searchAttr, true, bMove, retrieveFileDate, retrieveAttributes);
										}
									}
									else
									{
										this.RecursiveProcess(text4, baseDir1, mask, exclusionMasks, searchAttr, true, bMove, retrieveFileDate, retrieveAttributes);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00005690 File Offset: 0x00004690
		protected internal void InternalAddFiles(StringCollection FileMasks, uint SearchAttr, StringCollection ExclusionMasks, bool bMove, bool bRecurse)
		{
			lock (typeof(ab))
			{
				string a_ = global::ab.a();
				try
				{
					string text = global::n.c(this.aa, "");
					global::ab.e(text);
					for (int i = 0; i < FileMasks.Count; i++)
					{
						this.RecursiveProcess(text, text, FileMasks[i], ExclusionMasks, SearchAttr, bRecurse, bMove, true, true);
					}
				}
				finally
				{
					global::ab.e(a_);
				}
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00005724 File Offset: 0x00004724
		protected internal int AddFileInit(ArchiveItem item)
		{
			int num = 0;
			string fullName = item.FullName;
			item.SrcFileName = global::n.c(this.aa, item.SrcFileName);
			this.DoOnStoreFile(ref item);
			int num2;
			if (this.a0.i.a(item.FullName, ref num))
			{
				z z = this.a0.i.c(num);
				bool flag = false;
				switch (this.ae.Overwrite)
				{
				case OverwriteMode.Prompt:
					this.DoOnConfirmOverwrite(item.FullName, ref fullName, ref flag);
					if (fullName != item.FullName)
					{
						item.FileName = Path.GetFileName(fullName);
						item.StoredPath = Path.GetDirectoryName(fullName);
					}
					break;
				case OverwriteMode.Always:
					flag = true;
					break;
				case OverwriteMode.Never:
					flag = false;
					break;
				case OverwriteMode.IfNewer:
				case OverwriteMode.IfOlder:
				{
					uint a_ = (uint)((int)z.ag() << 16 | (int)z.at());
					DateTime t = global::n.a(a_);
					DateTime lastWriteTime = File.GetLastWriteTime(item.SrcFileName);
					flag = ((!(t >= lastWriteTime) || this.ae.Overwrite != OverwriteMode.IfNewer) && (!(t <= lastWriteTime) || this.ae.Overwrite != OverwriteMode.IfOlder));
					break;
				}
				}
				if (flag)
				{
					num2 = num;
					this.InitDirItem(num2, item.FileName == "");
					this.a0.i.c(num2).a(item, this.storeNTFSTimeStamps);
					z.c(true);
					z.a(ProcessOperation.Update);
				}
				else
				{
					num2 = -1;
				}
			}
			else
			{
				this.a0.i.b(new z());
				num2 = this.a0.i.f() - 1;
				this.InitDirItem(num2, item.FileName == "");
				this.a0.i.c(num2).a(item, this.storeNTFSTimeStamps);
				this.a0.i.c(num2).a(ProcessOperation.Add);
			}
			return num2;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00005925 File Offset: 0x00004925
		protected internal void ReopenFileStream(string NewFileName)
		{
			if (this.compressedStream != null)
			{
				this.compressedStream.Close();
			}
			this.compressedStream = new FileStream(NewFileName, this.w, this.x, this.y);
			this.u = NewFileName;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00005960 File Offset: 0x00004960
		protected internal void MakeDefaultVolumeName(ref string VolumeFileName, int VolumeNumber)
		{
			string text = Path.GetDirectoryName(VolumeFileName) + "\\";
			string text2 = Path.GetExtension(VolumeFileName);
			string text3 = Path.GetFileName(VolumeFileName);
			text3 = text3.Substring(0, text3.Length - text2.Length);
			bool flag = (this.a0 != null && this.a0.n != 0) || this.SFXStub != "" || this.IsSFXArchive(VolumeFileName);
			if (VolumeNumber == -1)
			{
				if (flag && this.ao == SpanningMode.Splitting)
				{
					if (this.compressionMethod < 252)
					{
						text2 = ".ZIP";
					}
					else
					{
						text2 = ".ZF";
					}
					VolumeFileName = text + text3 + text2;
				}
				return;
			}
			switch (this.ao)
			{
			case SpanningMode.Spanning:
				if (flag)
				{
					text2 = ".exe";
				}
				if (this.ap.AdvancedNaming)
				{
					VolumeFileName = string.Concat(new object[]
					{
						text,
						text3,
						'_',
						string.Format("{0:000}", VolumeNumber + 1),
						text2
					});
					return;
				}
				VolumeFileName = text + text3 + text2;
				return;
			case SpanningMode.Splitting:
				if (VolumeNumber == 0 && flag)
				{
					VolumeFileName = text + text3 + ".exe";
					return;
				}
				if (this.ap.AdvancedNaming)
				{
					VolumeFileName = string.Concat(new object[]
					{
						text,
						text3,
						'_',
						string.Format("{0:000}", VolumeNumber + 1),
						text2
					});
					return;
				}
				if (this.compressionMethod < 252)
				{
					VolumeFileName = text + text3 + ".Z" + string.Format("{0:00}", VolumeNumber + 1);
					return;
				}
				VolumeFileName = text + text3 + ".F" + string.Format("{0:00}", VolumeNumber + 1);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00005B40 File Offset: 0x00004B40
		protected internal long GetFreeDriveSpace(string VolumeFileName)
		{
			if (this.SpanningMode == SpanningMode.Spanning)
			{
				return 1000000000L;
			}
			string fullPath = Path.GetFullPath(VolumeFileName);
			int num = fullPath.IndexOf(':');
			if (num == -1)
			{
				throw b2.a(33);
			}
			string str = fullPath.Substring(0, num + 1);
			ManagementObject managementObject = new ManagementObject("Win32_LogicalDisk.DeviceID='" + str + "'");
			return long.Parse(managementObject.Properties["FreeSpace"].Value.ToString());
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00005BB9 File Offset: 0x00004BB9
		protected internal long WriteToStream(byte[] buffer, long Count, ref Stream stream, ref int VolumeNumber)
		{
			return this.WriteToStream(buffer, Count, ref stream, ref VolumeNumber, -1);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00005BC8 File Offset: 0x00004BC8
		protected internal virtual long WriteToStream(byte[] buffer, long Count, ref Stream stream, ref int VolumeNumber, int RequiredFreeSpace)
		{
			long num;
			if (this.ao != SpanningMode.None)
			{
				num = 0L;
				while (num < Count)
				{
					long num2 = this.GetFreeDriveSpace(this.u);
					long val = this.ap.a(VolumeNumber) - stream.Length;
					if (this.ap.a(VolumeNumber) != -1L)
					{
						num2 = Math.Min(num2, val);
					}
					if (num2 < 0L)
					{
						break;
					}
					if ((RequiredFreeSpace == -1 || Count - num + (long)RequiredFreeSpace <= num2) && Math.Min(Count - num, num2) > 0L)
					{
						long num3 = Math.Min(Count - num, num2);
						stream.Write(buffer, (int)num, (int)num3);
						num += num3;
					}
					if (stream is FileStream && this.SpanningMode == SpanningMode.Spanning)
					{
						stream.Flush();
					}
					if (num < Count)
					{
						VolumeNumber++;
						this.OpenVolume(false, false, VolumeNumber, -1);
						stream = this.compressedStream;
					}
				}
			}
			else
			{
				stream.Write(buffer, 0, (int)Count);
				num = Count;
			}
			return num;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00005CB3 File Offset: 0x00004CB3
		protected internal long WriteToStream(Stream SrcStream, ref Stream DestStream, ref int VolumeNumber)
		{
			return this.WriteToStream(SrcStream, ref DestStream, ref VolumeNumber, -1L, -1);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00005CC1 File Offset: 0x00004CC1
		protected internal long WriteToStream(Stream SrcStream, ref Stream DestStream, ref int VolumeNumber, long Size)
		{
			return this.WriteToStream(SrcStream, ref DestStream, ref VolumeNumber, Size, -1);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00005CD0 File Offset: 0x00004CD0
		protected internal virtual long WriteToStream(Stream SrcStream, ref Stream DestStream, ref int VolumeNumber, long Size, int RequiredFreeSpace)
		{
			long num;
			long num2;
			if (Size == -1L)
			{
				num = SrcStream.Length - SrcStream.Position;
				num2 = 1000000L;
			}
			else
			{
				num = Size;
				num2 = Math.Min(Size, 1000000L);
			}
			long num3;
			long count;
			for (num3 = 0L; num3 < num; num3 += this.WriteToStream(this.a3, count, ref DestStream, ref VolumeNumber, RequiredFreeSpace))
			{
				count = (long)SrcStream.Read(this.a3, 0, (int)num2);
			}
			return num3;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00005D3A File Offset: 0x00004D3A
		protected internal void WriteBufferToStream(byte[] buffer, long Count, ref Stream stream, ref int VolumeNumber)
		{
			this.WriteBufferToStream(buffer, Count, ref stream, ref VolumeNumber, -1);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00005D48 File Offset: 0x00004D48
		internal virtual void WriteBufferToStream(byte[] buffer, long Count, ref Stream stream, ref int VolumeNumber, int RequiredFreeSpace)
		{
			if (this.WriteToStream(buffer, Count, ref stream, ref VolumeNumber, RequiredFreeSpace) != Count)
			{
				throw b2.a(25);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00005D64 File Offset: 0x00004D64
		protected internal bool WriteToStreamWithOnDiskFull(byte[] buffer, int offset, int count, Stream stream)
		{
			long position = stream.Position;
			bool flag = false;
			bool flag2 = true;
			string text = this.t;
			do
			{
				try
				{
					flag2 = false;
					stream.Write(buffer, offset, count);
					return true;
				}
				catch
				{
					flag2 = true;
				}
				if (flag2)
				{
					this.DoOnDiskFull(-1, ref text, ref flag);
				}
				if (flag2 && !flag)
				{
					stream.Position = position;
				}
			}
			while (flag2 && !flag);
			if (flag)
			{
				this.al = true;
			}
			return !flag2;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00005DE0 File Offset: 0x00004DE0
		protected internal void OpenVolume(bool firstVolume, bool lastVolume, int volumeNumber, int lastVolumeNumber)
		{
			bool flag = false;
			string text = "";
			if (this.SpanningMode != SpanningMode.None)
			{
				if (this.w == FileMode.Create || this.w == FileMode.CreateNew || (this.w == FileMode.OpenOrCreate && !File.Exists(this.FileName)))
				{
					if (this.compressedStream != null)
					{
						this.compressedStream.Close();
						this.compressedStream = null;
					}
					long num = this.ap.a(volumeNumber);
					do
					{
						try
						{
							text = this.t;
							this.DoOnRequestBlankVolume(volumeNumber, ref text, ref flag);
							long freeDriveSpace = this.GetFreeDriveSpace(text);
							if (freeDriveSpace > 65536L && (num <= 0L || freeDriveSpace >= num))
							{
								break;
							}
							this.DoOnDiskFull(volumeNumber, ref text, ref flag);
						}
						catch
						{
							flag = true;
						}
					}
					while (!flag);
					if (!flag)
					{
						this.ReopenFileStream(text);
						if (this.SpanningMode == SpanningMode.Spanning)
						{
							string a_;
							if (volumeNumber < 0)
							{
								a_ = "pkback# " + string.Format("##0", 1);
							}
							else
							{
								a_ = "pkback# " + string.Format("##0", volumeNumber + 1);
							}
							Compression.SetVolumeLabel(global::n.a(text), a_);
						}
					}
				}
				else
				{
					string text2 = text;
					flag = false;
					if (this.v != volumeNumber)
					{
						for (;;)
						{
							text = this.FileName;
							flag = true;
							if (firstVolume || volumeNumber == 0)
							{
								this.DoOnRequestFirstVolume(ref text, ref flag);
							}
							else if (lastVolume || volumeNumber == lastVolumeNumber)
							{
								this.DoOnRequestLastVolume(ref text, ref flag);
							}
							else
							{
								this.DoOnRequestMiddleVolume(volumeNumber, ref text, ref flag);
							}
							if (!flag)
							{
								if (!(text != text2) && this.ao != SpanningMode.Spanning)
								{
									goto IL_1B7;
								}
								if (File.Exists(text) || this.w == FileMode.Create)
								{
									break;
								}
							}
							if (flag)
							{
								goto Block_15;
							}
						}
						this.ReopenFileStream(text);
						this.v = volumeNumber;
						Block_15:;
					}
				}
			}
			else
			{
				if (this.compressedStream == null)
				{
					this.ReopenFileStream(this.FileName);
				}
				flag = false;
			}
			IL_1B7:
			if (flag)
			{
				throw b2.a(24);
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00005FC0 File Offset: 0x00004FC0
		protected internal bool IsSFXArchive(string ArcFileName)
		{
			return Path.GetExtension(ArcFileName).ToLower().Equals(".exe");
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00005FD8 File Offset: 0x00004FD8
		protected internal void InternalCreateArchive()
		{
			if (this.ai)
			{
				this.compressedStream = new MemoryStream();
				this.a0 = this.a(this.compressedStream, true);
				return;
			}
			this.OpenVolume(this.ap.e, !this.ap.e, -1, -1);
			this.a0 = this.a(this.compressedStream, true);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00006040 File Offset: 0x00005040
		protected internal void InternalOpenNonSFXArchive()
		{
			this.a0 = null;
			do
			{
				this.v = 0;
				this.OpenVolume(this.ap.e, !this.ap.e, -1, -1);
				this.a0 = this.a(this.compressedStream, false);
				this.a0.h();
				this.DetectSpanning();
			}
			while (!this.a0.h() && this.ao != SpanningMode.None);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000060B8 File Offset: 0x000050B8
		protected internal void InternalOpenSFXArchive()
		{
			this.OpenVolume(true, false, 0, -1);
			this.a0 = this.a(this.compressedStream, false);
			if (!this.a0.h())
			{
				do
				{
					this.v = 0;
					this.OpenVolume(false, true, -1, -1);
					this.a0 = this.a(this.compressedStream, false);
				}
				while (!this.a0.h() && this.ao != SpanningMode.None);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00006128 File Offset: 0x00005128
		protected internal void DetectSpanning()
		{
			if (this.a0.h() && this.a0.m.d() == 0)
			{
				this.ao = SpanningMode.None;
				return;
			}
			this.ao = SpanningMode.Splitting;
			string path = this.t;
			this.MakeDefaultVolumeName(ref path, (int)(this.a0.m.d() - 1));
			if (!File.Exists(path))
			{
				this.ap.AdvancedNaming = !this.ap.AdvancedNaming;
				path = this.t;
				this.MakeDefaultVolumeName(ref path, (int)(this.a0.m.d() - 1));
				if (!File.Exists(path))
				{
					this.ap.AdvancedNaming = !this.ap.AdvancedNaming;
					this.ao = SpanningMode.Spanning;
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000061F0 File Offset: 0x000051F0
		protected internal void InternalOpenArchive()
		{
			if (this.w == FileMode.Create || (this.w == FileMode.OpenOrCreate && !File.Exists(this.FileName)) || this.ai)
			{
				this.InternalCreateArchive();
			}
			else
			{
				this.v = -2;
				if (this.IsSFXArchive(this.FileName))
				{
					this.InternalOpenSFXArchive();
				}
				else
				{
					this.InternalOpenNonSFXArchive();
				}
				if (!this.a0.h() && !this.ar)
				{
					if (!this.s)
					{
						this.compressedStream.Close();
						this.compressedStream = null;
					}
					throw b2.a(27);
				}
				this.DetectSpanning();
				this.a0.e();
			}
			this.r = true;
			this.DoAfterOpen();
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000062A5 File Offset: 0x000052A5
		protected internal void DoAfterOpen()
		{
			if (this.f != null)
			{
				this.f(this, this.t, ProcessOperation.Add, true);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000062C3 File Offset: 0x000052C3
		protected internal virtual void DoOnOverallProgress(double Progress, TimeSpan timeElapsed, TimeSpan timeLeft, ProcessOperation Operation, ProgressPhase ProgressPhase, ref bool Cancel)
		{
			if (this.b != null)
			{
				this.b(this, Progress, timeElapsed, timeLeft, Operation, ProgressPhase, ref Cancel);
				return;
			}
			Cancel = false;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000062E8 File Offset: 0x000052E8
		protected internal virtual void DoOnFileProgress(string FileName, double Progress, TimeSpan timeElapsed, TimeSpan timeLeft, ProcessOperation Operation, ProgressPhase ProgressPhase, ref bool Cancel)
		{
			if (this.c != null)
			{
				string fileName = FileName.Replace('/', '\\');
				this.c(this, fileName, Progress, timeElapsed, timeLeft, Operation, ProgressPhase, ref Cancel);
				return;
			}
			Cancel = false;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00006324 File Offset: 0x00005324
		protected internal virtual void DoOnConfirmOverwrite(string SourceFileName, ref string DestFileName, ref bool Confirm)
		{
			if (BaseArchiver.d != null)
			{
				BaseArchiver.d(this, SourceFileName, ref DestFileName, ref Confirm);
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x0000633B File Offset: 0x0000533B
		protected internal virtual void DoOnConfirmProcessFile(string FileName, ProcessOperation Operation, ref bool Confirm)
		{
			if (this.e != null)
			{
				this.e(this, FileName, Operation, ref Confirm);
				return;
			}
			Confirm = true;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00006358 File Offset: 0x00005358
		protected internal virtual void DoOnPassword(string FileName, ref string NewPassword, ref bool SkipFile)
		{
			if (this.g != null)
			{
				this.g(this, FileName, ref NewPassword, ref SkipFile);
				return;
			}
			throw b2.a(32);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00006379 File Offset: 0x00005379
		protected internal virtual void DoOnProcessFileFailure(string FileName, ProcessOperation Operation, int ErrorCode, object[] Args, string ErrorMessage, Exception innerException, ref FailureAction Action)
		{
			Action = FailureAction.Ignore;
			if (this.h != null)
			{
				this.h(this, FileName, Operation, ErrorCode, ErrorMessage, innerException, ref Action);
				return;
			}
			if (Args != null)
			{
				throw b2.a(ErrorCode, Args, innerException);
			}
			throw b2.a(ErrorCode, innerException);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x000063B4 File Offset: 0x000053B4
		protected internal virtual void DoOnRequestBlankVolume(int VolumeNumber, ref string VolumeFileName, ref bool Cancel)
		{
			if (VolumeNumber < 0)
			{
				VolumeNumber = 0;
			}
			this.MakeDefaultVolumeName(ref VolumeFileName, VolumeNumber);
			Cancel = false;
			if (this.i != null)
			{
				this.i(this, VolumeNumber + 1, ref VolumeFileName, ref Cancel);
				return;
			}
			if (this.SpanningMode == SpanningMode.Spanning)
			{
				throw b2.a(36);
			}
			Cancel = false;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00006404 File Offset: 0x00005404
		protected internal virtual void DoOnRequestFirstVolume(ref string VolumeFileName, ref bool Cancel)
		{
			this.MakeDefaultVolumeName(ref VolumeFileName, 0);
			Cancel = false;
			if (BaseArchiver.j != null)
			{
				BaseArchiver.j(this, ref VolumeFileName, ref Cancel);
				return;
			}
			if (this.SpanningMode == SpanningMode.Spanning)
			{
				throw b2.a(37);
			}
			Cancel = (!File.Exists(VolumeFileName) && this.w != FileMode.Create);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000645C File Offset: 0x0000545C
		protected internal virtual void DoOnRequestLastVolume(ref string VolumeFileName, ref bool Cancel)
		{
			this.MakeDefaultVolumeName(ref VolumeFileName, -1);
			Cancel = false;
			if (this.k != null)
			{
				this.k(this, ref VolumeFileName, ref Cancel);
				return;
			}
			if (this.SpanningMode == SpanningMode.Spanning)
			{
				throw b2.a(39);
			}
			Cancel = !File.Exists(VolumeFileName);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000064A8 File Offset: 0x000054A8
		protected internal virtual void DoOnRequestMiddleVolume(int VolumeNumber, ref string VolumeFileName, ref bool Cancel)
		{
			this.MakeDefaultVolumeName(ref VolumeFileName, VolumeNumber);
			Cancel = false;
			if (BaseArchiver.l != null)
			{
				BaseArchiver.l(this, VolumeNumber + 1, ref VolumeFileName, ref Cancel);
				return;
			}
			if (this.SpanningMode == SpanningMode.Spanning)
			{
				throw b2.a(38);
			}
			Cancel = !File.Exists(VolumeFileName);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000064F5 File Offset: 0x000054F5
		protected internal virtual void DoOnDiskFull(int VolumeNumber, ref string VolumeFileName, ref bool Cancel)
		{
			Cancel = false;
			if (this.m != null)
			{
				this.m(this, VolumeNumber + 1, VolumeFileName, ref Cancel);
				return;
			}
			throw b2.a(40);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x0000651C File Offset: 0x0000551C
		protected internal virtual void DoOnProcessVolumeFailure(ProcessOperation Operation, int VolumeNumber, ref string VolumeFileName, ref bool Cancel)
		{
			if (this.n != null)
			{
				this.n(this, Operation, VolumeNumber, VolumeFileName, ref Cancel);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00006538 File Offset: 0x00005538
		protected internal virtual void DoOnStoreFile(ref ArchiveItem item)
		{
			if (this.o != null)
			{
				item.FileName = item.FileName.Replace('/', '\\');
				this.o(this, ref item);
				item.FileName = item.FileName.Replace('\\', '/');
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00006588 File Offset: 0x00005588
		protected internal virtual void DoOnExtractFile(ref ArchiveItem item)
		{
			if (this.p != null)
			{
				item.FileName = item.FileName.Replace('/', '\\');
				this.p(this, ref item);
				item.FileName = item.FileName.Replace('\\', '/');
			}
		}

		// Token: 0x06000082 RID: 130
		internal abstract BaseArchiver CreateArchiver();

		// Token: 0x06000083 RID: 131 RVA: 0x000065D8 File Offset: 0x000055D8
		internal co a(Stream A_0, bool A_1)
		{
			return new co(A_0, A_1, this)
			{
				c = this.oemCodePage
			};
		}

		// Token: 0x06000084 RID: 132
		internal abstract bool FXCEncryptBuffer(int cryptoAlg, ref byte[] inBuf, int length, string password);

		// Token: 0x06000085 RID: 133
		internal abstract bool FXCDecryptBuffer(int cryptoAlg, ref byte[] inBuf, long length, string password);

		// Token: 0x06000086 RID: 134
		internal abstract bool FXCEncryptFilename(ref byte[] inBuf, int length, string Password);

		// Token: 0x06000087 RID: 135
		internal abstract bool FXCDecryptFilename(ref byte[] inBuf, int length, string Password);

		// Token: 0x06000088 RID: 136 RVA: 0x000065FC File Offset: 0x000055FC
		public BaseArchiver()
		{
			this.a0 = null;
			this.compressedStream = null;
			this.az = false;
			this.ae = new ArchiverOptions();
			this.CompressionLevel = CompressionLevel.Fastest;
			this.r = false;
			this.af = new StringCollection();
			this.ag = new StringCollection();
			this.ah = new StringCollection();
			this.aq = false;
			this.ar = true;
			this.ao = SpanningMode.None;
			this.ap = new SpanningOptions();
			this.zip64Mode = Zip64Mode.Disabled;
			this.ab = "";
			this.BaseDir = "";
			this.SFXStub = "";
			this.ac = EncryptionAlgorithm.None;
			this.compressionMethod = 8;
			this.oemCodePage = CultureInfo.CurrentCulture.TextInfo.OEMCodePage;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000066F4 File Offset: 0x000056F4
		~BaseArchiver()
		{
			this.CloseArchive();
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00006720 File Offset: 0x00005720
		public void OpenArchive()
		{
			if (!this.ai && Path.GetFileName(this.FileName) == "")
			{
				throw b2.a(5);
			}
			if (this.ai || !File.Exists(this.FileName))
			{
				this.w = FileMode.Create;
			}
			else
			{
				FileAttributes fileAttributes = global::ab.c(this.FileName);
				if ((fileAttributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
				{
					this.x = FileAccess.Read;
					this.y = FileShare.None;
					this.w = FileMode.Open;
				}
				else
				{
					this.x = FileAccess.ReadWrite;
					this.y = FileShare.Write;
					this.w = FileMode.Open;
				}
			}
			this.OpenArchive(this.w);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x000067BB File Offset: 0x000057BB
		public void OpenArchive(FileMode fileMode)
		{
			this.OpenArchive(fileMode, FileAccess.ReadWrite, FileShare.ReadWrite);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000067C6 File Offset: 0x000057C6
		public void OpenArchive(FileMode fileMode, FileAccess fileAccess)
		{
			this.OpenArchive(fileMode, fileAccess, FileShare.ReadWrite);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000067D4 File Offset: 0x000057D4
		public void OpenArchive(FileMode fileMode, FileAccess fileAccess, FileShare fileShare)
		{
			if (!this.ai && Path.GetFileName(this.FileName) == "")
			{
				throw b2.a(5);
			}
			if (fileMode != FileMode.Create && fileMode != FileMode.OpenOrCreate && fileMode != FileMode.CreateNew && !File.Exists(this.FileName) && this.SpanningMode != SpanningMode.Spanning)
			{
				throw b2.a(6, new object[]
				{
					this.FileName
				});
			}
			if (fileMode != FileMode.Create && this.ai)
			{
				throw b2.a(15, new object[]
				{
					this.FileName
				});
			}
			if (fileMode == FileMode.CreateNew && File.Exists(this.FileName))
			{
				throw b2.a(5, new object[]
				{
					this.FileName
				});
			}
			this.CloseArchive();
			this.s = false;
			this.w = fileMode;
			this.x = fileAccess;
			this.y = fileShare;
			this.InternalOpenArchive();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000068B8 File Offset: 0x000058B8
		public void OpenArchive(Stream stream, bool create)
		{
			if (this.SpanningMode != SpanningMode.None)
			{
				throw b2.a(30);
			}
			this.CloseArchive();
			this.s = true;
			if (create)
			{
				stream.SetLength(0L);
			}
			this.a0 = this.a(stream, create);
			this.compressedStream = stream;
			if (create)
			{
				this.a0.a(true);
			}
			else
			{
				this.a0.e();
			}
			this.r = true;
			this.DoAfterOpen();
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0000692C File Offset: 0x0000592C
		public void CloseArchive()
		{
			if (!this.r)
			{
				if (this.compressedStream != null)
				{
					this.compressedStream.Close();
				}
				this.compressedStream = null;
				this.a0 = null;
			}
			else
			{
				this.ForceUpdate();
				if (this.compressedStream != null && this.compressedStream.CanWrite && this.compressedStream.Length == 0L)
				{
					this.a0.a(true);
				}
				this.r = false;
			}
			if (!this.s && this.compressedStream != null)
			{
				this.compressedStream.Close();
			}
			this.compressedStream = null;
			this.a0 = null;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000069CC File Offset: 0x000059CC
		public void BeginUpdate()
		{
			if (this.q == 0)
			{
				this.Active = true;
				if (this.x == FileAccess.Read && this.y == FileShare.ReadWrite && !this.s)
				{
					throw b2.a(16);
				}
				for (int i = 0; i < this.a0.i.f(); i++)
				{
					this.a0.i.c(i).c(false);
				}
				this.a0.h = (bx)this.a0.i.i();
			}
			this.q++;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00006A6A File Offset: 0x00005A6A
		public void EndUpdate()
		{
			if (this.q == 1)
			{
				this.ForceUpdate();
				return;
			}
			if (this.q > 1)
			{
				this.q--;
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00006A93 File Offset: 0x00005A93
		public void CancelUpdate()
		{
			if (this.q > 0)
			{
				this.q = 0;
				this.a0.i = (bx)this.a0.h.i();
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00006AC8 File Offset: 0x00005AC8
		public void AddItem(ArchiveItem item)
		{
			this.CheckInactive();
			this.am = false;
			this.BeginUpdate();
			string path = global::n.a(item.FileName, this.aa, this.Options.StorePath);
			item.FileName = Path.GetFileName(path);
			item.StoredPath = Path.GetDirectoryName(path);
			int a_ = this.AddFile(item, false);
			if (File.Exists(this.a0.i.c(a_).g()))
			{
				this.a0.i.c(a_).d(new FileInfo(this.a0.i.c(a_).g()).Length);
			}
			this.EndUpdate();
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00006B7F File Offset: 0x00005B7F
		public void AddFromStream(string fileName, Stream stream)
		{
			this.AddFromStream(fileName, stream, 0L, 0);
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00006B8C File Offset: 0x00005B8C
		public void AddFromStream(string fileName, Stream stream, long position)
		{
			this.AddFromStream(fileName, stream, position, 0);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00006B98 File Offset: 0x00005B98
		public void AddFromStream(string fileName, Stream stream, long position, int count)
		{
			this.CheckInactive();
			this.am = false;
			this.BeginUpdate();
			int num = this.AddFileInit(new ArchiveItem
			{
				FileName = fileName,
				SrcFileName = fileName
			});
			if (num >= 0)
			{
				if (count == 0)
				{
					this.a0.i.c(num).a(stream);
					this.a0.i.c(num).a(0);
					this.a0.i.c(num).d(stream.Length);
					this.a0.i.c(num).b(false);
					this.EndUpdate();
					return;
				}
				MemoryStream a_ = new MemoryStream();
				try
				{
					long position2 = stream.Position;
					stream.Position = position;
					global::n.a(a_, stream, (long)count);
					this.a0.i.c(num).a(a_);
					this.a0.i.c(num).a(0);
					this.a0.i.c(num).b(true);
					this.EndUpdate();
					stream.Position = position2;
					return;
				}
				catch
				{
					if (this.a0.i.c(num).f() != null)
					{
						this.a0.i.c(num).f().Close();
					}
					throw;
				}
			}
			this.EndUpdate();
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00006D08 File Offset: 0x00005D08
		public void AddFromBuffer(string fileName, byte[] buffer, int count)
		{
			this.CheckInactive();
			this.am = false;
			this.BeginUpdate();
			ArchiveItem archiveItem = new ArchiveItem();
			ArchiveItem archiveItem2 = archiveItem;
			archiveItem.FileName = fileName;
			archiveItem2.SrcFileName = fileName;
			int num = this.AddFileInit(archiveItem);
			if (num >= 0)
			{
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					memoryStream.Write(buffer, 0, count);
					this.a0.i.c(num).a(memoryStream);
					this.a0.i.c(num).a(0);
					this.a0.i.c(num).d(memoryStream.Length);
					this.a0.i.c(num).b(true);
					this.EndUpdate();
					return;
				}
				catch
				{
					if (this.a0.i.c(num).f() != null)
					{
						this.a0.i.c(num).f().Close();
					}
					throw;
				}
			}
			this.EndUpdate();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00006E14 File Offset: 0x00005E14
		public void AddFromString(string fileName, string text)
		{
			this.CheckInactive();
			this.am = false;
			this.BeginUpdate();
			ArchiveItem archiveItem = new ArchiveItem();
			ArchiveItem archiveItem2 = archiveItem;
			archiveItem.SrcFileName = fileName;
			archiveItem2.FileName = fileName;
			int num = this.AddFileInit(archiveItem);
			if (num >= 0)
			{
				MemoryStream memoryStream = new MemoryStream(global::n.a(text, this.oemCodePage));
				try
				{
					this.a0.i.c(num).a(memoryStream);
					this.a0.i.c(num).a(0);
					this.a0.i.c(num).d(memoryStream.Length);
					this.a0.i.c(num).b(true);
					this.EndUpdate();
					return;
				}
				catch
				{
					if (num >= 0 && num < this.a0.i.f() && this.a0.i.c(num).f() != null)
					{
						this.a0.i.c(num).f().Close();
					}
					throw;
				}
			}
			this.EndUpdate();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00006F38 File Offset: 0x00005F38
		public void ExtractToStream(string fileName, Stream stream)
		{
			ArchiveItem archiveItem = new ArchiveItem();
			this.CheckInactive();
			this.CheckInUpdate();
			this.am = false;
			if (this.FindFirst(fileName, ref archiveItem))
			{
				this.ExtractItem(archiveItem.g.a, stream);
				return;
			}
			throw b2.a(6, new object[]
			{
				fileName
			});
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00006F90 File Offset: 0x00005F90
		public void ExtractToBuffer(string fileName, byte[] buffer, int count)
		{
			ArchiveItem archiveItem = new ArchiveItem();
			this.CheckInactive();
			this.CheckInUpdate();
			this.am = false;
			if (this.FindFirst(fileName, ref archiveItem))
			{
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					memoryStream.Position = 0L;
					this.ExtractItem(archiveItem.g.a, memoryStream);
					memoryStream.Position = 0L;
					memoryStream.Read(buffer, 0, count);
					return;
				}
				finally
				{
					memoryStream.Close();
					memoryStream = null;
				}
			}
			throw b2.a(6, new object[]
			{
				fileName
			});
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00007024 File Offset: 0x00006024
		public void ExtractToString(string fileName, out string text)
		{
			ArchiveItem archiveItem = new ArchiveItem();
			this.CheckInactive();
			this.CheckInUpdate();
			this.am = false;
			if (this.FindFirst(fileName, ref archiveItem))
			{
				MemoryStream memoryStream = new MemoryStream();
				try
				{
					this.ExtractItem(archiveItem.g.a, memoryStream);
					TextReader textReader = new StreamReader(memoryStream);
					memoryStream.Seek(0L, SeekOrigin.Begin);
					text = textReader.ReadToEnd();
					return;
				}
				finally
				{
					memoryStream.Close();
				}
			}
			throw b2.a(6, new object[]
			{
				fileName
			});
		}

		// Token: 0x0600009C RID: 156 RVA: 0x000070B4 File Offset: 0x000060B4
		public void MakeSFX(string SFXFileName)
		{
			if (this.SFXStub == "")
			{
				throw b2.a(8);
			}
			if (!File.Exists(this.SFXStub))
			{
				throw b2.a(6, new object[]
				{
					this.SFXStub
				});
			}
			if (this.SpanningMode != SpanningMode.None)
			{
				throw b2.a(28);
			}
			if (this.InUpdate)
			{
				this.ForceUpdate();
			}
			Stream stream = this.compressedStream;
			Stream stream2 = null;
			Stream stream3 = null;
			try
			{
				stream2 = new FileStream(this.SFXStub, FileMode.Open, FileAccess.Read, FileShare.None);
				stream3 = new FileStream(SFXFileName, FileMode.Create);
				bool flag;
				co co;
				if (this.r)
				{
					stream = this.compressedStream;
					flag = this.a0.b();
				}
				else
				{
					stream = new FileStream(this.t, FileMode.Open, FileAccess.Read, FileShare.None);
					co = this.a(stream, false);
					try
					{
						co.e();
						flag = co.b();
					}
					finally
					{
					}
					stream.Position = 0L;
				}
				if (flag)
				{
					throw b2.a(29);
				}
				global::n.a(stream2, stream3);
				global::n.a(stream, stream3, stream.Length);
				co = this.a(stream3, false);
				co.e();
				co.a(false);
			}
			finally
			{
				if (!this.r)
				{
					stream.Close();
				}
				stream2.Close();
				stream3.Close();
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00007204 File Offset: 0x00006204
		public virtual bool FindFirst(ref ArchiveItem f)
		{
			f.g.f = true;
			f.g.d = (int)this.ae.SearchAttr;
			f.g.a = 0;
			return this.InternalFind(ref f);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000723E File Offset: 0x0000623E
		public bool FindFirst(string fileMask, ref ArchiveItem f)
		{
			return this.FindFirst(fileMask, ref f, FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted, "");
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00007252 File Offset: 0x00006252
		public bool FindFirst(string fileMask, ref ArchiveItem f, FileAttributes searchAttr)
		{
			return this.FindFirst(fileMask, ref f, searchAttr, "");
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00007264 File Offset: 0x00006264
		public virtual bool FindFirst(string fileMask, ref ArchiveItem f, FileAttributes searchAttr, string exclusionMask)
		{
			int length = global::n.a(fileMask).Length;
			string text;
			if (length > 0)
			{
				text = fileMask.Substring(length, fileMask.Length - length);
			}
			else
			{
				text = fileMask;
			}
			text = text.Replace('\\', '/');
			f.g.b = text;
			f.g.e = exclusionMask;
			f.g.f = false;
			f.g.c = (text.IndexOf('*') >= 0 || text.IndexOf('?') >= 0);
			f.g.d = (int)searchAttr;
			f.g.a = 0;
			return this.InternalFind(ref f);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00007311 File Offset: 0x00006311
		public bool FindNext(ref ArchiveItem f)
		{
			f.g.a++;
			return this.InternalFind(ref f);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00007330 File Offset: 0x00006330
		public void RenameFile(string oldName, string newName)
		{
			this.CheckInactive();
			ArchiveItem archiveItem = new ArchiveItem();
			if (this.FindFirst(oldName, ref archiveItem))
			{
				this.BeginUpdate();
				try
				{
					string text = this.a0.i.c(archiveItem.g.a).o();
					string oldValue = oldName.Replace('\\', '/');
					string newValue = newName.Replace('\\', '/');
					text = text.Replace(oldValue, newValue);
					this.a0.i.c(archiveItem.g.a).b(text);
					if (!this.a0.i.c(archiveItem.g.a).p() || this.a0.i.c(archiveItem.g.a).k() == ProcessOperation.ChangeAttr || this.a0.i.c(archiveItem.g.a).k() == ProcessOperation.ChangeComment)
					{
						this.a0.i.c(archiveItem.g.a).c(true);
						this.a0.i.c(archiveItem.g.a).a(ProcessOperation.Rename);
					}
					this.EndUpdate();
					return;
				}
				catch
				{
					this.CancelUpdate();
					throw;
				}
			}
			throw b2.a(6, new object[]
			{
				oldName
			});
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000074AC File Offset: 0x000064AC
		public void ChangeFilesAttr(string fileMask, FileAttributes newAttr)
		{
			ArchiveItem archiveItem = new ArchiveItem();
			this.CheckInactive();
			if (this.FindFirst(fileMask, ref archiveItem))
			{
				this.BeginUpdate();
				try
				{
					do
					{
						this.a0.i.c(archiveItem.g.a).a(newAttr);
						if (!this.a0.i.c(archiveItem.g.a).p())
						{
							this.a0.i.c(archiveItem.g.a).c(true);
							this.a0.i.c(archiveItem.g.a).a(ProcessOperation.ChangeAttr);
						}
					}
					while (this.FindNext(ref archiveItem));
					this.EndUpdate();
					return;
				}
				catch
				{
					this.CancelUpdate();
					throw;
				}
			}
			throw b2.a(6, new object[]
			{
				fileMask
			});
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000075A0 File Offset: 0x000065A0
		internal void a(string A_0, ushort A_1)
		{
			this.CheckInactive();
			ArchiveItem archiveItem = new ArchiveItem();
			if (this.FindFirst(A_0, ref archiveItem))
			{
				this.BeginUpdate();
				try
				{
					do
					{
						this.a0.i.c(archiveItem.g.a).a(A_1);
						if (!this.a0.i.c(archiveItem.g.a).p())
						{
							this.a0.i.c(archiveItem.g.a).c(true);
							this.a0.i.c(archiveItem.g.a).a(ProcessOperation.ChangeAttr);
						}
					}
					while (this.FindNext(ref archiveItem));
					this.EndUpdate();
					return;
				}
				catch
				{
					this.CancelUpdate();
					throw;
				}
			}
			throw b2.a(6, new object[]
			{
				A_0
			});
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00007694 File Offset: 0x00006694
		public void ChangeFilesComment(string fileMask, string newComment)
		{
			this.CheckInactive();
			ArchiveItem archiveItem = new ArchiveItem();
			if (this.FindFirst(fileMask, ref archiveItem))
			{
				this.BeginUpdate();
				try
				{
					do
					{
						this.a0.i.c(archiveItem.g.a).d(newComment);
						if (!this.a0.i.c(archiveItem.g.a).p())
						{
							this.a0.i.c(archiveItem.g.a).c(true);
							this.a0.i.c(archiveItem.g.a).a(ProcessOperation.ChangeComment);
						}
					}
					while (this.FindNext(ref archiveItem));
					this.EndUpdate();
					return;
				}
				catch
				{
					this.CancelUpdate();
					throw;
				}
			}
			throw b2.a(6, new object[]
			{
				fileMask
			});
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00007788 File Offset: 0x00006788
		public bool IsFilePasswordValid(string fileName, string password)
		{
			this.CheckInactive();
			bool result = false;
			ArchiveItem archiveItem = new ArchiveItem();
			if (this.FindFirst(fileName, ref archiveItem))
			{
				if (archiveItem.Encrypted)
				{
					bb bb = b5.a(archiveItem.EncryptionAlgorithm, this.a0.i.c(archiveItem.g.a));
					bb.a(global::au.b, this.a0.i.c(archiveItem.g.a));
					this.compressedStream.Position = this.a0.i.c(archiveItem.g.a).m();
					this.compressedStream.Seek((long)this.a0.i.c(archiveItem.g.a).ah(), SeekOrigin.Current);
					if (this.a0.i.c(archiveItem.g.a).i() < 255)
					{
						bb.a(password);
						bb.b(this.compressedStream, this.compressedStream.Position);
						result = bb.a(password, this.a0.i.c(archiveItem.g.a));
					}
					else
					{
						byte[] array = new byte[50];
						if (this.compressedStream.Read(array, 0, 50) != 50)
						{
							return result;
						}
						cf cf = new cf();
						cf.a(array, 0U);
						cf cf2 = new cf();
						cf2.a(cf.c(), 0U);
						this.FXCDecryptBuffer((int)cf2.h, ref cf2.j, 16L, password);
						uint maxValue = uint.MaxValue;
						global::n.a(cf2.j, 16U, ref maxValue);
						result = (~maxValue == cf2.i);
					}
				}
				else
				{
					result = true;
				}
				return result;
			}
			throw b2.a(6, new object[]
			{
				fileName
			});
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0000796C File Offset: 0x0000696C
		public virtual void AddFiles()
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			this.BeginUpdate();
			try
			{
				this.ExclusionMasks.Add(global::n.c("", this.t));
				try
				{
					this.InternalAddFiles(this.FileMasks, (uint)this.ae.SearchAttr, this.ExclusionMasks, false, this.ae.Recurse);
				}
				finally
				{
					this.ExclusionMasks.Remove(global::n.c("", this.t));
				}
				this.EndUpdate();
			}
			catch
			{
				this.CancelUpdate();
				throw;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00007A1C File Offset: 0x00006A1C
		public void AddFiles(string fileMask)
		{
			this.AddFiles(fileMask, FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted, "");
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00007A2F File Offset: 0x00006A2F
		public void AddFiles(string fileMask, FileAttributes searchAttr)
		{
			this.AddFiles(fileMask, searchAttr, "");
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00007A40 File Offset: 0x00006A40
		public virtual void AddFiles(string fileMask, FileAttributes searchAttr, string exclusionMask)
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			StringCollection stringCollection = new StringCollection();
			StringCollection stringCollection2 = new StringCollection();
			stringCollection.Add(fileMask);
			if (exclusionMask != "")
			{
				stringCollection2.Add(exclusionMask);
			}
			stringCollection2.Add(global::n.c("", this.t));
			try
			{
				this.BeginUpdate();
				try
				{
					this.InternalAddFiles(stringCollection, (uint)searchAttr, stringCollection2, false, this.ae.Recurse);
					this.EndUpdate();
				}
				catch
				{
					this.CancelUpdate();
					throw;
				}
			}
			finally
			{
				stringCollection.Clear();
				stringCollection2.Clear();
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00007AF0 File Offset: 0x00006AF0
		public virtual void MoveFiles()
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			this.BeginUpdate();
			try
			{
				this.InternalAddFiles(this.FileMasks, (uint)this.ae.SearchAttr, this.ExclusionMasks, true, this.ae.Recurse);
				this.EndUpdate();
			}
			catch
			{
				this.CancelUpdate();
				throw;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00007B5C File Offset: 0x00006B5C
		public void MoveFiles(string fileMask)
		{
			this.MoveFiles(fileMask, FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted, "");
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00007B6F File Offset: 0x00006B6F
		public void MoveFiles(string fileMask, FileAttributes searchAttr)
		{
			this.MoveFiles(fileMask, searchAttr, "");
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00007B80 File Offset: 0x00006B80
		public virtual void MoveFiles(string fileMask, FileAttributes searchAttr, string exclusionMask)
		{
			this.CheckInactive();
			StringCollection stringCollection = new StringCollection();
			StringCollection stringCollection2 = new StringCollection();
			stringCollection.Add(fileMask);
			if (exclusionMask != "")
			{
				stringCollection2.Add(exclusionMask);
			}
			stringCollection2.Add(global::n.c("", this.t));
			try
			{
				this.BeginUpdate();
				try
				{
					this.InternalAddFiles(stringCollection, (uint)searchAttr, stringCollection2, true, this.ae.Recurse);
					this.EndUpdate();
				}
				catch
				{
					this.CancelUpdate();
					throw;
				}
			}
			finally
			{
				stringCollection.Clear();
				stringCollection2.Clear();
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00007C2C File Offset: 0x00006C2C
		public virtual void DeleteFiles()
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			this.TagFiles();
			this.BeginUpdate();
			try
			{
				this.ProcessTaggedFiles(ProcessOperation.Delete);
				this.EndUpdate();
			}
			catch
			{
				this.CancelUpdate();
				throw;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00007C7C File Offset: 0x00006C7C
		public void DeleteFiles(string fileMask)
		{
			this.DeleteFiles(fileMask, FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted, "");
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00007C8F File Offset: 0x00006C8F
		public void DeleteFiles(string fileMask, FileAttributes searchAttr)
		{
			this.DeleteFiles(fileMask, searchAttr, "");
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00007CA0 File Offset: 0x00006CA0
		public virtual void DeleteFiles(string fileMask, FileAttributes searchAttr, string exclusionMask)
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			this.TagFiles(fileMask, searchAttr, exclusionMask);
			this.BeginUpdate();
			try
			{
				this.ProcessTaggedFiles(ProcessOperation.Delete);
				this.EndUpdate();
			}
			catch
			{
				this.CancelUpdate();
				throw;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00007CF0 File Offset: 0x00006CF0
		public virtual void UpdateFiles()
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			this.TagFiles();
			this.BeginUpdate();
			try
			{
				this.ProcessTaggedFiles(ProcessOperation.Update);
				this.EndUpdate();
			}
			catch
			{
				this.CancelUpdate();
				throw;
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00007D40 File Offset: 0x00006D40
		public void UpdateFiles(string fileMask)
		{
			this.UpdateFiles(fileMask, FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted, "");
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00007D53 File Offset: 0x00006D53
		public void UpdateFiles(string fileMask, FileAttributes searchAttr)
		{
			this.UpdateFiles(fileMask, searchAttr, "");
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00007D64 File Offset: 0x00006D64
		public virtual void UpdateFiles(string fileMask, FileAttributes searchAttr, string exclusionMask)
		{
			this.CheckInactive();
			this.CheckModifySpanning();
			this.TagFiles(fileMask, searchAttr, exclusionMask);
			this.BeginUpdate();
			try
			{
				this.ProcessTaggedFiles(ProcessOperation.Update);
				this.EndUpdate();
			}
			catch
			{
				this.CancelUpdate();
				throw;
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00007DB4 File Offset: 0x00006DB4
		public virtual void TestFiles()
		{
			this.CheckInactive();
			this.CheckInUpdate();
			this.TagFiles();
			this.ProcessTaggedFiles(ProcessOperation.Test);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00007DCF File Offset: 0x00006DCF
		public void TestFiles(string fileMask)
		{
			this.TestFiles(fileMask, FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted, "");
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00007DE2 File Offset: 0x00006DE2
		public void TestFiles(string fileMask, FileAttributes searchAttr)
		{
			this.TestFiles(fileMask, searchAttr, "");
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00007DF1 File Offset: 0x00006DF1
		public virtual void TestFiles(string fileMask, FileAttributes searchAttr, string exclusionMask)
		{
			this.CheckInactive();
			this.CheckInUpdate();
			this.TagFiles(fileMask, searchAttr, exclusionMask);
			this.ProcessTaggedFiles(ProcessOperation.Test);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00007E0F File Offset: 0x00006E0F
		public void RepairArchive()
		{
			this.RepairArchive("");
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00007E1C File Offset: 0x00006E1C
		public void RepairArchive(string outputFileName)
		{
			bool extractCorruptedFiles = false;
			string text = "";
			if (this.r)
			{
				throw b2.a(20);
			}
			string text2 = outputFileName;
			if (outputFileName == "")
			{
				text2 = this.GetTempFileName();
			}
			FileStream fileStream;
			try
			{
				if (outputFileName == "")
				{
					text = text2;
					fileStream = new FileStream(text, FileMode.Open, FileAccess.ReadWrite, FileShare.None);
					fileStream.Close();
					File.Delete(text2);
					fileStream = new FileStream(text2, FileMode.Create);
					fileStream.Close();
					File.Delete(text2);
				}
				else
				{
					text = outputFileName;
					File.Delete(text);
					fileStream = new FileStream(text, FileMode.Create);
					fileStream.Close();
					File.Delete(text);
				}
			}
			catch (Exception a_)
			{
				throw b2.a(19, new object[]
				{
					text
				}, a_);
			}
			try
			{
				bool flag = this.ar;
				this.ar = true;
				this.OpenArchive(FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				extractCorruptedFiles = this.ExtractCorruptedFiles;
				this.ExtractCorruptedFiles = true;
				base.GetType();
				BaseArchiver baseArchiver = this.CreateArchiver();
				baseArchiver.FileName = text2;
				baseArchiver.OpenArchive(FileMode.Create);
				string tempFileName = this.GetTempFileName();
				fileStream = new FileStream(tempFileName, FileMode.Open);
				try
				{
					for (int i = 0; i < this.a0.i.f(); i++)
					{
						if ((this.a0.i.c(i).z() & FileAttributes.Directory) != (FileAttributes)0)
						{
							baseArchiver.a0.i.b(this.a0.i.c(i));
						}
						else
						{
							fileStream.SetLength(0L);
							try
							{
								this.ExtractToStream(this.a0.i.c(i).o(), fileStream);
								baseArchiver.Password = this.Password;
								baseArchiver.compressionMode = this.compressionMode;
								baseArchiver.compressionMethod = this.compressionMethod;
								baseArchiver.AddFromStream(this.a0.i.c(i).o(), fileStream);
								baseArchiver.ChangeFilesAttr(this.a0.i.c(i).o(), this.a0.i.c(i).z());
								baseArchiver.a(this.a0.i.c(i).o(), this.a0.i.c(i).ar());
							}
							catch
							{
							}
						}
					}
				}
				finally
				{
					this.ar = flag;
				}
			}
			finally
			{
				fileStream.Close();
				this.CloseArchive();
				BaseArchiver baseArchiver = null;
				this.ExtractCorruptedFiles = extractCorruptedFiles;
			}
			if (outputFileName == "")
			{
				File.Delete(this.FileName);
				File.Copy(text2, this.FileName, false);
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0000811C File Offset: 0x0000711C
		public virtual void ExtractFiles()
		{
			this.CheckInactive();
			this.CheckInUpdate();
			this.TagFiles();
			this.ProcessTaggedFiles(ProcessOperation.Extract);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00008137 File Offset: 0x00007137
		public void ExtractFiles(string fileMask)
		{
			this.ExtractFiles(fileMask, FileAttributes.ReadOnly | FileAttributes.Hidden | FileAttributes.System | FileAttributes.Directory | FileAttributes.Archive | FileAttributes.Device | FileAttributes.Normal | FileAttributes.Temporary | FileAttributes.SparseFile | FileAttributes.ReparsePoint | FileAttributes.Compressed | FileAttributes.Offline | FileAttributes.NotContentIndexed | FileAttributes.Encrypted, "");
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0000814A File Offset: 0x0000714A
		public void ExtractFiles(string fileMask, FileAttributes searchAttr)
		{
			this.ExtractFiles(fileMask, searchAttr, "");
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00008159 File Offset: 0x00007159
		public virtual void ExtractFiles(string fileMask, FileAttributes searchAttr, string exclusionMask)
		{
			this.CheckInactive();
			this.CheckInUpdate();
			this.TagFiles(fileMask, searchAttr, exclusionMask);
			this.ProcessTaggedFiles(ProcessOperation.Extract);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00008178 File Offset: 0x00007178
		public bool IsValidArchiveFile()
		{
			bool result;
			if (!this.r)
			{
				if (File.Exists(this.t))
				{
					this.compressedStream = new FileStream(this.t, FileMode.Open, FileAccess.Read, FileShare.None);
					try
					{
						this.a0 = this.a(this.compressedStream, false);
						bool flag = this.ar;
						this.ar = false;
						try
						{
							if (this.a0.h())
							{
								result = true;
							}
							else
							{
								try
								{
									this.a0.e();
									result = true;
								}
								catch
								{
									result = false;
								}
							}
						}
						finally
						{
							this.ar = flag;
							this.a0 = null;
						}
						return result;
					}
					finally
					{
						this.compressedStream.Close();
						this.compressedStream = null;
					}
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00008250 File Offset: 0x00007250
		[Browsable(false)]
		public long Size
		{
			get
			{
				return this.GetArchiveSize();
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00008258 File Offset: 0x00007258
		[Browsable(false)]
		public long FileCount
		{
			get
			{
				return (long)this.GetFileCount();
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00008261 File Offset: 0x00007261
		[Browsable(false)]
		public bool Exists
		{
			get
			{
				return this.GetExists();
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00008269 File Offset: 0x00007269
		[Browsable(false)]
		public bool InUpdate
		{
			get
			{
				return this.GetInUpdate();
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00008271 File Offset: 0x00007271
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00008279 File Offset: 0x00007279
		[Browsable(false)]
		public bool Active
		{
			get
			{
				return this.r;
			}
			set
			{
				this.SetActive(value);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00008282 File Offset: 0x00007282
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000828A File Offset: 0x0000728A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string Comment
		{
			get
			{
				return this.GetFileComment();
			}
			set
			{
				this.SetFileComment(value);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00008293 File Offset: 0x00007293
		// (set) Token: 0x060000CB RID: 203 RVA: 0x0000829B File Offset: 0x0000729B
		[Description("Specifies the archive encryption algorithm")]
		public EncryptionAlgorithm EncryptionAlgorithm
		{
			get
			{
				return this.ac;
			}
			set
			{
				this.ac = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000082A4 File Offset: 0x000072A4
		// (set) Token: 0x060000CD RID: 205 RVA: 0x000082AC File Offset: 0x000072AC
		[Description("Specifies whether the corrupted archives can be opened.")]
		public bool OpenCorruptedArchives
		{
			get
			{
				return this.ar;
			}
			set
			{
				this.ar = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000082B5 File Offset: 0x000072B5
		// (set) Token: 0x060000CF RID: 207 RVA: 0x000082BD File Offset: 0x000072BD
		[Description("Specifies whether the partially corrupted files can be extracted from damaged archive.")]
		public bool ExtractCorruptedFiles
		{
			get
			{
				return this.aq;
			}
			set
			{
				this.aq = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000082C6 File Offset: 0x000072C6
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x000082CE File Offset: 0x000072CE
		[Description("Specifies the compression algorithm to use to compress archive items")]
		public CompressionMethod CompressionMethod
		{
			get
			{
				return (CompressionMethod)this.compressionMethod;
			}
			set
			{
				this.compressionMethod = (ushort)value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000082D7 File Offset: 0x000072D7
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000082DF File Offset: 0x000072DF
		[Description("Specifies the compression level used for archive updating (from 0 to 9).")]
		public CompressionLevel CompressionLevel
		{
			get
			{
				return this.compressionLevel;
			}
			set
			{
				this.SetCompressionLevel(value);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000082E8 File Offset: 0x000072E8
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x000082F0 File Offset: 0x000072F0
		[Description("Specifies the compression level used for archive updating.")]
		public byte CompressionMode
		{
			get
			{
				return this.compressionMode;
			}
			set
			{
				this.SetCompressionMode(value);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000082F9 File Offset: 0x000072F9
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00008301 File Offset: 0x00007301
		[Description("Specifies the password for files stored within the archive.")]
		public string Password
		{
			get
			{
				return this.ab;
			}
			set
			{
				this.ab = value;
				if (value != "" && this.ac == EncryptionAlgorithm.None)
				{
					this.ac = EncryptionAlgorithm.PkzipClassic;
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00008326 File Offset: 0x00007326
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x0000832E File Offset: 0x0000732E
		[Description("Specifies the archive file name.")]
		public string FileName
		{
			get
			{
				return this.t;
			}
			set
			{
				this.t = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00008337 File Offset: 0x00007337
		// (set) Token: 0x060000DB RID: 219 RVA: 0x0000833F File Offset: 0x0000733F
		[Description("Specifies the default path for archive operations.")]
		public string BaseDir
		{
			get
			{
				return this.aa;
			}
			set
			{
				this.aa = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00008348 File Offset: 0x00007348
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00008350 File Offset: 0x00007350
		[Description("Specifies a temporary directory to use during archive operations.")]
		public string TempDir
		{
			get
			{
				return this.z;
			}
			set
			{
				this.z = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00008359 File Offset: 0x00007359
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00008361 File Offset: 0x00007361
		[Description("Specifies how the archive file will be stored on disk: as a single file, as multiple files or it will be spanned across removable disks.")]
		public SpanningMode SpanningMode
		{
			get
			{
				return this.ao;
			}
			set
			{
				this.SetSpanningMode(value);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x0000836A File Offset: 0x0000736A
		[Description("Specifies how the archive file will be splitted or spanned.")]
		public SpanningOptions SpanningOptions
		{
			get
			{
				return this.ap;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00008372 File Offset: 0x00007372
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x0000837A File Offset: 0x0000737A
		[Description("Specifies the file name of the executable stub.")]
		public string SFXStub
		{
			get
			{
				return this.ad;
			}
			set
			{
				this.ad = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00008383 File Offset: 0x00007383
		[Description("Specifies the options for archiving operations.")]
		public ArchiverOptions Options
		{
			get
			{
				return this.ae;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x0000838B File Offset: 0x0000738B
		[Description("Specifies files or wildcards for archive operations.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", "System.Drawing.Design.UITypeEditor, System.Drawing")]
		public StringCollection FileMasks
		{
			get
			{
				return this.af;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00008393 File Offset: 0x00007393
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", "System.Drawing.Design.UITypeEditor, System.Drawing")]
		[Description("Specifies files to be excluded from archive operations.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public StringCollection ExclusionMasks
		{
			get
			{
				return this.ag;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000839B File Offset: 0x0000739B
		[Description("Specifies files or wildcards for files that will be stored without compression.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design", "System.Drawing.Design.UITypeEditor, System.Drawing")]
		public StringCollection NoCompressionMasks
		{
			get
			{
				return this.ah;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000083A3 File Offset: 0x000073A3
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x000083AB File Offset: 0x000073AB
		[Description("Indicates if an archive file is stored in memory.")]
		public bool InMemory
		{
			get
			{
				return this.ai;
			}
			set
			{
				this.SetInMemory(value);
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000083B4 File Offset: 0x000073B4
		public IEnumerator GetEnumerator()
		{
			this.a5 = -1;
			return this;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000083C0 File Offset: 0x000073C0
		public object Current
		{
			get
			{
				ArchiveItem result = new ArchiveItem();
				this.a0.i.c(this.a5).a(ref result);
				return result;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000083F1 File Offset: 0x000073F1
		public bool MoveNext()
		{
			if (this.a5 < this.a0.i.j() - 1)
			{
				this.a5++;
				return true;
			}
			return false;
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000841E File Offset: 0x0000741E
		public void Reset()
		{
			this.a5 = 0;
		}

		// Token: 0x04000002 RID: 2
		private const int a = 1000000;

		// Token: 0x04000003 RID: 3
		private BaseArchiver.OnOverallProgressDelegate b;

		// Token: 0x04000004 RID: 4
		private BaseArchiver.OnFileProgressDelegate c;

		// Token: 0x04000005 RID: 5
		private static BaseArchiver.OnConfirmOverwriteDelegate d;

		// Token: 0x04000006 RID: 6
		private BaseArchiver.OnConfirmProcessFileDelegate e;

		// Token: 0x04000007 RID: 7
		private BaseArchiver.OnAfterOpenDelegate f;

		// Token: 0x04000008 RID: 8
		private BaseArchiver.OnPasswordDelegate g;

		// Token: 0x04000009 RID: 9
		private BaseArchiver.OnProcessFileFailureDelegate h;

		// Token: 0x0400000A RID: 10
		private BaseArchiver.OnRequestBlankVolumeDelegate i;

		// Token: 0x0400000B RID: 11
		private static BaseArchiver.OnRequestFirstVolumeDelegate j;

		// Token: 0x0400000C RID: 12
		private BaseArchiver.OnRequestLastVolumeDelegate k;

		// Token: 0x0400000D RID: 13
		private static BaseArchiver.OnRequestMiddleVolumeDelegate l;

		// Token: 0x0400000E RID: 14
		private BaseArchiver.OnDiskFullDelegate m;

		// Token: 0x0400000F RID: 15
		private BaseArchiver.OnProcessVolumeFailureDelegate n;

		// Token: 0x04000010 RID: 16
		private BaseArchiver.OnStoreFileDelegate o;

		// Token: 0x04000011 RID: 17
		private BaseArchiver.OnExtractFileDelegate p;

		// Token: 0x04000012 RID: 18
		internal int q;

		// Token: 0x04000013 RID: 19
		internal bool r;

		// Token: 0x04000014 RID: 20
		internal bool s;

		// Token: 0x04000015 RID: 21
		internal string t = "";

		// Token: 0x04000016 RID: 22
		internal string u;

		// Token: 0x04000017 RID: 23
		internal int v;

		// Token: 0x04000018 RID: 24
		internal FileMode w;

		// Token: 0x04000019 RID: 25
		internal FileAccess x;

		// Token: 0x0400001A RID: 26
		internal FileShare y;

		// Token: 0x0400001B RID: 27
		internal string z;

		// Token: 0x0400001C RID: 28
		internal string aa;

		// Token: 0x0400001D RID: 29
		private string ab;

		// Token: 0x0400001E RID: 30
		private EncryptionAlgorithm ac;

		// Token: 0x0400001F RID: 31
		internal string ad;

		// Token: 0x04000020 RID: 32
		internal ArchiverOptions ae;

		// Token: 0x04000021 RID: 33
		internal StringCollection af;

		// Token: 0x04000022 RID: 34
		internal StringCollection ag;

		// Token: 0x04000023 RID: 35
		internal StringCollection ah;

		// Token: 0x04000024 RID: 36
		internal bool ai;

		// Token: 0x04000025 RID: 37
		internal int aj;

		// Token: 0x04000026 RID: 38
		internal int ak;

		// Token: 0x04000027 RID: 39
		internal bool al;

		// Token: 0x04000028 RID: 40
		internal bool am;

		// Token: 0x04000029 RID: 41
		internal bool an;

		// Token: 0x0400002A RID: 42
		internal SpanningMode ao;

		// Token: 0x0400002B RID: 43
		internal SpanningOptions ap;

		// Token: 0x0400002C RID: 44
		internal bool aq;

		// Token: 0x0400002D RID: 45
		internal bool ar;

		// Token: 0x0400002E RID: 46
		internal long @as;

		// Token: 0x0400002F RID: 47
		internal long at;

		// Token: 0x04000030 RID: 48
		private long au;

		// Token: 0x04000031 RID: 49
		private long av;

		// Token: 0x04000032 RID: 50
		private z aw;

		// Token: 0x04000033 RID: 51
		internal DateTime ax;

		// Token: 0x04000034 RID: 52
		internal DateTime ay;

		// Token: 0x04000035 RID: 53
		internal bool az;

		// Token: 0x04000036 RID: 54
		internal co a0;

		// Token: 0x04000037 RID: 55
		protected internal ushort compressionMethod;

		// Token: 0x04000038 RID: 56
		protected internal byte compressionMode;

		// Token: 0x04000039 RID: 57
		protected internal CompressionLevel compressionLevel;

		// Token: 0x0400003A RID: 58
		protected internal Stream compressedStream;

		// Token: 0x0400003B RID: 59
		private Stream a1;

		// Token: 0x0400003C RID: 60
		private uint a2;

		// Token: 0x0400003D RID: 61
		protected internal Zip64Mode zip64Mode;

		// Token: 0x0400003E RID: 62
		protected internal bool unicodeFilenames;

		// Token: 0x0400003F RID: 63
		protected internal int oemCodePage;

		// Token: 0x04000040 RID: 64
		protected internal bool storeNTFSTimeStamps;

		// Token: 0x04000041 RID: 65
		private byte[] a3 = new byte[1000000];

		// Token: 0x04000042 RID: 66
		private byte[] a4 = new byte[257];

		// Token: 0x04000043 RID: 67
		private int a5;

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x06000127 RID: 295
		public delegate void OnOverallProgressDelegate(object sender, double progress, TimeSpan timeElapsed, TimeSpan timeLeft, ProcessOperation operation, ProgressPhase progressPhase, ref bool cancel);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x0600012B RID: 299
		public delegate void OnFileProgressDelegate(object sender, string fileName, double progress, TimeSpan timeElapsed, TimeSpan timeLeft, ProcessOperation operation, ProgressPhase progressPhase, ref bool cancel);

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x0600012F RID: 303
		public delegate void OnConfirmOverwriteDelegate(object sender, string sourceFileName, ref string destFileName, ref bool confirm);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000133 RID: 307
		public delegate void OnConfirmProcessFileDelegate(object sender, string fileName, ProcessOperation operation, ref bool confirm);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000137 RID: 311
		public delegate void OnAfterOpenDelegate(object sender, string fileName, ProcessOperation operation, bool confirm);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600013B RID: 315
		public delegate void OnPasswordDelegate(object sender, string fileName, ref string newPassword, ref bool skipFile);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600013F RID: 319
		public delegate void OnProcessFileFailureDelegate(object sender, string fileName, ProcessOperation operation, int errorCode, string errorMessage, Exception exception, ref FailureAction action);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000143 RID: 323
		public delegate void OnRequestBlankVolumeDelegate(object sender, int volumeNumber, ref string volumeFileName, ref bool cancel);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000147 RID: 327
		public delegate void OnRequestFirstVolumeDelegate(object sender, ref string volumeFileName, ref bool cancel);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x0600014B RID: 331
		public delegate void OnRequestLastVolumeDelegate(object sender, ref string volumeFileName, ref bool cancel);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600014F RID: 335
		public delegate void OnRequestMiddleVolumeDelegate(object sender, int volumeNumber, ref string volumeFileName, ref bool cancel);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000153 RID: 339
		public delegate void OnDiskFullDelegate(object sender, int volumeNumber, string volumeFileName, ref bool cancel);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000157 RID: 343
		public delegate void OnProcessVolumeFailureDelegate(object sender, ProcessOperation operation, int volumeNumber, string volumeFileName, ref bool cancel);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x0600015B RID: 347
		public delegate void OnStoreFileDelegate(object sender, ref ArchiveItem item);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x0600015F RID: 351
		public delegate void OnExtractFileDelegate(object sender, ref ArchiveItem item);
	}
}
