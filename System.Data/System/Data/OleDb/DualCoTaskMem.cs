using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000284 RID: 644
	internal sealed class DualCoTaskMem : SafeHandle
	{
		// Token: 0x060026F7 RID: 9975 RVA: 0x0010815C File Offset: 0x0010755C
		private DualCoTaskMem() : base(IntPtr.Zero, true)
		{
			this.handle2 = IntPtr.Zero;
		}

		// Token: 0x060026F8 RID: 9976 RVA: 0x00108180 File Offset: 0x00107580
		internal DualCoTaskMem(UnsafeNativeMethods.IDBInfo dbInfo, int[] literals, out int literalCount, out IntPtr literalInfo, out OleDbHResult hr) : this()
		{
			int cLiterals = (literals != null) ? literals.Length : 0;
			Bid.Trace("<oledb.IDBInfo.GetLiteralInfo|API|OLEDB>\n");
			hr = dbInfo.GetLiteralInfo(cLiterals, literals, out literalCount, out this.handle, out this.handle2);
			literalInfo = this.handle;
			Bid.Trace("<oledb.IDBInfo.GetLiteralInfo|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x060026F9 RID: 9977 RVA: 0x001081D8 File Offset: 0x001075D8
		internal DualCoTaskMem(UnsafeNativeMethods.IColumnsInfo columnsInfo, out IntPtr columnCount, out IntPtr columnInfos, out OleDbHResult hr) : this()
		{
			Bid.Trace("<oledb.IColumnsInfo.GetColumnInfo|API|OLEDB>\n");
			hr = columnsInfo.GetColumnInfo(out columnCount, out this.handle, out this.handle2);
			columnInfos = this.handle;
			Bid.Trace("<oledb.IColumnsInfo.GetColumnInfo|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x00108220 File Offset: 0x00107620
		internal DualCoTaskMem(UnsafeNativeMethods.IDBSchemaRowset dbSchemaRowset, out int schemaCount, out IntPtr schemaGuids, out IntPtr schemaRestrictions, out OleDbHResult hr) : this()
		{
			Bid.Trace("<oledb.IDBSchemaRowset.GetSchemas|API|OLEDB>\n");
			hr = dbSchemaRowset.GetSchemas(out schemaCount, out this.handle, out this.handle2);
			schemaGuids = this.handle;
			schemaRestrictions = this.handle2;
			Bid.Trace("<oledb.IDBSchemaRowset.GetSchemas|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x00108274 File Offset: 0x00107674
		internal DualCoTaskMem(UnsafeNativeMethods.IColumnsRowset icolumnsRowset, out IntPtr cOptColumns, out OleDbHResult hr) : base(IntPtr.Zero, true)
		{
			Bid.Trace("<oledb.IColumnsRowset.GetAvailableColumns|API|OLEDB>\n");
			hr = icolumnsRowset.GetAvailableColumns(out cOptColumns, out this.handle);
			Bid.Trace("<oledb.IColumnsRowset.GetAvailableColumns|API|OLEDB|RET> %08X{HRESULT}\n", hr);
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x001082B4 File Offset: 0x001076B4
		public override bool IsInvalid
		{
			get
			{
				return IntPtr.Zero == this.handle && IntPtr.Zero == this.handle2;
			}
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x001082E8 File Offset: 0x001076E8
		protected override bool ReleaseHandle()
		{
			IntPtr handle = this.handle;
			this.handle = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				SafeNativeMethods.CoTaskMemFree(handle);
			}
			handle = this.handle2;
			this.handle2 = IntPtr.Zero;
			if (IntPtr.Zero != handle)
			{
				SafeNativeMethods.CoTaskMemFree(handle);
			}
			return true;
		}

		// Token: 0x040019E5 RID: 6629
		private IntPtr handle2;
	}
}
