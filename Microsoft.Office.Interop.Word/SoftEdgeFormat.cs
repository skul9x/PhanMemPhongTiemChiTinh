using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002B4 RID: 692
	[TypeLibType(4288)]
	[Guid("D040DAF9-6CE4-4BE8-839D-F4538A4301CF")]
	[ComImport]
	public interface SoftEdgeFormat
	{
		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x060020E6 RID: 8422
		// (set) Token: 0x060020E7 RID: 8423
		[DispId(1)]
		MsoSoftEdgeType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x060020E8 RID: 8424
		// (set) Token: 0x060020E9 RID: 8425
		[DispId(2)]
		float Radius { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x060020EA RID: 8426
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x060020EB RID: 8427
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x060020EC RID: 8428
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
