using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000006 RID: 6
	internal struct MySqlSingle : IMySqlValue
	{
		// Token: 0x0600002D RID: 45 RVA: 0x00002BAD File Offset: 0x00001BAD
		public MySqlSingle(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0f;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002BC1 File Offset: 0x00001BC1
		public MySqlSingle(float val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002BD1 File Offset: 0x00001BD1
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002BD9 File Offset: 0x00001BD9
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Float;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002BDC File Offset: 0x00001BDC
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Single;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002BE0 File Offset: 0x00001BE0
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002BED File Offset: 0x00001BED
		public float Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002BF5 File Offset: 0x00001BF5
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(float);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002C01 File Offset: 0x00001C01
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "FLOAT";
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002C08 File Offset: 0x00001C08
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			float value = Convert.ToSingle(val);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString("R", CultureInfo.InvariantCulture));
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002C44 File Offset: 0x00001C44
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlSingle(true);
			}
			if (length == -1L)
			{
				byte[] array = new byte[4];
				stream.Read(array, 0, 4);
				return new MySqlSingle(BitConverter.ToSingle(array, 0));
			}
			return new MySqlSingle(float.Parse(stream.ReadString(length), CultureInfo.InvariantCulture));
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002CA3 File Offset: 0x00001CA3
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(4);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002CAC File Offset: 0x00001CAC
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "FLOAT";
			dataRow["ProviderDbType"] = MySqlDbType.Float;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "FLOAT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Single";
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

		// Token: 0x04000014 RID: 20
		private float mValue;

		// Token: 0x04000015 RID: 21
		private bool isNull;
	}
}
