using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200006C RID: 108
	internal struct MySqlString : IMySqlValue
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x000214DC File Offset: 0x000204DC
		public MySqlString(MySqlDbType type, bool isNull)
		{
			this.type = type;
			this.isNull = isNull;
			this.mValue = string.Empty;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000214F7 File Offset: 0x000204F7
		public MySqlString(MySqlDbType type, string val)
		{
			this.type = type;
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0002150E File Offset: 0x0002050E
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00021516 File Offset: 0x00020516
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x0002151E File Offset: 0x0002051E
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.String;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x00021522 File Offset: 0x00020522
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0002152A File Offset: 0x0002052A
		public string Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00021532 File Offset: 0x00020532
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0002153E File Offset: 0x0002053E
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				if (this.type == MySqlDbType.Set)
				{
					return "SET";
				}
				if (this.type != MySqlDbType.Enum)
				{
					return "VARCHAR";
				}
				return "ENUM";
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0002156C File Offset: 0x0002056C
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			string text = val.ToString();
			if (length > 0)
			{
				length = Math.Min(length, text.Length);
				text = text.Substring(0, length);
			}
			if (binary)
			{
				stream.WriteLenString(text);
				return;
			}
			stream.WriteStringNoNull("'" + MySqlHelper.EscapeString(text) + "'");
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000215C4 File Offset: 0x000205C4
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlString(this.type, true);
			}
			string val = string.Empty;
			if (length == -1L)
			{
				val = stream.ReadLenString();
			}
			else
			{
				val = stream.ReadString(length);
			}
			MySqlString mySqlString = new MySqlString(this.type, val);
			return mySqlString;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00021618 File Offset: 0x00020618
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00021634 File Offset: 0x00020634
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"CHAR",
				"VARCHAR",
				"SET",
				"ENUM",
				"TINYTEXT",
				"TEXT",
				"MEDIUMTEXT",
				"LONGTEXT"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.String,
				MySqlDbType.VarChar,
				MySqlDbType.Set,
				MySqlDbType.Enum,
				MySqlDbType.TinyText,
				MySqlDbType.Text,
				MySqlDbType.MediumText,
				MySqlDbType.LongText
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = ((i < 2) ? (array[i] + "({0})") : array[i]);
				dataRow["CreateParameters"] = ((i < 2) ? "size" : null);
				dataRow["DataType"] = "System.String";
				dataRow["IsAutoincrementable"] = false;
				dataRow["IsBestMatch"] = true;
				dataRow["IsCaseSensitive"] = false;
				dataRow["IsFixedLength"] = false;
				dataRow["IsFixedPrecisionScale"] = true;
				dataRow["IsLong"] = false;
				dataRow["IsNullable"] = true;
				dataRow["IsSearchable"] = true;
				dataRow["IsSearchableWithLike"] = true;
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

		// Token: 0x0400039E RID: 926
		private string mValue;

		// Token: 0x0400039F RID: 927
		private bool isNull;

		// Token: 0x040003A0 RID: 928
		private MySqlDbType type;
	}
}
