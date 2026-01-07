using System;
using System.Collections.Generic;
using System.IO;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200003C RID: 60
	internal class XlsFat
	{
		// Token: 0x0600013B RID: 315 RVA: 0x00004E60 File Offset: 0x00003060
		public XlsFat(XlsHeader hdr, List<uint> sectors, int sizeOfSector, bool isMini, XlsRootDirectory rootDir)
		{
			this.m_isMini = isMini;
			this.m_rootDir = rootDir;
			this.m_hdr = hdr;
			this.m_sectors_for_fat = sectors.Count;
			sizeOfSector = hdr.SectorSize;
			uint num = 0U;
			byte[] buffer = new byte[sizeOfSector];
			Stream fileStream = hdr.FileStream;
			using (MemoryStream memoryStream = new MemoryStream(sizeOfSector * this.m_sectors_for_fat))
			{
				lock (fileStream)
				{
					for (int i = 0; i < sectors.Count; i++)
					{
						uint num2 = sectors[i];
						if (num == 0U || num2 - num != 1U)
						{
							fileStream.Seek((long)((ulong)(num2 + 1U) * (ulong)((long)sizeOfSector)), SeekOrigin.Begin);
						}
						num = num2;
						fileStream.Read(buffer, 0, sizeOfSector);
						memoryStream.Write(buffer, 0, sizeOfSector);
					}
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				this.m_sectors = (int)memoryStream.Length / 4;
				this.m_fat = new List<uint>(this.m_sectors);
				for (int j = 0; j < this.m_sectors; j++)
				{
					this.m_fat.Add(binaryReader.ReadUInt32());
				}
				binaryReader.Close();
				memoryStream.Close();
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00004FB4 File Offset: 0x000031B4
		public int SectorsForFat
		{
			get
			{
				return this.m_sectors_for_fat;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004FBC File Offset: 0x000031BC
		public int SectorsCount
		{
			get
			{
				return this.m_sectors;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00004FC4 File Offset: 0x000031C4
		public XlsHeader Header
		{
			get
			{
				return this.m_hdr;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00004FCC File Offset: 0x000031CC
		public uint GetNextSector(uint sector)
		{
			if ((long)this.m_fat.Count <= (long)((ulong)sector))
			{
				throw new ArgumentException("Error reading as FAT table : There's no such sector in FAT.");
			}
			uint num = this.m_fat[(int)sector];
			if (num == 4294967293U || num == 4294967292U)
			{
				throw new InvalidOperationException("Error reading stream from FAT area.");
			}
			return num;
		}

		// Token: 0x04000138 RID: 312
		private readonly List<uint> m_fat;

		// Token: 0x04000139 RID: 313
		private readonly XlsHeader m_hdr;

		// Token: 0x0400013A RID: 314
		private readonly int m_sectors;

		// Token: 0x0400013B RID: 315
		private readonly int m_sectors_for_fat;

		// Token: 0x0400013C RID: 316
		private readonly int m_sectorSize;

		// Token: 0x0400013D RID: 317
		private readonly bool m_isMini;

		// Token: 0x0400013E RID: 318
		private readonly XlsRootDirectory m_rootDir;
	}
}
