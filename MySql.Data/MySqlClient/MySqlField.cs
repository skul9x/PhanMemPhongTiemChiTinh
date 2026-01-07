using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MySql.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200003D RID: 61
	internal class MySqlField
	{
		// Token: 0x0600030B RID: 779 RVA: 0x00013EBB File Offset: 0x00012EBB
		public MySqlField(MySqlConnection connection)
		{
			this.connection = connection;
			this.connVersion = connection.driver.Version;
			this.maxLength = 1;
			this.binaryOk = true;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00013EE9 File Offset: 0x00012EE9
		// (set) Token: 0x0600030D RID: 781 RVA: 0x00013EF1 File Offset: 0x00012EF1
		public int CharacterSetIndex
		{
			get
			{
				return this.charSetIndex;
			}
			set
			{
				this.charSetIndex = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00013EFA File Offset: 0x00012EFA
		public MySqlDbType Type
		{
			get
			{
				return this.mySqlDbType;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00013F02 File Offset: 0x00012F02
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00013F0A File Offset: 0x00012F0A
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

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00013F13 File Offset: 0x00012F13
		// (set) Token: 0x06000312 RID: 786 RVA: 0x00013F1B File Offset: 0x00012F1B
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

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00013F24 File Offset: 0x00012F24
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00013F2C File Offset: 0x00012F2C
		public int MaxLength
		{
			get
			{
				return this.maxLength;
			}
			set
			{
				this.maxLength = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00013F35 File Offset: 0x00012F35
		public ColumnFlags Flags
		{
			get
			{
				return this.colFlags;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00013F3D File Offset: 0x00012F3D
		public bool IsAutoIncrement
		{
			get
			{
				return (this.colFlags & ColumnFlags.AUTO_INCREMENT) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00013F4E File Offset: 0x00012F4E
		public bool IsNumeric
		{
			get
			{
				return (this.colFlags & ColumnFlags.NUMBER) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00013F5F File Offset: 0x00012F5F
		public bool AllowsNull
		{
			get
			{
				return (this.colFlags & ColumnFlags.NOT_NULL) == (ColumnFlags)0;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00013F6C File Offset: 0x00012F6C
		public bool IsUnique
		{
			get
			{
				return (this.colFlags & ColumnFlags.UNIQUE_KEY) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600031A RID: 794 RVA: 0x00013F79 File Offset: 0x00012F79
		public bool IsPrimaryKey
		{
			get
			{
				return (this.colFlags & ColumnFlags.PRIMARY_KEY) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00013F88 File Offset: 0x00012F88
		public bool IsBlob
		{
			get
			{
				return (this.mySqlDbType >= MySqlDbType.TinyBlob && this.mySqlDbType <= MySqlDbType.Blob) || (this.mySqlDbType >= MySqlDbType.TinyText && this.mySqlDbType <= MySqlDbType.Text) || (this.colFlags & ColumnFlags.BLOB) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600031C RID: 796 RVA: 0x00013FD7 File Offset: 0x00012FD7
		public bool IsBinary
		{
			get
			{
				if (this.connVersion.isAtLeast(4, 1, 0))
				{
					return this.binaryOk && this.CharacterSetIndex == 63;
				}
				return this.binaryOk && (this.colFlags & ColumnFlags.BINARY) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00014017 File Offset: 0x00013017
		public bool IsUnsigned
		{
			get
			{
				return (this.colFlags & ColumnFlags.UNSIGNED) > (ColumnFlags)0;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600031E RID: 798 RVA: 0x00014025 File Offset: 0x00013025
		public bool IsTextField
		{
			get
			{
				return this.Type == MySqlDbType.VarString || this.Type == MySqlDbType.VarChar || (this.IsBlob && !this.IsBinary);
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00014054 File Offset: 0x00013054
		public void SetTypeAndFlags(MySqlDbType type, ColumnFlags flags)
		{
			this.colFlags = flags;
			this.mySqlDbType = type;
			if (string.IsNullOrEmpty(this.TableName) && string.IsNullOrEmpty(this.RealTableName) && this.connection.Settings.FunctionsReturnString)
			{
				this.mySqlDbType = MySqlDbType.VarString;
				this.binaryOk = false;
			}
			if (this.IsUnsigned)
			{
				switch (type)
				{
				case MySqlDbType.Byte:
					this.mySqlDbType = MySqlDbType.UByte;
					return;
				case MySqlDbType.Int16:
					this.mySqlDbType = MySqlDbType.UInt16;
					return;
				case MySqlDbType.Int32:
					this.mySqlDbType = MySqlDbType.UInt32;
					return;
				case MySqlDbType.Int64:
					this.mySqlDbType = MySqlDbType.UInt64;
					return;
				case MySqlDbType.Int24:
					this.mySqlDbType = MySqlDbType.UInt24;
					return;
				}
			}
			if (this.IsBlob)
			{
				if (this.IsBinary && this.connection.Settings.TreatBlobsAsUTF8)
				{
					bool flag = false;
					Regex blobAsUTF8IncludeRegex = this.connection.Settings.BlobAsUTF8IncludeRegex;
					Regex blobAsUTF8ExcludeRegex = this.connection.Settings.BlobAsUTF8ExcludeRegex;
					if (blobAsUTF8IncludeRegex != null && blobAsUTF8IncludeRegex.IsMatch(this.ColumnName))
					{
						flag = true;
					}
					else if (blobAsUTF8IncludeRegex == null && blobAsUTF8ExcludeRegex != null && !blobAsUTF8ExcludeRegex.IsMatch(this.ColumnName))
					{
						flag = true;
					}
					if (flag)
					{
						this.binaryOk = false;
						this.Encoding = Encoding.GetEncoding("UTF-8");
						this.charSetIndex = -1;
						this.maxLength = 4;
					}
				}
				if (!this.IsBinary)
				{
					if (type == MySqlDbType.TinyBlob)
					{
						this.mySqlDbType = MySqlDbType.TinyText;
					}
					else if (type == MySqlDbType.MediumBlob)
					{
						this.mySqlDbType = MySqlDbType.MediumText;
					}
					else if (type == MySqlDbType.Blob)
					{
						this.mySqlDbType = MySqlDbType.Text;
					}
					else if (type == MySqlDbType.LongBlob)
					{
						this.mySqlDbType = MySqlDbType.LongText;
					}
				}
			}
			if (this.connection.Settings.RespectBinaryFlags)
			{
				this.CheckForExceptions();
			}
			if (!this.IsBinary)
			{
				return;
			}
			if (this.connection.Settings.RespectBinaryFlags)
			{
				if (type == MySqlDbType.String)
				{
					this.mySqlDbType = MySqlDbType.Binary;
					return;
				}
				if (type == MySqlDbType.VarChar || type == MySqlDbType.VarString)
				{
					this.mySqlDbType = MySqlDbType.VarBinary;
				}
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00014278 File Offset: 0x00013278
		private void CheckForExceptions()
		{
			string text = string.Empty;
			if (this.OriginalColumnName != null)
			{
				text = this.OriginalColumnName.ToLower(CultureInfo.InvariantCulture);
			}
			if (text.StartsWith("char("))
			{
				this.binaryOk = false;
				return;
			}
			if (this.connection.IsExecutingBuggyQuery)
			{
				this.binaryOk = false;
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000142D0 File Offset: 0x000132D0
		public IMySqlValue GetValueObject()
		{
			IMySqlValue mySqlValue = MySqlField.GetIMySqlValue(this.Type);
			if (mySqlValue is MySqlByte && this.ColumnLength == 1 && this.MaxLength == 1 && this.connection.Settings.TreatTinyAsBoolean)
			{
				MySqlByte mySqlByte = (MySqlByte)mySqlValue;
				mySqlByte.TreatAsBoolean = true;
				mySqlValue = mySqlByte;
			}
			else if (this.Type == MySqlDbType.Binary && this.ColumnLength == 16)
			{
				MySqlBinary mySqlBinary = (MySqlBinary)mySqlValue;
				mySqlBinary.IsGuid = true;
				mySqlValue = mySqlBinary;
			}
			return mySqlValue;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0001435C File Offset: 0x0001335C
		public static IMySqlValue GetIMySqlValue(MySqlDbType type)
		{
			if (type <= MySqlDbType.Geometry)
			{
				switch (type)
				{
				case MySqlDbType.Decimal:
					break;
				case MySqlDbType.Byte:
					return default(MySqlByte);
				case MySqlDbType.Int16:
					return default(MySqlInt16);
				case MySqlDbType.Int32:
				case MySqlDbType.Int24:
				case MySqlDbType.Year:
					return new MySqlInt32(type, true);
				case MySqlDbType.Float:
					return default(MySqlSingle);
				case MySqlDbType.Double:
					return default(MySqlDouble);
				case (MySqlDbType)6:
				case MySqlDbType.VarString:
					goto IL_1C9;
				case MySqlDbType.Timestamp:
				case MySqlDbType.Date:
				case MySqlDbType.DateTime:
				case MySqlDbType.Newdate:
					return new MySqlDateTime(type, true);
				case MySqlDbType.Int64:
					return default(MySqlInt64);
				case MySqlDbType.Time:
					return default(MySqlTimeSpan);
				case MySqlDbType.Bit:
					return default(MySqlBit);
				default:
					switch (type)
					{
					case MySqlDbType.NewDecimal:
						break;
					case MySqlDbType.Enum:
					case MySqlDbType.Set:
					case MySqlDbType.VarChar:
					case MySqlDbType.String:
						goto IL_1C9;
					case MySqlDbType.TinyBlob:
					case MySqlDbType.MediumBlob:
					case MySqlDbType.LongBlob:
					case MySqlDbType.Blob:
					case MySqlDbType.Geometry:
						goto IL_1D6;
					default:
						goto IL_1E3;
					}
					break;
				}
				return default(MySqlDecimal);
			}
			switch (type)
			{
			case MySqlDbType.UByte:
				return default(MySqlUByte);
			case MySqlDbType.UInt16:
				return default(MySqlUInt16);
			case MySqlDbType.UInt32:
			case MySqlDbType.UInt24:
				return new MySqlUInt32(type, true);
			case (MySqlDbType)504:
			case (MySqlDbType)505:
			case (MySqlDbType)506:
			case (MySqlDbType)507:
				goto IL_1E3;
			case MySqlDbType.UInt64:
				return default(MySqlUInt64);
			default:
				switch (type)
				{
				case MySqlDbType.Binary:
				case MySqlDbType.VarBinary:
					goto IL_1D6;
				default:
					switch (type)
					{
					case MySqlDbType.TinyText:
					case MySqlDbType.MediumText:
					case MySqlDbType.LongText:
					case MySqlDbType.Text:
						break;
					default:
						goto IL_1E3;
					}
					break;
				}
				break;
			}
			IL_1C9:
			return new MySqlString(type, true);
			IL_1D6:
			return new MySqlBinary(type, true);
			IL_1E3:
			throw new MySqlException("Unknown data type");
		}

		// Token: 0x04000248 RID: 584
		public string CatalogName;

		// Token: 0x04000249 RID: 585
		public int ColumnLength;

		// Token: 0x0400024A RID: 586
		public string ColumnName;

		// Token: 0x0400024B RID: 587
		public string OriginalColumnName;

		// Token: 0x0400024C RID: 588
		public string TableName;

		// Token: 0x0400024D RID: 589
		public string RealTableName;

		// Token: 0x0400024E RID: 590
		public string DatabaseName;

		// Token: 0x0400024F RID: 591
		public Encoding Encoding;

		// Token: 0x04000250 RID: 592
		public int maxLength;

		// Token: 0x04000251 RID: 593
		protected ColumnFlags colFlags;

		// Token: 0x04000252 RID: 594
		protected int charSetIndex;

		// Token: 0x04000253 RID: 595
		protected byte precision;

		// Token: 0x04000254 RID: 596
		protected byte scale;

		// Token: 0x04000255 RID: 597
		protected MySqlDbType mySqlDbType;

		// Token: 0x04000256 RID: 598
		protected DBVersion connVersion;

		// Token: 0x04000257 RID: 599
		protected MySqlConnection connection;

		// Token: 0x04000258 RID: 600
		protected bool binaryOk;
	}
}
