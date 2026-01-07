using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;
using System.Drawing.Design;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200004D RID: 77
	[ListBindable(true)]
	[Editor("MySql.Data.MySqlClient.Design.DBParametersEditor,MySql.Design", typeof(UITypeEditor))]
	public sealed class MySqlParameterCollection : DbParameterCollection
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x00016AA8 File Offset: 0x00015AA8
		internal MySqlParameterCollection(MySqlCommand cmd)
		{
			this.indexHash = new Hashtable(StringComparer.CurrentCultureIgnoreCase);
			this.Clear();
			this.owningCommand = cmd;
		}

		// Token: 0x170000EF RID: 239
		public MySqlParameter this[int index]
		{
			get
			{
				return (MySqlParameter)this.GetParameter(index);
			}
			set
			{
				this.SetParameter(index, value);
			}
		}

		// Token: 0x170000F0 RID: 240
		public MySqlParameter this[string name]
		{
			get
			{
				return (MySqlParameter)this.GetParameter(name);
			}
			set
			{
				this.SetParameter(name, value);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00016B08 File Offset: 0x00015B08
		public MySqlParameter Add(MySqlParameter value)
		{
			return this.InternalAdd(value, -1);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00016B12 File Offset: 0x00015B12
		[Obsolete("Add(String parameterName, Object value) has been deprecated.  Use AddWithValue(String parameterName, Object value)")]
		public MySqlParameter Add(string parameterName, object value)
		{
			return this.Add(new MySqlParameter(parameterName, value));
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00016B21 File Offset: 0x00015B21
		public MySqlParameter AddWithValue(string parameterName, object value)
		{
			return this.Add(new MySqlParameter(parameterName, value));
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00016B30 File Offset: 0x00015B30
		public MySqlParameter Add(string parameterName, MySqlDbType dbType)
		{
			return this.Add(new MySqlParameter(parameterName, dbType));
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00016B3F File Offset: 0x00015B3F
		public MySqlParameter Add(string parameterName, MySqlDbType dbType, int size)
		{
			return this.Add(new MySqlParameter(parameterName, dbType, size));
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00016B4F File Offset: 0x00015B4F
		public MySqlParameter Add(string parameterName, MySqlDbType dbType, int size, string sourceColumn)
		{
			return this.Add(new MySqlParameter(parameterName, dbType, size, sourceColumn));
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00016B64 File Offset: 0x00015B64
		public override void AddRange(Array values)
		{
			foreach (object obj in values)
			{
				DbParameter value = (DbParameter)obj;
				this.Add(value);
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00016BBC File Offset: 0x00015BBC
		private void CheckIndex(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new IndexOutOfRangeException("Parameter index is out of range.");
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00016BD8 File Offset: 0x00015BD8
		protected override DbParameter GetParameter(string parameterName)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				if (parameterName.StartsWith("@") || parameterName.StartsWith("?"))
				{
					string parameterName2 = parameterName.Substring(1);
					num = this.IndexOf(parameterName2);
					if (num != -1)
					{
						return (DbParameter)this.items[num];
					}
				}
				throw new ArgumentException("Parameter '" + parameterName + "' not found in the collection.");
			}
			return (DbParameter)this.items[num];
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00016C58 File Offset: 0x00015C58
		protected override DbParameter GetParameter(int index)
		{
			this.CheckIndex(index);
			return (DbParameter)this.items[index];
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00016C74 File Offset: 0x00015C74
		protected override void SetParameter(string parameterName, DbParameter value)
		{
			int num = this.IndexOf(parameterName);
			if (num < 0)
			{
				throw new ArgumentException("Parameter '" + parameterName + "' not found in the collection.");
			}
			this.SetParameter(num, value);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00016CAC File Offset: 0x00015CAC
		protected override void SetParameter(int index, DbParameter value)
		{
			this.CheckIndex(index);
			MySqlParameter mySqlParameter = (MySqlParameter)this.items[index];
			this.indexHash.Remove(mySqlParameter.ParameterName);
			this.items[index] = value;
			this.indexHash.Add(value.ParameterName, index);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00016D08 File Offset: 0x00015D08
		public override int Add(object value)
		{
			if (!(value is MySqlParameter))
			{
				throw new MySqlException("Only MySqlParameter objects may be stored");
			}
			MySqlParameter mySqlParameter = (MySqlParameter)value;
			if (mySqlParameter.ParameterName == null || mySqlParameter.ParameterName == string.Empty)
			{
				throw new MySqlException("Parameters must be named");
			}
			mySqlParameter = this.Add(mySqlParameter);
			return this.IndexOf(mySqlParameter);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00016D64 File Offset: 0x00015D64
		public override void Clear()
		{
			foreach (object obj in this.items)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)obj;
				mySqlParameter.Collection = null;
			}
			this.items.Clear();
			this.indexHash.Clear();
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00016DD4 File Offset: 0x00015DD4
		public override bool Contains(string parameterName)
		{
			return this.IndexOf(parameterName) != -1;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00016DE3 File Offset: 0x00015DE3
		public override bool Contains(object value)
		{
			return this.items.Contains(value);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00016DF1 File Offset: 0x00015DF1
		public override void CopyTo(Array array, int index)
		{
			this.items.CopyTo(array, index);
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00016E00 File Offset: 0x00015E00
		public override int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00016E0D File Offset: 0x00015E0D
		public override IEnumerator GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00016E1C File Offset: 0x00015E1C
		public override int IndexOf(string parameterName)
		{
			object obj = this.indexHash[parameterName];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00016E41 File Offset: 0x00015E41
		public override int IndexOf(object value)
		{
			return this.items.IndexOf(value);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00016E4F File Offset: 0x00015E4F
		public override void Insert(int index, object value)
		{
			if (!(value is MySqlParameter))
			{
				throw new MySqlException("Only MySqlParameter objects may be stored");
			}
			this.InternalAdd((MySqlParameter)value, index);
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00016E72 File Offset: 0x00015E72
		public override bool IsFixedSize
		{
			get
			{
				return this.items.IsFixedSize;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00016E7F File Offset: 0x00015E7F
		public override bool IsReadOnly
		{
			get
			{
				return this.items.IsReadOnly;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x00016E8C File Offset: 0x00015E8C
		public override bool IsSynchronized
		{
			get
			{
				return this.items.IsSynchronized;
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00016E9C File Offset: 0x00015E9C
		public override void Remove(object value)
		{
			MySqlParameter mySqlParameter = value as MySqlParameter;
			mySqlParameter.Collection = null;
			int keyIndex = this.IndexOf(mySqlParameter);
			this.items.Remove(mySqlParameter);
			this.indexHash.Remove(mySqlParameter.ParameterName);
			this.AdjustHash(keyIndex, false);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00016EE4 File Offset: 0x00015EE4
		public override void RemoveAt(string parameterName)
		{
			DbParameter parameter = this.GetParameter(parameterName);
			this.Remove(parameter);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00016F00 File Offset: 0x00015F00
		public override void RemoveAt(int index)
		{
			object value = this.items[index];
			this.Remove(value);
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00016F21 File Offset: 0x00015F21
		public override object SyncRoot
		{
			get
			{
				return this.items.SyncRoot;
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00016F30 File Offset: 0x00015F30
		internal void ParameterNameChanged(MySqlParameter p, string oldName, string newName)
		{
			int num = this.IndexOf(oldName);
			this.indexHash.Remove(oldName);
			this.indexHash.Add(newName, num);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00016F64 File Offset: 0x00015F64
		private MySqlParameter InternalAdd(MySqlParameter value, int index)
		{
			if (value == null)
			{
				throw new ArgumentException("The MySqlParameterCollection only accepts non-null MySqlParameter type objects.", "value");
			}
			string text = value.ParameterName;
			if (this.indexHash.ContainsKey(text))
			{
				throw new MySqlException(string.Format(Resources.ParameterAlreadyDefined, value.ParameterName));
			}
			if (text[0] == '@' || text[0] == '?')
			{
				text = text.Substring(1, text.Length - 1);
			}
			if (this.indexHash.ContainsKey(text))
			{
				throw new MySqlException(string.Format(Resources.ParameterAlreadyDefined, value.ParameterName));
			}
			if (index == -1)
			{
				index = this.items.Add(value);
				this.indexHash.Add(value.ParameterName, index);
			}
			else
			{
				this.items.Insert(index, value);
				this.AdjustHash(index, true);
				this.indexHash.Add(value.ParameterName, index);
			}
			value.Collection = this;
			return value;
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00017058 File Offset: 0x00016058
		private void AdjustHash(int keyIndex, bool addEntry)
		{
			for (int i = 0; i < this.Count; i++)
			{
				MySqlParameter mySqlParameter = (MySqlParameter)this.items[i];
				if (!this.indexHash.ContainsKey(mySqlParameter.ParameterName))
				{
					return;
				}
				int num = (int)this.indexHash[mySqlParameter.ParameterName];
				if (num >= keyIndex)
				{
					this.indexHash[mySqlParameter.ParameterName] = (addEntry ? (num + 1) : (num - 1));
				}
			}
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x000170DC File Offset: 0x000160DC
		internal MySqlParameter GetParameterFlexible(string parameterName, bool throwOnNotFound)
		{
			int num = this.IndexOf(parameterName);
			if (-1 == num)
			{
				num = this.IndexOf("?" + parameterName);
			}
			if (-1 == num)
			{
				num = this.IndexOf("@" + parameterName);
			}
			if (-1 == num && (parameterName.StartsWith("@") || parameterName.StartsWith("?")))
			{
				num = this.IndexOf(parameterName.Substring(1));
			}
			if (-1 != num)
			{
				return this[num];
			}
			if (throwOnNotFound)
			{
				throw new ArgumentException("Parameter '" + parameterName + "' not found in the collection.");
			}
			return null;
		}

		// Token: 0x04000282 RID: 642
		private ArrayList items = new ArrayList();

		// Token: 0x04000283 RID: 643
		private Hashtable indexHash;

		// Token: 0x04000284 RID: 644
		private MySqlCommand owningCommand;
	}
}
