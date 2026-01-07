using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000029 RID: 41
	internal struct MySqlDecimal : IMySqlValue
	{
		// Token: 0x060001FE RID: 510 RVA: 0x000106F4 File Offset: 0x0000F6F4
		public MySqlDecimal(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0m;
			this.precision = (this.scale = 0);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00010724 File Offset: 0x0000F724
		public MySqlDecimal(decimal val)
		{
			this.isNull = false;
			this.precision = (this.scale = 0);
			this.mValue = val;
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0001074F File Offset: 0x0000F74F
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00010757 File Offset: 0x0000F757
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Decimal;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0001075A File Offset: 0x0000F75A
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00010762 File Offset: 0x0000F762
		public byte Precision
		{
			get
			{
				return this.precision;
			}
			set
			{
				this.precision = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0001076B File Offset: 0x0000F76B
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00010773 File Offset: 0x0000F773
		public byte Scale
		{
			get
			{
				return this.scale;
			}
			set
			{
				this.scale = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0001077C File Offset: 0x0000F77C
		DbType IMySqlValue.DbType
		{
			get
			{
				return DbType.Decimal;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000207 RID: 519 RVA: 0x0001077F File Offset: 0x0000F77F
		object IMySqlValue.Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0001078C File Offset: 0x0000F78C
		public decimal Value
		{
			get
			{
				return this.mValue;
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00010794 File Offset: 0x0000F794
		Type IMySqlValue.SystemType
		{
			get
			{
				return typeof(decimal);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000107A0 File Offset: 0x0000F7A0
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "DECIMAL";
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x000107A8 File Offset: 0x0000F7A8
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			string text = Convert.ToDecimal(val).ToString(CultureInfo.InvariantCulture);
			if (binary)
			{
				stream.WriteLenString(text);
				return;
			}
			stream.WriteStringNoNull(text);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x000107DC File Offset: 0x0000F7DC
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlDecimal(true);
			}
			if (length == -1L)
			{
				string s = stream.ReadLenString();
				return new MySqlDecimal(decimal.Parse(s, CultureInfo.InvariantCulture));
			}
			string s2 = stream.ReadString(length);
			return new MySqlDecimal(decimal.Parse(s2, CultureInfo.InvariantCulture));
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00010838 File Offset: 0x0000F838
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			long num = stream.ReadFieldLength();
			stream.SkipBytes((int)num);
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00010854 File Offset: 0x0000F854
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "DECIMAL";
			dataRow["ProviderDbType"] = MySqlDbType.NewDecimal;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "DECIMAL({0},{1})";
			dataRow["CreateParameters"] = "precision,scale";
			dataRow["DataType"] = "System.Decimal";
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

		// Token: 0x040001D8 RID: 472
		private byte precision;

		// Token: 0x040001D9 RID: 473
		private byte scale;

		// Token: 0x040001DA RID: 474
		private decimal mValue;

		// Token: 0x040001DB RID: 475
		private bool isNull;
	}
}
