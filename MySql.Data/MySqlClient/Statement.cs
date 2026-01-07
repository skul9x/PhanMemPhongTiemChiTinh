using System;
using System.Collections;
using System.IO;
using System.Text;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000008 RID: 8
	internal abstract class Statement
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00003365 File Offset: 0x00002365
		private Statement(MySqlCommand cmd)
		{
			this.command = cmd;
			this.buffers = new ArrayList();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000337F File Offset: 0x0000237F
		public Statement(MySqlCommand cmd, string text) : this(cmd)
		{
			this.commandText = text;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000040 RID: 64 RVA: 0x0000338F File Offset: 0x0000238F
		public virtual string ResolvedCommandText
		{
			get
			{
				return this.commandText;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003397 File Offset: 0x00002397
		protected Driver Driver
		{
			get
			{
				return this.command.Connection.driver;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000042 RID: 66 RVA: 0x000033A9 File Offset: 0x000023A9
		protected MySqlConnection Connection
		{
			get
			{
				return this.command.Connection;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000033B6 File Offset: 0x000023B6
		protected MySqlParameterCollection Parameters
		{
			get
			{
				return this.command.Parameters;
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000033C3 File Offset: 0x000023C3
		public virtual void Close()
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000033C5 File Offset: 0x000023C5
		public virtual void Resolve()
		{
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000033C7 File Offset: 0x000023C7
		public virtual void Execute()
		{
			this.BindParameters();
			this.ExecuteNext();
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000033D8 File Offset: 0x000023D8
		public virtual bool ExecuteNext()
		{
			if (this.buffers.Count == 0)
			{
				return false;
			}
			MySqlStream mySqlStream = (MySqlStream)this.buffers[0];
			MemoryStream internalBuffer = mySqlStream.InternalBuffer;
			this.Driver.Query(internalBuffer.GetBuffer(), (int)internalBuffer.Length);
			this.buffers.RemoveAt(0);
			return true;
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003434 File Offset: 0x00002434
		protected virtual void BindParameters()
		{
			MySqlParameterCollection parameters = this.command.Parameters;
			int i = 0;
			for (;;)
			{
				this.InternalBindParameters(this.ResolvedCommandText, parameters, null);
				if (this.command.Batch == null)
				{
					break;
				}
				while (i < this.command.Batch.Count)
				{
					MySqlCommand mySqlCommand = this.command.Batch[i++];
					MySqlStream mySqlStream = (MySqlStream)this.buffers[this.buffers.Count - 1];
					long num = mySqlCommand.EstimatedSize();
					if (mySqlStream.InternalBuffer.Length + num > this.Connection.driver.MaxPacketSize)
					{
						parameters = mySqlCommand.Parameters;
						break;
					}
					this.buffers.RemoveAt(this.buffers.Count - 1);
					long length = mySqlStream.InternalBuffer.Length;
					string batchableCommandText = mySqlCommand.BatchableCommandText;
					if (batchableCommandText.StartsWith("("))
					{
						mySqlStream.WriteStringNoNull(", ");
					}
					else
					{
						mySqlStream.WriteStringNoNull("; ");
					}
					this.InternalBindParameters(batchableCommandText, mySqlCommand.Parameters, mySqlStream);
					if (mySqlStream.InternalBuffer.Length > this.Connection.driver.MaxPacketSize)
					{
						mySqlStream.InternalBuffer.SetLength(length);
						parameters = mySqlCommand.Parameters;
						break;
					}
				}
				if (i == this.command.Batch.Count)
				{
					return;
				}
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003598 File Offset: 0x00002598
		private void InternalBindParameters(string sql, MySqlParameterCollection parameters, MySqlStream stream)
		{
			ArrayList arrayList = this.TokenizeSql(sql);
			if (stream == null)
			{
				stream = new MySqlStream(this.Driver.Encoding);
				stream.Version = this.Driver.Version;
			}
			string a = (string)arrayList[arrayList.Count - 1];
			if (a != ";")
			{
				arrayList.Add(";");
			}
			foreach (object obj in arrayList)
			{
				string text = (string)obj;
				if (text.Trim().Length != 0)
				{
					if (text == ";")
					{
						this.buffers.Add(stream);
						stream = new MySqlStream(this.Driver.Encoding);
					}
					else if (text.Length < 2 || ((text[0] != '@' || text[1] == '@') && text[0] != '?') || !this.SerializeParameter(parameters, stream, text))
					{
						stream.WriteStringNoNull(text);
					}
				}
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000036C0 File Offset: 0x000026C0
		protected virtual bool ShouldIgnoreMissingParameter(string parameterName)
		{
			return this.Connection.Settings.AllowUserVariables || (this.command.parameterHash != null && parameterName.StartsWith("@" + this.command.parameterHash)) || (parameterName.Length > 1 && (parameterName[1] == '`' || parameterName[1] == '\''));
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003730 File Offset: 0x00002730
		private bool SerializeParameter(MySqlParameterCollection parameters, MySqlStream stream, string parmName)
		{
			MySqlParameter parameterFlexible = parameters.GetParameterFlexible(parmName, false);
			if (parameterFlexible != null)
			{
				parameterFlexible.Serialize(stream, false);
				return true;
			}
			if (parmName.StartsWith("@") && this.ShouldIgnoreMissingParameter(parmName))
			{
				return false;
			}
			throw new MySqlException(string.Format(Resources.ParameterMustBeDefined, parmName));
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000377C File Offset: 0x0000277C
		private ArrayList TokenizeSql2(string sql)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = this.Connection.Settings.AllowBatch & this.Driver.SupportsBatch;
			int num = 0;
			SqlTokenizer sqlTokenizer = new SqlTokenizer(sql);
			string text = this.Connection.driver.Property("sql_mode");
			if (text != null)
			{
				text = text.ToString().ToLower();
				sqlTokenizer.AnsiQuotes = (text.IndexOf("ansi_quotes") != -1);
				sqlTokenizer.BackslashEscapes = (text.IndexOf("no_backslash_escapes") == -1);
			}
			for (string text2 = sqlTokenizer.NextToken(); text2 != null; text2 = sqlTokenizer.NextToken())
			{
				if (text2 == ";" && !flag)
				{
					arrayList.Add(stringBuilder.ToString());
					stringBuilder.Remove(0, stringBuilder.Length);
				}
				else if (text2.Length >= 2 && ((text2[0] == '@' && text2[1] != '@') || text2[0] == '?'))
				{
					arrayList.Add(stringBuilder.ToString());
					stringBuilder.Remove(0, stringBuilder.Length);
				}
				else
				{
					stringBuilder.Append(sql.Substring(num, sqlTokenizer.Index - num + 1));
					num = sqlTokenizer.Index;
				}
			}
			if (stringBuilder.Length > 0)
			{
				arrayList.Add(stringBuilder.ToString());
			}
			return arrayList;
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000038E4 File Offset: 0x000028E4
		public ArrayList TokenizeSql(string sql)
		{
			bool flag = this.Connection.Settings.AllowBatch & this.Driver.SupportsBatch;
			char c = '\0';
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = false;
			ArrayList arrayList = new ArrayList();
			sql = sql.TrimStart(new char[]
			{
				';'
			}).TrimEnd(new char[]
			{
				';'
			});
			int i = 0;
			while (i < sql.Length)
			{
				char c2 = sql[i];
				if (flag2)
				{
					flag2 = !flag2;
					goto IL_1C1;
				}
				if (c2 == c)
				{
					c = '\0';
					goto IL_1C1;
				}
				if (c2 == ';' && !flag2 && c == '\0' && !flag)
				{
					arrayList.Add(stringBuilder.ToString());
					arrayList.Add(";");
					stringBuilder.Remove(0, stringBuilder.Length);
				}
				else
				{
					if ((c2 == '\'' || c2 == '"' || c2 == '`') && !flag2 && c == '\0')
					{
						c = c2;
						goto IL_1C1;
					}
					if (c2 == '\\')
					{
						flag2 = !flag2;
						goto IL_1C1;
					}
					if ((stringBuilder.Length == 1 && stringBuilder[0] == '@' && c2 == '@') || (stringBuilder.Length > 0 && stringBuilder[0] == '?' && c2 == '@'))
					{
						goto IL_1C1;
					}
					if ((c2 == '@' || c2 == '?') && c == '\0' && !flag2)
					{
						if (stringBuilder[0] != c2)
						{
							arrayList.Add(stringBuilder.ToString());
							stringBuilder.Remove(0, stringBuilder.Length);
							goto IL_1C1;
						}
						goto IL_1C1;
					}
					else
					{
						if (stringBuilder.Length > 0 && (stringBuilder[0] == '@' || stringBuilder[0] == '?') && !char.IsLetterOrDigit(c2) && c2 != '_' && c2 != '.' && c2 != '$')
						{
							arrayList.Add(stringBuilder.ToString());
							stringBuilder.Remove(0, stringBuilder.Length);
							goto IL_1C1;
						}
						goto IL_1C1;
					}
				}
				IL_1CA:
				i++;
				continue;
				IL_1C1:
				stringBuilder.Append(c2);
				goto IL_1CA;
			}
			arrayList.Add(stringBuilder.ToString());
			return arrayList;
		}

		// Token: 0x04000016 RID: 22
		protected MySqlCommand command;

		// Token: 0x04000017 RID: 23
		protected string commandText;

		// Token: 0x04000018 RID: 24
		private ArrayList buffers;
	}
}
