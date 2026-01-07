using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002C9 RID: 713
	[Guid("00024441-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface OLEFormat
	{
		// Token: 0x17001E13 RID: 7699
		// (get) Token: 0x06003C59 RID: 15449
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E14 RID: 7700
		// (get) Token: 0x06003C5A RID: 15450
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E15 RID: 7701
		// (get) Token: 0x06003C5B RID: 15451
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003C5C RID: 15452
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17001E16 RID: 7702
		// (get) Token: 0x06003C5D RID: 15453
		[DispId(1049)]
		object Object { [DispId(1049)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E17 RID: 7703
		// (get) Token: 0x06003C5E RID: 15454
		[DispId(1523)]
		string progID { [DispId(1523)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003C5F RID: 15455
		[DispId(606)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Verb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Verb);
	}
}
