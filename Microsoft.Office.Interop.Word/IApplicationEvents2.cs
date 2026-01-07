using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001EF RID: 495
	[TypeLibType(4304)]
	[Guid("000209FE-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IApplicationEvents2
	{
		// Token: 0x06001B68 RID: 7016
		[DispId(1)]
		[TypeLibFunc(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Startup();

		// Token: 0x06001B69 RID: 7017
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Quit();

		// Token: 0x06001B6A RID: 7018
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentChange();

		// Token: 0x06001B6B RID: 7019
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentOpen([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001B6C RID: 7020
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeClose([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001B6D RID: 7021
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforePrint([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool Cancel);

		// Token: 0x06001B6E RID: 7022
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DocumentBeforeSave([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [In] ref bool SaveAsUI, [In] ref bool Cancel);

		// Token: 0x06001B6F RID: 7023
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NewDocument([MarshalAs(UnmanagedType.Interface)] [In] Document Doc);

		// Token: 0x06001B70 RID: 7024
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowActivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001B71 RID: 7025
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowDeactivate([MarshalAs(UnmanagedType.Interface)] [In] Document Doc, [MarshalAs(UnmanagedType.Interface)] [In] Window Wn);

		// Token: 0x06001B72 RID: 7026
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowSelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel);

		// Token: 0x06001B73 RID: 7027
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);

		// Token: 0x06001B74 RID: 7028
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowBeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Selection Sel, [In] ref bool Cancel);
	}
}
