using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000010 RID: 16
	[Guid("A43788C1-D91B-11D3-8F39-00C04F3651B8")]
	[TypeLibType(4160)]
	[ComImport]
	public interface IRTDUpdateEvent
	{
		// Token: 0x06000136 RID: 310
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateNotify();

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000137 RID: 311
		// (set) Token: 0x06000138 RID: 312
		[DispId(11)]
		int HeartbeatInterval { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000139 RID: 313
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Disconnect();
	}
}
