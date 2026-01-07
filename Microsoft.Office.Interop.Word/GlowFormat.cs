using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002B5 RID: 693
	[Guid("F1B14F40-5C32-4C8C-B5B2-DE537BB6B89D")]
	[TypeLibType(4288)]
	[ComImport]
	public interface GlowFormat
	{
		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x060020ED RID: 8429
		// (set) Token: 0x060020EE RID: 8430
		[DispId(1)]
		float Radius { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060020EF RID: 8431
		[DispId(2)]
		ColorFormat Color { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x060020F0 RID: 8432
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x060020F1 RID: 8433
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x060020F2 RID: 8434
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x060020F3 RID: 8435
		// (set) Token: 0x060020F4 RID: 8436
		[DispId(3)]
		float Transparency { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
