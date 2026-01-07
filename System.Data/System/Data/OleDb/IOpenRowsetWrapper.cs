using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x0200027B RID: 635
	internal struct IOpenRowsetWrapper : IDisposable
	{
		// Token: 0x06002696 RID: 9878 RVA: 0x001052C4 File Offset: 0x001046C4
		internal IOpenRowsetWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IOpenRowset);
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06002697 RID: 9879 RVA: 0x001052E4 File Offset: 0x001046E4
		internal UnsafeNativeMethods.IOpenRowset Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x001052F8 File Offset: 0x001046F8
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

		// Token: 0x04001837 RID: 6199
		private object _unknown;

		// Token: 0x04001838 RID: 6200
		private UnsafeNativeMethods.IOpenRowset _value;
	}
}
