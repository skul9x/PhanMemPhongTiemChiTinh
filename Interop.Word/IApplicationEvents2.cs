using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001A4 RID: 420
	[TypeLibType(4304)]
	[Guid("000209FE-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents2
	{
		// Token: 0x0600151D RID: 5405
		[DispId(1)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x0600151E RID: 5406
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x0600151F RID: 5407
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001520 RID: 5408
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001521 RID: 5409
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001522 RID: 5410
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001523 RID: 5411
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);

		// Token: 0x06001524 RID: 5412
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001525 RID: 5413
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001526 RID: 5414
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001527 RID: 5415
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001528 RID: 5416
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001529 RID: 5417
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
	}
}
