using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001F0 RID: 496
	[TypeLibType(4112)]
	[Guid("000209FE-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface ApplicationEvents2
	{
		// Token: 0x06001B75 RID: 7029
		[DispId(1)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001B76 RID: 7030
		[DispId(2)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001B77 RID: 7031
		[DispId(3)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001B78 RID: 7032
		[DispId(4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001B79 RID: 7033
		[DispId(6)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001B7A RID: 7034
		[DispId(7)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001B7B RID: 7035
		[DispId(8)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);

		// Token: 0x06001B7C RID: 7036
		[DispId(9)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001B7D RID: 7037
		[DispId(10)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001B7E RID: 7038
		[DispId(11)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001B7F RID: 7039
		[DispId(12)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001B80 RID: 7040
		[DispId(13)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001B81 RID: 7041
		[DispId(14)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
	}
}
