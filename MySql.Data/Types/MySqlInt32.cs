using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200001F RID: 31
	internal struct MySqlInt32 : IMySqlValue
	{
		// Token: 0x0600015A RID: 346 RVA: 0x0000ADD0 File Offset: 0x00009DD0
		private MySqlInt32(MySqlDbType type)
		{
			this.is24Bit = (type == MySqlDbType.Int24);
			this.isNull = true;
			this.mValue = 0;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000ADEF File Offset: 0x00009DEF
		public MySqlInt32(MySqlDbType type, bool isNull)
		{
			this = new MySqlInt32(type);
			this.isNull = isNull;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000ADFF File Offset: 0x00009DFF
		public MySqlInt32(MySqlDbType type, int val)
		{
			this = new MySqlInt32(type);
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000AE16 File Offset: 0x00009E16
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600015E RID: 350 RVA: 0x0000AE1E File Offset: 0x00009E1E
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Int32;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000AE21 File Offset: 0x00009E21
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Int32;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000160 RID: 352 RVA: 0x0000AE25 File Offset: 0x00009E25
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000AE32 File Offset: 0x00009E32
		public int Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0000AE3A File Offset: 0x00009E3A
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000AE46 File Offset: 0x00009E46
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				if (!this.is24Bit)
				{
					return "INT";
				}
				return "MEDIUMINT";
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000AE5C File Offset: 0x00009E5C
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

		// Token: 0x06000165 RID: 357 RVA: 0x0000AE90 File Offset: 0x00009E90
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlInt32(((IMySqlValue)this).MySqlDbType, true);
			}
			if (length == -1L)
			{
				return new MySqlInt32(((IMySqlValue)this).MySqlDbType, stream.ReadInteger(4));
			}
			return new MySqlInt32(((IMySqlValue)this).MySqlDbType, int.Parse(stream.ReadString(length), CultureInfo.InvariantCulture));
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000AF0E File Offset: 0x00009F0E
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(4);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000AF18 File Offset: 0x00009F18
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"INT",
				"YEAR",
				"MEDIUMINT"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.Int32,
				MySqlDbType.Year,
				MySqlDbType.Int24
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i];
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.Int32";
				dataRow["IsAutoincrementable"] = (array2[i] != MySqlDbType.Year);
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

		// Token: 0x04000116 RID: 278
		private int mValue;

		// Token: 0x04000117 RID: 279
		private bool isNull;

		// Token: 0x04000118 RID: 280
		private bool is24Bit;
	}
}
