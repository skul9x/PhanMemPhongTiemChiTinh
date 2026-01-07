using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OracleClient;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Unity;
using Microsoft.Practices.EnterpriseLibrary.Data.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Data.Oracle
{
	// Token: 0x02000031 RID: 49
	[DatabaseAssembler(typeof(OracleDatabaseAssembler))]
	[ContainerPolicyCreator(typeof(OracleDatabasePolicyCreator))]
	[OraclePermission(SecurityAction.Demand)]
	public class OracleDatabase : Database
	{
		// Token: 0x0600012F RID: 303 RVA: 0x00005A19 File Offset: 0x00004A19
		public OracleDatabase(string connectionString) : this(connectionString, OracleDatabase.emptyPackages)
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00005A27 File Offset: 0x00004A27
		public OracleDatabase(string connectionString, IList<IOraclePackage> packages) : base(connectionString, OracleClientFactory.Instance)
		{
			if (packages == null)
			{
				throw new ArgumentNullException("packages");
			}
			this.packages = packages;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005A58 File Offset: 0x00004A58
		public override void AddParameter(DbCommand command, string name, DbType dbType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			if (DbType.Guid.Equals(dbType))
			{
				object value2 = OracleDatabase.ConvertGuidToByteArray(value);
				this.AddParameter((OracleCommand)command, name, OracleType.Raw, 16, direction, nullable, precision, scale, sourceColumn, sourceVersion, value2);
				this.RegisterParameterType(command, name, dbType);
				return;
			}
			base.AddParameter(command, name, dbType, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005AC4 File Offset: 0x00004AC4
		public void AddParameter(OracleCommand command, string name, OracleType oracleType, int size, ParameterDirection direction, bool nullable, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, object value)
		{
			OracleParameter oracleParameter = base.CreateParameter(name, DbType.AnsiString, size, direction, nullable, precision, scale, sourceColumn, sourceVersion, value) as OracleParameter;
			oracleParameter.OracleType = oracleType;
			command.Parameters.Add(oracleParameter);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005B03 File Offset: 0x00004B03
		public override IDataReader ExecuteReader(DbCommand command)
		{
			this.PrepareCWRefCursor(command);
			return new OracleDataReaderWrapper((OracleDataReader)base.ExecuteReader(command));
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005B1D File Offset: 0x00004B1D
		public override IDataReader ExecuteReader(DbCommand command, DbTransaction transaction)
		{
			this.PrepareCWRefCursor(command);
			return new OracleDataReaderWrapper((OracleDataReader)base.ExecuteReader(command, transaction));
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005B38 File Offset: 0x00004B38
		public override DataSet ExecuteDataSet(DbCommand command)
		{
			this.PrepareCWRefCursor(command);
			return base.ExecuteDataSet(command);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00005B48 File Offset: 0x00004B48
		public override DataSet ExecuteDataSet(DbCommand command, DbTransaction transaction)
		{
			this.PrepareCWRefCursor(command);
			return base.ExecuteDataSet(command, transaction);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005B59 File Offset: 0x00004B59
		public override void LoadDataSet(DbCommand command, DataSet dataSet, string[] tableNames)
		{
			this.PrepareCWRefCursor(command);
			base.LoadDataSet(command, dataSet, tableNames);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005B6B File Offset: 0x00004B6B
		public override void LoadDataSet(DbCommand command, DataSet dataSet, string[] tableNames, DbTransaction transaction)
		{
			this.PrepareCWRefCursor(command);
			base.LoadDataSet(command, dataSet, tableNames, transaction);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005B80 File Offset: 0x00004B80
		public override object GetParameterValue(DbCommand command, string parameterName)
		{
			object obj = base.GetParameterValue(command, parameterName);
			ParameterTypeRegistry parameterTypeRegistry = this.GetParameterTypeRegistry(command.CommandText);
			if (parameterTypeRegistry != null && parameterTypeRegistry.HasRegisteredParameterType(parameterName))
			{
				DbType registeredParameterType = parameterTypeRegistry.GetRegisteredParameterType(parameterName);
				if (DbType.Guid == registeredParameterType)
				{
					obj = OracleDatabase.ConvertByteArrayToGuid(obj);
				}
				else if (DbType.Boolean == registeredParameterType)
				{
					obj = Convert.ToBoolean(obj, CultureInfo.InvariantCulture);
				}
			}
			return obj;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00005BDC File Offset: 0x00004BDC
		public override void SetParameterValue(DbCommand command, string parameterName, object value)
		{
			object value2 = value;
			ParameterTypeRegistry parameterTypeRegistry = this.GetParameterTypeRegistry(command.CommandText);
			if (parameterTypeRegistry != null && parameterTypeRegistry.HasRegisteredParameterType(parameterName))
			{
				DbType registeredParameterType = parameterTypeRegistry.GetRegisteredParameterType(parameterName);
				if (DbType.Guid == registeredParameterType)
				{
					value2 = OracleDatabase.ConvertGuidToByteArray(value);
				}
			}
			base.SetParameterValue(command, parameterName, value2);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005C24 File Offset: 0x00004C24
		private void PrepareCWRefCursor(DbCommand command)
		{
			if (command == null)
			{
				throw new ArgumentNullException("command");
			}
			if (CommandType.StoredProcedure == command.CommandType && OracleDatabase.QueryProcedureNeedsCursorParameter(command))
			{
				this.AddParameter(command as OracleCommand, "cur_OUT", OracleType.Cursor, 0, ParameterDirection.Output, true, 0, 0, string.Empty, DataRowVersion.Default, Convert.DBNull);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00005C78 File Offset: 0x00004C78
		private ParameterTypeRegistry GetParameterTypeRegistry(string commandText)
		{
			ParameterTypeRegistry result;
			this.registeredParameterTypes.TryGetValue(commandText, out result);
			return result;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005C98 File Offset: 0x00004C98
		private void RegisterParameterType(DbCommand command, string parameterName, DbType dbType)
		{
			ParameterTypeRegistry parameterTypeRegistry = this.GetParameterTypeRegistry(command.CommandText);
			if (parameterTypeRegistry == null)
			{
				parameterTypeRegistry = new ParameterTypeRegistry(command.CommandText);
				this.registeredParameterTypes.Add(command.CommandText, parameterTypeRegistry);
			}
			parameterTypeRegistry.RegisterParameterType(parameterName, dbType);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005CDC File Offset: 0x00004CDC
		private static object ConvertGuidToByteArray(object value)
		{
			if (!(value is DBNull) && value != null)
			{
				return ((Guid)value).ToByteArray();
			}
			return Convert.DBNull;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005D08 File Offset: 0x00004D08
		private static object ConvertByteArrayToGuid(object value)
		{
			byte[] array = (byte[])value;
			if (array.Length == 0)
			{
				return DBNull.Value;
			}
			return new Guid(array);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00005D34 File Offset: 0x00004D34
		private static bool QueryProcedureNeedsCursorParameter(DbCommand command)
		{
			foreach (object obj in command.Parameters)
			{
				OracleParameter oracleParameter = (OracleParameter)obj;
				if (oracleParameter.OracleType == OracleType.Cursor)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00005D98 File Offset: 0x00004D98
		private void OnOracleRowUpdated(object sender, OracleRowUpdatedEventArgs args)
		{
			if (args.RecordsAffected == 0 && args.Errors != null)
			{
				args.Row.RowError = Resources.ExceptionMessageUpdateDataSetRowFailure;
				args.Status = UpdateStatus.SkipCurrentRow;
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00005DC1 File Offset: 0x00004DC1
		protected override void DeriveParameters(DbCommand discoveryCommand)
		{
			OracleCommandBuilder.DeriveParameters((OracleCommand)discoveryCommand);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005DD0 File Offset: 0x00004DD0
		public override DbCommand GetStoredProcCommand(string storedProcedureName, params object[] parameterValues)
		{
			string storedProcedureName2 = this.TranslatePackageSchema(storedProcedureName);
			return base.GetStoredProcCommand(storedProcedureName2, parameterValues);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00005DF0 File Offset: 0x00004DF0
		public override DbCommand GetStoredProcCommand(string storedProcedureName)
		{
			string storedProcedureName2 = this.TranslatePackageSchema(storedProcedureName);
			return base.GetStoredProcCommand(storedProcedureName2);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00005E10 File Offset: 0x00004E10
		private string TranslatePackageSchema(string storedProcedureName)
		{
			string text = string.Empty;
			string result = storedProcedureName;
			if (this.packages != null && !string.IsNullOrEmpty(storedProcedureName))
			{
				foreach (IOraclePackage oraclePackage in this.packages)
				{
					if (oraclePackage.Prefix == "*" || storedProcedureName.StartsWith(oraclePackage.Prefix))
					{
						text = oraclePackage.Name;
						break;
					}
				}
			}
			if (text.Length != 0)
			{
				result = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
				{
					text,
					storedProcedureName
				});
			}
			return result;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00005EC4 File Offset: 0x00004EC4
		protected override void SetUpRowUpdatedEvent(DbDataAdapter adapter)
		{
			((OracleDataAdapter)adapter).RowUpdated += this.OnOracleRowUpdated;
		}

		// Token: 0x04000053 RID: 83
		private const string RefCursorName = "cur_OUT";

		// Token: 0x04000054 RID: 84
		private readonly IList<IOraclePackage> packages;

		// Token: 0x04000055 RID: 85
		private static readonly IList<IOraclePackage> emptyPackages = new List<IOraclePackage>(0);

		// Token: 0x04000056 RID: 86
		private readonly IDictionary<string, ParameterTypeRegistry> registeredParameterTypes = new Dictionary<string, ParameterTypeRegistry>();
	}
}
