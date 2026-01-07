using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027A RID: 634
	internal struct IDBSchemaRowsetWrapper : IDisposable
	{
		// Token: 0x06002693 RID: 9875 RVA: 0x00105264 File Offset: 0x00104664
		internal IDBSchemaRowsetWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IDBSchemaRowset);
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06002694 RID: 9876 RVA: 0x00105284 File Offset: 0x00104684
		internal UnsafeNativeMethods.IDBSchemaRowset Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06002695 RID: 9877 RVA: 0x00105298 File Offset: 0x00104698
		public void Dispose()
		{
			object unknown = this._unknown;
			this._unknown = null;
			this._value = null;
			if (unknown != null)
			{
				Marshal.ReleaseComObject(unknown);
			}
		}

		// Token: 0x04001835 RID: 6197
		private object _unknown;

		// Token: 0x04001836 RID: 6198
		private UnsafeNativeMethods.IDBSchemaRowset _value;
	}
}
