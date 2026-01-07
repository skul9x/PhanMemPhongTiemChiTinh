using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000278 RID: 632
	internal struct IDBInfoWrapper : IDisposable
	{
		// Token: 0x0600268D RID: 9869 RVA: 0x001051A4 File Offset: 0x001045A4
		internal IDBInfoWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IDBInfo);
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x0600268E RID: 9870 RVA: 0x001051C4 File Offset: 0x001045C4
		internal UnsafeNativeMethods.IDBInfo Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x0600268F RID: 9871 RVA: 0x001051D8 File Offset: 0x001045D8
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

		// Token: 0x04001831 RID: 6193
		private object _unknown;

		// Token: 0x04001832 RID: 6194
		private UnsafeNativeMethods.IDBInfo _value;
	}
}
