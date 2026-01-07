using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000039 RID: 57
	internal struct MySqlUInt32 : IMySqlValue
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x000137E3 File Offset: 0x000127E3
		private MySqlUInt32(MySqlDbType type)
		{
			this.is24Bit = (type == MySqlDbType.Int24);
			this.isNull = true;
			this.mValue = 0U;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x00013802 File Offset: 0x00012802
		public MySqlUInt32(MySqlDbType type, bool isNull)
		{
			this = new MySqlUInt32(type);
			this.isNull = isNull;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00013812 File Offset: 0x00012812
		public MySqlUInt32(MySqlDbType type, uint val)
		{
			this = new MySqlUInt32(type);
			this.isNull = false;
			this.mValue = val;
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x00013829 File Offset: 0x00012829
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00013831 File Offset: 0x00012831
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.UInt32;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00013838 File Offset: 0x00012838
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.UInt32;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0001383C File Offset: 0x0001283C
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x00013849 File Offset: 0x00012849
		public uint Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00013851 File Offset: 0x00012851
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(uint);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0001385D File Offset: 0x0001285D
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

		// Token: 0x060002FC RID: 764 RVA: 0x00013874 File Offset: 0x00012874
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object v, int length)
		{
			uint value = Convert.ToUInt32(v);
			if (binary)
			{
				stream.Write(BitConverter.GetBytes(value));
				return;
			}
			stream.WriteStringNoNull(value.ToString());
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000138A8 File Offset: 0x000128A8
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlUInt32(((IMySqlValue)this).MySqlDbType, true);
			}
			if (length == -1L)
			{
				return new MySqlUInt32(((IMySqlValue)this).MySqlDbType, (uint)stream.ReadInteger(4));
			}
			return new MySqlUInt32(((IMySqlValue)this).MySqlDbType, uint.Parse(stream.ReadString(length), NumberStyles.Any, CultureInfo.InvariantCulture));
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0001392B File Offset: 0x0001292B
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.SkipBytes(4);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00013934 File Offset: 0x00012934
		internal static void SetDSInfo(DataTable dsTable)
		{
			string[] array = new string[]
			{
				"MEDIUMINT",
				"INT"
			};
			MySqlDbType[] array2 = new MySqlDbType[]
			{
				MySqlDbType.UInt24,
				MySqlDbType.UInt32
			};
			for (int i = 0; i < array.Length; i++)
			{
				DataRow dataRow = dsTable.NewRow();
				dataRow["TypeName"] = array[i];
				dataRow["ProviderDbType"] = array2[i];
				dataRow["ColumnSize"] = 0;
				dataRow["CreateFormat"] = array[i] + " UNSIGNED";
				dataRow["CreateParameters"] = null;
				dataRow["DataType"] = "System.UInt32";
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
		}

		// Token: 0x04000231 RID: 561
		private uint mValue;

		// Token: 0x04000232 RID: 562
		private bool isNull;

		// Token: 0x04000233 RID: 563
		private bool is24Bit;
	}
}
