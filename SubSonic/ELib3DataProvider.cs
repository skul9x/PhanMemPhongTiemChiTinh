using System;
using System.Data;
using System.Data.Common;
using Microsoft.Practices.EnterpriseLibrary.Data;

namespace SubSonic
{
	/// <summary>
	/// Summary for the ELib3DataProvider class
	/// </summary>
	// Token: 0x0200005E RID: 94
	public class ELib3DataProvider : SqlDataProvider
	{
		/// <summary>
		/// Gets the reader.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004F7 RID: 1271 RVA: 0x0001892C File Offset: 0x00016B2C
		public override IDataReader GetReader(QueryCommand qry)
		{
			Database database = DatabaseFactory.CreateDatabase();
			DbCommand command = (qry.CommandType == CommandType.Text) ? database.GetSqlStringCommand(qry.CommandSql) : database.GetStoredProcCommand(qry.CommandSql);
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				database.AddInParameter(command, queryParameter.ParameterName, queryParameter.DataType, queryParameter.ParameterValue);
			}
			return database.ExecuteReader(command);
		}

		/// <summary>
		/// Gets the data set command.
		/// </summary>
		/// <param name="db">The db.</param>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004F8 RID: 1272 RVA: 0x000189C4 File Offset: 0x00016BC4
		private static DbCommand GetDataSetCommand(Database db, QueryCommand qry)
		{
			DbCommand dbCommand = (qry.CommandType == CommandType.Text) ? db.GetSqlStringCommand(qry.CommandSql) : db.GetStoredProcCommand(qry.CommandSql);
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				db.AddInParameter(dbCommand, queryParameter.ParameterName, queryParameter.DataType, queryParameter.ParameterValue);
			}
			return dbCommand;
		}

		/// <summary>
		/// Gets the data set.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004F9 RID: 1273 RVA: 0x00018A50 File Offset: 0x00016C50
		public override T GetDataSet<T>(QueryCommand qry)
		{
			Database database = DatabaseFactory.CreateDatabase();
			DbCommand dataSetCommand = ELib3DataProvider.GetDataSetCommand(database, qry);
			T t;
			if (typeof(T) == typeof(DataSet))
			{
				t = (T)((object)database.ExecuteDataSet(dataSetCommand));
			}
			else
			{
				t = Activator.CreateInstance<T>();
				database.LoadDataSet(dataSetCommand, t, DataProvider.GetTableNames(t));
			}
			return t;
		}

		/// <summary>
		/// Executes the scalar.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004FA RID: 1274 RVA: 0x00018AB0 File Offset: 0x00016CB0
		public override object ExecuteScalar(QueryCommand qry)
		{
			Database database = DatabaseFactory.CreateDatabase();
			DbCommand dbCommand = (qry.CommandType == CommandType.Text) ? database.GetSqlStringCommand(qry.CommandSql) : database.GetStoredProcCommand(qry.CommandSql);
			dbCommand.CommandType = qry.CommandType;
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				database.AddInParameter(dbCommand, queryParameter.ParameterName, queryParameter.DataType, queryParameter.ParameterValue);
			}
			return database.ExecuteScalar(dbCommand);
		}

		/// <summary>
		/// Executes the query.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004FB RID: 1275 RVA: 0x00018B54 File Offset: 0x00016D54
		public override int ExecuteQuery(QueryCommand qry)
		{
			Database database = DatabaseFactory.CreateDatabase();
			DbCommand dbCommand = (qry.CommandType == CommandType.Text) ? database.GetSqlStringCommand(qry.CommandSql) : database.GetStoredProcCommand(qry.CommandSql);
			dbCommand.CommandType = qry.CommandType;
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				database.AddInParameter(dbCommand, queryParameter.ParameterName, queryParameter.DataType, queryParameter.ParameterValue);
			}
			return database.ExecuteNonQuery(dbCommand);
		}

		/// <summary>
		/// Executes a transaction using the passed-commands
		/// </summary>
		/// <param name="commands"></param>
		// Token: 0x060004FC RID: 1276 RVA: 0x00018BF8 File Offset: 0x00016DF8
		public override void ExecuteTransaction(QueryCommandCollection commands)
		{
			Database database = DatabaseFactory.CreateDatabase();
			if (commands.Count > 0)
			{
				DbCommand dbCommand = null;
				using (DbConnection dbConnection = database.CreateConnection())
				{
					dbConnection.Open();
					DbTransaction dbTransaction = dbConnection.BeginTransaction();
					foreach (QueryCommand queryCommand in commands)
					{
						dbCommand = ((queryCommand.CommandType == CommandType.Text) ? database.GetSqlStringCommand(queryCommand.CommandSql) : database.GetStoredProcCommand(queryCommand.CommandSql));
						try
						{
							foreach (QueryParameter queryParameter in queryCommand.Parameters)
							{
								database.AddInParameter(dbCommand, queryParameter.ParameterName, queryParameter.DataType, queryParameter.ParameterValue);
							}
							database.ExecuteNonQuery(dbCommand, dbTransaction);
						}
						catch (DbException ex)
						{
							dbTransaction.Rollback();
							dbConnection.Close();
							dbCommand.Dispose();
							throw new Exception(ex.Message);
						}
					}
					dbTransaction.Commit();
					dbConnection.Close();
					if (dbCommand != null)
					{
						dbCommand.Dispose();
					}
					return;
				}
			}
			throw new Exception("No commands present");
		}

		/// <summary>
		/// Gets the db command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004FD RID: 1277 RVA: 0x00018D60 File Offset: 0x00016F60
		public override DbCommand GetDbCommand(QueryCommand qry)
		{
			Database database = DatabaseFactory.CreateDatabase();
			DbCommand dbCommand = (qry.CommandType == CommandType.StoredProcedure) ? database.GetStoredProcCommand(qry.CommandSql) : database.GetSqlStringCommand(qry.CommandSql);
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				database.AddInParameter(dbCommand, queryParameter.ParameterName, queryParameter.DataType, queryParameter.ParameterValue);
			}
			return dbCommand;
		}

		/// <summary>
		/// Gets the command.
		/// </summary>
		/// <param name="qry">The qry.</param>
		/// <returns></returns>
		// Token: 0x060004FE RID: 1278 RVA: 0x00018DF0 File Offset: 0x00016FF0
		public override IDbCommand GetCommand(QueryCommand qry)
		{
			Database database = DatabaseFactory.CreateDatabase();
			DbCommand sqlStringCommand = database.GetSqlStringCommand(qry.CommandSql);
			foreach (QueryParameter queryParameter in qry.Parameters)
			{
				database.AddInParameter(sqlStringCommand, queryParameter.ParameterName, queryParameter.DataType, queryParameter.ParameterValue);
			}
			return sqlStringCommand;
		}
	}
}
