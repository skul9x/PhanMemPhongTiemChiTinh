using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000044 RID: 68
	internal struct MySqlUInt64 : IMySqlValue
	{
		// Token: 0x0600034B RID: 843 RVA: 0x00014A98 File Offset: 0x00013A98
		public MySqlUInt64(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0UL;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00014AA9 File Offset: 0x00013AA9
		public MySqlUInt64(ulong val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00014AB9 File Offset: 0x00013AB9
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00014AC1 File Offset: 0x00013AC1
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UInt64;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600034F RID: 847 RVA: 0x00014AC8 File Offset: 0x00013AC8
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt64;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00014ACC File Offset: 0x00013ACC
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00014AD9 File Offset: 0x00013AD9
		public ulong Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00014AE1 File Offset: 0x00013AE1
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(ulong);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00014AED File Offset: 0x00013AED
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "BIGINT";
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00014AF4 File Offset: 0x00013AF4
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			ulong value = Convert.ToUInt64(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x06000355 RID: 853 RVA: 0x00014B25 File Offset: 0x00013B25
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUInt64(true);
			}
			if (length == -1L)
			{
				return new MySqlUInt64(stream.ReadLong(8));
			}
			return new MySqlUInt64(ulong.Parse(stream.ReadString(length)));
		}

		// Token: 0x06000356 RID: 854 RVA: 0x00014B63 File Offset: 0x00013B63
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(8);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x00014B6C File Offset: 0x00013B6C
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "BIGINT";
			dataRow["ProviderDbType"] = MySqlDbType.UInt64;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "BIGINT UNSIGNED";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.UInt64";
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

		// Token: 0x04000265 RID: 613
		private ulong mValue;

		// Token: 0x04000266 RID: 614
		private bool isNull;
	}
}
