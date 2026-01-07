using System;
using System.IO;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000023 RID: 35
	internal class XlsStream
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00003200 File Offset: 0x00001400
		public XlsStream(XlsHeader hdr, uint startSector, bool isMini, XlsRootDirectory rootDir)
		{
			this.m_fileStream = hdr.FileStream;
			this.m_fat = hdr.FAT;
			this.m_hdr = hdr;
			this.m_startSector = startSector;
			this.m_isMini = isMini;
			this.m_rootDir = rootDir;
			this.CalculateMiniFat(rootDir);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003250 File Offset: 0x00001450
		public void CalculateMiniFat(XlsRootDirectory rootDir)
		{
			this.m_minifat = this.m_hdr.GetMiniFAT(rootDir);
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003264 File Offset: 0x00001464
		public uint BaseOffset
		{
			get
			{
				return (uint)((ulong)(this.m_startSector + 1U) * (ulong)((long)this.m_hdr.SectorSize));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000077 RID: 119 RVA: 0x0000327D File Offset: 0x0000147D
		public uint BaseSector
		{
			get
			{
				return this.m_startSector;
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003288 File Offset: 0x00001488
		public byte[] ReadStream()
		{
			uint num = this.m_startSector;
			uint num2 = 0U;
			int num3 = this.m_isMini ? this.m_hdr.MiniSectorSize : this.m_hdr.SectorSize;
			XlsFat xlsFat = this.m_isMini ? this.m_minifat : this.m_fat;
			long num4 = 0L;
			if (this.m_isMini && this.m_rootDir != null)
			{
				num4 = (long)((ulong)(this.m_rootDir.RootEntry.StreamFirstSector + 1U) * (ulong)((long)this.m_hdr.SectorSize));
			}
			byte[] buffer = new byte[num3];
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream(num3 * 8))
			{
				lock (this.m_fileStream)
				{
					for (;;)
					{
						if (num2 == 0U || num - num2 != 1U)
						{
							uint num5 = this.m_isMini ? num : (num + 1U);
							this.m_fileStream.Seek((long)((ulong)num5 * (ulong)((long)num3) + (ulong)num4), SeekOrigin.Begin);
						}
						if (num2 != 0U && num2 == num)
						{
							break;
						}
						num2 = num;
						this.m_fileStream.Read(buffer, 0, num3);
						memoryStream.Write(buffer, 0, num3);
						num = xlsFat.GetNextSector(num);
						if (num == 0U)
						{
							goto Block_12;
						}
						if (num == 4294967294U)
						{
							goto Block_13;
						}
					}
					throw new InvalidOperationException("The excel file may be corrupt. We appear to be stuck");
					Block_12:
					throw new InvalidOperationException("Next sector cannot be 0. Possibly corrupt excel file");
					Block_13:;
				}
				result = memoryStream.ToArray();
			}
			return result;
		}

		// Token: 0x040000B8 RID: 184
		protected XlsFat m_fat;

		// Token: 0x040000B9 RID: 185
		protected XlsFat m_minifat;

		// Token: 0x040000BA RID: 186
		protected Stream m_fileStream;

		// Token: 0x040000BB RID: 187
		protected XlsHeader m_hdr;

		// Token: 0x040000BC RID: 188
		protected uint m_startSector;

		// Token: 0x040000BD RID: 189
		protected bool m_isMini;

		// Token: 0x040000BE RID: 190
		protected XlsRootDirectory m_rootDir;
	}
}
