using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000046 RID: 70
	internal struct MySqlUByte : IMySqlValue
	{
		// Token: 0x06000369 RID: 873 RVA: 0x00014E6F File Offset: 0x00013E6F
		public MySqlUByte(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00014E7F File Offset: 0x00013E7F
		public MySqlUByte(byte val)
		{
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00014E8F File Offset: 0x00013E8F
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00014E97 File Offset: 0x00013E97
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UByte;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600036D RID: 877 RVA: 0x00014E9E File Offset: 0x00013E9E
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Byte;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00014EA1 File Offset: 0x00013EA1
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00014EAE File Offset: 0x00013EAE
		public byte Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00014EB6 File Offset: 0x00013EB6
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(byte);
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00014EC2 File Offset: 0x00013EC2
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "TINYINT";
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00014ECC File Offset: 0x00013ECC
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			byte value = ((IConvertible)val).ToByte(null);
			if (binary)
			{
				stream.WriteByte(value);
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00014EFE File Offset: 0x00013EFE
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUByte(true);
			}
			if (length == -1L)
			{
				return new MySqlUByte((byte)stream.ReadByte());
			}
			return new MySqlUByte(byte.Parse(stream.ReadString(length)));
		}

		// Token: 0x06000374 RID: 884 RVA: 0x00014F3C File Offset: 0x00013F3C
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.ReadByte();
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00014F48 File Offset: 0x00013F48
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "TINY INT";
			dataRow["ProviderDbType"] = MySqlDbType.UByte;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "TINYINT UNSIGNED";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.Byte";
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

		// Token: 0x04000267 RID: 615
		private byte mValue;

		// Token: 0x04000268 RID: 616
		private bool isNull;
	}
}
