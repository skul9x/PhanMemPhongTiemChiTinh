using System;
using System.IO;
using System.Text;
using \u008C\u0083\u0002;

namespace \u0080\u0083\u0002
{
	// Token: 0x020000B1 RID: 177
	internal class \u0081\u0083\u0002
	{
		// Token: 0x060006FC RID: 1788 RVA: 0x0003709C File Offset: 0x0003389C
		internal \u0081\u0083\u0002(\u0083\u0083\u0002 owner)
		{
			this.\u0005 = owner;
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x000370AC File Offset: 0x000338AC
		public string FileName
		{
			get
			{
				return this.\u001B;
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x000370B4 File Offset: 0x000338B4
		public int SizeUncompressed
		{
			get
			{
				return this.\u0013;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x000370BC File Offset: 0x000338BC
		public int SizeCompressed
		{
			get
			{
				return this.\u0012;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000370C4 File Offset: 0x000338C4
		public int CRC32
		{
			get
			{
				return this.\u0011;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x000370CC File Offset: 0x000338CC
		public DateTime Date
		{
			get
			{
				return \u0081\u0083\u0002.\u009C\u0092\u0002((int)this.\u0010, (int)this.\u000F);
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x000370E0 File Offset: 0x000338E0
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x000370E8 File Offset: 0x000338E8
		public string Comment
		{
			get
			{
				return this.\u001D;
			}
			set
			{
				this.\u0005.\u001A\u0093\u0002(this.FileName, value);
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000370FC File Offset: 0x000338FC
		public FileAttributes Attributes
		{
			get
			{
				return (FileAttributes)this.\u0019;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x00037104 File Offset: 0x00033904
		public bool IsEncrypted
		{
			get
			{
				return (this.\u0008 & 1) != 0;
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00037114 File Offset: 0x00033914
		public bool \u0093\u0092\u0002()
		{
			long num = 0L;
			Stream stream = null;
			try
			{
				stream = this.\u0095\u0092\u0002();
				\u008E\u0083\u0002 u008E_u0083_u = new \u008E\u0083\u0002();
				int i = this.\u0013;
				byte[] array = new byte[32768];
				while (i > 0)
				{
					int count = Math.Min(array.Length, i);
					int num2 = stream.Read(array, 0, count);
					if (num2 == 0)
					{
						break;
					}
					i -= num2;
					num = u008E_u0083_u.\u0092\u0093\u0002(num, array, 0, num2);
				}
			}
			catch
			{
				num = (long)(this.\u0011 + 1);
				throw;
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
			return (int)num == this.\u0011;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x000371BC File Offset: 0x000339BC
		public bool \u0094\u0092\u0002()
		{
			return this.\u0005.\u0094\u0092\u0002(this);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x000371CC File Offset: 0x000339CC
		public Stream \u0095\u0092\u0002()
		{
			return this.\u0005.\u0095\u0092\u0002(this);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x000371DC File Offset: 0x000339DC
		internal bool \u0096\u0092\u0002(Stream fs)
		{
			fs.Position = (long)((ulong)(this.\u0005.\u0011 + this.\u001A));
			BinaryReader binaryReader = new BinaryReader(fs);
			byte[] array = binaryReader.ReadBytes(\u0081\u0083\u0002.\u0004.Length);
			if (array.Length != \u0081\u0083\u0002.\u0004.Length || !\u0083\u0083\u0002.\u001B\u0093\u0002(array, \u0081\u0083\u0002.\u0004, 0))
			{
				return false;
			}
			this.\u0007 = binaryReader.ReadInt16();
			this.\u0008 = binaryReader.ReadInt16();
			this.\u000E = binaryReader.ReadInt16();
			this.\u000F = binaryReader.ReadInt16();
			this.\u0010 = binaryReader.ReadInt16();
			int num = binaryReader.ReadInt32();
			int num2 = binaryReader.ReadInt32();
			int num3 = binaryReader.ReadInt32();
			this.\u0014 = binaryReader.ReadInt16();
			this.\u0015 = binaryReader.ReadInt16();
			if (!this.HasDataDescriptor && num != 0 && num2 > 0 && num3 > 0)
			{
				this.\u0011 = num;
				this.\u0012 = num2;
				this.\u0013 = num3;
			}
			return true;
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x000372C8 File Offset: 0x00033AC8
		internal bool \u0097\u0092\u0002(Stream fs)
		{
			Encoding encoding = \u0084\u0083\u0002.Encoding;
			BinaryReader binaryReader = new BinaryReader(fs);
			byte[] array = binaryReader.ReadBytes(\u0081\u0083\u0002.\u0003.Length);
			if (array.Length != \u0081\u0083\u0002.\u0003.Length || !\u0083\u0083\u0002.\u001B\u0093\u0002(array, \u0081\u0083\u0002.\u0003, 0))
			{
				return false;
			}
			this.\u0006 = binaryReader.ReadInt16();
			this.\u0007 = binaryReader.ReadInt16();
			this.\u0008 = binaryReader.ReadInt16();
			this.\u000E = binaryReader.ReadInt16();
			this.\u000F = binaryReader.ReadInt16();
			this.\u0010 = binaryReader.ReadInt16();
			this.\u0011 = binaryReader.ReadInt32();
			this.\u0012 = binaryReader.ReadInt32();
			this.\u0013 = binaryReader.ReadInt32();
			this.\u0014 = binaryReader.ReadInt16();
			this.\u0015 = binaryReader.ReadInt16();
			this.\u0016 = binaryReader.ReadInt16();
			this.\u0017 = binaryReader.ReadInt16();
			this.\u0018 = binaryReader.ReadInt16();
			this.\u0019 = binaryReader.ReadInt32();
			this.\u001A = (uint)binaryReader.ReadInt32();
			byte[] array2 = binaryReader.ReadBytes((int)this.\u0014);
			if (array2.Length != (int)this.\u0014)
			{
				string msg = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file is corrupted (wrong entry name size).");
				throw new \u0086\u0083\u0002(msg, this.FileName);
			}
			this.\u001B = encoding.GetString(array2, 0, array2.Length);
			this.\u001C = null;
			if (this.\u0015 > 0)
			{
				this.\u001C = binaryReader.ReadBytes((int)this.\u0015);
			}
			this.\u001D = string.Empty;
			if (this.\u0016 > 0)
			{
				array2 = binaryReader.ReadBytes((int)this.\u0016);
				if (array2.Length != (int)this.\u0016)
				{
					string msg2 = \u0088\u0004\u0002.\u0086\u0005\u0002("Zip file is corrupted (wrong entry comment size).");
					throw new \u0086\u0083\u0002(msg2, this.FileName);
				}
				this.\u001D = encoding.GetString(array2, 0, array2.Length);
			}
			return true;
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0003748C File Offset: 0x00033C8C
		internal int \u0098\u0092\u0002(Stream fs)
		{
			Encoding encoding = \u0084\u0083\u0002.Encoding;
			byte[] bytes = encoding.GetBytes(this.\u001B);
			byte[] bytes2 = encoding.GetBytes(this.\u001D);
			this.\u0014 = (short)bytes.Length;
			this.\u0016 = (short)bytes2.Length;
			BinaryWriter binaryWriter = new BinaryWriter(fs);
			binaryWriter.Write(\u0081\u0083\u0002.\u0003);
			binaryWriter.Write(this.\u0006);
			binaryWriter.Write(this.\u0007);
			binaryWriter.Write(this.\u0008);
			binaryWriter.Write(this.\u000E);
			binaryWriter.Write(this.\u000F);
			binaryWriter.Write(this.\u0010);
			binaryWriter.Write(this.\u0011);
			binaryWriter.Write(this.\u0012);
			binaryWriter.Write(this.\u0013);
			binaryWriter.Write(this.\u0014);
			binaryWriter.Write(this.\u0015);
			binaryWriter.Write(this.\u0016);
			binaryWriter.Write(this.\u0017);
			binaryWriter.Write(this.\u0018);
			binaryWriter.Write(this.\u0019);
			binaryWriter.Write(this.\u001A);
			binaryWriter.Write(bytes);
			if (this.\u0015 > 0)
			{
				binaryWriter.Write(this.\u001C);
			}
			binaryWriter.Write(bytes2);
			return (int)(46 + this.\u0014 + this.\u0015 + this.\u0016);
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x000375DC File Offset: 0x00033DDC
		internal int \u0099\u0092\u0002(Stream fs)
		{
			Encoding encoding = \u0084\u0083\u0002.Encoding;
			byte[] bytes = encoding.GetBytes(this.\u001B);
			this.\u0014 = (short)bytes.Length;
			BinaryWriter binaryWriter = new BinaryWriter(fs);
			binaryWriter.Write(\u0081\u0083\u0002.\u0004);
			binaryWriter.Write(this.\u0007);
			binaryWriter.Write(this.\u0008);
			binaryWriter.Write(this.\u000E);
			binaryWriter.Write(this.\u000F);
			binaryWriter.Write(this.\u0010);
			binaryWriter.Write(this.\u0011);
			binaryWriter.Write(this.\u0012);
			binaryWriter.Write(this.\u0013);
			binaryWriter.Write(this.\u0014);
			binaryWriter.Write(this.\u0015);
			binaryWriter.Write(bytes);
			if (this.\u0015 > 0)
			{
				binaryWriter.Write(this.\u001C);
			}
			return (int)(30 + this.\u0014 + this.\u0015);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000376BC File Offset: 0x00033EBC
		internal void \u009A\u0092\u0002(string fileName, string entryName)
		{
			entryName = \u0081\u0083\u0002.\u009F\u0092\u0002(entryName);
			this.\u001B = entryName;
			this.\u0014 = (short)this.\u001B.Length;
			this.\u001D = string.Empty;
			this.\u0016 = 0;
			this.\u000E = 8;
			this.\u0006 = 20;
			this.\u0007 = 20;
			this.\u009E\u0092\u0002();
			if (fileName != null && (File.Exists(fileName) || Directory.Exists(fileName)))
			{
				this.\u009D\u0092\u0002(File.GetLastWriteTime(fileName));
				FileInfo fileInfo = new FileInfo(fileName);
				this.\u0019 = (int)fileInfo.Attributes;
				return;
			}
			this.\u009D\u0092\u0002(DateTime.Now);
			this.\u0019 = 32;
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x00037760 File Offset: 0x00033F60
		internal bool HasDataDescriptor
		{
			get
			{
				return (this.\u0008 & 8) != 0;
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00037770 File Offset: 0x00033F70
		private static DateTime \u009C\u0092\u0002(int wDosDate, int wDosTime)
		{
			ushort num = (ushort)wDosTime;
			ushort num2 = (ushort)wDosDate;
			int second = (int)(num & 31) << 1;
			int minute = num >> 5 & 63;
			int hour = num >> 11 & 31;
			int num3 = (int)(num2 & 31);
			int num4 = num2 >> 5 & 15;
			int year = (num2 >> 9 & 127) + 1980;
			DateTime result = DateTime.MinValue;
			if (num4 > 0 && num3 > 0)
			{
				try
				{
					result = new DateTime(year, num4, num3, hour, minute, second);
				}
				catch
				{
				}
			}
			return result;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000377F0 File Offset: 0x00033FF0
		private void \u009D\u0092\u0002(DateTime time)
		{
			int num = Math.Max(time.Year - 1980, 0);
			this.\u0010 = (short)(time.Day + (time.Month << 5) + (num << 9));
			this.\u000F = (short)((time.Second >> 1) + (time.Minute << 5) + (time.Hour << 11));
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00037854 File Offset: 0x00034054
		private void \u009E\u0092\u0002()
		{
			this.\u0008 = 0;
			\u0088\u0083\u0002 u0088_u0083_u = this.\u0005.CompressionLevel;
			switch (u0088_u0083_u)
			{
			case \u0088\u0083\u0002.\u0001:
				this.\u0008 = 6;
				break;
			case \u0088\u0083\u0002.\u0002:
				this.\u0008 = 4;
				break;
			default:
				if (u0088_u0083_u == \u0088\u0083\u0002.\u0003)
				{
					this.\u0008 = 2;
				}
				break;
			}
			bool flag = this.\u0005.Password.Length > 0;
			if (flag)
			{
				this.\u0008 = (short)((ushort)this.\u0008 | 9);
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000378C8 File Offset: 0x000340C8
		private static string \u009F\u0092\u0002(string str)
		{
			str = str.Replace(Path.DirectorySeparatorChar, '/');
			return str.Replace(Path.AltDirectorySeparatorChar, '/');
		}

		// Token: 0x04000654 RID: 1620
		internal const int \u0001 = 46;

		// Token: 0x04000655 RID: 1621
		internal const int \u0002 = 30;

		// Token: 0x04000656 RID: 1622
		internal static byte[] \u0003 = new byte[]
		{
			80,
			75,
			1,
			2
		};

		// Token: 0x04000657 RID: 1623
		internal static byte[] \u0004 = new byte[]
		{
			80,
			75,
			3,
			4
		};

		// Token: 0x04000658 RID: 1624
		internal \u0083\u0083\u0002 \u0005;

		// Token: 0x04000659 RID: 1625
		internal short \u0006;

		// Token: 0x0400065A RID: 1626
		internal short \u0007;

		// Token: 0x0400065B RID: 1627
		internal short \u0008;

		// Token: 0x0400065C RID: 1628
		internal short \u000E;

		// Token: 0x0400065D RID: 1629
		internal short \u000F;

		// Token: 0x0400065E RID: 1630
		internal short \u0010;

		// Token: 0x0400065F RID: 1631
		internal int \u0011;

		// Token: 0x04000660 RID: 1632
		internal int \u0012;

		// Token: 0x04000661 RID: 1633
		internal int \u0013;

		// Token: 0x04000662 RID: 1634
		internal short \u0014;

		// Token: 0x04000663 RID: 1635
		internal short \u0015;

		// Token: 0x04000664 RID: 1636
		internal short \u0016;

		// Token: 0x04000665 RID: 1637
		internal short \u0017;

		// Token: 0x04000666 RID: 1638
		internal short \u0018;

		// Token: 0x04000667 RID: 1639
		internal int \u0019;

		// Token: 0x04000668 RID: 1640
		internal uint \u001A;

		// Token: 0x04000669 RID: 1641
		internal string \u001B;

		// Token: 0x0400066A RID: 1642
		internal byte[] \u001C;

		// Token: 0x0400066B RID: 1643
		internal string \u001D;
	}
}
