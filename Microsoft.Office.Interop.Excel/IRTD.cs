using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D9 RID: 473
	[TypeLibType(4112)]
	[Guid("0002446E-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IRTD
	{
		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x0600207D RID: 8317
		// (set) Token: 0x0600207E RID: 8318
		[DispId(2240)]
		int ThrottleInterval { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600207F RID: 8319
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshData();

		// Token: 0x06002080 RID: 8320
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RestartServers();
	}
}
