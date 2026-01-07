using System;
using System.Data;
using System.Globalization;
using MySql.Data.Common;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000030 RID: 48
	public struct MySqlDateTime : IMySqlValue, IConvertible, IComparable
	{
		// Token: 0x06000267 RID: 615 RVA: 0x00011EFD File Offset: 0x00010EFD
		public MySqlDateTime(int year, int month, int day, int hour, int minute, int second)
		{
			this = new MySqlDateTime(MySqlDbType.DateTime, year, month, day, hour, minute, second);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00011F10 File Offset: 0x00010F10
		public MySqlDateTime(DateTime dt)
		{
			this = new MySqlDateTime(MySqlDbType.DateTime, dt);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00011F1C File Offset: 0x00010F1C
		public MySqlDateTime(MySqlDateTime mdt)
		{
			this.year = mdt.Year;
			this.month = mdt.Month;
			this.day = mdt.Day;
			this.hour = mdt.Hour;
			this.minute = mdt.Minute;
			this.second = mdt.Second;
			this.millisecond = 0;
			this.type = MySqlDbType.DateTime;
			this.isNull = false;
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00011F8D File Offset: 0x00010F8D
		public MySqlDateTime(string s)
		{
			this = new MySqlDateTime(MySqlDateTime.Parse(s));
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00011F9C File Offset: 0x00010F9C
		internal MySqlDateTime(MySqlDbType type, int year, int month, int day, int hour, int minute, int second)
		{
			this.isNull = false;
			this.type = type;
			this.year = year;
			this.month = month;
			this.day = day;
			this.hour = hour;
			this.minute = minute;
			this.second = second;
			this.millisecond = 0;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00011FEC File Offset: 0x00010FEC
		internal MySqlDateTime(MySqlDbType type, bool isNull)
		{
			this = new MySqlDateTime(type, 0, 0, 0, 0, 0, 0);
			this.isNull = isNull;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00012004 File Offset: 0x00011004
		internal MySqlDateTime(MySqlDbType type, DateTime val)
		{
			this = new MySqlDateTime(type, 0, 0, 0, 0, 0, 0);
			this.isNull = false;
			this.year = val.Year;
			this.month = val.Month;
			this.day = val.Day;
			this.hour = val.Hour;
			this.minute = val.Minute;
			this.second = val.Second;
			this.millisecond = val.Millisecond;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00012080 File Offset: 0x00011080
		public bool IsValidDateTime
		{
			get
			{
				return this.year != 0 && this.month != 0 && this.day != 0;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600026F RID: 623 RVA: 0x000120A0 File Offset: 0x000110A0
		// (set) Token: 0x06000270 RID: 624 RVA: 0x000120A8 File Offset: 0x000110A8
		public int Year
		{
			get
			{
				return this.year;
			}
			set
			{
				this.year = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000271 RID: 625 RVA: 0x000120B1 File Offset: 0x000110B1
		// (set) Token: 0x06000272 RID: 626 RVA: 0x000120B9 File Offset: 0x000110B9
		public int Month
		{
			get
			{
				return this.month;
			}
			set
			{
				this.month = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000273 RID: 627 RVA: 0x000120C2 File Offset: 0x000110C2
		// (set) Token: 0x06000274 RID: 628 RVA: 0x000120CA File Offset: 0x000110CA
		public int Day
		{
			get
			{
				return this.day;
			}
			set
			{
				this.day = value;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000275 RID: 629 RVA: 0x000120D3 File Offset: 0x000110D3
		// (set) Token: 0x06000276 RID: 630 RVA: 0x000120DB File Offset: 0x000110DB
		public int Hour
		{
			get
			{
				return this.hour;
			}
			set
			{
				this.hour = value;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000277 RID: 631 RVA: 0x000120E4 File Offset: 0x000110E4
		// (set) Token: 0x06000278 RID: 632 RVA: 0x000120EC File Offset: 0x000110EC
		public int Minute
		{
			get
			{
				return this.minute;
			}
			set
			{
				this.minute = value;
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000279 RID: 633 RVA: 0x000120F5 File Offset: 0x000110F5
		// (set) Token: 0x0600027A RID: 634 RVA: 0x000120FD File Offset: 0x000110FD
		public int Second
		{
			get
			{
				return this.second;
			}
			set
			{
				this.second = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600027B RID: 635 RVA: 0x00012106 File Offset: 0x00011106
		// (set) Token: 0x0600027C RID: 636 RVA: 0x0001210E File Offset: 0x0001110E
		public int Millisecond
		{
			get
			{
				return this.millisecond;
			}
			set
			{
				this.millisecond = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00012117 File Offset: 0x00011117
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0001211F File Offset: 0x0001111F
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00012127 File Offset: 0x00011127
		DbType IMySqlValue.DbType
		{
			get
			{
				if (this.type == MySqlDbType.Date || this.type == MySqlDbType.Newdate)
				{
					return DbType.Date;
				}
				return DbType.DateTime;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000280 RID: 640 RVA: 0x00012140 File Offset: 0x00011140
		object IMySqlValue.Value
		{
			get
			{
				return this.GetDateTime();
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0001214D File Offset: 0x0001114D
		public DateTime Value
		{
			get
			{
				return this.GetDateTime();
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000282 RID: 642 RVA: 0x00012155 File Offset: 0x00011155
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(DateTime);
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00012164 File Offset: 0x00011164
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				MySqlDbType mySqlDbType = this.type;
				if (mySqlDbType == MySqlDbType.Timestamp)
				{
					return "TIMESTAMP";
				}
				if (mySqlDbType == MySqlDbType.Date)
				{
					return "DATE";
				}
				if (mySqlDbType != MySqlDbType.Newdate)
				{
					return "DATETIME";
				}
				return "NEWDATE";
			}
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000121A0 File Offset: 0x000111A0
		private void SerializeText(MySqlStream stream, MySqlDateTime value)
		{
			string text = string.Empty;
			if (this.type == MySqlDbType.Timestamp && !stream.Version.isAtLeast(4, 1, 0))
			{
				text = string.Format("{0:0000}{1:00}{2:00}{3:00}{4:00}{5:00}", new object[]
				{
					value.Year,
					value.Month,
					value.Day,
					value.Hour,
					value.Minute,
					value.Second
				});
			}
			else
			{
				text = string.Format("{0:0000}-{1:00}-{2:00}", value.Year, value.Month, value.Day);
				if (this.type != MySqlDbType.Date)
				{
					text = string.Format("{0}  {1:00}:{2:00}:{3:00}", new object[]
					{
						text,
						value.Hour,
						value.Minute,
						value.Second
					});
				}
			}
			stream.WriteStringNoNull("'" + text + "'");
		}

		// Token: 0x06000285 RID: 645 RVA: 0x000122D4 File Offset: 0x000112D4
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object value, int length)
		{
			MySqlDateTime value2;
			if (value is DateTime)
			{
				value2 = new MySqlDateTime(this.type, (DateTime)value);
			}
			else if (value is string)
			{
				value2 = new MySqlDateTime(this.type, DateTime.Parse((string)value, CultureInfo.CurrentCulture));
			}
			else
			{
				if (!(value is MySqlDateTime))
				{
					throw new MySqlException("Unable to serialize date/time value.");
				}
				value2 = (MySqlDateTime)value;
			}
			if (!binary)
			{
				this.SerializeText(stream, value2);
				return;
			}
			if (this.type == MySqlDbType.Timestamp)
			{
				stream.WriteByte(11);
			}
			else
			{
				stream.WriteByte(7);
			}
			stream.WriteInteger((long)value2.Year, 2);
			stream.WriteByte((byte)value2.Month);
			stream.WriteByte((byte)value2.Day);
			if (this.type == MySqlDbType.Date)
			{
				stream.WriteByte(0);
				stream.WriteByte(0);
				stream.WriteByte(0);
			}
			else
			{
				stream.WriteByte((byte)value2.Hour);
				stream.WriteByte((byte)value2.Minute);
				stream.WriteByte((byte)value2.Second);
			}
			if (this.type == MySqlDbType.Timestamp)
			{
				stream.WriteInteger((long)value2.Millisecond, 4);
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x000123F8 File Offset: 0x000113F8
		private MySqlDateTime Parse40Timestamp(string s)
		{
			int num = 0;
			this.year = (this.month = (this.day = 1));
			this.hour = (this.minute = (this.second = 0));
			if (s.Length == 14 || s.Length == 8)
			{
				this.year = int.Parse(s.Substring(num, 4));
				num += 4;
			}
			else
			{
				this.year = int.Parse(s.Substring(num, 2));
				num += 2;
				if (this.year >= 70)
				{
					this.year += 1900;
				}
				else
				{
					this.year += 2000;
				}
			}
			if (s.Length > 2)
			{
				this.month = int.Parse(s.Substring(num, 2));
				num += 2;
			}
			if (s.Length > 4)
			{
				this.day = int.Parse(s.Substring(num, 2));
				num += 2;
			}
			if (s.Length > 8)
			{
				this.hour = int.Parse(s.Substring(num, 2));
				this.minute = int.Parse(s.Substring(num + 2, 2));
				num += 4;
			}
			if (s.Length > 10)
			{
				this.second = int.Parse(s.Substring(num, 2));
			}
			return new MySqlDateTime(this.type, this.year, this.month, this.day, this.hour, this.minute, this.second);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00012570 File Offset: 0x00011570
		internal static MySqlDateTime Parse(string s)
		{
			return default(MySqlDateTime).ParseMySql(s, true);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00012590 File Offset: 0x00011590
		internal static MySqlDateTime Parse(string s, DBVersion version)
		{
			return default(MySqlDateTime).ParseMySql(s, version.isAtLeast(4, 1, 0));
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000125B8 File Offset: 0x000115B8
		private MySqlDateTime ParseMySql(string s, bool is41)
		{
			if (this.type == MySqlDbType.Timestamp && !is41)
			{
				return this.Parse40Timestamp(s);
			}
			string[] array = s.Split(new char[]
			{
				'-',
				' ',
				':',
				'/'
			});
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			int num3 = int.Parse(array[2]);
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			if (array.Length > 3)
			{
				num4 = int.Parse(array[3]);
				num5 = int.Parse(array[4]);
				num6 = int.Parse(array[5]);
			}
			return new MySqlDateTime(this.type, num, num2, num3, num4, num5, num6);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00012660 File Offset: 0x00011660
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlDateTime(this.type, true);
			}
			if (length >= 0L)
			{
				string s = stream.ReadString(length);
				return this.ParseMySql(s, stream.Version.isAtLeast(4, 1, 0));
			}
			long num = (long)stream.ReadByte();
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			if (num >= 4L)
			{
				num2 = stream.ReadInteger(2);
				num3 = stream.ReadByte();
				num4 = stream.ReadByte();
			}
			if (num > 4L)
			{
				num5 = stream.ReadByte();
				num6 = stream.ReadByte();
				num7 = stream.ReadByte();
			}
			if (num > 7L)
			{
				stream.ReadInteger(4);
			}
			return new MySqlDateTime(this.type, num2, num3, num4, num5, num6, num7);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x00012728 File Offset: 0x00011728
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = (long)stream.ReadByte();
			stream.SkipBytes((int)num);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00012745 File Offset: 0x00011745
		public DateTime GetDateTime()
		{
			if (!this.IsValidDateTime)
			{
				throw new MySqlConversionException("Unable to convert MySQL date/time value to System.DateTime");
			}
			return new DateTime(this.year, this.month, this.day, this.hour, this.minute, this.second);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00012784 File Offset: 0x00011784
		private string FormatDateCustom(string format, int monthVal, int dayVal, int yearVal)
		{
			format = format.Replace("MM", "{0:00}");
			format = format.Replace("M", "{0}");
			format = format.Replace("dd", "{1:00}");
			format = format.Replace("d", "{1}");
			format = format.Replace("yyyy", "{2:0000}");
			format = format.Replace("yy", "{3:00}");
			format = format.Replace("y", "{4:0}");
			int num = yearVal - yearVal / 1000 * 1000;
			num -= num / 100 * 100;
			int num2 = num - num / 10 * 10;
			return string.Format(format, new object[]
			{
				monthVal,
				dayVal,
				yearVal,
				num,
				num2
			});
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00012874 File Offset: 0x00011874
		public override string ToString()
		{
			if (this.IsValidDateTime)
			{
				DateTime dateTime = new DateTime(this.year, this.month, this.day, this.hour, this.minute, this.second);
				if (this.type != MySqlDbType.Date)
				{
					return dateTime.ToString();
				}
				return dateTime.ToString("d");
			}
			else
			{
				string text = this.FormatDateCustom(CultureInfo.CurrentUICulture.DateTimeFormat.ShortDatePattern, this.month, this.day, this.year);
				if (this.type == MySqlDbType.Date)
				{
					return text;
				}
				DateTime dateTime2 = new DateTime(1, 2, 3, this.hour, this.minute, this.second);
				return string.Format("{0} {1}", text, dateTime2.ToLongTimeString());
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0001293D File Offset: 0x0001193D
		public static explicit operator DateTime(MySqlDateTime val)
		{
			if (!val.IsValidDateTime)
			{
				return DateTime.MinValue;
			}
			return val.GetDateTime();
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00012958 File Offset: 0x00011958
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"DATE",
				"DATETIME",
				"TIMESTAMP"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.Date,
				MySqlDbType.DateTime,
				MySqlDbType.Timestamp
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i];
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.DateTime";
				dataRow["IsAutoincrementable"] = false;
				dataRow["IsBestMatch"] = true;
				dataRow["IsCaseSensitive"] = false;
				dataRow["IsFixedLength"] = true;
				dataRow["IsFixedPrecisionScale"] = true;
				dataRow["IsLong"] = false;
				dataRow["IsNullable"] = true;
				dataRow["IsSearchable"] = true;
				dataRow["IsSearchableWithLike"] = false;
				dataRow["IsUnsigned"] = false;
				dataRow["MaximumScale"] = 0;
				dataRow["MinimumScale"] = 0;
				dataRow["IsConcurrencyType"] = DBNull.Value;
				dataRow["IsLiteralsSupported"] = false;
				dataRow["LiteralPrefix"] = null;
				dataRow["LiteralSuffix"] = null;
				dataRow["NativeDataType"] = null;
				dsTable.Rows.Add(dataRow);
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00012B3B File Offset: 0x00011B3B
		ulong IConvertible.ToUInt64(IFormatProvider provider)
		{
			return 0UL;
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00012B3F File Offset: 0x00011B3F
		sbyte IConvertible.ToSByte(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00012B42 File Offset: 0x00011B42
		double IConvertible.ToDouble(IFormatProvider provider)
		{
			return 0.0;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00012B4D File Offset: 0x00011B4D
		DateTime IConvertible.ToDateTime(IFormatProvider provider)
		{
			return this.GetDateTime();
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00012B55 File Offset: 0x00011B55
		float IConvertible.ToSingle(IFormatProvider provider)
		{
			return 0f;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00012B5C File Offset: 0x00011B5C
		bool IConvertible.ToBoolean(IFormatProvider provider)
		{
			return false;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00012B5F File Offset: 0x00011B5F
		int IConvertible.ToInt32(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00012B62 File Offset: 0x00011B62
		ushort IConvertible.ToUInt16(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00012B65 File Offset: 0x00011B65
		short IConvertible.ToInt16(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00012B68 File Offset: 0x00011B68
		string IConvertible.ToString(IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00012B6B File Offset: 0x00011B6B
		byte IConvertible.ToByte(IFormatProvider provider)
		{
			return 0;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00012B6E File Offset: 0x00011B6E
		char IConvertible.ToChar(IFormatProvider provider)
		{
			return '\0';
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00012B71 File Offset: 0x00011B71
		long IConvertible.ToInt64(IFormatProvider provider)
		{
			return 0L;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00012B75 File Offset: 0x00011B75
		TypeCode IConvertible.GetTypeCode()
		{
			return TypeCode.Empty;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00012B78 File Offset: 0x00011B78
		decimal IConvertible.ToDecimal(IFormatProvider provider)
		{
			return 0m;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00012B80 File Offset: 0x00011B80
		object IConvertible.ToType(Type conversionType, IFormatProvider provider)
		{
			return null;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00012B83 File Offset: 0x00011B83
		uint IConvertible.ToUInt32(IFormatProvider provider)
		{
			return 0U;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00012B88 File Offset: 0x00011B88
		int IComparable.CompareTo(object obj)
		{
			MySqlDateTime mySqlDateTime = (MySqlDateTime)obj;
			if (this.Year < mySqlDateTime.Year)
			{
				return -1;
			}
			if (this.Year > mySqlDateTime.Year)
			{
				return 1;
			}
			if (this.Month < mySqlDateTime.Month)
			{
				return -1;
			}
			if (this.Month > mySqlDateTime.Month)
			{
				return 1;
			}
			if (this.Day < mySqlDateTime.Day)
			{
				return -1;
			}
			if (this.Day > mySqlDateTime.Day)
			{
				return 1;
			}
			if (this.Hour < mySqlDateTime.Hour)
			{
				return -1;
			}
			if (this.Hour > mySqlDateTime.Hour)
			{
				return 1;
			}
			if (this.Minute < mySqlDateTime.Minute)
			{
				return -1;
			}
			if (this.Minute > mySqlDateTime.Minute)
			{
				return 1;
			}
			if (this.Second < mySqlDateTime.Second)
			{
				return -1;
			}
			if (this.Second > mySqlDateTime.Second)
			{
				return 1;
			}
			if (this.Millisecond < mySqlDateTime.Millisecond)
			{
				return -1;
			}
			if (this.Millisecond > mySqlDateTime.Millisecond)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x04000219 RID: 537
		private bool isNull;

		// Token: 0x0400021A RID: 538
		private MySqlDbType type;

		// Token: 0x0400021B RID: 539
		private int year;

		// Token: 0x0400021C RID: 540
		private int month;

		// Token: 0x0400021D RID: 541
		private int day;

		// Token: 0x0400021E RID: 542
		private int hour;

		// Token: 0x0400021F RID: 543
		private int minute;

		// Token: 0x04000220 RID: 544
		private int second;

		// Token: 0x04000221 RID: 545
		private int millisecond;
	}
}
