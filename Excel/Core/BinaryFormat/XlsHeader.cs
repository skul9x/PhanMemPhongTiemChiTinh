using System;
using System.Collections.Generic;
using System.IO;
using Excel.Exceptions;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200003D RID: 61
	internal class XlsHeader
	{
		// Token: 0x06000140 RID: 320 RVA: 0x00005017 File Offset: 0x00003217
		private XlsHeader(Stream file)
		{
			this.m_bytes = new byte[512];
			this.m_file = file;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00005036 File Offset: 0x00003236
		public ulong Signature
		{
			get
			{
				return BitConverter.ToUInt64(this.m_bytes, 0);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00005044 File Offset: 0x00003244
		public bool IsSignatureValid
		{
			get
			{
				return this.Signature == 16220472316735377360UL;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00005058 File Offset: 0x00003258
		public Guid ClassId
		{
			get
			{
				byte[] array = new byte[16];
				Buffer.BlockCopy(this.m_bytes, 8, array, 0, 16);
				return new Guid(array);
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00005083 File Offset: 0x00003283
		public ushort Version
		{
			get
			{
				return BitConverter.ToUInt16(this.m_bytes, 24);
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00005092 File Offset: 0x00003292
		public ushort DllVersion
		{
			get
			{
				return BitConverter.ToUInt16(this.m_bytes, 26);
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000146 RID: 326 RVA: 0x000050A1 File Offset: 0x000032A1
		public ushort ByteOrder
		{
			get
			{
				return BitConverter.ToUInt16(this.m_bytes, 28);
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000050B0 File Offset: 0x000032B0
		public int SectorSize
		{
			get
			{
				return 1 << (int)BitConverter.ToUInt16(this.m_bytes, 30);
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000050C4 File Offset: 0x000032C4
		public int MiniSectorSize
		{
			get
			{
				return 1 << (int)BitConverter.ToUInt16(this.m_bytes, 32);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000149 RID: 329 RVA: 0x000050D8 File Offset: 0x000032D8
		public int FatSectorCount
		{
			get
			{
				return BitConverter.ToInt32(this.m_bytes, 44);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600014A RID: 330 RVA: 0x000050E7 File Offset: 0x000032E7
		public uint RootDirectoryEntryStart
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 48);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600014B RID: 331 RVA: 0x000050F6 File Offset: 0x000032F6
		public uint TransactionSignature
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 52);
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00005105 File Offset: 0x00003305
		public uint MiniStreamCutoff
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 56);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00005114 File Offset: 0x00003314
		public uint MiniFatFirstSector
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 60);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00005123 File Offset: 0x00003323
		public int MiniFatSectorCount
		{
			get
			{
				return BitConverter.ToInt32(this.m_bytes, 64);
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00005132 File Offset: 0x00003332
		public uint DifFirstSector
		{
			get
			{
				return BitConverter.ToUInt32(this.m_bytes, 68);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00005141 File Offset: 0x00003341
		public int DifSectorCount
		{
			get
			{
				return BitConverter.ToInt32(this.m_bytes, 72);
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00005150 File Offset: 0x00003350
		public Stream FileStream
		{
			get
			{
				return this.m_file;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00005158 File Offset: 0x00003358
		public XlsFat GetMiniFAT(XlsRootDirectory rootDir)
		{
			if (this.m_minifat != null)
			{
				return this.m_minifat;
			}
			if (this.MiniFatSectorCount == 0 || (long)this.MiniSectorSize == (long)((ulong)-2))
			{
				return null;
			}
			int miniSectorSize = this.MiniSectorSize;
			List<uint> list = new List<uint>(this.MiniFatSectorCount);
			uint item = BitConverter.ToUInt32(this.m_bytes, 60);
			list.Add(item);
			this.m_minifat = new XlsFat(this, list, this.MiniSectorSize, true, rootDir);
			return this.m_minifat;
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000051D0 File Offset: 0x000033D0
		public XlsFat FAT
		{
			get
			{
				if (this.m_fat != null)
				{
					return this.m_fat;
				}
				int sectorSize = this.SectorSize;
				List<uint> list = new List<uint>(this.FatSectorCount);
				for (int i = 76; i < sectorSize; i += 4)
				{
					uint num = BitConverter.ToUInt32(this.m_bytes, i);
					if (num == 4294967295U)
					{
						IL_129:
						this.m_fat = new XlsFat(this, list, this.SectorSize, false, null);
						return this.m_fat;
					}
					list.Add(num);
				}
				int j;
				if ((j = this.DifSectorCount) != 0)
				{
					lock (this.m_file)
					{
						uint num2 = this.DifFirstSector;
						byte[] array = new byte[sectorSize];
						uint num3 = 0U;
						while (j > 0)
						{
							list.Capacity += 128;
							if (num3 == 0U || num2 - num3 != 1U)
							{
								this.m_file.Seek((long)((ulong)(num2 + 1U) * (ulong)((long)sectorSize)), SeekOrigin.Begin);
							}
							num3 = num2;
							this.m_file.Read(array, 0, sectorSize);
							uint num;
							for (int k = 0; k < 508; k += 4)
							{
								num = BitConverter.ToUInt32(array, k);
								if (num == 4294967295U)
								{
									goto IL_129;
								}
								list.Add(num);
							}
							num = BitConverter.ToUInt32(array, 508);
							if (num == 4294967295U)
							{
								break;
							}
							if (j-- > 1)
							{
								num2 = num;
							}
							else
							{
								list.Add(num);
							}
						}
					}
					goto IL_129;
				}
				goto IL_129;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00005334 File Offset: 0x00003534
		public static XlsHeader ReadHeader(Stream file)
		{
			XlsHeader xlsHeader = new XlsHeader(file);
			lock (file)
			{
				file.Seek(0L, SeekOrigin.Begin);
				file.Read(xlsHeader.m_bytes, 0, 512);
			}
			if (!xlsHeader.IsSignatureValid)
			{
				throw new HeaderException("Error: Invalid file signature.");
			}
			if (xlsHeader.ByteOrder != 65534)
			{
				throw new FormatException("Error: Invalid byte order specified in header.");
			}
			return xlsHeader;
		}

		// Token: 0x0400013F RID: 319
		private readonly byte[] m_bytes;

		// Token: 0x04000140 RID: 320
		private readonly Stream m_file;

		// Token: 0x04000141 RID: 321
		private XlsFat m_fat;

		// Token: 0x04000142 RID: 322
		private XlsFat m_minifat;
	}
}
