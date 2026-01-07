using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200000D RID: 13
	internal struct MySqlUInt16 : IMySqlValue
	{
		// Token: 0x060000A0 RID: 160 RVA: 0x00005E85 File Offset: 0x00004E85
		public MySqlUInt16(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005E95 File Offset: 0x00004E95
		public MySqlUInt16(ushort val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00005EA5 File Offset: 0x00004EA5
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005EAD File Offset: 0x00004EAD
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UInt16;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00005EB4 File Offset: 0x00004EB4
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt16;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00005EB8 File Offset: 0x00004EB8
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00005EC5 File Offset: 0x00004EC5
		public ushort Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005ECD File Offset: 0x00004ECD
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(ushort);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00005ED9 File Offset: 0x00004ED9
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "SMALLINT";
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00005EE0 File Offset: 0x00004EE0
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			int value = (int)Convert.ToUInt16(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005F11 File Offset: 0x00004F11
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUInt16(true);
			}
			if (length == -1L)
			{
				return new MySqlUInt16((ushort)stream.ReadInteger(2));
			}
			return new MySqlUInt16(ushort.Parse(stream.ReadString(length)));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005F50 File Offset: 0x00004F50
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(2);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00005F5C File Offset: 0x00004F5C
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "SMALLINT";
			dataRow["ProviderDbType"] = MySqlDbType.UInt16;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "SMALLINT UNSIGNED";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.UInt16";
			dataRow["IsAutoincrementable"] = true;
			dataRow["IsBestMatch"] = true;
			dataRow["IsCaseSensitive"] = false;
			dataRow["IsFixedLength"] = true;
			dataRow["IsFixedPrecisionScale"] = true;
			dataRow["IsLong"] = false;
			dataRow["IsNullable"] = true;
			dataRow["IsSearchable"] = true;
			dataRow["IsSearchableWithLike"] = false;
			dataRow["IsUnsigned"] = true;
			dataRow["MaximumScale"] = 0;
			dataRow["MinimumScale"] = 0;
			dataRow["IsConcurrencyType"] = DBNull.Value;
			dataRow["IsLiteralsSupported"] = false;
			dataRow["LiteralPrefix"] = null;
			dataRow["LiteralSuffix"] = null;
			dataRow["NativeDataType"] = null;
			dsTable.Rows.Add(dataRow);
		}

		// Token: 0x0400005D RID: 93
		private ushort mValue;

		// Token: 0x0400005E RID: 94
		private bool isNull;
	}
}
