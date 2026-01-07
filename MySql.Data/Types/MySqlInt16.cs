using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200005F RID: 95
	internal struct MySqlInt16 : IMySqlValue
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x0001BCFC File Offset: 0x0001ACFC
		public MySqlInt16(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001BD0C File Offset: 0x0001AD0C
		public MySqlInt16(short val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0001BD1C File Offset: 0x0001AD1C
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0001BD24 File Offset: 0x0001AD24
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Int16;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0001BD27 File Offset: 0x0001AD27
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Int16;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0001BD2B File Offset: 0x0001AD2B
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x0001BD38 File Offset: 0x0001AD38
		public short Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0001BD40 File Offset: 0x0001AD40
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(short);
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0001BD4C File Offset: 0x0001AD4C
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "SMALLINT";
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001BD54 File Offset: 0x0001AD54
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			int value = Convert.ToInt32(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001BD85 File Offset: 0x0001AD85
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlInt16(true);
			}
			if (length == -1L)
			{
				return new MySqlInt16((short)stream.ReadInteger(2));
			}
			return new MySqlInt16(short.Parse(stream.ReadString(length)));
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001BDC4 File Offset: 0x0001ADC4
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(2);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001BDD0 File Offset: 0x0001ADD0
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "SMALLINT";
			dataRow["ProviderDbType"] = MySqlDbType.Int16;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "SMALLINT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Int16";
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

		// Token: 0x04000304 RID: 772
		private short mValue;

		// Token: 0x04000305 RID: 773
		private bool isNull;
	}
}
