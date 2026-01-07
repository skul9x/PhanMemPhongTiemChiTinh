using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Sql
{
	// Token: 0x02000036 RID: 54
	[ContainerPolicyCreator(typeof(SqlDatabasePolicyCreator))]
	[DatabaseAssembler(typeof(SqlDatabaseAssembler))]
	[SqlClientPermission(SecurityAction.Demand)]
	public class SqlDatabase : Database
	{
		// Token: 0x06000178 RID: 376 RVA: 0x00006309 File Offset: 0x00005309
		public SqlDatabase(string connectionString) : base(connectionString, SqlClientFactory.Instance)
		{
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00006317 File Offset: 0x00005317
		protected char ParameterToken
		{
			get
			{
				return '@';
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000631C File Offset: 0x0000531C
		public XmlReader ExecuteXmlReader(DbCommand command)
		{
			SqlCommand sqlCommand = SqlDatabase.CheckIfSqlCommand(command);
			Database.ConnectionWrapper openConnection = base.GetOpenConnection(false);
			Database.PrepareCommand(command, openConnection.Connection);
			return this.DoExecuteXmlReader(sqlCommand);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000634C File Offset: 0x0000534C
		public XmlReader ExecuteXmlReader(DbCommand command, DbTransaction transaction)
		{
			SqlCommand sqlCommand = SqlDatabase.CheckIfSqlCommand(command);
			Database.PrepareCommand(sqlCommand, transaction);
			return this.DoExecuteXmlReader(sqlCommand);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006370 File Offset: 0x00005370
		private XmlReader DoExecuteXmlReader(SqlCommand sqlCommand)
		{
			XmlReader result;
			try
			{
				DateTime now = DateTime.Now;
				XmlReader xmlReader = sqlCommand.ExecuteXmlReader();
				this.instrumentationProvider.FireCommandExecutedEvent(now);
				result = xmlReader;
			}
			catch (Exception exception)
			{
				this.instrumentationProvider.FireCommandFailedEvent(sqlCommand.CommandText, base.ConnectionStringNoCredentials, exception);
				throw;
			}
			return result;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000063C8 File Offset: 0x000053C8
		private static SqlCommand CheckIfSqlCommand(DbCommand command)
		{
			SqlCommand sqlCommand = command as SqlCommand;
			if (sqlCommand == null)
			{
				throw new ArgumentException(Resources.ExceptionCommandNotSqlCommand, "command");
			}
			return sqlCommand;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000063F0 File Offset: 0x000053F0
		private void OnSqlRowUpdated(object sender, SqlRowUpdatedEventArgs rowThatCouldNotBeWritten)
		{
			if (rowThatCouldNotBeWritten.RecordsAffected == 0 && rowThatCouldNotBeWritten.Errors != null)
			{
				rowThatCouldNotBeWritten.Row.RowError = Resources.ExceptionMessageUpdateDataSetRowFailure;
				rowThatCouldNotBeWritten.Status = UpdateStatus.SkipCurrentRow;
			}
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00006419 File Offset: 0x00005419
		protected override void DeriveParameters(DbCommand discoveryCommand)
		{
			SqlCommandBuilder.DeriveParameters((SqlCommand)discoveryCommand);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00006426 File Offset: 0x00005426
		protected override int UserParametersStartIndex()
		{
			return 1;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006429 File Offset: 0x00005429
		public override string BuildParameterName(string name)
		{
			if (name[0] != this.ParameterToken)
			{
				return name.Insert(0, new string(this.ParameterToken, 1));
			}
			return name;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000644F File Offset: 0x0000544F
		protected override void SetUpRowUpdatedEvent(DbDataAdapter adapter)
		{
			((SqlDataAdapter)adapter).RowUpdated += this.OnSqlRowUpdated;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006468 File Offset: 0x00005468
		protected override bool SameNumberOfParametersAndValues(DbCommand command, object[] values)
		{
			int num = 1;
			int num2 = command.Parameters.Count - num;
			int num3 = values.Length;
			return num2 == num3;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006490 File Offset: 0x00005490
		public virtual void AddParameter(DbCommand command, string name, SqlDbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			DbParameter value2 = this.CreateParameter(name, dbType, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value);
			command.Parameters.Add(value2);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000064C4 File Offset: 0x000054C4
		public void AddParameter(DbCommand command, string name, SqlDbType dbType, ParameterDirection direction, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			this.AddParameter(command, name, dbType, 0, direction, false, 0, 0, sourceColumn, sourceVersion, value);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000064E8 File Offset: 0x000054E8
		public void AddOutParameter(DbCommand command, string name, SqlDbType dbType, int size)
		{
			this.AddParameter(command, name, dbType, size, ParameterDirection.Output, true, 0, 0, string.Empty, DataRowVersion.Default, DBNull.Value);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006513 File Offset: 0x00005513
		public void AddInParameter(DbCommand command, string name, SqlDbType dbType)
		{
			this.AddParameter(command, name, dbType, ParameterDirection.Input, string.Empty, DataRowVersion.Default, null);
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000652A File Offset: 0x0000552A
		public void AddInParameter(DbCommand command, string name, SqlDbType dbType, object value)
		{
			this.AddParameter(command, name, dbType, ParameterDirection.Input, string.Empty, DataRowVersion.Default, value);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006544 File Offset: 0x00005544
		public void AddInParameter(DbCommand command, string name, SqlDbType dbType, string sourceColumn, DataRowVersion sourceVersion)
		{
			this.AddParameter(command, name, dbType, 0, ParameterDirection.Input, true, 0, 0, sourceColumn, sourceVersion, null);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006564 File Offset: 0x00005564
		protected DbParameter CreateParameter(string name, SqlDbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			SqlParameter sqlParameter = base.CreateParameter(name) as SqlParameter;
			this.ConfigureParameter(sqlParameter, name, dbType, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value);
			return sqlParameter;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006598 File Offset: 0x00005598
		protected virtual void ConfigureParameter(SqlParameter param, string name, SqlDbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			param.SqlDbType = dbType;
			param.Size = size;
			param.Value = ((value == null) ? DBNull.Value : value);
			param.Direction = direction;
			param.IsNullable = nullable;
			param.SourceColumn = sourceColumn;
			param.SourceVersion = sourceVersion;
		}
	}
}
