using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using MySql.Data.Common;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200003E RID: 62
	public class MySqlScript
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000323 RID: 803 RVA: 0x00014556 File Offset: 0x00013556
		// (remove) Token: 0x06000324 RID: 804 RVA: 0x0001456F File Offset: 0x0001356F
		public event MySqlStatementExecutedEventHandler StatementExecuted;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000325 RID: 805 RVA: 0x00014588 File Offset: 0x00013588
		// (remove) Token: 0x06000326 RID: 806 RVA: 0x000145A1 File Offset: 0x000135A1
		public event MySqlScriptErrorEventHandler Error;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000327 RID: 807 RVA: 0x000145BA File Offset: 0x000135BA
		// (remove) Token: 0x06000328 RID: 808 RVA: 0x000145D3 File Offset: 0x000135D3
		public event EventHandler ScriptCompleted;

		// Token: 0x06000329 RID: 809 RVA: 0x000145EC File Offset: 0x000135EC
		public MySqlScript()
		{
			this.delimiter = ";";
		}

		// Token: 0x0600032A RID: 810 RVA: 0x000145FF File Offset: 0x000135FF
		public MySqlScript(MySqlConnection connection) : this()
		{
			this.connection = connection;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0001460E File Offset: 0x0001360E
		public MySqlScript(string query) : this()
		{
			this.query = query;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0001461D File Offset: 0x0001361D
		public MySqlScript(MySqlConnection connection, string query) : this()
		{
			this.connection = connection;
			this.query = query;
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00014633 File Offset: 0x00013633
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0001463B File Offset: 0x0001363B
		public MySqlConnection Connection
		{
			get
			{
				return this.connection;
			}
			set
			{
				this.connection = value;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00014644 File Offset: 0x00013644
		// (set) Token: 0x06000330 RID: 816 RVA: 0x0001464C File Offset: 0x0001364C
		public string Query
		{
			get
			{
				return this.query;
			}
			set
			{
				this.query = value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00014655 File Offset: 0x00013655
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0001465D File Offset: 0x0001365D
		public string Delimiter
		{
			get
			{
				return this.delimiter;
			}
			set
			{
				this.delimiter = value;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00014668 File Offset: 0x00013668
		public int Execute()
		{
			bool flag = false;
			if (this.connection == null)
			{
				throw new InvalidOperationException(Resources.ConnectionNotSet);
			}
			if (this.query == null || this.query.Length == 0)
			{
				return 0;
			}
			if (this.connection.State != ConnectionState.Open)
			{
				flag = true;
				this.connection.Open();
			}
			int result;
			try
			{
				string text = this.connection.driver.Property("sql_mode");
				text = text.ToLower(CultureInfo.InvariantCulture);
				bool ansiQuotes = text.IndexOf("ansi_quotes") != -1;
				bool noBackslashEscapes = text.IndexOf("no_backslash_escpaes") != -1;
				List<ScriptStatement> list = this.BreakIntoStatements(ansiQuotes, noBackslashEscapes);
				int num = 0;
				MySqlCommand mySqlCommand = new MySqlCommand(null, this.connection);
				foreach (ScriptStatement statement in list)
				{
					mySqlCommand.CommandText = statement.text;
					try
					{
						mySqlCommand.ExecuteNonQuery();
						num++;
						this.OnQueryExecuted(statement);
					}
					catch (Exception ex)
					{
						if (this.Error == null)
						{
							throw;
						}
						if (!this.OnScriptError(ex))
						{
							break;
						}
					}
				}
				this.OnScriptCompleted();
				result = num;
			}
			finally
			{
				if (flag)
				{
					this.connection.Close();
				}
			}
			return result;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000147D0 File Offset: 0x000137D0
		private void OnQueryExecuted(ScriptStatement statement)
		{
			if (this.StatementExecuted != null)
			{
				MySqlScriptEventArgs mySqlScriptEventArgs = new MySqlScriptEventArgs();
				mySqlScriptEventArgs.Statement = statement;
				this.StatementExecuted(this, mySqlScriptEventArgs);
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000147FF File Offset: 0x000137FF
		private void OnScriptCompleted()
		{
			if (this.ScriptCompleted != null)
			{
				this.ScriptCompleted(this, null);
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00014818 File Offset: 0x00013818
		private bool OnScriptError(Exception ex)
		{
			if (this.Error != null)
			{
				MySqlScriptErrorEventArgs mySqlScriptErrorEventArgs = new MySqlScriptErrorEventArgs(ex);
				this.Error(this, mySqlScriptErrorEventArgs);
				return mySqlScriptErrorEventArgs.Ignore;
			}
			return false;
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0001484C File Offset: 0x0001384C
		private List<int> BreakScriptIntoLines()
		{
			List<int> list = new List<int>();
			StringReader stringReader = new StringReader(this.query);
			string text = stringReader.ReadLine();
			int num = 0;
			while (text != null)
			{
				list.Add(num);
				num += text.Length;
				text = stringReader.ReadLine();
			}
			return list;
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00014894 File Offset: 0x00013894
		private int FindLineNumber(int position, List<int> lineNumbers)
		{
			int num = 0;
			while (num < lineNumbers.Count && position < lineNumbers[num])
			{
				num++;
			}
			return num;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x000148C0 File Offset: 0x000138C0
		private List<ScriptStatement> BreakIntoStatements(bool ansiQuotes, bool noBackslashEscapes)
		{
			int num = 0;
			List<ScriptStatement> list = new List<ScriptStatement>();
			List<int> list2 = this.BreakScriptIntoLines();
			SqlTokenizer sqlTokenizer = new SqlTokenizer(this.query);
			sqlTokenizer.AnsiQuotes = ansiQuotes;
			sqlTokenizer.BackslashEscapes = !noBackslashEscapes;
			for (string text = sqlTokenizer.NextToken(); text != null; text = sqlTokenizer.NextToken())
			{
				if (!sqlTokenizer.Quoted && !sqlTokenizer.IsSize)
				{
					int num2 = text.IndexOf(this.Delimiter);
					if (num2 != -1)
					{
						int num3 = sqlTokenizer.Index - text.Length + num2;
						if (sqlTokenizer.Index == this.query.Length - 1)
						{
							num3++;
						}
						string text2 = this.query.Substring(num, num3 - num);
						ScriptStatement item = default(ScriptStatement);
						item.text = text2.Trim();
						item.line = this.FindLineNumber(num, list2);
						item.position = num - list2[item.line];
						list.Add(item);
						num = num3 + this.delimiter.Length;
					}
				}
			}
			if (sqlTokenizer.Index > num)
			{
				string text3 = this.query.Substring(num).Trim();
				if (!string.IsNullOrEmpty(text3))
				{
					ScriptStatement item2 = default(ScriptStatement);
					item2.text = text3;
					item2.line = this.FindLineNumber(num, list2);
					item2.position = num - list2[item2.line];
					list.Add(item2);
				}
			}
			return list;
		}

		// Token: 0x04000259 RID: 601
		private MySqlConnection connection;

		// Token: 0x0400025A RID: 602
		private string query;

		// Token: 0x0400025B RID: 603
		private string delimiter;
	}
}
