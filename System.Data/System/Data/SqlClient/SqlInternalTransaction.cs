using System;
using System.Data.Common;
using System.Threading;

namespace System.Data.SqlClient
{
	// Token: 0x020001E4 RID: 484
	internal sealed class SqlInternalTransaction
	{
		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x000D3BB0 File Offset: 0x000D2FB0
		// (set) Token: 0x06001E26 RID: 7718 RVA: 0x000D3BC4 File Offset: 0x000D2FC4
		internal bool RestoreBrokenConnection { get; set; }

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x000D3BD8 File Offset: 0x000D2FD8
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x000D3BEC File Offset: 0x000D2FEC
		internal bool ConnectionHasBeenRestored { get; set; }

		// Token: 0x06001E29 RID: 7721 RVA: 0x000D3C00 File Offset: 0x000D3000
		internal SqlInternalTransaction(SqlInternalConnection innerConnection, TransactionType type, SqlTransaction outerTransaction) : this(innerConnection, type, outerTransaction, 0L)
		{
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x000D3C18 File Offset: 0x000D3018
		internal SqlInternalTransaction(SqlInternalConnection innerConnection, TransactionType type, SqlTransaction outerTransaction, long transactionId)
		{
			Bid.PoolerTrace("<sc.SqlInternalTransaction.ctor|RES|CPOOL> %d#, Created for connection %d#, outer transaction %d#, Type %d\n", this.ObjectID, innerConnection.ObjectID, (outerTransaction != null) ? outerTransaction.ObjectID : -1, (int)type);
			this._innerConnection = innerConnection;
			this._transactionType = type;
			if (outerTransaction != null)
			{
				this._parent = new WeakReference(outerTransaction);
			}
			this._transactionId = transactionId;
			this.RestoreBrokenConnection = false;
			this.ConnectionHasBeenRestored = false;
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x000D3C94 File Offset: 0x000D3094
		internal bool HasParentTransaction
		{
			get
			{
				return TransactionType.LocalFromAPI == this._transactionType || (TransactionType.LocalFromTSQL == this._transactionType && this._parent != null);
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001E2C RID: 7724 RVA: 0x000D3CC4 File Offset: 0x000D30C4
		internal bool IsAborted
		{
			get
			{
				return TransactionState.Aborted == this._transactionState;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x000D3CDC File Offset: 0x000D30DC
		internal bool IsActive
		{
			get
			{
				return TransactionState.Active == this._transactionState;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06001E2E RID: 7726 RVA: 0x000D3CF4 File Offset: 0x000D30F4
		internal bool IsCommitted
		{
			get
			{
				return TransactionState.Committed == this._transactionState;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x000D3D0C File Offset: 0x000D310C
		internal bool IsCompleted
		{
			get
			{
				return TransactionState.Aborted == this._transactionState || TransactionState.Committed == this._transactionState || TransactionState.Unknown == this._transactionState;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06001E30 RID: 7728 RVA: 0x000D3D38 File Offset: 0x000D3138
		internal bool IsContext
		{
			get
			{
				return TransactionType.Context == this._transactionType;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x000D3D50 File Offset: 0x000D3150
		internal bool IsDelegated
		{
			get
			{
				return TransactionType.Delegated == this._transactionType;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06001E32 RID: 7730 RVA: 0x000D3D68 File Offset: 0x000D3168
		internal bool IsDistributed
		{
			get
			{
				return TransactionType.Distributed == this._transactionType;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x000D3D80 File Offset: 0x000D3180
		internal bool IsLocal
		{
			get
			{
				return TransactionType.LocalFromTSQL == this._transactionType || TransactionType.LocalFromAPI == this._transactionType || TransactionType.Context == this._transactionType;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x000D3DB0 File Offset: 0x000D31B0
		internal bool IsOrphaned
		{
			get
			{
				return this._parent != null && this._parent.Target == null;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001E35 RID: 7733 RVA: 0x000D3DE0 File Offset: 0x000D31E0
		internal bool IsZombied
		{
			get
			{
				return this._innerConnection == null;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06001E36 RID: 7734 RVA: 0x000D3DF8 File Offset: 0x000D31F8
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06001E37 RID: 7735 RVA: 0x000D3E0C File Offset: 0x000D320C
		internal int OpenResultsCount
		{
			get
			{
				return this._openResultCount;
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06001E38 RID: 7736 RVA: 0x000D3E20 File Offset: 0x000D3220
		internal SqlTransaction Parent
		{
			get
			{
				SqlTransaction result = null;
				if (this._parent != null)
				{
					result = (SqlTransaction)this._parent.Target;
				}
				return result;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06001E39 RID: 7737 RVA: 0x000D3E4C File Offset: 0x000D324C
		// (set) Token: 0x06001E3A RID: 7738 RVA: 0x000D3E60 File Offset: 0x000D3260
		internal long TransactionId
		{
			get
			{
				return this._transactionId;
			}
			set
			{
				this._transactionId = value;
			}
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x000D3E74 File Offset: 0x000D3274
		internal void Activate()
		{
			this._transactionState = TransactionState.Active;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x000D3E88 File Offset: 0x000D3288
		private void CheckTransactionLevelAndZombie()
		{
			try
			{
				if (!this.IsZombied && this.GetServerTransactionLevel() == 0)
				{
					this.Zombie();
				}
			}
			catch (Exception e)
			{
				if (!ADP.IsCatchableExceptionType(e))
				{
					throw;
				}
				ADP.TraceExceptionWithoutRethrow(e);
				this.Zombie();
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x000D3EE4 File Offset: 0x000D32E4
		internal void CloseFromConnection()
		{
			SqlInternalConnection innerConnection = this._innerConnection;
			Bid.PoolerTrace("<sc.SqlInteralTransaction.CloseFromConnection|RES|CPOOL> %d#, Closing\n", this.ObjectID);
			bool flag = true;
			try
			{
				innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.IfRollback, null, IsolationLevel.Unspecified, null, false);
			}
			catch (Exception e)
			{
				flag = ADP.IsCatchableExceptionType(e);
				throw;
			}
			finally
			{
				if (flag)
				{
					this.Zombie();
				}
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x000D3F64 File Offset: 0x000D3364
		internal void Commit()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Commit|API> %d#", this.ObjectID);
			if (this._innerConnection.IsLockedForBulkCopy)
			{
				throw SQL.ConnectionLockedForBcpEvent();
			}
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Commit, null, IsolationLevel.Unspecified, null, false);
				if (!this.IsZombied && !this._innerConnection.IsYukonOrNewer)
				{
					this.Zombie();
				}
				else
				{
					this.ZombieParent();
				}
			}
			catch (Exception e)
			{
				if (ADP.IsCatchableExceptionType(e))
				{
					this.CheckTransactionLevelAndZombie();
				}
				throw;
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x000D4028 File Offset: 0x000D3428
		internal void Completed(TransactionState transactionState)
		{
			this._transactionState = transactionState;
			this.Zombie();
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x000D4044 File Offset: 0x000D3444
		internal int DecrementAndObtainOpenResultCount()
		{
			int num = Interlocked.Decrement(ref this._openResultCount);
			if (num < 0)
			{
				throw SQL.OpenResultCountExceeded();
			}
			return num;
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x000D4068 File Offset: 0x000D3468
		internal void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x000D4084 File Offset: 0x000D3484
		private void Dispose(bool disposing)
		{
			Bid.PoolerTrace("<sc.SqlInteralTransaction.Dispose|RES|CPOOL> %d#, Disposing\n", this.ObjectID);
			if (disposing && this._innerConnection != null)
			{
				this._disposing = true;
				this.Rollback();
			}
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x000D40BC File Offset: 0x000D34BC
		private int GetServerTransactionLevel()
		{
			int result;
			using (SqlCommand sqlCommand = new SqlCommand("set @out = @@trancount", (SqlConnection)this._innerConnection.Owner))
			{
				sqlCommand.Transaction = this.Parent;
				SqlParameter sqlParameter = new SqlParameter("@out", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.Output;
				sqlCommand.Parameters.Add(sqlParameter);
				sqlCommand.RunExecuteReader(CommandBehavior.Default, RunBehavior.UntilDone, false, "GetServerTransactionLevel");
				result = (int)sqlParameter.Value;
			}
			return result;
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x000D4154 File Offset: 0x000D3554
		internal int IncrementAndObtainOpenResultCount()
		{
			int num = Interlocked.Increment(ref this._openResultCount);
			if (num < 0)
			{
				throw SQL.OpenResultCountExceeded();
			}
			return num;
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x000D4178 File Offset: 0x000D3578
		internal void InitParent(SqlTransaction transaction)
		{
			this._parent = new WeakReference(transaction);
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x000D4194 File Offset: 0x000D3594
		internal void Rollback()
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Rollback|API> %d#", this.ObjectID);
			if (this._innerConnection.IsLockedForBulkCopy)
			{
				throw SQL.ConnectionLockedForBcpEvent();
			}
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.IfRollback, null, IsolationLevel.Unspecified, null, false);
				this.Zombie();
			}
			catch (Exception e)
			{
				if (!ADP.IsCatchableExceptionType(e))
				{
					throw;
				}
				this.CheckTransactionLevelAndZombie();
				if (!this._disposing)
				{
					throw;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x000D4248 File Offset: 0x000D3648
		internal void Rollback(string transactionName)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Rollback|API> %d#, transactionName='%ls'", this.ObjectID, transactionName);
			if (this._innerConnection.IsLockedForBulkCopy)
			{
				throw SQL.ConnectionLockedForBcpEvent();
			}
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				if (ADP.IsEmpty(transactionName))
				{
					throw SQL.NullEmptyTransactionName();
				}
				try
				{
					this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Rollback, transactionName, IsolationLevel.Unspecified, null, false);
					if (!this.IsZombied && !this._innerConnection.IsYukonOrNewer)
					{
						this.CheckTransactionLevelAndZombie();
					}
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this.CheckTransactionLevelAndZombie();
					}
					throw;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x000D4314 File Offset: 0x000D3714
		internal void Save(string savePointName)
		{
			IntPtr intPtr;
			Bid.ScopeEnter(out intPtr, "<sc.SqlInternalTransaction.Save|API> %d#, savePointName='%ls'", this.ObjectID, savePointName);
			this._innerConnection.ValidateConnectionForExecute(null);
			try
			{
				if (ADP.IsEmpty(savePointName))
				{
					throw SQL.NullEmptyTransactionName();
				}
				try
				{
					this._innerConnection.ExecuteTransaction(SqlInternalConnection.TransactionRequest.Save, savePointName, IsolationLevel.Unspecified, null, false);
				}
				catch (Exception e)
				{
					if (ADP.IsCatchableExceptionType(e))
					{
						this.CheckTransactionLevelAndZombie();
					}
					throw;
				}
			}
			finally
			{
				Bid.ScopeLeave(ref intPtr);
			}
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x000D43B4 File Offset: 0x000D37B4
		internal void Zombie()
		{
			this.ZombieParent();
			SqlInternalConnection innerConnection = this._innerConnection;
			this._innerConnection = null;
			if (innerConnection != null)
			{
				innerConnection.DisconnectTransaction(this);
			}
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x000D43E0 File Offset: 0x000D37E0
		private void ZombieParent()
		{
			if (this._parent != null)
			{
				SqlTransaction sqlTransaction = (SqlTransaction)this._parent.Target;
				if (sqlTransaction != null)
				{
					sqlTransaction.Zombie();
				}
				this._parent = null;
			}
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000D4418 File Offset: 0x000D3818
		internal string TraceString()
		{
			return string.Format(null, "(ObjId={0}, tranId={1}, state={2}, type={3}, open={4}, disp={5}", new object[]
			{
				this.ObjectID,
				this._transactionId,
				this._transactionState,
				this._transactionType,
				this._openResultCount,
				this._disposing
			});
		}

		// Token: 0x0400113B RID: 4411
		internal const long NullTransactionId = 0L;

		// Token: 0x0400113C RID: 4412
		private TransactionState _transactionState;

		// Token: 0x0400113D RID: 4413
		private TransactionType _transactionType;

		// Token: 0x0400113E RID: 4414
		private long _transactionId;

		// Token: 0x0400113F RID: 4415
		private int _openResultCount;

		// Token: 0x04001140 RID: 4416
		private SqlInternalConnection _innerConnection;

		// Token: 0x04001141 RID: 4417
		private bool _disposing;

		// Token: 0x04001142 RID: 4418
		private WeakReference _parent;

		// Token: 0x04001143 RID: 4419
		private static int _objectTypeCount;

		// Token: 0x04001144 RID: 4420
		internal readonly int _objectID = Interlocked.Increment(ref SqlInternalTransaction._objectTypeCount);
	}
}
