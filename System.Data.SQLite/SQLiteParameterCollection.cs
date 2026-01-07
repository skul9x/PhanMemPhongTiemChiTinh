using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Common;
using System.Globalization;

namespace System.Data.SQLite
{
	// Token: 0x02000024 RID: 36
	[Editor("Microsoft.VSDesigner.Data.Design.DBParametersEditor, Microsoft.VSDesigner, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ListBindable(false)]
	public sealed class SQLiteParameterCollection : DbParameterCollection
	{
		// Token: 0x0600020A RID: 522 RVA: 0x000B1609 File Offset: 0x000ACA09
		internal SQLiteParameterCollection(SQLiteCommand cmd)
		{
			this._command = cmd;
			this._parameterList = new List<SQLiteParameter>();
			this._unboundFlag = true;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600020B RID: 523 RVA: 0x000B162A File Offset: 0x000ACA2A
		public override bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600020C RID: 524 RVA: 0x000B162D File Offset: 0x000ACA2D
		public override bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600020D RID: 525 RVA: 0x000B1630 File Offset: 0x000ACA30
		public override bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600020E RID: 526 RVA: 0x000B1633 File Offset: 0x000ACA33
		public override object SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x000B1636 File Offset: 0x000ACA36
		public override IEnumerator GetEnumerator()
		{
			return this._parameterList.GetEnumerator();
		}

		// Token: 0x06000210 RID: 528 RVA: 0x000B1648 File Offset: 0x000ACA48
		public SQLiteParameter Add(string parameterName, DbType parameterType, int parameterSize, string sourceColumn)
		{
			SQLiteParameter sqliteParameter = new SQLiteParameter(parameterName, parameterType, parameterSize, sourceColumn);
			this.Add(sqliteParameter);
			return sqliteParameter;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000B166C File Offset: 0x000ACA6C
		public SQLiteParameter Add(string parameterName, DbType parameterType, int parameterSize)
		{
			SQLiteParameter sqliteParameter = new SQLiteParameter(parameterName, parameterType, parameterSize);
			this.Add(sqliteParameter);
			return sqliteParameter;
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000B168C File Offset: 0x000ACA8C
		public SQLiteParameter Add(string parameterName, DbType parameterType)
		{
			SQLiteParameter sqliteParameter = new SQLiteParameter(parameterName, parameterType);
			this.Add(sqliteParameter);
			return sqliteParameter;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000B16AC File Offset: 0x000ACAAC
		public int Add(SQLiteParameter parameter)
		{
			int num = -1;
			if (!string.IsNullOrEmpty(parameter.ParameterName))
			{
				num = this.IndexOf(parameter.ParameterName);
			}
			if (num == -1)
			{
				num = this._parameterList.Count;
				this._parameterList.Add(parameter);
			}
			this.SetParameter(num, parameter);
			return num;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000B16FA File Offset: 0x000ACAFA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int Add(object value)
		{
			return this.Add((SQLiteParameter)value);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x000B1708 File Offset: 0x000ACB08
		public SQLiteParameter AddWithValue(string parameterName, object value)
		{
			SQLiteParameter sqliteParameter = new SQLiteParameter(parameterName, value);
			this.Add(sqliteParameter);
			return sqliteParameter;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000B1728 File Offset: 0x000ACB28
		public void AddRange(SQLiteParameter[] values)
		{
			int num = values.Length;
			for (int i = 0; i < num; i++)
			{
				this.Add(values[i]);
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000B1750 File Offset: 0x000ACB50
		public override void AddRange(Array values)
		{
			int length = values.Length;
			for (int i = 0; i < length; i++)
			{
				this.Add((SQLiteParameter)values.GetValue(i));
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x000B1783 File Offset: 0x000ACB83
		public override void Clear()
		{
			this._unboundFlag = true;
			this._parameterList.Clear();
		}

		// Token: 0x06000219 RID: 537 RVA: 0x000B1797 File Offset: 0x000ACB97
		public override bool Contains(string parameterName)
		{
			return this.IndexOf(parameterName) != -1;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x000B17A6 File Offset: 0x000ACBA6
		public override bool Contains(object value)
		{
			return this._parameterList.Contains((SQLiteParameter)value);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000B17B9 File Offset: 0x000ACBB9
		public override void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600021C RID: 540 RVA: 0x000B17C0 File Offset: 0x000ACBC0
		public override int Count
		{
			get
			{
				return this._parameterList.Count;
			}
		}

		// Token: 0x1700004C RID: 76
		public SQLiteParameter this[string parameterName]
		{
			get
			{
				return (SQLiteParameter)this.GetParameter(parameterName);
			}
			set
			{
				this.SetParameter(parameterName, value);
			}
		}

		// Token: 0x1700004D RID: 77
		public SQLiteParameter this[int index]
		{
			get
			{
				return (SQLiteParameter)this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000B17FD File Offset: 0x000ACBFD
		protected override DbParameter GetParameter(string parameterName)
		{
			return this.GetParameter(this.IndexOf(parameterName));
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000B180C File Offset: 0x000ACC0C
		protected override DbParameter GetParameter(int index)
		{
			return this._parameterList[index];
		}

		// Token: 0x06000223 RID: 547 RVA: 0x000B181C File Offset: 0x000ACC1C
		public override int IndexOf(string parameterName)
		{
			int count = this._parameterList.Count;
			for (int i = 0; i < count; i++)
			{
				if (string.Compare(parameterName, this._parameterList[i].ParameterName, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000B1863 File Offset: 0x000ACC63
		public override int IndexOf(object value)
		{
			return this._parameterList.IndexOf((SQLiteParameter)value);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x000B1876 File Offset: 0x000ACC76
		public override void Insert(int index, object value)
		{
			this._unboundFlag = true;
			this._parameterList.Insert(index, (SQLiteParameter)value);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000B1891 File Offset: 0x000ACC91
		public override void Remove(object value)
		{
			this._unboundFlag = true;
			this._parameterList.Remove((SQLiteParameter)value);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000B18AC File Offset: 0x000ACCAC
		public override void RemoveAt(string parameterName)
		{
			this.RemoveAt(this.IndexOf(parameterName));
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000B18BB File Offset: 0x000ACCBB
		public override void RemoveAt(int index)
		{
			this._unboundFlag = true;
			this._parameterList.RemoveAt(index);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000B18D0 File Offset: 0x000ACCD0
		protected override void SetParameter(string parameterName, DbParameter value)
		{
			this.SetParameter(this.IndexOf(parameterName), value);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000B18E0 File Offset: 0x000ACCE0
		protected override void SetParameter(int index, DbParameter value)
		{
			this._unboundFlag = true;
			this._parameterList[index] = (SQLiteParameter)value;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000B18FB File Offset: 0x000ACCFB
		internal void Unbind()
		{
			this._unboundFlag = true;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000B1904 File Offset: 0x000ACD04
		internal void MapParameters(SQLiteStatement activeStatement)
		{
			if (!this._unboundFlag || this._parameterList.Count == 0 || this._command._statementList == null)
			{
				return;
			}
			int num = 0;
			int num2 = -1;
			foreach (SQLiteParameter sqliteParameter in this._parameterList)
			{
				num2++;
				string text = sqliteParameter.ParameterName;
				if (text == null)
				{
					text = string.Format(CultureInfo.InvariantCulture, ";{0}", new object[]
					{
						num
					});
					num++;
				}
				bool flag = false;
				int num3;
				if (activeStatement == null)
				{
					num3 = this._command._statementList.Count;
				}
				else
				{
					num3 = 1;
				}
				SQLiteStatement sqliteStatement = activeStatement;
				for (int i = 0; i < num3; i++)
				{
					flag = false;
					if (sqliteStatement == null)
					{
						sqliteStatement = this._command._statementList[i];
					}
					if (sqliteStatement._paramNames != null && sqliteStatement.MapParameter(text, sqliteParameter))
					{
						flag = true;
					}
					sqliteStatement = null;
				}
				if (!flag)
				{
					text = string.Format(CultureInfo.InvariantCulture, ";{0}", new object[]
					{
						num2
					});
					sqliteStatement = activeStatement;
					for (int i = 0; i < num3; i++)
					{
						if (sqliteStatement == null)
						{
							sqliteStatement = this._command._statementList[i];
						}
						if (sqliteStatement._paramNames == null || sqliteStatement.MapParameter(text, sqliteParameter))
						{
						}
						sqliteStatement = null;
					}
				}
			}
			if (activeStatement == null)
			{
				this._unboundFlag = false;
			}
		}

		// Token: 0x040000A3 RID: 163
		private SQLiteCommand _command;

		// Token: 0x040000A4 RID: 164
		private List<SQLiteParameter> _parameterList;

		// Token: 0x040000A5 RID: 165
		private bool _unboundFlag;
	}
}
