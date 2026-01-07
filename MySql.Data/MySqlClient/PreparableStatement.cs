using System;
using System.Collections;
using System.Text;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000009 RID: 9
	internal class PreparableStatement : Statement
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00003ADE File Offset: 0x00002ADE
		public PreparableStatement(MySqlCommand command, string text) : base(command, text)
		{
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003AE8 File Offset: 0x00002AE8
		public int NumParameters
		{
			get
			{
				return this.paramList.Length;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003AF2 File Offset: 0x00002AF2
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00003AFA File Offset: 0x00002AFA
		public int ExecutionCount
		{
			get
			{
				return this.executionCount;
			}
			set
			{
				this.executionCount = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003B03 File Offset: 0x00002B03
		public bool IsPrepared
		{
			get
			{
				return this.statementId > 0;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003B0E File Offset: 0x00002B0E
		public int StatementId
		{
			get
			{
				return this.statementId;
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003B18 File Offset: 0x00002B18
		public virtual void Prepare()
		{
			string sql;
			ArrayList arrayList = this.PrepareCommandText(out sql);
			this.statementId = base.Driver.PrepareStatement(sql, ref this.paramList);
			for (int i = 0; i < arrayList.Count; i++)
			{
				this.paramList[i].ColumnName = (string)arrayList[i];
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003B70 File Offset: 0x00002B70
		public override void Execute()
		{
			if (!this.IsPrepared)
			{
				base.Execute();
				return;
			}
			MySqlStream mySqlStream = new MySqlStream(base.Driver.Encoding);
			BitArray bitArray = new BitArray(base.Parameters.Count);
			if (this.paramList != null)
			{
				for (int i = 0; i < this.paramList.Length; i++)
				{
					MySqlParameter mySqlParameter = base.Parameters[this.paramList[i].ColumnName];
					if (mySqlParameter.Value == DBNull.Value || mySqlParameter.Value == null)
					{
						bitArray[i] = true;
					}
				}
			}
			byte[] array = new byte[(base.Parameters.Count + 7) / 8];
			if (array.Length > 0)
			{
				bitArray.CopyTo(array, 0);
			}
			mySqlStream.WriteInteger((long)this.statementId, 4);
			mySqlStream.WriteByte(0);
			mySqlStream.WriteInteger(1L, 4);
			mySqlStream.Write(array);
			mySqlStream.WriteByte(1);
			if (this.paramList != null)
			{
				foreach (MySqlField mySqlField in this.paramList)
				{
					MySqlParameter mySqlParameter2 = base.Parameters[mySqlField.ColumnName];
					mySqlStream.WriteInteger((long)mySqlParameter2.GetPSType(), 2);
				}
				foreach (MySqlField mySqlField2 in this.paramList)
				{
					int num = base.Parameters.IndexOf(mySqlField2.ColumnName);
					if (num == -1)
					{
						throw new MySqlException("Parameter '" + mySqlField2.ColumnName + "' is not defined.");
					}
					MySqlParameter mySqlParameter3 = base.Parameters[num];
					if (mySqlParameter3.Value != DBNull.Value && mySqlParameter3.Value != null)
					{
						mySqlStream.Encoding = mySqlField2.Encoding;
						mySqlParameter3.Serialize(mySqlStream, true);
					}
				}
			}
			this.executionCount++;
			base.Driver.ExecuteStatement(mySqlStream.InternalBuffer.ToArray());
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003D5C File Offset: 0x00002D5C
		public override bool ExecuteNext()
		{
			return !this.IsPrepared && base.ExecuteNext();
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003D70 File Offset: 0x00002D70
		private ArrayList PrepareCommandText(out string stripped_sql)
		{
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = base.TokenizeSql(this.ResolvedCommandText);
			arrayList.Clear();
			foreach (object obj in arrayList2)
			{
				string text = (string)obj;
				if (text[0] != '@' && text[0] != '?')
				{
					stringBuilder.Append(text);
				}
				else
				{
					arrayList.Add(text);
					stringBuilder.Append("?");
				}
			}
			stripped_sql = stringBuilder.ToString();
			return arrayList;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003E20 File Offset: 0x00002E20
		public virtual void CloseStatement()
		{
			if (!this.IsPrepared)
			{
				return;
			}
			base.Driver.CloseStatement(this.statementId);
			this.statementId = 0;
		}

		// Token: 0x04000019 RID: 25
		private MySqlField[] paramList;

		// Token: 0x0400001A RID: 26
		private int executionCount;

		// Token: 0x0400001B RID: 27
		private int statementId;
	}
}
