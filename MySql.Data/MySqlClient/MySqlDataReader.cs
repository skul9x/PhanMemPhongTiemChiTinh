using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using MySql.Data.MySqlClient.Properties;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000C RID: 12
	public sealed class MySqlDataReader : DbDataReader, IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x06000062 RID: 98 RVA: 0x000049C4 File Offset: 0x000039C4
		internal MySqlDataReader(MySqlCommand cmd, PreparableStatement statement, CommandBehavior behavior)
		{
			this.command = cmd;
			this.connection = this.command.Connection;
			this.commandBehavior = behavior;
			this.driver = this.connection.driver;
			this.affectedRows = -1L;
			this.statement = statement;
			this.nextResultDone = false;
			this.fieldHashCS = new Hashtable();
			this.fieldHashCI = new Hashtable(StringComparer.InvariantCultureIgnoreCase);
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00004A3F File Offset: 0x00003A3F
		internal long InsertedId
		{
			get
			{
				return this.lastInsertId;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00004A47 File Offset: 0x00003A47
		internal CommandBehavior Behavior
		{
			get
			{
				return this.commandBehavior;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00004A4F File Offset: 0x00003A4F
		public override int Depth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00004A52 File Offset: 0x00003A52
		public override int FieldCount
		{
			get
			{
				if (this.fields != null)
				{
					return this.fields.Length;
				}
				return 0;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00004A66 File Offset: 0x00003A66
		public override bool HasRows
		{
			get
			{
				return this.hasRows;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00004A6E File Offset: 0x00003A6E
		public override bool IsClosed
		{
			get
			{
				return !this.isOpen;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00004A79 File Offset: 0x00003A79
		public override int RecordsAffected
		{
			get
			{
				return (int)this.affectedRows;
			}
		}

		// Token: 0x1700002C RID: 44
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x1700002D RID: 45
		public override object this[string name]
		{
			get
			{
				return this[this.GetOrdinal(name)];
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004A9C File Offset: 0x00003A9C
		public override void Close()
		{
			if (!this.isOpen)
			{
				return;
			}
			bool flag = (this.commandBehavior & CommandBehavior.CloseConnection) != CommandBehavior.Default;
			this.commandBehavior = CommandBehavior.Default;
			this.connection.Reader = null;
			if (!this.nextResultDone)
			{
				while (this.NextResult())
				{
				}
			}
			this.command.Close();
			if (flag)
			{
				this.connection.Close();
			}
			this.command = null;
			this.connection = null;
			this.isOpen = false;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004B13 File Offset: 0x00003B13
		public bool GetBoolean(string name)
		{
			return this.GetBoolean(this.GetOrdinal(name));
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004B22 File Offset: 0x00003B22
		public override bool GetBoolean(int i)
		{
			return Convert.ToBoolean(this.GetValue(i));
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00004B30 File Offset: 0x00003B30
		public byte GetByte(string name)
		{
			return this.GetByte(this.GetOrdinal(name));
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00004B40 File Offset: 0x00003B40
		public override byte GetByte(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, false);
			if (fieldValue is MySqlUByte)
			{
				return ((MySqlUByte)fieldValue).Value;
			}
			return (byte)((MySqlByte)fieldValue).Value;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00004B7C File Offset: 0x00003B7C
		public override long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			IMySqlValue fieldValue = this.GetFieldValue(i, false);
			if (!(fieldValue is MySqlBinary))
			{
				throw new MySqlException("GetBytes can only be called on binary columns");
			}
			MySqlBinary mySqlBinary = (MySqlBinary)fieldValue;
			if (buffer == null)
			{
				return (long)mySqlBinary.Value.Length;
			}
			if (bufferoffset >= buffer.Length || bufferoffset < 0)
			{
				throw new IndexOutOfRangeException("Buffer index must be a valid index in buffer");
			}
			if (buffer.Length < bufferoffset + length)
			{
				throw new ArgumentException("Buffer is not large enough to hold the requested data");
			}
			if (fieldOffset < 0L || (fieldOffset >= (long)mySqlBinary.Value.Length && (long)mySqlBinary.Value.Length != 0L))
			{
				throw new IndexOutOfRangeException("Data index must be a valid index in the field");
			}
			byte[] value = mySqlBinary.Value;
			if ((long)mySqlBinary.Value.Length < fieldOffset + (long)length)
			{
				length = (int)((long)mySqlBinary.Value.Length - fieldOffset);
			}
			Buffer.BlockCopy(value, (int)fieldOffset, buffer, bufferoffset, length);
			return (long)length;
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004C5A File Offset: 0x00003C5A
		public char GetChar(string name)
		{
			return this.GetChar(this.GetOrdinal(name));
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004C6C File Offset: 0x00003C6C
		public override char GetChar(int i)
		{
			string @string = this.GetString(i);
			return @string[0];
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004C88 File Offset: 0x00003C88
		public override long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			string @string = this.GetString(i);
			if (buffer == null)
			{
				return (long)@string.Length;
			}
			if (bufferoffset >= buffer.Length || bufferoffset < 0)
			{
				throw new IndexOutOfRangeException("Buffer index must be a valid index in buffer");
			}
			if (buffer.Length < bufferoffset + length)
			{
				throw new ArgumentException("Buffer is not large enough to hold the requested data");
			}
			if (fieldoffset < 0L || fieldoffset >= (long)@string.Length)
			{
				throw new IndexOutOfRangeException("Field offset must be a valid index in the field");
			}
			if (@string.Length < length)
			{
				length = @string.Length;
			}
			@string.CopyTo((int)fieldoffset, buffer, bufferoffset, length);
			return (long)length;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00004D21 File Offset: 0x00003D21
		public override string GetDataTypeName(int i)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			return this.values[i].MySqlTypeName;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004D54 File Offset: 0x00003D54
		public MySqlDateTime GetMySqlDateTime(string column)
		{
			return this.GetMySqlDateTime(this.GetOrdinal(column));
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00004D63 File Offset: 0x00003D63
		public MySqlDateTime GetMySqlDateTime(int column)
		{
			return (MySqlDateTime)this.GetFieldValue(column, true);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00004D72 File Offset: 0x00003D72
		public DateTime GetDateTime(string column)
		{
			return this.GetDateTime(this.GetOrdinal(column));
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00004D84 File Offset: 0x00003D84
		public override DateTime GetDateTime(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			MySqlDateTime mySqlDateTime;
			if (fieldValue is MySqlDateTime)
			{
				mySqlDateTime = (MySqlDateTime)fieldValue;
			}
			else
			{
				string @string = this.GetString(i);
				mySqlDateTime = MySqlDateTime.Parse(@string, this.connection.driver.Version);
			}
			if (this.connection.Settings.ConvertZeroDateTime && !mySqlDateTime.IsValidDateTime)
			{
				return DateTime.MinValue;
			}
			return mySqlDateTime.GetDateTime();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004DF2 File Offset: 0x00003DF2
		public decimal GetDecimal(string column)
		{
			return this.GetDecimal(this.GetOrdinal(column));
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004E04 File Offset: 0x00003E04
		public override decimal GetDecimal(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlDecimal)
			{
				return ((MySqlDecimal)fieldValue).Value;
			}
			return Convert.ToDecimal(fieldValue.Value);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00004E3C File Offset: 0x00003E3C
		public double GetDouble(string column)
		{
			return this.GetDouble(this.GetOrdinal(column));
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004E4C File Offset: 0x00003E4C
		public override double GetDouble(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlDouble)
			{
				return ((MySqlDouble)fieldValue).Value;
			}
			return Convert.ToDouble(fieldValue.Value);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004E84 File Offset: 0x00003E84
		public override Type GetFieldType(int i)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			if (!(this.values[i] is MySqlDateTime))
			{
				return this.values[i].SystemType;
			}
			if (!this.connection.Settings.AllowZeroDateTime)
			{
				return typeof(DateTime);
			}
			return typeof(MySqlDateTime);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004EF9 File Offset: 0x00003EF9
		public float GetFloat(string column)
		{
			return this.GetFloat(this.GetOrdinal(column));
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00004F08 File Offset: 0x00003F08
		public override float GetFloat(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlSingle)
			{
				return ((MySqlSingle)fieldValue).Value;
			}
			return Convert.ToSingle(fieldValue.Value);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004F40 File Offset: 0x00003F40
		public Guid GetGuid(string column)
		{
			return this.GetGuid(this.GetOrdinal(column));
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004F4F File Offset: 0x00003F4F
		public override Guid GetGuid(int i)
		{
			return new Guid(this.GetString(i));
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004F5D File Offset: 0x00003F5D
		public short GetInt16(string column)
		{
			return this.GetInt16(this.GetOrdinal(column));
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004F6C File Offset: 0x00003F6C
		public override short GetInt16(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlInt16)
			{
				return ((MySqlInt16)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[i].ColumnName, fieldValue.MySqlTypeName, "Int16");
			return ((IConvertible)fieldValue.Value).ToInt16(null);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004FDD File Offset: 0x00003FDD
		public int GetInt32(string column)
		{
			return this.GetInt32(this.GetOrdinal(column));
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004FEC File Offset: 0x00003FEC
		public override int GetInt32(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlInt32)
			{
				return ((MySqlInt32)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[i].ColumnName, fieldValue.MySqlTypeName, "Int32");
			return ((IConvertible)fieldValue.Value).ToInt32(null);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x0000505D File Offset: 0x0000405D
		public long GetInt64(string column)
		{
			return this.GetInt64(this.GetOrdinal(column));
		}

		// Token: 0x06000088 RID: 136 RVA: 0x0000506C File Offset: 0x0000406C
		public override long GetInt64(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlInt64)
			{
				return ((MySqlInt64)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[i].ColumnName, fieldValue.MySqlTypeName, "Int64");
			return ((IConvertible)fieldValue.Value).ToInt64(null);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x000050DD File Offset: 0x000040DD
		public override string GetName(int i)
		{
			return this.fields[i].ColumnName;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000050EC File Offset: 0x000040EC
		public override int GetOrdinal(string name)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			object obj = this.fieldHashCS[name];
			if (obj != null)
			{
				return (int)obj;
			}
			obj = this.fieldHashCI[name];
			if (obj != null)
			{
				return (int)obj;
			}
			throw new IndexOutOfRangeException("Could not find specified column in results");
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00005144 File Offset: 0x00004144
		public override DataTable GetSchemaTable()
		{
			if (this.fields == null || this.fields.Length == 0)
			{
				return null;
			}
			DataTable dataTable = new DataTable("SchemaTable");
			dataTable.Columns.Add("ColumnName", typeof(string));
			dataTable.Columns.Add("ColumnOrdinal", typeof(int));
			dataTable.Columns.Add("ColumnSize", typeof(int));
			dataTable.Columns.Add("NumericPrecision", typeof(int));
			dataTable.Columns.Add("NumericScale", typeof(int));
			dataTable.Columns.Add("IsUnique", typeof(bool));
			dataTable.Columns.Add("IsKey", typeof(bool));
			DataColumn dataColumn = dataTable.Columns["IsKey"];
			dataColumn.AllowDBNull = true;
			dataTable.Columns.Add("BaseCatalogName", typeof(string));
			dataTable.Columns.Add("BaseColumnName", typeof(string));
			dataTable.Columns.Add("BaseSchemaName", typeof(string));
			dataTable.Columns.Add("BaseTableName", typeof(string));
			dataTable.Columns.Add("DataType", typeof(Type));
			dataTable.Columns.Add("AllowDBNull", typeof(bool));
			dataTable.Columns.Add("ProviderType", typeof(int));
			dataTable.Columns.Add("IsAliased", typeof(bool));
			dataTable.Columns.Add("IsExpression", typeof(bool));
			dataTable.Columns.Add("IsIdentity", typeof(bool));
			dataTable.Columns.Add("IsAutoIncrement", typeof(bool));
			dataTable.Columns.Add("IsRowVersion", typeof(bool));
			dataTable.Columns.Add("IsHidden", typeof(bool));
			dataTable.Columns.Add("IsLong", typeof(bool));
			dataTable.Columns.Add("IsReadOnly", typeof(bool));
			int num = 1;
			for (int i = 0; i < this.fields.Length; i++)
			{
				MySqlField mySqlField = this.fields[i];
				DataRow dataRow = dataTable.NewRow();
				dataRow["ColumnName"] = mySqlField.ColumnName;
				dataRow["ColumnOrdinal"] = num++;
				dataRow["ColumnSize"] = (mySqlField.IsTextField ? (mySqlField.ColumnLength / mySqlField.MaxLength) : mySqlField.ColumnLength);
				int precision = (int)mySqlField.Precision;
				int scale = (int)mySqlField.Scale;
				if (precision != -1)
				{
					dataRow["NumericPrecision"] = (short)precision;
				}
				if (scale != -1)
				{
					dataRow["NumericScale"] = (short)scale;
				}
				dataRow["DataType"] = this.GetFieldType(i);
				dataRow["ProviderType"] = (int)mySqlField.Type;
				dataRow["IsLong"] = (mySqlField.IsBlob && mySqlField.ColumnLength > 255);
				dataRow["AllowDBNull"] = mySqlField.AllowsNull;
				dataRow["IsReadOnly"] = false;
				dataRow["IsRowVersion"] = false;
				dataRow["IsUnique"] = mySqlField.IsUnique;
				dataRow["IsKey"] = mySqlField.IsPrimaryKey;
				dataRow["IsAutoIncrement"] = mySqlField.IsAutoIncrement;
				dataRow["BaseSchemaName"] = mySqlField.DatabaseName;
				dataRow["BaseCatalogName"] = null;
				dataRow["BaseTableName"] = mySqlField.RealTableName;
				dataRow["BaseColumnName"] = mySqlField.OriginalColumnName;
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000055D4 File Offset: 0x000045D4
		public string GetString(string column)
		{
			return this.GetString(this.GetOrdinal(column));
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000055E4 File Offset: 0x000045E4
		public override string GetString(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlBinary)
			{
				byte[] value = ((MySqlBinary)fieldValue).Value;
				return this.fields[i].Encoding.GetString(value, 0, value.Length);
			}
			return fieldValue.Value.ToString();
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00005634 File Offset: 0x00004634
		public TimeSpan GetTimeSpan(string column)
		{
			return this.GetTimeSpan(this.GetOrdinal(column));
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00005644 File Offset: 0x00004644
		public TimeSpan GetTimeSpan(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			return ((MySqlTimeSpan)fieldValue).Value;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00005668 File Offset: 0x00004668
		public override object GetValue(int i)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			IMySqlValue fieldValue = this.GetFieldValue(i, false);
			if (fieldValue.IsNull)
			{
				return DBNull.Value;
			}
			if (!(fieldValue is MySqlDateTime))
			{
				return fieldValue.Value;
			}
			MySqlDateTime mySqlDateTime = (MySqlDateTime)fieldValue;
			if (!mySqlDateTime.IsValidDateTime && this.connection.Settings.ConvertZeroDateTime)
			{
				return DateTime.MinValue;
			}
			if (this.connection.Settings.AllowZeroDateTime)
			{
				return fieldValue;
			}
			return mySqlDateTime.GetDateTime();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0000570C File Offset: 0x0000470C
		public override int GetValues(object[] values)
		{
			if (!this.hasRead)
			{
				return 0;
			}
			int num = Math.Min(values.Length, this.fields.Length);
			for (int i = 0; i < num; i++)
			{
				values[i] = this.GetValue(i);
			}
			return num;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0000574B File Offset: 0x0000474B
		public ushort GetUInt16(string column)
		{
			return this.GetUInt16(this.GetOrdinal(column));
		}

		// Token: 0x06000093 RID: 147 RVA: 0x0000575C File Offset: 0x0000475C
		public ushort GetUInt16(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			if (fieldValue is MySqlUInt16)
			{
				return ((MySqlUInt16)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[column].ColumnName, fieldValue.MySqlTypeName, "UInt16");
			return Convert.ToUInt16(fieldValue.Value);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000057C7 File Offset: 0x000047C7
		public uint GetUInt32(string column)
		{
			return this.GetUInt32(this.GetOrdinal(column));
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000057D8 File Offset: 0x000047D8
		public uint GetUInt32(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			if (fieldValue is MySqlUInt32)
			{
				return ((MySqlUInt32)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[column].ColumnName, fieldValue.MySqlTypeName, "UInt32");
			return Convert.ToUInt32(fieldValue.Value);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005843 File Offset: 0x00004843
		public ulong GetUInt64(string column)
		{
			return this.GetUInt64(this.GetOrdinal(column));
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00005854 File Offset: 0x00004854
		public ulong GetUInt64(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			if (fieldValue is MySqlUInt64)
			{
				return ((MySqlUInt64)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[column].ColumnName, fieldValue.MySqlTypeName, "UInt64");
			return Convert.ToUInt64(fieldValue.Value);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000058BF File Offset: 0x000048BF
		IDataReader IDataRecord.GetData(int i)
		{
			return base.GetData(i);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000058C8 File Offset: 0x000048C8
		public override bool IsDBNull(int i)
		{
			return DBNull.Value == this.GetValue(i);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000058D8 File Offset: 0x000048D8
		private long GetResultSet()
		{
			long num2;
			for (;;)
			{
				ulong num = 0UL;
				num2 = this.driver.ReadResult(ref num, ref this.lastInsertId);
				if (num2 > 0L)
				{
					break;
				}
				if (num2 == 0L)
				{
					this.command.lastInsertedId = this.lastInsertId;
					if (this.affectedRows == -1L)
					{
						this.affectedRows = (long)num;
					}
					else
					{
						this.affectedRows += (long)num;
					}
				}
				else if (num2 == -1L && !this.statement.ExecuteNext())
				{
					goto Block_4;
				}
			}
			return num2;
			Block_4:
			return -1L;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005950 File Offset: 0x00004950
		public override bool NextResult()
		{
			if (!this.isOpen)
			{
				throw new MySqlException(Resources.NextResultIsClosed);
			}
			bool flag = this.fields == null;
			if (this.fields != null)
			{
				this.ClearCurrentResultset();
				this.fields = null;
			}
			if (!flag && (this.commandBehavior & CommandBehavior.SingleResult) != CommandBehavior.Default)
			{
				return false;
			}
			bool result;
			try
			{
				long resultSet = this.GetResultSet();
				if (resultSet == -1L)
				{
					this.nextResultDone = true;
					this.hasRows = (this.canRead = false);
					result = false;
				}
				else
				{
					if (this.connection.Settings.UseUsageAdvisor)
					{
						if ((this.connection.driver.ServerStatus & ServerStatusFlags.NoIndex) != (ServerStatusFlags)0)
						{
							this.connection.UsageAdvisor.UsingNoIndex(this.command.CommandText);
						}
						if ((this.connection.driver.ServerStatus & ServerStatusFlags.BadIndex) != (ServerStatusFlags)0)
						{
							this.connection.UsageAdvisor.UsingBadIndex(this.command.CommandText);
						}
					}
					this.fields = this.driver.ReadColumnMetadata((int)resultSet);
					this.fieldHashCS.Clear();
					this.fieldHashCI.Clear();
					this.values = new IMySqlValue[this.fields.Length];
					for (int i = 0; i < this.fields.Length; i++)
					{
						string columnName = this.fields[i].ColumnName;
						if (!this.fieldHashCS.ContainsKey(columnName))
						{
							this.fieldHashCS.Add(columnName, i);
							this.fieldHashCI.Add(columnName, i);
						}
						this.values[i] = this.fields[i].GetValueObject();
					}
					this.hasRead = false;
					this.uaFieldsUsed = new bool[this.fields.Length];
					this.hasRows = (this.canRead = this.driver.FetchDataRow(this.statement.StatementId, 0, this.fields.Length));
					result = true;
				}
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.connection.Abort();
				}
				this.nextResultDone = true;
				this.hasRows = (this.canRead = false);
				if (this.command.TimedOut)
				{
					throw new MySqlException(Resources.Timeout);
				}
				if (ex.Number == 0)
				{
					throw new MySqlException(Resources.FatalErrorReadingResult, ex);
				}
				throw;
			}
			return result;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005BB0 File Offset: 0x00004BB0
		public override bool Read()
		{
			if (!this.isOpen)
			{
				throw new MySqlException("Invalid attempt to Read when reader is closed.");
			}
			if (!this.canRead)
			{
				return false;
			}
			if (this.Behavior == CommandBehavior.SingleRow && this.hasRead)
			{
				return false;
			}
			bool result;
			try
			{
				bool flag = (this.Behavior & CommandBehavior.SequentialAccess) != CommandBehavior.Default;
				this.seqIndex = -1;
				if (this.hasRead)
				{
					this.canRead = this.driver.FetchDataRow(this.statement.StatementId, 0, this.fields.Length);
				}
				this.hasRead = true;
				if (this.canRead && !flag)
				{
					for (int i = 0; i < this.fields.Length; i++)
					{
						this.values[i] = this.driver.ReadColumnValue(i, this.fields[i], this.values[i]);
					}
				}
				result = this.canRead;
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.connection.Abort();
				}
				if (ex.Number != 1317)
				{
					throw new MySqlException(Resources.FatalErrorDuringRead, ex);
				}
				this.nextResultDone = true;
				this.canRead = false;
				if (this.command.TimedOut)
				{
					throw new MySqlException(Resources.Timeout);
				}
				result = false;
			}
			return result;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005CEC File Offset: 0x00004CEC
		private IMySqlValue GetFieldValue(int index, bool checkNull)
		{
			if (index < 0 || index >= this.fields.Length)
			{
				throw new ArgumentException("You have specified an invalid column ordinal.");
			}
			if (!this.hasRead)
			{
				throw new MySqlException("Invalid attempt to access a field before calling Read()");
			}
			this.uaFieldsUsed[index] = true;
			if ((this.commandBehavior & CommandBehavior.SequentialAccess) != CommandBehavior.Default && index != this.seqIndex)
			{
				if (index < this.seqIndex)
				{
					throw new MySqlException("Invalid attempt to read a prior column using SequentialAccess");
				}
				while (this.seqIndex < index - 1)
				{
					this.driver.SkipColumnValue(this.values[++this.seqIndex]);
				}
				this.values[index] = this.driver.ReadColumnValue(index, this.fields[index], this.values[index]);
				this.seqIndex = index;
			}
			IMySqlValue mySqlValue = this.values[index];
			if (checkNull && mySqlValue.IsNull)
			{
				throw new SqlNullValueException();
			}
			return mySqlValue;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00005DCC File Offset: 0x00004DCC
		private void ClearCurrentResultset()
		{
			if (!this.canRead)
			{
				return;
			}
			while (this.driver.SkipDataRow())
			{
			}
			if (!this.connection.Settings.UseUsageAdvisor)
			{
				return;
			}
			if (this.canRead)
			{
				this.connection.UsageAdvisor.ReadPartialResultSet(this.command.CommandText);
			}
			bool flag = true;
			foreach (bool flag2 in this.uaFieldsUsed)
			{
				flag = (flag && flag2);
			}
			if (!flag)
			{
				this.connection.UsageAdvisor.ReadPartialRowSet(this.command.CommandText, this.uaFieldsUsed, this.fields);
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00005E6E File Offset: 0x00004E6E
		public override IEnumerator GetEnumerator()
		{
			return new DbEnumerator(this, (this.commandBehavior & CommandBehavior.CloseConnection) != CommandBehavior.Default);
		}

		// Token: 0x0400004B RID: 75
		private bool isOpen = true;

		// Token: 0x0400004C RID: 76
		private MySqlField[] fields;

		// Token: 0x0400004D RID: 77
		internal IMySqlValue[] values;

		// Token: 0x0400004E RID: 78
		private CommandBehavior commandBehavior;

		// Token: 0x0400004F RID: 79
		private MySqlCommand command;

		// Token: 0x04000050 RID: 80
		private bool canRead;

		// Token: 0x04000051 RID: 81
		private bool hasRows;

		// Token: 0x04000052 RID: 82
		private long affectedRows;

		// Token: 0x04000053 RID: 83
		private bool[] uaFieldsUsed;

		// Token: 0x04000054 RID: 84
		private Driver driver;

		// Token: 0x04000055 RID: 85
		private long lastInsertId;

		// Token: 0x04000056 RID: 86
		private PreparableStatement statement;

		// Token: 0x04000057 RID: 87
		private int seqIndex;

		// Token: 0x04000058 RID: 88
		private bool hasRead;

		// Token: 0x04000059 RID: 89
		private bool nextResultDone;

		// Token: 0x0400005A RID: 90
		private Hashtable fieldHashCS;

		// Token: 0x0400005B RID: 91
		private Hashtable fieldHashCI;

		// Token: 0x0400005C RID: 92
		private MySqlConnection connection;
	}
}
