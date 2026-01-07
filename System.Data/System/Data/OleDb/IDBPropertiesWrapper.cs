using System;
using System.Data.Common;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000279 RID: 633
	internal struct IDBPropertiesWrapper : IDisposable
	{
		// Token: 0x06002690 RID: 9872 RVA: 0x00105204 File Offset: 0x00104604
		internal IDBPropertiesWrapper(object unknown)
		{
			this._unknown = unknown;
			this._value = (unknown as UnsafeNativeMethods.IDBProperties);
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06002691 RID: 9873 RVA: 0x00105224 File Offset: 0x00104624
		internal UnsafeNativeMethods.IDBProperties Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x00105238 File Offset: 0x00104638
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

		// Token: 0x04001833 RID: 6195
		private object _unknown;

		// Token: 0x04001834 RID: 6196
		private UnsafeNativeMethods.IDBProperties _value;
	}
}
