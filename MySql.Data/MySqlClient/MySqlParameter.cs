using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000017 RID: 23
	[TypeConverter(typeof(MySqlParameterConverter))]
	public sealed class MySqlParameter : DbParameter, IDbDataParameter, IDataParameter, ICloneable
	{
		// Token: 0x060000DF RID: 223 RVA: 0x00009488 File Offset: 0x00008488
		public MySqlParameter()
		{
			this.inferType = true;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000094A9 File Offset: 0x000084A9
		public MySqlParameter(string parameterName, object value) : this()
		{
			this.ParameterName = parameterName;
			this.Value = value;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000094BF File Offset: 0x000084BF
		public MySqlParameter(string parameterName, MySqlDbType dbType) : this(parameterName, null)
		{
			this.MySqlDbType = dbType;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000094D0 File Offset: 0x000084D0
		public MySqlParameter(string parameterName, MySqlDbType dbType, int size) : this(parameterName, dbType)
		{
			this.size = size;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000094E1 File Offset: 0x000084E1
		public MySqlParameter(string parameterName, MySqlDbType dbType, int size, string sourceColumn) : this(parameterName, dbType)
		{
			this.size = size;
			this.direction = ParameterDirection.Input;
			this.sourceColumn = sourceColumn;
			this.sourceVersion = DataRowVersion.Current;
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000950C File Offset: 0x0000850C
		internal MySqlParameter(string name, MySqlDbType type, ParameterDirection dir, string col, DataRowVersion ver, object val) : this(name, type)
		{
			this.direction = dir;
			this.sourceColumn = col;
			this.sourceVersion = ver;
			this.Value = val;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00009535 File Offset: 0x00008535
		public MySqlParameter(string parameterName, MySqlDbType dbType, int size, ParameterDirection direction, bool isNullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value) : this(parameterName, dbType, size, sourceColumn)
		{
			this.direction = direction;
			this.sourceVersion = sourceVersion;
			this.Value = value;
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x0000955A File Offset: 0x0000855A
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x00009562 File Offset: 0x00008562
		internal MySqlParameterCollection Collection
		{
			get
			{
				return this.collection;
			}
			set
			{
				this.collection = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x0000956B File Offset: 0x0000856B
		internal bool TypeHasBeenSet
		{
			get
			{
				return !this.inferType;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00009576 File Offset: 0x00008576
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000957E File Offset: 0x0000857E
		public override DbType DbType
		{
			get
			{
				return this.dbType;
			}
			set
			{
				this.SetDbType(value);
				this.inferType = false;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000EB RID: 235 RVA: 0x0000958E File Offset: 0x0000858E
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00009596 File Offset: 0x00008596
		[Category("Data")]
		public override ParameterDirection Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				this.direction = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000959F File Offset: 0x0000859F
		// (set) Token: 0x060000EE RID: 238 RVA: 0x000095A7 File Offset: 0x000085A7
		[Browsable(false)]
		public override bool IsNullable
		{
			get
			{
				return this.isNullable;
			}
			set
			{
				this.isNullable = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000095B0 File Offset: 0x000085B0
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000095B8 File Offset: 0x000085B8
		[Category("Data")]
		[DbProviderSpecificTypeProperty(true)]
		public MySqlDbType MySqlDbType
		{
			get
			{
				return this.mySqlDbType;
			}
			set
			{
				this.SetMySqlDbType(value);
				this.inferType = false;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000095C8 File Offset: 0x000085C8
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000095D0 File Offset: 0x000085D0
		[Category("Misc")]
		public override string ParameterName
		{
			get
			{
				return this.paramName;
			}
			set
			{
				if (this.collection != null)
				{
					this.collection.ParameterNameChanged(this, this.paramName, value);
				}
				this.paramName = value;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000095F4 File Offset: 0x000085F4
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000095FC File Offset: 0x000085FC
		[Category("Data")]
		public new byte Precision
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

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00009605 File Offset: 0x00008605
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000960D File Offset: 0x0000860D
		[Category("Data")]
		public new byte Scale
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00009616 File Offset: 0x00008616
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000961E File Offset: 0x0000861E
		[Category("Data")]
		public override int Size
		{
			get
			{
				return this.size;
			}
			set
			{
				this.size = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00009627 File Offset: 0x00008627
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000962F File Offset: 0x0000862F
		[Category("Data")]
		public override string SourceColumn
		{
			get
			{
				return this.sourceColumn;
			}
			set
			{
				this.sourceColumn = value;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00009638 File Offset: 0x00008638
		// (set) Token: 0x060000FC RID: 252 RVA: 0x00009640 File Offset: 0x00008640
		[Category("Data")]
		public override DataRowVersion SourceVersion
		{
			get
			{
				return this.sourceVersion;
			}
			set
			{
				this.sourceVersion = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00009649 File Offset: 0x00008649
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00009654 File Offset: 0x00008654
		[TypeConverter(typeof(StringConverter))]
		[Category("Data")]
		public override object Value
		{
			get
			{
				return this.paramValue;
			}
			set
			{
				this.paramValue = value;
				if (value is byte[])
				{
					this.size = (value as byte[]).Length;
				}
				else if (value is string)
				{
					this.size = (value as string).Length;
				}
				if (this.inferType)
				{
					this.SetTypeFromValue();
				}
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000096A7 File Offset: 0x000086A7
		public override string ToString()
		{
			return this.paramName;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000096B0 File Offset: 0x000086B0
		internal int GetPSType()
		{
			MySqlDbType mySqlDbType = this.mySqlDbType;
			if (mySqlDbType != MySqlDbType.Bit)
			{
				switch (mySqlDbType)
				{
				case MySqlDbType.UByte:
					return 32769;
				case MySqlDbType.UInt16:
					return 32770;
				case MySqlDbType.UInt32:
					return 32771;
				case MySqlDbType.UInt64:
					return 32776;
				case MySqlDbType.UInt24:
					return 32771;
				}
				return (int)this.mySqlDbType;
			}
			return 32776;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00009728 File Offset: 0x00008728
		internal void Serialize(MySqlStream stream, bool binary)
		{
			IMySqlValue imySqlValue = MySqlField.GetIMySqlValue(this.mySqlDbType);
			if (!binary && (this.paramValue == null || this.paramValue == DBNull.Value))
			{
				stream.WriteStringNoNull("NULL");
				return;
			}
			imySqlValue.WriteValue(stream, binary, this.paramValue, this.size);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x0000977C File Offset: 0x0000877C
		private void SetMySqlDbType(MySqlDbType mysql_dbtype)
		{
			this.mySqlDbType = mysql_dbtype;
			MySqlDbType mySqlDbType = this.mySqlDbType;
			switch (mySqlDbType)
			{
			case MySqlDbType.Decimal:
				this.dbType = DbType.Decimal;
				return;
			case MySqlDbType.Byte:
				this.dbType = DbType.SByte;
				return;
			case MySqlDbType.Int16:
				this.dbType = DbType.Int16;
				return;
			case MySqlDbType.Int32:
			case MySqlDbType.Int24:
				this.dbType = DbType.Int32;
				return;
			case MySqlDbType.Float:
				this.dbType = DbType.Single;
				return;
			case MySqlDbType.Double:
				this.dbType = DbType.Double;
				return;
			case (MySqlDbType)6:
			case MySqlDbType.VarString:
				break;
			case MySqlDbType.Timestamp:
			case MySqlDbType.DateTime:
				this.dbType = DbType.DateTime;
				return;
			case MySqlDbType.Int64:
				this.dbType = DbType.Int64;
				return;
			case MySqlDbType.Date:
			case MySqlDbType.Year:
			case MySqlDbType.Newdate:
				this.dbType = DbType.Date;
				return;
			case MySqlDbType.Time:
				this.dbType = DbType.Time;
				return;
			case MySqlDbType.Bit:
				this.dbType = DbType.UInt64;
				return;
			default:
				switch (mySqlDbType)
				{
				case MySqlDbType.Enum:
				case MySqlDbType.Set:
				case MySqlDbType.VarChar:
					this.dbType = DbType.String;
					return;
				case MySqlDbType.TinyBlob:
				case MySqlDbType.MediumBlob:
				case MySqlDbType.LongBlob:
				case MySqlDbType.Blob:
					this.dbType = DbType.Object;
					return;
				case MySqlDbType.String:
					this.dbType = DbType.StringFixedLength;
					break;
				default:
					switch (mySqlDbType)
					{
					case MySqlDbType.UByte:
						this.dbType = DbType.Byte;
						return;
					case MySqlDbType.UInt16:
						this.dbType = DbType.UInt16;
						return;
					case MySqlDbType.UInt32:
					case MySqlDbType.UInt24:
						this.dbType = DbType.UInt32;
						return;
					case (MySqlDbType)504:
					case (MySqlDbType)505:
					case (MySqlDbType)506:
					case (MySqlDbType)507:
						break;
					case MySqlDbType.UInt64:
						this.dbType = DbType.UInt64;
						return;
					default:
						return;
					}
					break;
				}
				break;
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000098DC File Offset: 0x000088DC
		private void SetDbType(DbType db_type)
		{
			this.dbType = db_type;
			switch (this.dbType)
			{
			case DbType.AnsiString:
			case DbType.Guid:
			case DbType.String:
				this.mySqlDbType = MySqlDbType.VarChar;
				return;
			case DbType.Byte:
			case DbType.Boolean:
				this.mySqlDbType = MySqlDbType.UByte;
				return;
			case DbType.Currency:
			case DbType.Decimal:
				this.mySqlDbType = MySqlDbType.Decimal;
				return;
			case DbType.Date:
				this.mySqlDbType = MySqlDbType.Date;
				return;
			case DbType.DateTime:
				this.mySqlDbType = MySqlDbType.DateTime;
				return;
			case DbType.Double:
				this.mySqlDbType = MySqlDbType.Double;
				return;
			case DbType.Int16:
				this.mySqlDbType = MySqlDbType.Int16;
				return;
			case DbType.Int32:
				this.mySqlDbType = MySqlDbType.Int32;
				return;
			case DbType.Int64:
				this.mySqlDbType = MySqlDbType.Int64;
				return;
			case DbType.SByte:
				this.mySqlDbType = MySqlDbType.Byte;
				return;
			case DbType.Single:
				this.mySqlDbType = MySqlDbType.Float;
				return;
			case DbType.Time:
				this.mySqlDbType = MySqlDbType.Time;
				return;
			case DbType.UInt16:
				this.mySqlDbType = MySqlDbType.UInt16;
				return;
			case DbType.UInt32:
				this.mySqlDbType = MySqlDbType.UInt32;
				return;
			case DbType.UInt64:
				this.mySqlDbType = MySqlDbType.UInt64;
				return;
			case DbType.AnsiStringFixedLength:
			case DbType.StringFixedLength:
				this.mySqlDbType = MySqlDbType.String;
				return;
			}
			this.mySqlDbType = MySqlDbType.Blob;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00009A08 File Offset: 0x00008A08
		private void SetTypeFromValue()
		{
			if (this.paramValue == null || this.paramValue == DBNull.Value)
			{
				return;
			}
			if (this.paramValue is Guid)
			{
				this.DbType = DbType.String;
				return;
			}
			if (this.paramValue is TimeSpan)
			{
				this.DbType = DbType.Time;
				return;
			}
			if (this.paramValue is bool)
			{
				this.DbType = DbType.Byte;
				return;
			}
			switch (Type.GetTypeCode(this.paramValue.GetType()))
			{
			case TypeCode.SByte:
				this.DbType = DbType.SByte;
				return;
			case TypeCode.Byte:
				this.DbType = DbType.Byte;
				return;
			case TypeCode.Int16:
				this.DbType = DbType.Int16;
				return;
			case TypeCode.UInt16:
				this.DbType = DbType.UInt16;
				return;
			case TypeCode.Int32:
				this.DbType = DbType.Int32;
				return;
			case TypeCode.UInt32:
				this.DbType = DbType.UInt32;
				return;
			case TypeCode.Int64:
				this.DbType = DbType.Int64;
				return;
			case TypeCode.UInt64:
				this.DbType = DbType.UInt64;
				return;
			case TypeCode.Single:
				this.DbType = DbType.Single;
				return;
			case TypeCode.Double:
				this.DbType = DbType.Double;
				return;
			case TypeCode.Decimal:
				this.DbType = DbType.Decimal;
				return;
			case TypeCode.DateTime:
				this.DbType = DbType.DateTime;
				return;
			case TypeCode.String:
				this.DbType = DbType.String;
				return;
			}
			this.DbType = DbType.Object;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00009B4C File Offset: 0x00008B4C
		object ICloneable.Clone()
		{
			return new MySqlParameter(this.paramName, this.mySqlDbType, this.direction, this.sourceColumn, this.sourceVersion, this.paramValue)
			{
				inferType = this.inferType
			};
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00009B90 File Offset: 0x00008B90
		public override void ResetDbType()
		{
			this.inferType = true;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00009B99 File Offset: 0x00008B99
		// (set) Token: 0x06000108 RID: 264 RVA: 0x00009BA1 File Offset: 0x00008BA1
		public override bool SourceColumnNullMapping
		{
			get
			{
				return this.sourceColumnNullMapping;
			}
			set
			{
				this.sourceColumnNullMapping = value;
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00009BAC File Offset: 0x00008BAC
		internal long EstimatedSize()
		{
			if (this.Value == null || this.Value == DBNull.Value)
			{
				return 4L;
			}
			if (this.Value is byte[])
			{
				return (long)(this.Value as byte[]).Length;
			}
			if (this.Value is string)
			{
				return (long)((this.Value as string).Length * 4);
			}
			if (this.Value is decimal || this.Value is float)
			{
				return 64L;
			}
			return 32L;
		}

		// Token: 0x040000EA RID: 234
		private const int UNSIGNED_MASK = 32768;

		// Token: 0x040000EB RID: 235
		private object paramValue;

		// Token: 0x040000EC RID: 236
		private ParameterDirection direction = ParameterDirection.Input;

		// Token: 0x040000ED RID: 237
		private bool isNullable;

		// Token: 0x040000EE RID: 238
		private string paramName;

		// Token: 0x040000EF RID: 239
		private string sourceColumn;

		// Token: 0x040000F0 RID: 240
		private DataRowVersion sourceVersion = DataRowVersion.Current;

		// Token: 0x040000F1 RID: 241
		private int size;

		// Token: 0x040000F2 RID: 242
		private byte precision;

		// Token: 0x040000F3 RID: 243
		private byte scale;

		// Token: 0x040000F4 RID: 244
		private MySqlDbType mySqlDbType;

		// Token: 0x040000F5 RID: 245
		private DbType dbType;

		// Token: 0x040000F6 RID: 246
		private bool inferType;

		// Token: 0x040000F7 RID: 247
		private bool sourceColumnNullMapping;

		// Token: 0x040000F8 RID: 248
		private MySqlParameterCollection collection;
	}
}
