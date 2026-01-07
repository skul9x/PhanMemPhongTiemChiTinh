using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Transactions;

namespace Microsoft.Practices.EnterpriseLibrary.Data
{
	// Token: 0x02000038 RID: 56
	public static class TransactionScopeConnections
	{
		// Token: 0x0600018E RID: 398 RVA: 0x000065FC File Offset: 0x000055FC
		public static DbConnection GetConnection(Database db)
		{
			Transaction transaction = Transaction.Current;
			if (transaction == null)
			{
				return null;
			}
			Dictionary<string, DbConnection> dictionary;
			lock (TransactionScopeConnections.transactionConnections)
			{
				if (!TransactionScopeConnections.transactionConnections.TryGetValue(transaction, out dictionary))
				{
					dictionary = new Dictionary<string, DbConnection>();
					TransactionScopeConnections.transactionConnections.Add(transaction, dictionary);
					transaction.TransactionCompleted += TransactionScopeConnections.OnTransactionCompleted;
				}
			}
			DbConnection newOpenConnection;
			lock (dictionary)
			{
				if (!dictionary.TryGetValue(db.ConnectionString, out newOpenConnection))
				{
					newOpenConnection = db.GetNewOpenConnection();
					dictionary.Add(db.ConnectionString, newOpenConnection);
				}
			}
			return newOpenConnection;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000066B8 File Offset: 0x000056B8
		private static void OnTransactionCompleted(object sender, TransactionEventArgs e)
		{
			Dictionary<string, DbConnection> dictionary;
			lock (TransactionScopeConnections.transactionConnections)
			{
				if (!TransactionScopeConnections.transactionConnections.TryGetValue(e.Transaction, out dictionary))
				{
					return;
				}
				TransactionScopeConnections.transactionConnections.Remove(e.Transaction);
			}
			lock (dictionary)
			{
				foreach (DbConnection dbConnection in dictionary.Values)
				{
					dbConnection.Dispose();
				}
			}
		}

		// Token: 0x0400005B RID: 91
		private static readonly Dictionary<Transaction, Dictionary<string, DbConnection>> transactionConnections = new Dictionary<Transaction, Dictionary<string, DbConnection>>();
	}
}
