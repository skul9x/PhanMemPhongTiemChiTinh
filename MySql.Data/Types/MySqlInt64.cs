using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000024 RID: 36
	internal struct MySqlInt64 : IMySqlValue
	{
		// Token: 0x060001CD RID: 461 RVA: 0x0000DC82 File Offset: 0x0000CC82
		public MySqlInt64(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0L;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000DC93 File Offset: 0x0000CC93
		public MySqlInt64(long val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001CF RID: 463 RVA: 0x0000DCA3 File Offset: 0x0000CCA3
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000DCAB File Offset: 0x0000CCAB
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Int64;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001D1 RID: 465 RVA: 0x0000DCAE File Offset: 0x0000CCAE
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Int64;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000DCB2 File Offset: 0x0000CCB2
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001D3 RID: 467 RVA: 0x0000DCBF File Offset: 0x0000CCBF
		public long Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000DCC7 File Offset: 0x0000CCC7
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(long);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000DCD3 File Offset: 0x0000CCD3
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "BIGINT";
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000DCDC File Offset: 0x0000CCDC
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			long value = Convert.ToInt64(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000DD0D File Offset: 0x0000CD0D
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlInt64(true);
			}
			if (length == -1L)
			{
				return new MySqlInt64((long)stream.ReadLong(8));
			}
			return new MySqlInt64(long.Parse(stream.ReadString(length)));
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000DD4B File Offset: 0x0000CD4B
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(8);
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000DD54 File Offset: 0x0000CD54
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "BIGINT";
			dataRow["ProviderDbType"] = MySqlDbType.Int64;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "BIGINT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Int64";
			dataRow["IsAutoincrementable"] = true;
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

		// Token: 0x040001A1 RID: 417
		private long mValue;

		// Token: 0x040001A2 RID: 418
		private bool isNull;
	}
}
