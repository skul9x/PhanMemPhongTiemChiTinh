using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000005 RID: 5
	internal struct MySqlTimeSpan : IMySqlValue
	{
		// Token: 0x0600001E RID: 30 RVA: 0x000026B8 File Offset: 0x000016B8
		public MySqlTimeSpan(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = TimeSpan.MinValue;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000026CC File Offset: 0x000016CC
		public MySqlTimeSpan(TimeSpan val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000026DC File Offset: 0x000016DC
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000026E4 File Offset: 0x000016E4
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Time;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000026E8 File Offset: 0x000016E8
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Time;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000026EC File Offset: 0x000016EC
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000026F9 File Offset: 0x000016F9
		public TimeSpan Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002701 File Offset: 0x00001701
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(TimeSpan);
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000026 RID: 38 RVA: 0x0000270D File Offset: 0x0000170D
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "TIME";
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002714 File Offset: 0x00001714
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			if (!(val is TimeSpan))
			{
				throw new MySqlException("Only TimeSpan objects can be serialized by MySqlTimeSpan");
			}
			TimeSpan timeSpan = (TimeSpan)val;
			if (binary)
			{
				stream.WriteByte(8);
				stream.WriteByte((timeSpan.TotalSeconds < 0.0) ? 1 : 0);
				stream.WriteInteger((long)timeSpan.Days, 4);
				stream.WriteByte((byte)timeSpan.Hours);
				stream.WriteByte((byte)timeSpan.Minutes);
				stream.WriteByte((byte)timeSpan.Seconds);
				return;
			}
			stream.WriteStringNoNull(string.Format("'{0} {1:00}:{2:00}:{3:00}.{4}'", new object[]
			{
				timeSpan.Days,
				timeSpan.Hours,
				timeSpan.Minutes,
				timeSpan.Seconds,
				timeSpan.Milliseconds
			}));
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002800 File Offset: 0x00001800
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlTimeSpan(true);
			}
			if (length >= 0L)
			{
				string s = stream.ReadString(length);
				this.ParseMySql(s, stream.Version.isAtLeast(4, 1, 0));
				return this;
			}
			long num = (long)stream.ReadByte();
			int num2 = 0;
			if (num > 0L)
			{
				num2 = stream.ReadByte();
			}
			this.isNull = false;
			if (num == 0L)
			{
				this.isNull = true;
			}
			else if (num == 5L)
			{
				this.mValue = new TimeSpan(stream.ReadInteger(4), 0, 0, 0);
			}
			else if (num == 8L)
			{
				this.mValue = new TimeSpan(stream.ReadInteger(4), stream.ReadByte(), stream.ReadByte(), stream.ReadByte());
			}
			else
			{
				this.mValue = new TimeSpan(stream.ReadInteger(4), stream.ReadByte(), stream.ReadByte(), stream.ReadByte(), stream.ReadInteger(4) / 1000000);
			}
			if (num2 == 1)
			{
				this.mValue = this.mValue.Negate();
			}
			return this;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002910 File Offset: 0x00001910
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			int len = stream.ReadByte();
			stream.SkipBytes(len);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x0000292C File Offset: 0x0000192C
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "TIME";
			dataRow["ProviderDbType"] = MySqlDbType.Time;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "TIME";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.TimeSpan";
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

		// Token: 0x0600002B RID: 43 RVA: 0x00002ABC File Offset: 0x00001ABC
		public override string ToString()
		{
			return string.Format("{0} {1:00}:{2:00}:{3:00}.{4}", new object[]
			{
				this.mValue.Days,
				this.mValue.Hours,
				this.mValue.Minutes,
				this.mValue.Seconds,
				this.mValue.Milliseconds
			});
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002B3C File Offset: 0x00001B3C
		private void ParseMySql(string s, bool is41)
		{
			string[] array = s.Split(new char[]
			{
				':'
			});
			int num = int.Parse(array[0]);
			int num2 = int.Parse(array[1]);
			int num3 = int.Parse(array[2]);
			if (num < 0)
			{
				num2 *= -1;
				num3 *= -1;
			}
			int num4 = num / 24;
			num -= num4 * 24;
			this.mValue = new TimeSpan(num4, num, num2, num3, 0);
			this.isNull = false;
		}

		// Token: 0x04000012 RID: 18
		private TimeSpan mValue;

		// Token: 0x04000013 RID: 19
		private bool isNull;
	}
}
