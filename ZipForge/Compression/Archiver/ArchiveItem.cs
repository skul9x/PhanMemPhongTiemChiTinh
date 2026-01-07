using System;
using System.IO;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x02000026 RID: 38
	public class ArchiveItem
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00009242 File Offset: 0x00008242
		public DateTime LastWriteTime
		{
			get
			{
				return this.a();
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000924A File Offset: 0x0000824A
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00009252 File Offset: 0x00008252
		public DateTime FileCreationDateTime
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000925B File Offset: 0x0000825B
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00009263 File Offset: 0x00008263
		public DateTime FileLastAccessDateTime
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000926C File Offset: 0x0000826C
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00009274 File Offset: 0x00008274
		public DateTime FileModificationDateTime
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00009280 File Offset: 0x00008280
		public string FullName
		{
			get
			{
				string str = this.StoredPath;
				if (this.StoredPath != "")
				{
					str += "/";
				}
				return str + this.FileName;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000092C0 File Offset: 0x000082C0
		internal DateTime a()
		{
			uint a_ = (uint)((int)this.b << 16 | (int)this.c);
			return n.a(a_);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600017A RID: 378 RVA: 0x000092E4 File Offset: 0x000082E4
		// (set) Token: 0x0600017B RID: 379 RVA: 0x000092EC File Offset: 0x000082EC
		public EncryptionAlgorithm EncryptionAlgorithm
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000092F8 File Offset: 0x000082F8
		public void Reset()
		{
			this.FileName = "";
			this.SrcFileName = "";
			this.StoredPath = "";
			this.CompressedSize = 0L;
			this.UncompressedSize = 0L;
			this.CompressionRate = 0.0;
			this.Encrypted = false;
			uint num = n.a(DateTime.Now);
			this.b = (ushort)(num >> 16);
			this.c = (ushort)(num & 65535U);
			this.FileModificationDateTime = DateTime.Now;
			this.FileLastAccessDateTime = DateTime.Now;
			this.FileCreationDateTime = DateTime.Now;
			this.CRC = 0U;
			this.ExternalFileAttributes = (FileAttributes)0;
			this.Comment = "";
			this.g = null;
			this.g = new at();
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000093BC File Offset: 0x000083BC
		public ArchiveItem()
		{
			this.Reset();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000093F0 File Offset: 0x000083F0
		internal ArchiveItem(string A_0, string A_1, StorePathMode A_2)
		{
			this.SrcFileName = A_0;
			string text = n.a(A_0, A_1, A_2);
			bool flag = ab.a(A_0);
			if (!flag && !File.Exists(A_0))
			{
				throw b2.a(6, new object[]
				{
					A_0
				});
			}
			this.CompressedSize = 0L;
			if (!flag)
			{
				this.FileName = Path.GetFileName(text);
				this.StoredPath = Path.GetDirectoryName(text).Replace('\\', '/');
				FileInfo fileInfo = new FileInfo(A_0);
				this.UncompressedSize = fileInfo.Length;
				uint num = n.a(fileInfo.LastWriteTime);
				this.b = (ushort)(num >> 16);
				this.c = (ushort)(num & 65535U);
				this.FileModificationDateTime = fileInfo.LastWriteTime;
				this.FileLastAccessDateTime = fileInfo.LastAccessTime;
				this.FileCreationDateTime = fileInfo.CreationTime;
				this.ExternalFileAttributes = fileInfo.Attributes;
			}
			else
			{
				this.FileName = "";
				this.StoredPath = text;
				DirectoryInfo directoryInfo = new DirectoryInfo(A_0);
				this.UncompressedSize = 0L;
				uint num2 = n.a(directoryInfo.LastWriteTime);
				this.b = (ushort)(num2 >> 16);
				this.c = (ushort)(num2 & 65535U);
				this.FileModificationDateTime = directoryInfo.LastWriteTime;
				this.FileLastAccessDateTime = directoryInfo.LastAccessTime;
				this.FileCreationDateTime = directoryInfo.CreationTime;
				this.ExternalFileAttributes = directoryInfo.Attributes;
			}
			this.CRC = uint.MaxValue;
			this.CompressionRate = 0.0;
			this.Encrypted = false;
			this.Comment = "";
			this.g = new at();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000095AA File Offset: 0x000085AA
		public ArchiveItem(string fileName) : this(fileName, "", StorePathMode.RelativePath)
		{
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000095BC File Offset: 0x000085BC
		internal ArchiveItem(z A_0, int A_1)
		{
			string text = A_0.o();
			text = text.Replace('/', '\\');
			if (text[text.Length - 1] == '\\')
			{
				text = text.Substring(0, text.Length - 1);
			}
			this.FileName = Path.GetFileName(A_0.o());
			this.StoredPath = Path.GetDirectoryName(text);
			this.CompressedSize = A_0.aa();
			this.UncompressedSize = A_0.e();
			if (this.UncompressedSize > 0L)
			{
				this.CompressionRate = (double)(1f - (float)this.CompressedSize / (float)this.UncompressedSize) * 100.0;
			}
			else
			{
				this.CompressionRate = 100.0;
			}
			if (this.CompressionRate < 0.0)
			{
				this.CompressionRate = 0.0;
			}
			this.Encrypted = A_0.b(0);
			this.b = A_0.ag();
			this.c = A_0.at();
			this.CRC = A_0.al();
			this.ExternalFileAttributes = A_0.z();
			this.Comment = A_0.ao();
			this.g = new at();
			this.g.a = A_1;
		}

		// Token: 0x040000F7 RID: 247
		public string FileName;

		// Token: 0x040000F8 RID: 248
		public string SrcFileName;

		// Token: 0x040000F9 RID: 249
		public string StoredPath;

		// Token: 0x040000FA RID: 250
		public long CompressedSize;

		// Token: 0x040000FB RID: 251
		public long UncompressedSize;

		// Token: 0x040000FC RID: 252
		public double CompressionRate;

		// Token: 0x040000FD RID: 253
		public bool Encrypted;

		// Token: 0x040000FE RID: 254
		private EncryptionAlgorithm a;

		// Token: 0x040000FF RID: 255
		internal ushort b;

		// Token: 0x04000100 RID: 256
		internal ushort c;

		// Token: 0x04000101 RID: 257
		internal DateTime d = default(DateTime);

		// Token: 0x04000102 RID: 258
		internal DateTime e = default(DateTime);

		// Token: 0x04000103 RID: 259
		internal DateTime f = default(DateTime);

		// Token: 0x04000104 RID: 260
		public uint CRC;

		// Token: 0x04000105 RID: 261
		public FileAttributes ExternalFileAttributes;

		// Token: 0x04000106 RID: 262
		public string Comment;

		// Token: 0x04000107 RID: 263
		internal at g;
	}
}
