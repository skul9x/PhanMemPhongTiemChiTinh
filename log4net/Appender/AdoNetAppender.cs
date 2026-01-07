using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x020000C9 RID: 201
	public class AdoNetAppender : BufferingAppenderSkeleton
	{
		// Token: 0x060005E0 RID: 1504 RVA: 0x00011A6D File Offset: 0x00010A6D
		public AdoNetAppender()
		{
			this.m_connectionType = "System.Data.OleDb.OleDbConnection, System.Data, Version=1.0.3300.0, Culture=neutral, PublicKeyToken=b77a5c561934e089";
			this.m_useTransactions = true;
			this.m_commandType = CommandType.Text;
			this.m_parameters = new ArrayList();
			this.m_reconnectOnError = false;
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00011AA0 File Offset: 0x00010AA0
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00011AA8 File Offset: 0x00010AA8
		public string ConnectionString
		{
			get
			{
				return this.m_connectionString;
			}
			set
			{
				this.m_connectionString = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00011AB1 File Offset: 0x00010AB1
		// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00011AB9 File Offset: 0x00010AB9
		public string ConnectionType
		{
			get
			{
				return this.m_connectionType;
			}
			set
			{
				this.m_connectionType = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00011AC2 File Offset: 0x00010AC2
		// (set) Token: 0x060005E6 RID: 1510 RVA: 0x00011ACA File Offset: 0x00010ACA
		public string CommandText
		{
			get
			{
				return this.m_commandText;
			}
			set
			{
				this.m_commandText = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00011AD3 File Offset: 0x00010AD3
		// (set) Token: 0x060005E8 RID: 1512 RVA: 0x00011ADB File Offset: 0x00010ADB
		public CommandType CommandType
		{
			get
			{
				return this.m_commandType;
			}
			set
			{
				this.m_commandType = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00011AE4 File Offset: 0x00010AE4
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00011AEC File Offset: 0x00010AEC
		public bool UseTransactions
		{
			get
			{
				return this.m_useTransactions;
			}
			set
			{
				this.m_useTransactions = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00011AF5 File Offset: 0x00010AF5
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x00011AFD File Offset: 0x00010AFD
		public SecurityContext SecurityContext
		{
			get
			{
				return this.m_securityContext;
			}
			set
			{
				this.m_securityContext = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00011B06 File Offset: 0x00010B06
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00011B0E File Offset: 0x00010B0E
		public bool ReconnectOnError
		{
			get
			{
				return this.m_reconnectOnError;
			}
			set
			{
				this.m_reconnectOnError = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00011B17 File Offset: 0x00010B17
		// (set) Token: 0x060005F0 RID: 1520 RVA: 0x00011B1F File Offset: 0x00010B1F
		protected IDbConnection Connection
		{
			get
			{
				return this.m_dbConnection;
			}
			set
			{
				this.m_dbConnection = value;
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x00011B28 File Offset: 0x00010B28
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			this.m_usePreparedCommand = (this.m_commandText != null && this.m_commandText.Length > 0);
			if (this.m_securityContext == null)
			{
				this.m_securityContext = SecurityContextProvider.DefaultProvider.CreateSecurityContext(this);
			}
			this.InitializeDatabaseConnection();
			this.InitializeDatabaseCommand();
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00011B80 File Offset: 0x00010B80
		protected override void OnClose()
		{
			base.OnClose();
			if (this.m_dbCommand != null)
			{
				try
				{
					this.m_dbCommand.Dispose();
				}
				catch (Exception exception)
				{
					LogLog.Warn("AdoNetAppender: Exception while disposing cached command object", exception);
				}
				this.m_dbCommand = null;
			}
			if (this.m_dbConnection != null)
			{
				try
				{
					this.m_dbConnection.Close();
				}
				catch (Exception exception2)
				{
					LogLog.Warn("AdoNetAppender: Exception while disposing cached connection object", exception2);
				}
				this.m_dbConnection = null;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x00011C04 File Offset: 0x00010C04
		protected override void SendBuffer(LoggingEvent[] events)
		{
			if (this.m_reconnectOnError && (this.m_dbConnection == null || this.m_dbConnection.State != ConnectionState.Open))
			{
				LogLog.Debug("AdoNetAppender: Attempting to reconnect to database. Current Connection State: " + ((this.m_dbConnection == null) ? "<null>" : this.m_dbConnection.State.ToString()));
				this.InitializeDatabaseConnection();
				this.InitializeDatabaseCommand();
			}
			if (this.m_dbConnection != null && this.m_dbConnection.State == ConnectionState.Open)
			{
				if (this.m_useTransactions)
				{
					IDbTransaction dbTransaction = null;
					try
					{
						dbTransaction = this.m_dbConnection.BeginTransaction();
						this.SendBuffer(dbTransaction, events);
						dbTransaction.Commit();
						return;
					}
					catch (Exception e)
					{
						if (dbTransaction != null)
						{
							try
							{
								dbTransaction.Rollback();
							}
							catch (Exception)
							{
							}
						}
						this.ErrorHandler.Error("Exception while writing to database", e);
						return;
					}
				}
				this.SendBuffer(null, events);
			}
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00011CF0 File Offset: 0x00010CF0
		public void AddParameter(AdoNetAppenderParameter parameter)
		{
			this.m_parameters.Add(parameter);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00011D00 File Offset: 0x00010D00
		protected virtual void SendBuffer(IDbTransaction dbTran, LoggingEvent[] events)
		{
			if (this.m_usePreparedCommand)
			{
				if (this.m_dbCommand != null)
				{
					if (dbTran != null)
					{
						this.m_dbCommand.Transaction = dbTran;
					}
					foreach (LoggingEvent loggingEvent in events)
					{
						foreach (object obj in this.m_parameters)
						{
							AdoNetAppenderParameter adoNetAppenderParameter = (AdoNetAppenderParameter)obj;
							adoNetAppenderParameter.FormatValue(this.m_dbCommand, loggingEvent);
						}
						this.m_dbCommand.ExecuteNonQuery();
					}
					return;
				}
			}
			else
			{
				using (IDbCommand dbCommand = this.m_dbConnection.CreateCommand())
				{
					if (dbTran != null)
					{
						dbCommand.Transaction = dbTran;
					}
					foreach (LoggingEvent logEvent in events)
					{
						string logStatement = this.GetLogStatement(logEvent);
						LogLog.Debug("AdoNetAppender: LogStatement [" + logStatement + "]");
						dbCommand.CommandText = logStatement;
						dbCommand.ExecuteNonQuery();
					}
				}
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x00011E2C File Offset: 0x00010E2C
		protected virtual string GetLogStatement(LoggingEvent logEvent)
		{
			if (this.Layout == null)
			{
				this.ErrorHandler.Error("ADOAppender: No Layout specified.");
				return "";
			}
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.Layout.Format(stringWriter, logEvent);
			return stringWriter.ToString();
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00011E78 File Offset: 0x00010E78
		private void InitializeDatabaseConnection()
		{
			try
			{
				if (this.m_dbCommand != null)
				{
					try
					{
						this.m_dbCommand.Dispose();
					}
					catch (Exception exception)
					{
						LogLog.Warn("AdoNetAppender: Exception while disposing cached command object", exception);
					}
					this.m_dbCommand = null;
				}
				if (this.m_dbConnection != null)
				{
					try
					{
						this.m_dbConnection.Close();
					}
					catch (Exception exception2)
					{
						LogLog.Warn("AdoNetAppender: Exception while disposing cached connection object", exception2);
					}
					this.m_dbConnection = null;
				}
				this.m_dbConnection = (IDbConnection)Activator.CreateInstance(this.ResolveConnectionType());
				this.m_dbConnection.ConnectionString = this.m_connectionString;
				using (this.SecurityContext.Impersonate(this))
				{
					this.m_dbConnection.Open();
				}
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Could not open database connection [" + this.m_connectionString + "]", e);
				this.m_dbConnection = null;
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00011F88 File Offset: 0x00010F88
		protected virtual Type ResolveConnectionType()
		{
			Type typeFromString;
			try
			{
				typeFromString = SystemInfo.GetTypeFromString(this.m_connectionType, true, false);
			}
			catch (Exception e)
			{
				this.ErrorHandler.Error("Failed to load connection type [" + this.m_connectionType + "]", e);
				throw;
			}
			return typeFromString;
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00011FDC File Offset: 0x00010FDC
		private void InitializeDatabaseCommand()
		{
			if (this.m_dbConnection != null && this.m_usePreparedCommand)
			{
				try
				{
					if (this.m_dbCommand != null)
					{
						try
						{
							this.m_dbCommand.Dispose();
						}
						catch (Exception exception)
						{
							LogLog.Warn("AdoNetAppender: Exception while disposing cached command object", exception);
						}
						this.m_dbCommand = null;
					}
					this.m_dbCommand = this.m_dbConnection.CreateCommand();
					this.m_dbCommand.CommandText = this.m_commandText;
					this.m_dbCommand.CommandType = this.m_commandType;
				}
				catch (Exception e)
				{
					this.ErrorHandler.Error("Could not create database command [" + this.m_commandText + "]", e);
					if (this.m_dbCommand != null)
					{
						try
						{
							this.m_dbCommand.Dispose();
						}
						catch
						{
						}
						this.m_dbCommand = null;
					}
				}
				if (this.m_dbCommand != null)
				{
					try
					{
						foreach (object obj in this.m_parameters)
						{
							AdoNetAppenderParameter adoNetAppenderParameter = (AdoNetAppenderParameter)obj;
							try
							{
								adoNetAppenderParameter.Prepare(this.m_dbCommand);
							}
							catch (Exception e2)
							{
								this.ErrorHandler.Error("Could not add database command parameter [" + adoNetAppenderParameter.ParameterName + "]", e2);
								throw;
							}
						}
					}
					catch
					{
						try
						{
							this.m_dbCommand.Dispose();
						}
						catch
						{
						}
						this.m_dbCommand = null;
					}
				}
				if (this.m_dbCommand != null)
				{
					try
					{
						this.m_dbCommand.Prepare();
					}
					catch (Exception e3)
					{
						this.ErrorHandler.Error("Could not prepare database command [" + this.m_commandText + "]", e3);
						try
						{
							this.m_dbCommand.Dispose();
						}
						catch
						{
						}
						this.m_dbCommand = null;
					}
				}
			}
		}

		// Token: 0x04000213 RID: 531
		protected bool m_usePreparedCommand;

		// Token: 0x04000214 RID: 532
		protected ArrayList m_parameters;

		// Token: 0x04000215 RID: 533
		private SecurityContext m_securityContext;

		// Token: 0x04000216 RID: 534
		private IDbConnection m_dbConnection;

		// Token: 0x04000217 RID: 535
		private IDbCommand m_dbCommand;

		// Token: 0x04000218 RID: 536
		private string m_connectionString;

		// Token: 0x04000219 RID: 537
		private string m_connectionType;

		// Token: 0x0400021A RID: 538
		private string m_commandText;

		// Token: 0x0400021B RID: 539
		private CommandType m_commandType;

		// Token: 0x0400021C RID: 540
		private bool m_useTransactions;

		// Token: 0x0400021D RID: 541
		private bool m_reconnectOnError;
	}
}
