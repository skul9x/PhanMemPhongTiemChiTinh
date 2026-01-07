using System;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.TSLV
{
	// Token: 0x02000182 RID: 386
	[CLSCompliant(false)]
	public class TSLVReader
	{
		// Token: 0x060006C7 RID: 1735 RVA: 0x0001A3D4 File Offset: 0x000193D4
		private void DateToYearMonthDay(int date, ref short year, ref short month, ref short day)
		{
			int num = date + 1;
			int num2;
			if ((long)num < 2299161L)
			{
				num2 = num;
			}
			else
			{
				int num3 = (int)(((double)num - 1867216.25) / 36524.25);
				num2 = num + 1 + num3 - num3 / 4;
			}
			int num4 = ((long)num2 > 1721423L) ? (num2 + 1524) : (num2 + 1158);
			int num5 = (int)(((double)num4 - 122.1) / 365.25);
			int num6 = (int)(365.25 * (double)num5);
			int num7 = (int)((double)(num4 - num6) / 30.6001);
			day = (short)(num4 - num6 - (int)(30.6001 * (double)num7));
			month = (short)(((double)num7 < 13.5) ? (num7 - 1) : (num7 - 13));
			year = (short)(((double)month > 2.5) ? (num5 - 4716) : (num5 - 4715));
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001A4CE File Offset: 0x000194CE
		private void TimeToHourMinuteSecond(int time, ref short hour, ref short minute, ref short second)
		{
			hour = (short)(time / 3600);
			minute = (short)(time / 60 % 60);
			second = (short)(time % 60);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001A4ED File Offset: 0x000194ED
		public void InitRead(Stream byteStream)
		{
			this.m_ByteStream = byteStream;
			this.m_ByteStream.Seek(0L, SeekOrigin.Begin);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001A508 File Offset: 0x00019508
		public TSLVHeaderData ReadHeader(ref bool isEnd, bool bSkipToNextRecord)
		{
			isEnd = false;
			TSLVHeaderData tslvheaderData = new TSLVHeaderData(0, 0, 0, 0);
			if (bSkipToNextRecord)
			{
				this.m_LastHdrPos = this.m_ByteStream.Seek(0L, SeekOrigin.Current);
			}
			TSLVHeaderData result;
			if (this.m_nUnreadBytesForCurRec < 0 || this.m_LastHdrPos == this.m_ByteStream.Length)
			{
				isEnd = true;
				result = tslvheaderData;
			}
			else
			{
				if (bSkipToNextRecord)
				{
					this.m_ByteStream.Seek((long)this.m_nUnreadBytesForCurRec, SeekOrigin.Current);
				}
				ushort num = this.ReadUInt16(ref isEnd);
				if (isEnd)
				{
					result = tslvheaderData;
				}
				else
				{
					tslvheaderData.recordType = (short)num;
					int num2 = ((int)tslvheaderData.recordType & 49152) >> 14;
					bool flag = (tslvheaderData.recordType & 8192) != 0;
					bool flag2 = (tslvheaderData.recordType & 1024) != 0;
					if (flag2)
					{
						tslvheaderData.recordType = (short)this.ReadUInt16(ref isEnd);
						tslvheaderData.headerLength += 2;
					}
					else
					{
						tslvheaderData.recordType &= 1023;
					}
					tslvheaderData.headerLength = 2;
					if (flag)
					{
						ushort num3 = this.ReadUInt16(ref isEnd);
						tslvheaderData.schema = (short)num3;
						if (isEnd)
						{
							return tslvheaderData;
						}
						tslvheaderData.headerLength += 2;
					}
					else
					{
						tslvheaderData.schema = 1360;
					}
					tslvheaderData.byteValueLength = 0;
					switch (num2)
					{
					case 0:
						tslvheaderData.byteValueLength = 0;
						break;
					case 1:
					{
						byte byteValueLength = this.ReadByte(ref isEnd);
						if (isEnd)
						{
							return tslvheaderData;
						}
						tslvheaderData.headerLength++;
						tslvheaderData.byteValueLength = (int)byteValueLength;
						break;
					}
					case 2:
					{
						ushort byteValueLength2 = this.ReadUInt16(ref isEnd);
						if (isEnd)
						{
							return tslvheaderData;
						}
						tslvheaderData.headerLength += 2;
						tslvheaderData.byteValueLength = (int)byteValueLength2;
						break;
					}
					case 3:
					{
						uint byteValueLength3 = this.ReadUInt32(ref isEnd);
						if (isEnd)
						{
							return tslvheaderData;
						}
						tslvheaderData.headerLength += 4;
						tslvheaderData.byteValueLength = (int)byteValueLength3;
						break;
					}
					}
					this.m_nUnreadBytesForCurRec = tslvheaderData.byteValueLength;
					result = tslvheaderData;
				}
			}
			return result;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001A768 File Offset: 0x00019768
		public TSLVHeaderData ReadNestedHeader(ref bool isEnd)
		{
			isEnd = false;
			return this.ReadHeader(ref isEnd, false);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001A788 File Offset: 0x00019788
		public Metafile ReadMetafile(ref bool isEnd)
		{
			if (isEnd)
			{
			}
			long num = this.m_ByteStream.Seek(0L, SeekOrigin.Current);
			Metafile result = new Metafile(this.m_ByteStream);
			long num2 = this.m_ByteStream.Seek(0L, SeekOrigin.Current);
			int num3 = (int)(num2 - num);
			this.m_nUnreadBytesForCurRec -= num3;
			return result;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001A7E8 File Offset: 0x000197E8
		public int UnreadBytesForCurRec()
		{
			return this.m_nUnreadBytesForCurRec;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001A800 File Offset: 0x00019800
		public void StartRecord(short recordType, short schema)
		{
			if (recordType == 0)
			{
			}
			if (schema == 0)
			{
			}
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001A828 File Offset: 0x00019828
		public void EndRecord()
		{
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001A82C File Offset: 0x0001982C
		public long GetLength()
		{
			return this.m_ByteStream.Length;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001A849 File Offset: 0x00019849
		public void Close()
		{
			this.m_ByteStream.Close();
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001A858 File Offset: 0x00019858
		public void Reset()
		{
			this.m_ByteStream.Seek(0L, SeekOrigin.Begin);
			this.m_nUnreadBytesForCurRec = 0;
			this.m_LastHdrPos = 0L;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001A87C File Offset: 0x0001987C
		public long Seek(long byteLength)
		{
			long result = this.m_ByteStream.Seek(byteLength, SeekOrigin.Current);
			this.m_nUnreadBytesForCurRec = 0;
			this.m_LastHdrPos = 0L;
			return result;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001A8AC File Offset: 0x000198AC
		public byte[] ReadBlock(int blockSize, ref bool isEnd)
		{
			isEnd = false;
			byte[] array = new byte[blockSize];
			try
			{
				int num = this.m_ByteStream.Read(array, 0, blockSize);
				if (blockSize > num)
				{
					isEnd = true;
				}
				this.m_nUnreadBytesForCurRec -= blockSize;
			}
			catch
			{
				isEnd = true;
			}
			return array;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001A914 File Offset: 0x00019914
		public DateTime ReadDate(ref bool isEnd)
		{
			isEnd = false;
			short year = 0;
			short month = 0;
			short day = 0;
			try
			{
				int date = this.ReadInt32(ref isEnd);
				if (!isEnd)
				{
					this.DateToYearMonthDay(date, ref year, ref month, ref day);
				}
			}
			catch
			{
				isEnd = true;
			}
			return new DateTime((int)year, (int)month, (int)day);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001A978 File Offset: 0x00019978
		public DateTime ReadTime(ref bool isEnd)
		{
			isEnd = false;
			short hour = 0;
			short minute = 0;
			short second = 0;
			try
			{
				int time = this.ReadInt32(ref isEnd);
				if (!isEnd)
				{
					this.TimeToHourMinuteSecond(time, ref hour, ref minute, ref second);
				}
			}
			catch
			{
				isEnd = true;
			}
			return new DateTime(0, 0, 0, (int)hour, (int)minute, (int)second);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001A9E0 File Offset: 0x000199E0
		public DateTime ReadDateTime(ref bool isEnd)
		{
			isEnd = false;
			short year = 0;
			short month = 0;
			short day = 0;
			short hour = 0;
			short minute = 0;
			short second = 0;
			try
			{
				int time = 0;
				int date = this.ReadInt32(ref isEnd);
				if (!isEnd)
				{
					time = this.ReadInt32(ref isEnd);
				}
				if (!isEnd)
				{
					this.DateToYearMonthDay(date, ref year, ref month, ref day);
					this.TimeToHourMinuteSecond(time, ref hour, ref minute, ref second);
				}
			}
			catch
			{
				isEnd = true;
			}
			return new DateTime((int)year, (int)month, (int)day, (int)hour, (int)minute, (int)second);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0001AA78 File Offset: 0x00019A78
		public int ReadTwip(ref bool isEnd)
		{
			return this.Read16_32(ref isEnd);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001AA94 File Offset: 0x00019A94
		public TwipPoint ReadTwipPoint(ref bool isEnd)
		{
			isEnd = false;
			int xCor = 0;
			int yCor = 0;
			try
			{
				xCor = this.ReadTwip(ref isEnd);
				if (!isEnd)
				{
					yCor = this.ReadTwip(ref isEnd);
				}
			}
			catch
			{
				isEnd = true;
			}
			return new TwipPoint(xCor, yCor);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001AAE8 File Offset: 0x00019AE8
		public TwipRect ReadTwipRect(ref bool isEnd)
		{
			isEnd = false;
			int l = 0;
			int t = 0;
			int r = 0;
			int b = 0;
			try
			{
				l = this.ReadTwip(ref isEnd);
				if (!isEnd)
				{
					t = this.ReadTwip(ref isEnd);
					if (!isEnd)
					{
						r = this.ReadTwip(ref isEnd);
						if (!isEnd)
						{
							b = this.ReadTwip(ref isEnd);
						}
					}
				}
			}
			catch
			{
				isEnd = true;
			}
			return new TwipRect(l, t, r, b);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001AB6C File Offset: 0x00019B6C
		public TwipSize ReadTwipSize(ref bool isEnd)
		{
			isEnd = false;
			int width = 0;
			int height = 0;
			try
			{
				width = this.ReadTwip(ref isEnd);
				if (!isEnd)
				{
					height = this.ReadTwip(ref isEnd);
				}
			}
			catch
			{
				isEnd = true;
			}
			return new TwipSize(width, height);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001ABC0 File Offset: 0x00019BC0
		public int ReadEnum(ref bool isEnd)
		{
			return (int)this.Read8_16(ref isEnd);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001ABDC File Offset: 0x00019BDC
		public double ReadDouble(ref bool isEnd)
		{
			isEnd = false;
			double result = 0.0;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 8);
				this.swapByte(ref this.m_bytes[0], ref this.m_bytes[7]);
				this.swapByte(ref this.m_bytes[1], ref this.m_bytes[6]);
				this.swapByte(ref this.m_bytes[2], ref this.m_bytes[5]);
				this.swapByte(ref this.m_bytes[3], ref this.m_bytes[4]);
				result = BitConverter.ToDouble(this.m_bytes, 0);
				this.m_nUnreadBytesForCurRec -= 8;
			}
			catch
			{
				isEnd = true;
			}
			return result;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0001ACC4 File Offset: 0x00019CC4
		public string ReadString(ref bool isEnd)
		{
			isEnd = false;
			byte b = this.ReadByte(ref isEnd);
			string result;
			if (isEnd)
			{
				result = null;
			}
			else if (b == 0)
			{
				result = "";
			}
			else
			{
				int num = 0;
				while (b != 0)
				{
					num++;
					b = this.ReadByte(ref isEnd);
					if (isEnd)
					{
						return null;
					}
					this.m_nUnreadBytesForCurRec++;
				}
				this.m_nUnreadBytesForCurRec++;
				int num2 = -(num + 1);
				this.m_ByteStream.Seek((long)num2, SeekOrigin.Current);
				byte[] bytes = this.ReadBlock(num, ref isEnd);
				if (isEnd)
				{
					result = null;
				}
				else
				{
					this.ReadByte(ref isEnd);
					if (isEnd)
					{
						result = null;
					}
					else
					{
						UTF8Encoding utf8Encoding = new UTF8Encoding();
						result = utf8Encoding.GetString(bytes);
					}
				}
			}
			return result;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001ADB4 File Offset: 0x00019DB4
		public byte ReadByte(ref bool isEnd)
		{
			isEnd = false;
			byte result = 0;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 1);
				result = this.m_bytes[0];
				this.m_nUnreadBytesForCurRec--;
			}
			catch
			{
				isEnd = true;
			}
			return result;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001AE14 File Offset: 0x00019E14
		public short ReadInt16(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 2);
				this.swapByte(ref this.m_bytes[0], ref this.m_bytes[1]);
				short result = BitConverter.ToInt16(this.m_bytes, 0);
				this.m_nUnreadBytesForCurRec -= 2;
				return result;
			}
			catch
			{
				isEnd = true;
			}
			return 0;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001AE98 File Offset: 0x00019E98
		public int ReadInt32(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 4);
				this.swapByte(ref this.m_bytes[0], ref this.m_bytes[3]);
				this.swapByte(ref this.m_bytes[1], ref this.m_bytes[2]);
				int result = BitConverter.ToInt32(this.m_bytes, 0);
				this.m_nUnreadBytesForCurRec -= 4;
				return result;
			}
			catch
			{
				isEnd = true;
			}
			return 0;
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0001AF3C File Offset: 0x00019F3C
		public long ReadInt64(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 8);
				this.swapByte(ref this.m_bytes[0], ref this.m_bytes[7]);
				this.swapByte(ref this.m_bytes[1], ref this.m_bytes[6]);
				this.swapByte(ref this.m_bytes[2], ref this.m_bytes[5]);
				this.swapByte(ref this.m_bytes[3], ref this.m_bytes[4]);
				long result = BitConverter.ToInt64(this.m_bytes, 0);
				this.m_nUnreadBytesForCurRec -= 8;
				return result;
			}
			catch
			{
				isEnd = true;
			}
			return 0L;
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0001B020 File Offset: 0x0001A020
		private void swapByte(ref byte b0, ref byte b1)
		{
			byte b2 = b1;
			b1 = b0;
			b0 = b2;
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0001B038 File Offset: 0x0001A038
		public ushort ReadUInt16(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 2);
				this.swapByte(ref this.m_bytes[0], ref this.m_bytes[1]);
				ushort result = BitConverter.ToUInt16(this.m_bytes, 0);
				this.m_nUnreadBytesForCurRec -= 2;
				return result;
			}
			catch
			{
				isEnd = true;
			}
			return 0;
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001B0BC File Offset: 0x0001A0BC
		public uint ReadUInt32(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 4);
				this.swapByte(ref this.m_bytes[0], ref this.m_bytes[3]);
				this.swapByte(ref this.m_bytes[1], ref this.m_bytes[2]);
				uint result = BitConverter.ToUInt32(this.m_bytes, 0);
				this.m_nUnreadBytesForCurRec -= 4;
				return result;
			}
			catch
			{
				isEnd = true;
			}
			return 0U;
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001B160 File Offset: 0x0001A160
		public ulong ReadUInt64(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				this.m_ByteStream.Read(this.m_bytes, 0, 8);
				this.swapByte(ref this.m_bytes[0], ref this.m_bytes[7]);
				this.swapByte(ref this.m_bytes[1], ref this.m_bytes[6]);
				this.swapByte(ref this.m_bytes[2], ref this.m_bytes[5]);
				this.swapByte(ref this.m_bytes[3], ref this.m_bytes[4]);
				ulong result = BitConverter.ToUInt64(this.m_bytes, 0);
				this.m_nUnreadBytesForCurRec -= 8;
				return result;
			}
			catch
			{
				isEnd = true;
			}
			return 0UL;
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001B244 File Offset: 0x0001A244
		public short Read8_16(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				int num = (int)this.ReadByte(ref isEnd);
				if (isEnd)
				{
					return 0;
				}
				if ((num & 128) != 0)
				{
					num = ((num & 127) << 8) + (int)this.ReadByte(ref isEnd);
				}
				return (short)num;
			}
			catch
			{
				isEnd = true;
			}
			return 0;
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0001B2AC File Offset: 0x0001A2AC
		public int Read16_32(ref bool isEnd)
		{
			isEnd = false;
			try
			{
				int num = (int)this.ReadUInt16(ref isEnd);
				if (isEnd)
				{
					return 0;
				}
				if ((num & 32768) != 0)
				{
					num = ((num & 32767) << 16) + (int)this.ReadUInt16(ref isEnd);
				}
				return num;
			}
			catch
			{
				isEnd = true;
			}
			return 0;
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001B318 File Offset: 0x0001A318
		public void Write16_8(ref bool isEnd)
		{
			if (isEnd)
			{
			}
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0001B334 File Offset: 0x0001A334
		public void Write32_16(ref bool isEnd)
		{
			if (isEnd)
			{
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001B34D File Offset: 0x0001A34D
		public void InitWrite()
		{
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001B350 File Offset: 0x0001A350
		public void WriteByte(byte aVal)
		{
			if (aVal == 0)
			{
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001B36C File Offset: 0x0001A36C
		public void WriteBlock(byte[] aBuf, int ulLength)
		{
			if (aBuf == null)
			{
			}
			if (ulLength == 0)
			{
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001B394 File Offset: 0x0001A394
		public void WriteChar(char aVal)
		{
			if (aVal == '0')
			{
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001B3B0 File Offset: 0x0001A3B0
		public void WriteDouble(double aVal)
		{
			if (aVal == 0.0)
			{
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001B3D4 File Offset: 0x0001A3D4
		public void WriteInt16(short aVal)
		{
			if (aVal == 0)
			{
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0001B3F0 File Offset: 0x0001A3F0
		public void WriteInt32(int aVal)
		{
			if (aVal == 0)
			{
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0001B40C File Offset: 0x0001A40C
		public void WriteInt64(long aVal)
		{
			if (aVal == 0L)
			{
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001B428 File Offset: 0x0001A428
		public void WriteUInt16(ushort aVal)
		{
			if (aVal == 0)
			{
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001B444 File Offset: 0x0001A444
		public void WriteUInt32(uint aVal)
		{
			if (aVal == 0U)
			{
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001B460 File Offset: 0x0001A460
		public void WriteUInt64(ulong aVal)
		{
			if (aVal == 0UL)
			{
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001B47C File Offset: 0x0001A47C
		public void WriteEnum(int aVal)
		{
			if (aVal == 0)
			{
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001B498 File Offset: 0x0001A498
		public void WriteString(string aVal)
		{
			if (aVal == null)
			{
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001B4B4 File Offset: 0x0001A4B4
		public void WriteDate(DateTime aDate)
		{
			if (aDate.GetHashCode() == 0)
			{
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001B4DC File Offset: 0x0001A4DC
		public void WriteTime(DateTime aDate)
		{
			if (aDate.GetHashCode() == 0)
			{
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001B504 File Offset: 0x0001A504
		public void WriteDateTime(DateTime aDate)
		{
			if (aDate.GetHashCode() == 0)
			{
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001B52C File Offset: 0x0001A52C
		public void WriteTwip(int aVal)
		{
			if (aVal == 0)
			{
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0001B548 File Offset: 0x0001A548
		public void WriteTwipSize(TwipSize aSize)
		{
			if (aSize.GetHashCode() == 0)
			{
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001B570 File Offset: 0x0001A570
		public void WriteTwipPoint(TwipPoint aPoint)
		{
			if (aPoint.GetHashCode() == 0)
			{
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001B598 File Offset: 0x0001A598
		public void WriteTwipRect(TwipRect aRect)
		{
			if (aRect.GetHashCode() == 0)
			{
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0001B5C0 File Offset: 0x0001A5C0
		public Array GetWriteBuffer(ref int pcActual)
		{
			if (pcActual == 0)
			{
			}
			return null;
		}

		// Token: 0x04000F95 RID: 3989
		private Stream m_ByteStream = null;

		// Token: 0x04000F96 RID: 3990
		private int m_nUnreadBytesForCurRec = 0;

		// Token: 0x04000F97 RID: 3991
		private long m_LastHdrPos = 0L;

		// Token: 0x04000F98 RID: 3992
		private byte[] m_bytes = new byte[8];
	}
}
