using System;
using System.ComponentModel;
using System.Data.Common;

namespace System.Data.SQLite
{
	// Token: 0x0200001C RID: 28
	public sealed class SQLiteParameter : DbParameter, ICloneable
	{
		// Token: 0x060000FB RID: 251 RVA: 0x000AF3ED File Offset: 0x000AA7ED
		public SQLiteParameter() : this(null, (DbType)(-1), 0, null, DataRowVersion.Current)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000AF3FE File Offset: 0x000AA7FE
		public SQLiteParameter(string parameterName) : this(parameterName, (DbType)(-1), 0, null, DataRowVersion.Current)
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000AF40F File Offset: 0x000AA80F
		public SQLiteParameter(string parameterName, object value) : this(parameterName, (DbType)(-1), 0, null, DataRowVersion.Current)
		{
			this.Value = value;
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000AF427 File Offset: 0x000AA827
		public SQLiteParameter(string parameterName, DbType dbType) : this(parameterName, dbType, 0, null, DataRowVersion.Current)
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000AF438 File Offset: 0x000AA838
		public SQLiteParameter(string parameterName, DbType dbType, string sourceColumn) : this(parameterName, dbType, 0, sourceColumn, DataRowVersion.Current)
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x000AF449 File Offset: 0x000AA849
		public SQLiteParameter(string parameterName, DbType dbType, string sourceColumn, DataRowVersion rowVersion) : this(parameterName, dbType, 0, sourceColumn, rowVersion)
		{
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000AF457 File Offset: 0x000AA857
		public SQLiteParameter(DbType dbType) : this(null, dbType, 0, null, DataRowVersion.Current)
		{
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000AF468 File Offset: 0x000AA868
		public SQLiteParameter(DbType dbType, object value) : this(null, dbType, 0, null, DataRowVersion.Current)
		{
			this.Value = value;
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000AF480 File Offset: 0x000AA880
		public SQLiteParameter(DbType dbType, string sourceColumn) : this(null, dbType, 0, sourceColumn, DataRowVersion.Current)
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000AF491 File Offset: 0x000AA891
		public SQLiteParameter(DbType dbType, string sourceColumn, DataRowVersion rowVersion) : this(null, dbType, 0, sourceColumn, rowVersion)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000AF49E File Offset: 0x000AA89E
		public SQLiteParameter(string parameterName, DbType parameterType, int parameterSize) : this(parameterName, parameterType, parameterSize, null, DataRowVersion.Current)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000AF4AF File Offset: 0x000AA8AF
		public SQLiteParameter(string parameterName, DbType parameterType, int parameterSize, string sourceColumn) : this(parameterName, parameterType, parameterSize, sourceColumn, DataRowVersion.Current)
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000AF4C4 File Offset: 0x000AA8C4
		public SQLiteParameter(string parameterName, DbType parameterType, int parameterSize, string sourceColumn, DataRowVersion rowVersion)
		{
			this._parameterName = parameterName;
			this._dbType = (int)parameterType;
			this._sourceColumn = sourceColumn;
			this._rowVersion = rowVersion;
			this._objValue = null;
			this._dataSize = parameterSize;
			this._nullMapping = false;
			this._nullable = true;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000AF514 File Offset: 0x000AA914
		private SQLiteParameter(SQLiteParameter source) : this(source.ParameterName, (DbType)source._dbType, 0, source.Direction, source.IsNullable, 0, 0, source.SourceColumn, source.SourceVersion, source.Value)
		{
			this._nullMapping = source._nullMapping;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000AF560 File Offset: 0x000AA960
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public SQLiteParameter(string parameterName, DbType parameterType, int parameterSize, ParameterDirection direction, bool isNullable, byte precision, byte scale, string sourceColumn, DataRowVersion rowVersion, object value) : this(parameterName, parameterType, parameterSize, sourceColumn, rowVersion)
		{
			this.Direction = direction;
			this.IsNullable = isNullable;
			this.Value = value;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000AF587 File Offset: 0x000AA987
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public SQLiteParameter(string parameterName, DbType parameterType, int parameterSize, ParameterDirection direction, byte precision, byte scale, string sourceColumn, DataRowVersion rowVersion, bool sourceColumnNullMapping, object value) : this(parameterName, parameterType, parameterSize, sourceColumn, rowVersion)
		{
			this.Direction = direction;
			this.SourceColumnNullMapping = sourceColumnNullMapping;
			this.Value = value;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000AF5AE File Offset: 0x000AA9AE
		public SQLiteParameter(DbType parameterType, int parameterSize) : this(null, parameterType, parameterSize, null, DataRowVersion.Current)
		{
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000AF5BF File Offset: 0x000AA9BF
		public SQLiteParameter(DbType parameterType, int parameterSize, string sourceColumn) : this(null, parameterType, parameterSize, sourceColumn, DataRowVersion.Current)
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000AF5D0 File Offset: 0x000AA9D0
		public SQLiteParameter(DbType parameterType, int parameterSize, string sourceColumn, DataRowVersion rowVersion) : this(null, parameterType, parameterSize, sourceColumn, rowVersion)
		{
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000AF5DE File Offset: 0x000AA9DE
		// (set) Token: 0x0600010F RID: 271 RVA: 0x000AF5E6 File Offset: 0x000AA9E6
		public override bool IsNullable
		{
			get
			{
				return this._nullable;
			}
			set
			{
				this._nullable = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000110 RID: 272 RVA: 0x000AF5EF File Offset: 0x000AA9EF
		// (set) Token: 0x06000111 RID: 273 RVA: 0x000AF629 File Offset: 0x000AAA29
		[DbProviderSpecificTypeProperty(true)]
		[RefreshProperties(RefreshProperties.All)]
		public override DbType DbType
		{
			get
			{
				if (this._dbType != -1)
				{
					return (DbType)this._dbType;
				}
				if (this._objValue != null && this._objValue != DBNull.Value)
				{
					return SQLiteConvert.TypeToDbType(this._objValue.GetType());
				}
				return DbType.String;
			}
			set
			{
				this._dbType = (int)value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000AF632 File Offset: 0x000AAA32
		// (set) Token: 0x06000113 RID: 275 RVA: 0x000AF635 File Offset: 0x000AAA35
		public override ParameterDirection Direction
		{
			get
			{
				return ParameterDirection.Input;
			}
			set
			{
				if (value != ParameterDirection.Input)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000114 RID: 276 RVA: 0x000AF641 File Offset: 0x000AAA41
		// (set) Token: 0x06000115 RID: 277 RVA: 0x000AF649 File Offset: 0x000AAA49
		public override string ParameterName
		{
			get
			{
				return this._parameterName;
			}
			set
			{
				this._parameterName = value;
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x000AF652 File Offset: 0x000AAA52
		public override void ResetDbType()
		{
			this._dbType = -1;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000117 RID: 279 RVA: 0x000AF65B File Offset: 0x000AAA5B
		// (set) Token: 0x06000118 RID: 280 RVA: 0x000AF663 File Offset: 0x000AAA63
		[DefaultValue(0)]
		public override int Size
		{
			get
			{
				return this._dataSize;
			}
			set
			{
				this._dataSize = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000119 RID: 281 RVA: 0x000AF66C File Offset: 0x000AAA6C
		// (set) Token: 0x0600011A RID: 282 RVA: 0x000AF674 File Offset: 0x000AAA74
		public override string SourceColumn
		{
			get
			{
				return this._sourceColumn;
			}
			set
			{
				this._sourceColumn = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000AF67D File Offset: 0x000AAA7D
		// (set) Token: 0x0600011C RID: 284 RVA: 0x000AF685 File Offset: 0x000AAA85
		public override bool SourceColumnNullMapping
		{
			get
			{
				return this._nullMapping;
			}
			set
			{
				this._nullMapping = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000AF68E File Offset: 0x000AAA8E
		// (set) Token: 0x0600011E RID: 286 RVA: 0x000AF696 File Offset: 0x000AAA96
		public override DataRowVersion SourceVersion
		{
			get
			{
				return this._rowVersion;
			}
			set
			{
				this._rowVersion = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000AF69F File Offset: 0x000AAA9F
		// (set) Token: 0x06000120 RID: 288 RVA: 0x000AF6A7 File Offset: 0x000AAAA7
		[TypeConverter(typeof(StringConverter))]
		[RefreshProperties(RefreshProperties.All)]
		public override object Value
		{
			get
			{
				return this._objValue;
			}
			set
			{
				this._objValue = value;
				if (this._dbType == -1 && this._objValue != null && this._objValue != DBNull.Value)
				{
					this._dbType = (int)SQLiteConvert.TypeToDbType(this._objValue.GetType());
				}
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000AF6E4 File Offset: 0x000AAAE4
		public object Clone()
		{
			return new SQLiteParameter(this);
		}

		// Token: 0x04000078 RID: 120
		internal int _dbType;

		// Token: 0x04000079 RID: 121
		private DataRowVersion _rowVersion;

		// Token: 0x0400007A RID: 122
		private object _objValue;

		// Token: 0x0400007B RID: 123
		private string _sourceColumn;

		// Token: 0x0400007C RID: 124
		private string _parameterName;

		// Token: 0x0400007D RID: 125
		private int _dataSize;

		// Token: 0x0400007E RID: 126
		private bool _nullable;

		// Token: 0x0400007F RID: 127
		private bool _nullMapping;
	}
}
