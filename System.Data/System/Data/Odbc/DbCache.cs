using System;

namespace System.Data.Odbc
{
	// Token: 0x02000289 RID: 649
	internal sealed class DbCache
	{
		// Token: 0x06002709 RID: 9993 RVA: 0x00108524 File Offset: 0x00107924
		internal DbCache(OdbcDataReader record, int count)
		{
			this._count = count;
			this._record = record;
			this._randomaccess = !record.IsBehavior(CommandBehavior.SequentialAccess);
			this._values = new object[count];
			this._isBadValue = new bool[count];
		}

		// Token: 0x1700064B RID: 1611
		internal object this[int i]
		{
			get
			{
				if (this._isBadValue[i])
				{
					OverflowException ex = (OverflowException)this.Values[i];
					throw new OverflowException(ex.Message, ex);
				}
				return this.Values[i];
			}
			set
			{
				this.Values[i] = value;
				this._isBadValue[i] = false;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x0600270C RID: 9996 RVA: 0x001085D4 File Offset: 0x001079D4
		internal int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x001085E8 File Offset: 0x001079E8
		internal void InvalidateValue(int i)
		{
			this._isBadValue[i] = true;
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600270E RID: 9998 RVA: 0x00108600 File Offset: 0x00107A00
		internal object[] Values
		{
			get
			{
				return this._values;
			}
		}

		// Token: 0x0600270F RID: 9999 RVA: 0x00108614 File Offset: 0x00107A14
		internal object AccessIndex(int i)
		{
			object[] values = this.Values;
			if (this._randomaccess)
			{
				for (int j = 0; j < i; j++)
				{
					if (values[j] == null)
					{
						values[j] = this._record.GetValue(j);
					}
				}
			}
			return values[i];
		}

		// Token: 0x06002710 RID: 10000 RVA: 0x00108654 File Offset: 0x00107A54
		internal DbSchemaInfo GetSchema(int i)
		{
			if (this._schema == null)
			{
				this._schema = new DbSchemaInfo[this.Count];
			}
			if (this._schema[i] == null)
			{
				this._schema[i] = new DbSchemaInfo();
			}
			return this._schema[i];
		}

		// Token: 0x06002711 RID: 10001 RVA: 0x0010869C File Offset: 0x00107A9C
		internal void FlushValues()
		{
			int num = this._values.Length;
			for (int i = 0; i < num; i++)
			{
				this._values[i] = null;
			}
		}

		// Token: 0x040019F3 RID: 6643
		private bool[] _isBadValue;

		// Token: 0x040019F4 RID: 6644
		private DbSchemaInfo[] _schema;

		// Token: 0x040019F5 RID: 6645
		private object[] _values;

		// Token: 0x040019F6 RID: 6646
		private OdbcDataReader _record;

		// Token: 0x040019F7 RID: 6647
		internal int _count;

		// Token: 0x040019F8 RID: 6648
		internal bool _randomaccess = true;
	}
}
