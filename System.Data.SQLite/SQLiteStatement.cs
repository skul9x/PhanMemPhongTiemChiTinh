using System;
using System.Globalization;

namespace System.Data.SQLite
{
	// Token: 0x02000036 RID: 54
	internal sealed class SQLiteStatement : IDisposable
	{
		// Token: 0x060002C6 RID: 710 RVA: 0x000B209C File Offset: 0x000AD49C
		internal SQLiteStatement(SQLiteBase sqlbase, SQLiteStatementHandle stmt, string strCommand, SQLiteStatement previous)
		{
			this._sql = sqlbase;
			this._sqlite_stmt = stmt;
			this._sqlStatement = strCommand;
			int num = 0;
			int num2 = this._sql.Bind_ParamCount(this);
			if (num2 > 0)
			{
				if (previous != null)
				{
					num = previous._unnamedParameters;
				}
				this._paramNames = new string[num2];
				this._paramValues = new SQLiteParameter[num2];
				for (int i = 0; i < num2; i++)
				{
					string text = this._sql.Bind_ParamName(this, i + 1);
					if (string.IsNullOrEmpty(text))
					{
						text = string.Format(CultureInfo.InvariantCulture, ";{0}", new object[]
						{
							num
						});
						num++;
						this._unnamedParameters++;
					}
					this._paramNames[i] = text;
					this._paramValues[i] = null;
				}
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x000B216C File Offset: 0x000AD56C
		internal bool MapParameter(string s, SQLiteParameter p)
		{
			if (this._paramNames == null)
			{
				return false;
			}
			int num = 0;
			if (s.Length > 0 && ":$@;".IndexOf(s[0]) == -1)
			{
				num = 1;
			}
			int num2 = this._paramNames.Length;
			for (int i = 0; i < num2; i++)
			{
				if (string.Compare(this._paramNames[i], num, s, 0, Math.Max(this._paramNames[i].Length - num, s.Length), true, CultureInfo.InvariantCulture) == 0)
				{
					this._paramValues[i] = p;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x000B21F7 File Offset: 0x000AD5F7
		public void Dispose()
		{
			if (this._sqlite_stmt != null)
			{
				this._sqlite_stmt.Dispose();
			}
			this._sqlite_stmt = null;
			this._paramNames = null;
			this._paramValues = null;
			this._sql = null;
			this._sqlStatement = null;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x000B2230 File Offset: 0x000AD630
		internal void BindParameters()
		{
			if (this._paramNames == null)
			{
				return;
			}
			int num = this._paramNames.Length;
			for (int i = 0; i < num; i++)
			{
				this.BindParameter(i + 1, this._paramValues[i]);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x000B226C File Offset: 0x000AD66C
		private void BindParameter(int index, SQLiteParameter param)
		{
			if (param == null)
			{
				throw new SQLiteException(1, "Insufficient parameters supplied to the command");
			}
			object value = param.Value;
			DbType dbType = param.DbType;
			if (Convert.IsDBNull(value) || value == null)
			{
				this._sql.Bind_Null(this, index);
				return;
			}
			if (dbType == DbType.Object)
			{
				dbType = SQLiteConvert.TypeToDbType(value.GetType());
			}
			switch (dbType)
			{
			case DbType.Binary:
				this._sql.Bind_Blob(this, index, (byte[])value);
				return;
			case DbType.Byte:
			case DbType.Boolean:
			case DbType.Int16:
			case DbType.Int32:
			case DbType.SByte:
			case DbType.UInt16:
			case DbType.UInt32:
				this._sql.Bind_Int32(this, index, Convert.ToInt32(value, CultureInfo.CurrentCulture));
				return;
			case DbType.Currency:
			case DbType.Double:
			case DbType.Single:
				this._sql.Bind_Double(this, index, Convert.ToDouble(value, CultureInfo.CurrentCulture));
				return;
			case DbType.Date:
			case DbType.DateTime:
			case DbType.Time:
				this._sql.Bind_DateTime(this, index, Convert.ToDateTime(value, CultureInfo.CurrentCulture));
				return;
			case DbType.Decimal:
				this._sql.Bind_Text(this, index, Convert.ToDecimal(value, CultureInfo.CurrentCulture).ToString(CultureInfo.InvariantCulture));
				return;
			case DbType.Guid:
				if (this._command.Connection._binaryGuid)
				{
					this._sql.Bind_Blob(this, index, ((Guid)value).ToByteArray());
					return;
				}
				this._sql.Bind_Text(this, index, value.ToString());
				return;
			case DbType.Int64:
			case DbType.UInt64:
				this._sql.Bind_Int64(this, index, Convert.ToInt64(value, CultureInfo.CurrentCulture));
				return;
			}
			this._sql.Bind_Text(this, index, value.ToString());
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002CB RID: 715 RVA: 0x000B2413 File Offset: 0x000AD813
		internal string[] TypeDefinitions
		{
			get
			{
				return this._types;
			}
		}

		// Token: 0x060002CC RID: 716 RVA: 0x000B241C File Offset: 0x000AD81C
		internal void SetTypes(string typedefs)
		{
			int num = typedefs.IndexOf("TYPES", 0, StringComparison.OrdinalIgnoreCase);
			if (num == -1)
			{
				throw new ArgumentOutOfRangeException();
			}
			string[] array = typedefs.Substring(num + 6).Replace(" ", "").Replace(";", "").Replace("\"", "").Replace("[", "").Replace("]", "").Replace("`", "").Split(new char[]
			{
				',',
				'\r',
				'\n',
				'\t'
			});
			for (int i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					array[i] = null;
				}
			}
			this._types = array;
		}

		// Token: 0x040000D9 RID: 217
		internal SQLiteBase _sql;

		// Token: 0x040000DA RID: 218
		internal string _sqlStatement;

		// Token: 0x040000DB RID: 219
		internal SQLiteStatementHandle _sqlite_stmt;

		// Token: 0x040000DC RID: 220
		internal int _unnamedParameters;

		// Token: 0x040000DD RID: 221
		internal string[] _paramNames;

		// Token: 0x040000DE RID: 222
		internal SQLiteParameter[] _paramValues;

		// Token: 0x040000DF RID: 223
		internal SQLiteCommand _command;

		// Token: 0x040000E0 RID: 224
		private string[] _types;
	}
}
