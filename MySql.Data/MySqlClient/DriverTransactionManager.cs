using System;
using System.Collections;
using System.Transactions;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200004F RID: 79
	internal class DriverTransactionManager
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x00017298 File Offset: 0x00016298
		public static Driver GetDriverInTransaction(Transaction transaction)
		{
			Driver result;
			lock (DriverTransactionManager.driversInUse.SyncRoot)
			{
				Driver driver = (Driver)DriverTransactionManager.driversInUse[transaction.GetHashCode()];
				result = driver;
			}
			return result;
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x000172F0 File Offset: 0x000162F0
		public static void SetDriverInTransaction(Driver driver)
		{
			lock (DriverTransactionManager.driversInUse.SyncRoot)
			{
				DriverTransactionManager.driversInUse[driver.CurrentTransaction.BaseTransaction.GetHashCode()] = driver;
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00017348 File Offset: 0x00016348
		public static void RemoveDriverInTransaction(Transaction transaction)
		{
			lock (DriverTransactionManager.driversInUse.SyncRoot)
			{
				DriverTransactionManager.driversInUse.Remove(transaction.GetHashCode());
			}
		}

		// Token: 0x04000288 RID: 648
		private static Hashtable driversInUse = new Hashtable();
	}
}
