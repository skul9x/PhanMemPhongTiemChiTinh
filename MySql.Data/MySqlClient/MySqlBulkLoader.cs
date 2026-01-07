using System;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using System.Text;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200002C RID: 44
	public class MySqlBulkLoader
	{
		// Token: 0x06000242 RID: 578 RVA: 0x00011454 File Offset: 0x00010454
		public MySqlBulkLoader(MySqlConnection connection)
		{
			this.Connection = connection;
			this.Local = true;
			this.FieldTerminator = "\t";
			this.LineTerminator = "\n";
			this.FieldQuotationCharacter = '\0';
			this.ConflictOption = MySqlBulkLoaderConflictOption.None;
			this.columns = new StringCollection();
			this.expressions = new StringCollection();
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000243 RID: 579 RVA: 0x000114AF File Offset: 0x000104AF
		// (set) Token: 0x06000244 RID: 580 RVA: 0x000114B7 File Offset: 0x000104B7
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000245 RID: 581 RVA: 0x000114C0 File Offset: 0x000104C0
		// (set) Token: 0x06000246 RID: 582 RVA: 0x000114C8 File Offset: 0x000104C8
		public string FieldTerminator
		{
			get
			{
				return this.fieldTerminator;
			}
			set
			{
				this.fieldTerminator = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000247 RID: 583 RVA: 0x000114D1 File Offset: 0x000104D1
		// (set) Token: 0x06000248 RID: 584 RVA: 0x000114D9 File Offset: 0x000104D9
		public string LineTerminator
		{
			get
			{
				return this.lineTerminator;
			}
			set
			{
				this.lineTerminator = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000114E2 File Offset: 0x000104E2
		// (set) Token: 0x0600024A RID: 586 RVA: 0x000114EA File Offset: 0x000104EA
		public string TableName
		{
			get
			{
				return this.tableName;
			}
			set
			{
				this.tableName = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600024B RID: 587 RVA: 0x000114F3 File Offset: 0x000104F3
		// (set) Token: 0x0600024C RID: 588 RVA: 0x000114FB File Offset: 0x000104FB
		public string CharacterSet
		{
			get
			{
				return this.charSet;
			}
			set
			{
				this.charSet = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00011504 File Offset: 0x00010504
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0001150C File Offset: 0x0001050C
		public string FileName
		{
			get
			{
				return this.filename;
			}
			set
			{
				this.filename = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00011515 File Offset: 0x00010515
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0001151D File Offset: 0x0001051D
		public int Timeout
		{
			get
			{
				return this.timeout;
			}
			set
			{
				this.timeout = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00011526 File Offset: 0x00010526
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0001152E File Offset: 0x0001052E
		public bool Local
		{
			get
			{
				return this.local;
			}
			set
			{
				this.local = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00011537 File Offset: 0x00010537
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0001153F File Offset: 0x0001053F
		public int NumberOfLinesToSkip
		{
			get
			{
				return this.numLinesToIgnore;
			}
			set
			{
				this.numLinesToIgnore = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00011548 File Offset: 0x00010548
		// (set) Token: 0x06000256 RID: 598 RVA: 0x00011550 File Offset: 0x00010550
		public string LinePrefix
		{
			get
			{
				return this.linePrefix;
			}
			set
			{
				this.linePrefix = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00011559 File Offset: 0x00010559
		// (set) Token: 0x06000258 RID: 600 RVA: 0x00011561 File Offset: 0x00010561
		public char FieldQuotationCharacter
		{
			get
			{
				return this.fieldQuotationCharacter;
			}
			set
			{
				this.fieldQuotationCharacter = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0001156A File Offset: 0x0001056A
		// (set) Token: 0x0600025A RID: 602 RVA: 0x00011572 File Offset: 0x00010572
		public bool FieldQuotationOptional
		{
			get
			{
				return this.fieldQuotationOptional;
			}
			set
			{
				this.fieldQuotationOptional = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0001157B File Offset: 0x0001057B
		// (set) Token: 0x0600025C RID: 604 RVA: 0x00011583 File Offset: 0x00010583
		public char EscapeCharacter
		{
			get
			{
				return this.escapeChar;
			}
			set
			{
				this.escapeChar = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0001158C File Offset: 0x0001058C
		// (set) Token: 0x0600025E RID: 606 RVA: 0x00011594 File Offset: 0x00010594
		public MySqlBulkLoaderConflictOption ConflictOption
		{
			get
			{
				return this.conflictOption;
			}
			set
			{
				this.conflictOption = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0001159D File Offset: 0x0001059D
		// (set) Token: 0x06000260 RID: 608 RVA: 0x000115A5 File Offset: 0x000105A5
		public MySqlBulkLoaderPriority Priority
		{
			get
			{
				return this.priority;
			}
			set
			{
				this.priority = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000261 RID: 609 RVA: 0x000115AE File Offset: 0x000105AE
		public StringCollection Columns
		{
			get
			{
				return this.columns;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000262 RID: 610 RVA: 0x000115B6 File Offset: 0x000105B6
		public StringCollection Expressions
		{
			get
			{
				return this.expressions;
			}
		}

		// Token: 0x06000263 RID: 611 RVA: 0x000115C0 File Offset: 0x000105C0
		public int Load()
		{
			bool flag = false;
			if (this.Connection == null)
			{
				throw new InvalidOperationException(Resources.ConnectionNotSet);
			}
			if (this.connection.State != ConnectionState.Open)
			{
				flag = true;
				this.connection.Open();
			}
			int result;
			try
			{
				string cmdText = this.BuildSqlCommand();
				result = new MySqlCommand(cmdText, this.Connection)
				{
					CommandTimeout = this.Timeout
				}.ExecuteNonQuery();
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

		// Token: 0x06000264 RID: 612 RVA: 0x00011648 File Offset: 0x00010648
		private string BuildSqlCommand()
		{
			StringBuilder stringBuilder = new StringBuilder("LOAD DATA ");
			if (this.Priority == MySqlBulkLoaderPriority.Low)
			{
				stringBuilder.Append("LOW_PRIORITY ");
			}
			else if (this.Priority == MySqlBulkLoaderPriority.Concurrent)
			{
				stringBuilder.Append("CONCURRENT ");
			}
			if (this.Local)
			{
				stringBuilder.Append("LOCAL ");
			}
			stringBuilder.Append("INFILE ");
			if (Path.DirectorySeparatorChar == '\\')
			{
				stringBuilder.AppendFormat("'{0}' ", this.FileName.Replace("\\", "\\\\"));
			}
			else
			{
				stringBuilder.AppendFormat("'{0}' ", this.FileName);
			}
			if (this.ConflictOption == MySqlBulkLoaderConflictOption.Ignore)
			{
				stringBuilder.Append("IGNORE ");
			}
			else if (this.ConflictOption == MySqlBulkLoaderConflictOption.Replace)
			{
				stringBuilder.Append("REPLACE ");
			}
			stringBuilder.AppendFormat("INTO TABLE {0} ", this.TableName);
			if (this.CharacterSet != null)
			{
				stringBuilder.AppendFormat("CHARACTER SET {0} ", this.CharacterSet);
			}
			StringBuilder stringBuilder2 = new StringBuilder(string.Empty);
			if (this.FieldTerminator != "\t")
			{
				stringBuilder2.AppendFormat("TERMINATED BY '{0}' ", this.FieldTerminator);
			}
			if (this.FieldQuotationCharacter != '\0')
			{
				stringBuilder2.AppendFormat("{0} ENCLOSED BY '{1}' ", this.FieldQuotationOptional ? "OPTIONALLY" : "", this.FieldQuotationCharacter);
			}
			if (this.EscapeCharacter != '\\' && this.EscapeCharacter != '\0')
			{
				stringBuilder2.AppendFormat("ESCAPED BY '{0}' ", this.EscapeCharacter);
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder.AppendFormat("FIELDS {0}", stringBuilder2.ToString());
			}
			stringBuilder2 = new StringBuilder(string.Empty);
			if (this.LinePrefix != null && this.LinePrefix.Length > 0)
			{
				stringBuilder2.AppendFormat("STARTING BY '{0}' ", this.LinePrefix);
			}
			if (this.LineTerminator != "\n")
			{
				stringBuilder2.AppendFormat("TERMINATED BY '{0}' ", this.LineTerminator);
			}
			if (stringBuilder2.Length > 0)
			{
				stringBuilder.AppendFormat("LINES {0}", stringBuilder2.ToString());
			}
			if (this.NumberOfLinesToSkip > 0)
			{
				stringBuilder.AppendFormat("IGNORE {0} LINES ", this.NumberOfLinesToSkip);
			}
			if (this.Columns.Count > 0)
			{
				stringBuilder.Append("(");
				stringBuilder.Append(this.Columns[0]);
				for (int i = 1; i < this.Columns.Count; i++)
				{
					stringBuilder.AppendFormat(",{0}", this.Columns[i]);
				}
				stringBuilder.Append(") ");
			}
			if (this.Expressions.Count > 0)
			{
				stringBuilder.Append("SET ");
				stringBuilder.Append(this.Expressions[0]);
				for (int j = 1; j < this.Expressions.Count; j++)
				{
					stringBuilder.AppendFormat(",{0}", this.Expressions[j]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040001EB RID: 491
		private const string defaultFieldTerminator = "\t";

		// Token: 0x040001EC RID: 492
		private const string defaultLineTerminator = "\n";

		// Token: 0x040001ED RID: 493
		private const char defaultEscapeCharacter = '\\';

		// Token: 0x040001EE RID: 494
		private string fieldTerminator;

		// Token: 0x040001EF RID: 495
		private string lineTerminator;

		// Token: 0x040001F0 RID: 496
		private string charSet;

		// Token: 0x040001F1 RID: 497
		private string tableName;

		// Token: 0x040001F2 RID: 498
		private int numLinesToIgnore;

		// Token: 0x040001F3 RID: 499
		private MySqlConnection connection;

		// Token: 0x040001F4 RID: 500
		private string filename;

		// Token: 0x040001F5 RID: 501
		private int timeout;

		// Token: 0x040001F6 RID: 502
		private bool local;

		// Token: 0x040001F7 RID: 503
		private int numLinesToSkip;

		// Token: 0x040001F8 RID: 504
		private string linePrefix;

		// Token: 0x040001F9 RID: 505
		private char fieldQuotationCharacter;

		// Token: 0x040001FA RID: 506
		private bool fieldQuotationOptional;

		// Token: 0x040001FB RID: 507
		private char escapeChar;

		// Token: 0x040001FC RID: 508
		private MySqlBulkLoaderPriority priority;

		// Token: 0x040001FD RID: 509
		private MySqlBulkLoaderConflictOption conflictOption;

		// Token: 0x040001FE RID: 510
		private StringCollection columns;

		// Token: 0x040001FF RID: 511
		private StringCollection expressions;
	}
}
