using System;
using System.Collections;
using System.Globalization;
using System.Text;
using MySql.Data.Common;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000021 RID: 33
	internal abstract class Driver : IDisposable
	{
		// Token: 0x06000179 RID: 377 RVA: 0x0000B530 File Offset: 0x0000A530
		public Driver(MySqlConnectionStringBuilder settings)
		{
			this.encoding = Encoding.GetEncoding(1252);
			this.connectionString = settings;
			this.threadId = -1;
			this.serverCharSetIndex = -1;
			this.serverCharSet = null;
			this.hasWarnings = false;
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000B56B File Offset: 0x0000A56B
		public MySqlConnection Connection
		{
			get
			{
				return this.connection;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000B573 File Offset: 0x0000A573
		public int ThreadID
		{
			get
			{
				return this.threadId;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000B57B File Offset: 0x0000A57B
		public DBVersion Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000B583 File Offset: 0x0000A583
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000B58B File Offset: 0x0000A58B
		public MySqlConnectionStringBuilder Settings
		{
			get
			{
				return this.connectionString;
			}
			set
			{
				this.connectionString = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000B594 File Offset: 0x0000A594
		// (set) Token: 0x06000180 RID: 384 RVA: 0x0000B59C File Offset: 0x0000A59C
		public Encoding Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				this.encoding = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000B5A5 File Offset: 0x0000A5A5
		public ServerStatusFlags ServerStatus
		{
			get
			{
				return this.serverStatus;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000B5AD File Offset: 0x0000A5AD
		public bool HasWarnings
		{
			get
			{
				return this.hasWarnings;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000183 RID: 387 RVA: 0x0000B5B5 File Offset: 0x0000A5B5
		// (set) Token: 0x06000184 RID: 388 RVA: 0x0000B5BD File Offset: 0x0000A5BD
		public MySqlPromotableTransaction CurrentTransaction
		{
			get
			{
				return this.currentTransaction;
			}
			set
			{
				this.currentTransaction = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000185 RID: 389 RVA: 0x0000B5C6 File Offset: 0x0000A5C6
		// (set) Token: 0x06000186 RID: 390 RVA: 0x0000B5CE File Offset: 0x0000A5CE
		public bool IsInActiveUse
		{
			get
			{
				return this.inActiveUse;
			}
			set
			{
				this.inActiveUse = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000B5D7 File Offset: 0x0000A5D7
		public bool IsOpen
		{
			get
			{
				return this.isOpen;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000B5DF File Offset: 0x0000A5DF
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000B5E7 File Offset: 0x0000A5E7
		public MySqlPool Pool
		{
			get
			{
				return this.pool;
			}
			set
			{
				this.pool = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000B5F0 File Offset: 0x0000A5F0
		public long MaxPacketSize
		{
			get
			{
				return this.maxPacketSize;
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000B5F8 File Offset: 0x0000A5F8
		public string Property(string key)
		{
			return (string)this.serverProps[key];
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000B60C File Offset: 0x0000A60C
		public bool IsTooOld()
		{
			TimeSpan timeSpan = DateTime.Now.Subtract(this.creationTime);
			return this.Settings.ConnectionLifeTime != 0U && timeSpan.TotalSeconds > this.Settings.ConnectionLifeTime;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000B654 File Offset: 0x0000A654
		public static Driver Create(MySqlConnectionStringBuilder settings)
		{
			Driver driver = null;
			if (settings.DriverType == MySqlDriverType.Native)
			{
				driver = new NativeDriver(settings);
			}
			driver.Open();
			return driver;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000B679 File Offset: 0x0000A679
		public virtual void Open()
		{
			this.creationTime = DateTime.Now;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000B688 File Offset: 0x0000A688
		public virtual void SafeClose()
		{
			try
			{
				this.Close();
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000B6B0 File Offset: 0x0000A6B0
		public virtual void Close()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000B6C0 File Offset: 0x0000A6C0
		public virtual void Configure(MySqlConnection connection)
		{
			this.connection = connection;
			bool flag = false;
			if (this.serverProps == null)
			{
				flag = true;
				this.serverProps = new Hashtable();
				MySqlCommand mySqlCommand = new MySqlCommand("SHOW VARIABLES", connection);
				using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
				{
					try
					{
						while (mySqlDataReader.Read())
						{
							string @string = mySqlDataReader.GetString(0);
							string string2 = mySqlDataReader.GetString(1);
							this.serverProps[@string] = string2;
						}
					}
					catch (Exception ex)
					{
						Logger.LogException(ex);
						throw;
					}
				}
				if (this.serverProps.Contains("max_allowed_packet"))
				{
					this.maxPacketSize = Convert.ToInt64(this.serverProps["max_allowed_packet"]);
				}
				this.LoadCharacterSets();
			}
			if (!this.Settings.ConnectionReset && !flag)
			{
				return;
			}
			string text = this.connectionString.CharacterSet;
			if (text == null || text.Length == 0)
			{
				if (!this.version.isAtLeast(4, 1, 0))
				{
					if (this.serverProps.Contains("character_set"))
					{
						text = this.serverProps["character_set"].ToString();
					}
				}
				else if (this.serverCharSetIndex >= 0)
				{
					text = (string)this.charSets[this.serverCharSetIndex];
				}
				else
				{
					text = this.serverCharSet;
				}
			}
			if (this.version.isAtLeast(4, 1, 0))
			{
				MySqlCommand mySqlCommand2 = new MySqlCommand("SET character_set_results=NULL", connection);
				object obj = this.serverProps["character_set_client"];
				object obj2 = this.serverProps["character_set_connection"];
				if ((obj != null && obj.ToString() != text) || (obj2 != null && obj2.ToString() != text))
				{
					mySqlCommand2.CommandText = "SET NAMES " + text + ";" + mySqlCommand2.CommandText;
				}
				mySqlCommand2.ExecuteNonQuery();
			}
			if (text != null)
			{
				this.Encoding = CharSetMap.GetEncoding(this.version, text);
				return;
			}
			this.Encoding = CharSetMap.GetEncoding(this.version, "latin1");
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000B8EC File Offset: 0x0000A8EC
		private void LoadCharacterSets()
		{
			if (!this.version.isAtLeast(4, 1, 0))
			{
				return;
			}
			MySqlCommand mySqlCommand = new MySqlCommand("SHOW COLLATION", this.connection);
			try
			{
				using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
				{
					this.charSets = new Hashtable();
					while (mySqlDataReader.Read())
					{
						this.charSets[Convert.ToInt32(mySqlDataReader["id"], NumberFormatInfo.InvariantInfo)] = mySqlDataReader.GetString(mySqlDataReader.GetOrdinal("charset"));
					}
				}
			}
			catch (Exception ex)
			{
				Logger.LogException(ex);
				throw;
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000B9A0 File Offset: 0x0000A9A0
		public void ReportWarnings()
		{
			ArrayList arrayList = new ArrayList();
			MySqlCommand mySqlCommand = new MySqlCommand("SHOW WARNINGS", this.connection);
			using (MySqlDataReader mySqlDataReader = mySqlCommand.ExecuteReader())
			{
				while (mySqlDataReader.Read())
				{
					arrayList.Add(new MySqlError(mySqlDataReader.GetString(0), mySqlDataReader.GetInt32(1), mySqlDataReader.GetString(2)));
				}
				this.hasWarnings = false;
				if (arrayList.Count != 0)
				{
					MySqlInfoMessageEventArgs mySqlInfoMessageEventArgs = new MySqlInfoMessageEventArgs();
					mySqlInfoMessageEventArgs.errors = (MySqlError[])arrayList.ToArray(typeof(MySqlError));
					if (this.connection != null)
					{
						this.connection.OnInfoMessage(mySqlInfoMessageEventArgs);
					}
				}
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000194 RID: 404
		public abstract bool SupportsBatch { get; }

		// Token: 0x06000195 RID: 405
		public abstract void SetDatabase(string dbName);

		// Token: 0x06000196 RID: 406
		public abstract int PrepareStatement(string sql, ref MySqlField[] parameters);

		// Token: 0x06000197 RID: 407
		public abstract void Reset();

		// Token: 0x06000198 RID: 408
		public abstract void Query(byte[] bytes, int length);

		// Token: 0x06000199 RID: 409
		public abstract long ReadResult(ref ulong affectedRows, ref long lastInsertId);

		// Token: 0x0600019A RID: 410
		public abstract bool FetchDataRow(int statementId, int pageSize, int columns);

		// Token: 0x0600019B RID: 411
		public abstract bool SkipDataRow();

		// Token: 0x0600019C RID: 412
		public abstract IMySqlValue ReadColumnValue(int index, MySqlField field, IMySqlValue value);

		// Token: 0x0600019D RID: 413
		public abstract void ExecuteStatement(byte[] bytes);

		// Token: 0x0600019E RID: 414
		public abstract void SkipColumnValue(IMySqlValue valObject);

		// Token: 0x0600019F RID: 415
		public abstract MySqlField[] ReadColumnMetadata(int count);

		// Token: 0x060001A0 RID: 416
		public abstract bool Ping();

		// Token: 0x060001A1 RID: 417
		public abstract void CloseStatement(int id);

		// Token: 0x060001A2 RID: 418 RVA: 0x0000BA58 File Offset: 0x0000AA58
		protected virtual void Dispose(bool disposing)
		{
			if (this.connectionString.Pooling)
			{
				MySqlPoolManager.RemoveConnection(this);
			}
			this.isOpen = false;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000BA74 File Offset: 0x0000AA74
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000119 RID: 281
		protected int threadId;

		// Token: 0x0400011A RID: 282
		protected DBVersion version;

		// Token: 0x0400011B RID: 283
		protected Encoding encoding;

		// Token: 0x0400011C RID: 284
		protected ServerStatusFlags serverStatus;

		// Token: 0x0400011D RID: 285
		protected MySqlConnectionStringBuilder connectionString;

		// Token: 0x0400011E RID: 286
		protected ClientFlags serverCaps;

		// Token: 0x0400011F RID: 287
		protected bool isOpen;

		// Token: 0x04000120 RID: 288
		protected DateTime creationTime;

		// Token: 0x04000121 RID: 289
		protected string serverCharSet;

		// Token: 0x04000122 RID: 290
		protected int serverCharSetIndex;

		// Token: 0x04000123 RID: 291
		protected Hashtable serverProps;

		// Token: 0x04000124 RID: 292
		protected MySqlConnection connection;

		// Token: 0x04000125 RID: 293
		protected Hashtable charSets;

		// Token: 0x04000126 RID: 294
		protected bool hasWarnings;

		// Token: 0x04000127 RID: 295
		protected long maxPacketSize;

		// Token: 0x04000128 RID: 296
		protected MySqlPromotableTransaction currentTransaction;

		// Token: 0x04000129 RID: 297
		protected bool inActiveUse;

		// Token: 0x0400012A RID: 298
		protected MySqlPool pool;
	}
}
