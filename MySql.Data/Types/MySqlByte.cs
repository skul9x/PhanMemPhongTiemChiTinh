using System;
using System.Data;
using System.Globalization;
using MySql.Data.MySqlClient;

namespace MySql.Data.Types
{
	// Token: 0x02000058 RID: 88
	internal struct MySqlByte : IMySqlValue
	{
		// Token: 0x06000436 RID: 1078 RVA: 0x0001A52F File Offset: 0x0001952F
		public MySqlByte(bool isNull)
		{
			this.isNull = isNull;
			this.mValue = 0;
			this.treatAsBool = false;
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x0001A546 File Offset: 0x00019546
		public MySqlByte(sbyte val)
		{
			this.isNull = false;
			this.mValue = val;
			this.treatAsBool = false;
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0001A55D File Offset: 0x0001955D
		public bool IsNull
		{
			get
			{
				return this.isNull;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0001A565 File Offset: 0x00019565
		MySqlDbType IMySqlValue.MySqlDbType
		{
			get
			{
				return MySqlDbType.Byte;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0001A568 File Offset: 0x00019568
		DbType IMySqlValue.DbType
		{
			get
			{
				if (this.TreatAsBoolean)
				{
					return DbType.Boolean;
				}
				return DbType.SByte;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0001A576 File Offset: 0x00019576
		object IMySqlValue.Value
		{
			get
			{
				if (this.TreatAsBoolean)
				{
					return Convert.ToBoolean(this.mValue);
				}
				return this.mValue;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0001A59C File Offset: 0x0001959C
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0001A5A4 File Offset: 0x000195A4
		public sbyte Value
		{
			get
			{
				return this.mValue;
			}
			set
			{
				this.mValue = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0001A5AD File Offset: 0x000195AD
		Type IMySqlValue.SystemType
		{
			get
			{
				if (this.TreatAsBoolean)
				{
					return typeof(bool);
				}
				return typeof(sbyte);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0001A5CC File Offset: 0x000195CC
		string IMySqlValue.MySqlTypeName
		{
			get
			{
				return "TINYINT";
			}
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0001A5D4 File Offset: 0x000195D4
		void IMySqlValue.WriteValue(MySqlStream stream, bool binary, object val, int length)
		{
			sbyte b = ((IConvertible)val).ToSByte(null);
			if (binary)
			{
				stream.WriteByte((byte)b);
				return;
			}
			stream.WriteStringNoNull(b.ToString());
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x0001A608 File Offset: 0x00019608
		IMySqlValue IMySqlValue.ReadValue(MySqlStream stream, long length, bool nullVal)
		{
			if (nullVal)
			{
				return new MySqlByte(true);
			}
			if (length == -1L)
			{
				return new MySqlByte((sbyte)stream.ReadByte());
			}
			string s = stream.ReadString(length);
			return new MySqlByte(sbyte.Parse(s, NumberStyles.Any, CultureInfo.InvariantCulture))
			{
				TreatAsBoolean = this.TreatAsBoolean
			};
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x0001A66D File Offset: 0x0001966D
		void IMySqlValue.SkipValue(MySqlStream stream)
		{
			stream.ReadByte();
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0001A676 File Offset: 0x00019676
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x0001A67E File Offset: 0x0001967E
		internal bool TreatAsBoolean
		{
			get
			{
				return this.treatAsBool;
			}
			set
			{
				this.treatAsBool = value;
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001A688 File Offset: 0x00019688
		internal static void SetDSInfo(DataTable dsTable)
		{
			DataRow dataRow = dsTable.NewRow();
			dataRow["TypeName"] = "TINYINT";
			dataRow["ProviderDbType"] = MySqlDbType.Byte;
			dataRow["ColumnSize"] = 0;
			dataRow["CreateFormat"] = "TINYINT";
			dataRow["CreateParameters"] = null;
			dataRow["DataType"] = "System.SByte";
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

		// Token: 0x040002E5 RID: 741
		private sbyte mValue;

		// Token: 0x040002E6 RID: 742
		private bool isNull;

		// Token: 0x040002E7 RID: 743
		private bool treatAsBool;
	}
}
