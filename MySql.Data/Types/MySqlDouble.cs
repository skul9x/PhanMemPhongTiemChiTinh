using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000057 RID: 87
	internal struct MySqlDouble : IMySqlValue
	{
		// Token: 0x06000429 RID: 1065 RVA: 0x0001A29E File Offset: 0x0001929E
		public MySqlDouble(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0.0;
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0001A2B6 File Offset: 0x000192B6
		public MySqlDouble(double val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x0001A2C6 File Offset: 0x000192C6
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x0001A2CE File Offset: 0x000192CE
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Double;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x0001A2D1 File Offset: 0x000192D1
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Double;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x0001A2D4 File Offset: 0x000192D4
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x0001A2E1 File Offset: 0x000192E1
		public double Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x0001A2E9 File Offset: 0x000192E9
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(double);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0001A2F5 File Offset: 0x000192F5
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "DOUBLE";
			}
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0001A2FC File Offset: 0x000192FC
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			double value = Convert.ToDouble(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0001A338 File Offset: 0x00019338
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlDouble(true);
			}
			if (length == -1L)
			{
				byte[] array = new byte[8];
				stream.Read(array, 0, 8);
				return new MySqlDouble(BitConverter.ToDouble(array, 0));
			}
			return new MySqlDouble(double.Parse(stream.ReadString(length), CultureInfo.InvariantCulture));
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x0001A397 File Offset: 0x00019397
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(8);
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0001A3A0 File Offset: 0x000193A0
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "DOUBLE";
			dataRow["ProviderDbType"] = MySqlDbType.Double;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "DOUBLE";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Double";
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

		// Token: 0x040002E3 RID: 739
		private double mValue;

		// Token: 0x040002E4 RID: 740
		private bool isNull;
	}
}
