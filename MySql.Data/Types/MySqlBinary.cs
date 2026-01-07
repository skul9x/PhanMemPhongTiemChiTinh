using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x0200006D RID: 109
	internal struct MySqlBinary : IMySqlValue
	{
		// Token: 0x060005BB RID: 1467 RVA: 0x00021899 File Offset: 0x00020899
		public MySqlBinary(MySqlDbType type, bool isNull)
		{
			this.type = type;
			this.isNull = isNull;
			this.mValue = null;
			this.IsGuid = false;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x000218B7 File Offset: 0x000208B7
		public MySqlBinary(MySqlDbType type, byte[] val)
		{
			this.type = type;
			this.isNull = false;
			this.mValue = val;
			this.IsGuid = false;
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x000218D5 File Offset: 0x000208D5
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x000218DD File Offset: 0x000208DD
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x000218E5 File Offset: 0x000208E5
		DbType IMySqlValue.DbType
		{
			get
			{
				if (!this.IsGuid)
				{
					return DbType.Binary;
				}
				return DbType.Guid;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x000218F3 File Offset: 0x000208F3
		object IMySqlValue.Value
		{
			get
			{
				if (this.IsGuid)
				{
					return new Guid(this.mValue);
				}
				return this.mValue;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00021914 File Offset: 0x00020914
		public byte[] Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0002191C File Offset: 0x0002091C
		Type IMySqlValue.SystemType
		{
			get
			{
				if (!this.IsGuid)
				{
					return typeof(byte[]);
				}
				return typeof(Guid);
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0002193C File Offset: 0x0002093C
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				switch (this.type)
				{
				case MySqlDbType.TinyBlob:
					return "TINY_BLOB";
				case MySqlDbType.MediumBlob:
					return "MEDIUM_BLOB";
				case MySqlDbType.LongBlob:
					return "LONG_BLOB";
				}
				return "BLOB";
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00021988 File Offset: 0x00020988
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			byte[] array;
			if (val is byte[])
			{
				array = (byte[])val;
			}
			else if (val is char[])
			{
				array = stream.Encoding.GetBytes(val as char[]);
			}
			else
			{
				string text = val.ToString();
				if (length == 0)
				{
					length = text.Length;
				}
				else
				{
					text = text.Substring(0, length);
				}
				array = stream.Encoding.GetBytes(text);
			}
			if (length == 0)
			{
				length = array.Length;
			}
			if (array == null)
			{
				throw new MySqlException("Only byte arrays and strings can be serialized by MySqlBinary");
			}
			if (binary)
			{
				stream.WriteLength((long)length);
				stream.Write(array, 0, length);
				return;
			}
			if (stream.Version.isAtLeast(4, 1, 0))
			{
				stream.WriteStringNoNull("_binary ");
			}
			stream.WriteByte(39);
			this.EscapeByteArray(array, length, stream);
			stream.WriteByte(39);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00021A58 File Offset: 0x00020A58
		private void EscapeByteArray(byte[] bytes, int length, MySqlStream stream)
		{
			for (int i = 0; i < length; i++)
			{
				byte b = bytes[i];
				if (b == 0)
				{
					stream.WriteByte(92);
					stream.WriteByte(48);
				}
				else if (b == 92 || b == 39 || b == 34)
				{
					stream.WriteByte(92);
					stream.WriteByte(b);
				}
				else
				{
					stream.WriteByte(b);
				}
			}
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00021AB4 File Offset: 0x00020AB4
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			MySqlBinary mySqlBinary;
			if (nullVal)
			{
				mySqlBinary = new MySqlBinary(this.type, true);
			}
			else
			{
				if (length == -1L)
				{
					length = stream.ReadFieldLength();
				}
				byte[] array = new byte[length];
				stream.Read(array, 0, (int)length);
				mySqlBinary = new MySqlBinary(this.type, array);
			}
			mySqlBinary.IsGuid = this.IsGuid;
			return mySqlBinary;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00021B18 File Offset: 0x00020B18
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00021B34 File Offset: 0x00020B34
		public static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"BLOB",
				"TINYBLOB",
				"MEDIUMBLOB",
				"LONGBLOB"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.Blob,
				MySqlDbType.TinyBlob,
				MySqlDbType.MediumBlob,
				MySqlDbType.LongBlob
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i];
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.Byte[]";
				dataRow["IsAutoincrementable"] = false;
				dataRow["IsBestMatch"] = true;
				dataRow["IsCaseSensitive"] = false;
				dataRow["IsFixedLength"] = false;
				dataRow["IsFixedPrecisionScale"] = true;
				dataRow["IsLong"] = true;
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

		// Token: 0x040003A1 RID: 929
		private MySqlDbType type;

		// Token: 0x040003A2 RID: 930
		private byte[] mValue;

		// Token: 0x040003A3 RID: 931
		private bool isNull;

		// Token: 0x040003A4 RID: 932
		internal bool IsGuid;
	}
}
