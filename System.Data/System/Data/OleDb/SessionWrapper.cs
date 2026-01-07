using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000277 RID: 631
	internal sealed class SessionWrapper : WrappedIUnknown
	{
		// Token: 0x06002686 RID: 9862 RVA: 0x00104F40 File Offset: 0x00104340
		internal SessionWrapper()
		{
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x00104F54 File Offset: 0x00104354
		internal void QueryInterfaceIDBCreateCommand(OleDbConnectionString constr)
		{
			if (!constr.HaveQueriedForCreateCommand || constr.DangerousIDBCreateCommandCreateCommand != null)
			{
				IntPtr zero = IntPtr.Zero;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					IntPtr ptr = Marshal.ReadIntPtr(this.handle, 0);
					IntPtr ptr2 = Marshal.ReadIntPtr(ptr, 0);
					UnsafeNativeMethods.IUnknownQueryInterface unknownQueryInterface = (UnsafeNativeMethods.IUnknownQueryInterface)Marshal.GetDelegateForFunctionPointer(ptr2, typeof(UnsafeNativeMethods.IUnknownQueryInterface));
					int num = unknownQueryInterface(this.handle, ref ODB.IID_IDBCreateCommand, ref zero);
					if (0 <= num && IntPtr.Zero != zero)
					{
						ptr = Marshal.ReadIntPtr(zero, 0);
						ptr2 = Marshal.ReadIntPtr(ptr, 3 * IntPtr.Size);
						this.DangerousIDBCreateCommandCreateCommand = (UnsafeNativeMethods.IDBCreateCommandCreateCommand)Marshal.GetDelegateForFunctionPointer(ptr2, typeof(UnsafeNativeMethods.IDBCreateCommandCreateCommand));
						constr.DangerousIDBCreateCommandCreateCommand = this.DangerousIDBCreateCommandCreateCommand;
					}
					constr.HaveQueriedForCreateCommand = true;
				}
				finally
				{
					if (IntPtr.Zero != zero)
					{
						IntPtr handle = this.handle;
						this.handle = zero;
						Marshal.Release(handle);
					}
				}
			}
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x00105058 File Offset: 0x00104458
		internal void VerifyIDBCreateCommand(OleDbConnectionString constr)
		{
			IntPtr ptr = Marshal.ReadIntPtr(this.handle, 0);
			IntPtr intPtr = Marshal.ReadIntPtr(ptr, 3 * IntPtr.Size);
			UnsafeNativeMethods.IDBCreateCommandCreateCommand idbcreateCommandCreateCommand = constr.DangerousIDBCreateCommandCreateCommand;
			if (idbcreateCommandCreateCommand == null || intPtr != Marshal.GetFunctionPointerForDelegate(idbcreateCommandCreateCommand))
			{
				idbcreateCommandCreateCommand = (UnsafeNativeMethods.IDBCreateCommandCreateCommand)Marshal.GetDelegateForFunctionPointer(intPtr, typeof(UnsafeNativeMethods.IDBCreateCommandCreateCommand));
				constr.DangerousIDBCreateCommandCreateCommand = idbcreateCommandCreateCommand;
			}
			this.DangerousIDBCreateCommandCreateCommand = idbcreateCommandCreateCommand;
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x001050BC File Offset: 0x001044BC
		internal OleDbHResult CreateCommand(ref object icommandText)
		{
			OleDbHResult result = OleDbHResult.E_NOINTERFACE;
			UnsafeNativeMethods.IDBCreateCommandCreateCommand dangerousIDBCreateCommandCreateCommand = this.DangerousIDBCreateCommandCreateCommand;
			if (dangerousIDBCreateCommandCreateCommand != null)
			{
				bool flag = false;
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					base.DangerousAddRef(ref flag);
					result = dangerousIDBCreateCommandCreateCommand(this.handle, IntPtr.Zero, ref ODB.IID_ICommandText, ref icommandText);
				}
				finally
				{
					if (flag)
					{
						base.DangerousRelease();
					}
				}
			}
			return result;
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x0010512C File Offset: 0x0010452C
		internal IDBSchemaRowsetWrapper IDBSchemaRowset(OleDbConnectionInternal connection)
		{
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|session> %d#, IDBSchemaRowset\n", connection.ObjectID);
			return new IDBSchemaRowsetWrapper(base.ComWrapper());
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x00105154 File Offset: 0x00104554
		internal IOpenRowsetWrapper IOpenRowset(OleDbConnectionInternal connection)
		{
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|session> %d#, IOpenRowset\n", connection.ObjectID);
			return new IOpenRowsetWrapper(base.ComWrapper());
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x0010517C File Offset: 0x0010457C
		internal ITransactionJoinWrapper ITransactionJoin(OleDbConnectionInternal connection)
		{
			Bid.Trace("<oledb.IUnknown.QueryInterface|API|OLEDB|session> %d#, ITransactionJoin\n", connection.ObjectID);
			return new ITransactionJoinWrapper(base.ComWrapper());
		}

		// Token: 0x04001830 RID: 6192
		private UnsafeNativeMethods.IDBCreateCommandCreateCommand DangerousIDBCreateCommandCreateCommand;
	}
}
