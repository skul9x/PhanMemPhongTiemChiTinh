using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002B6 RID: 694
	[Guid("F01943FF-1985-445E-8602-8FB8F39CCA75")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReflectionFormat
	{
		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x060020F5 RID: 8437
		// (set) Token: 0x060020F6 RID: 8438
		[DispId(1)]
		MsoReflectionType Type { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x060020F7 RID: 8439
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x060020F8 RID: 8440
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060020F9 RID: 8441
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060020FA RID: 8442
		// (set) Token: 0x060020FB RID: 8443
		[DispId(2)]
		float Transparency { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x060020FC RID: 8444
		// (set) Token: 0x060020FD RID: 8445
		[DispId(3)]
		float Size { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x060020FE RID: 8446
		// (set) Token: 0x060020FF RID: 8447
		[DispId(4)]
		float Offset { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06002100 RID: 8448
		// (set) Token: 0x06002101 RID: 8449
		[DispId(5)]
		float Blur { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
