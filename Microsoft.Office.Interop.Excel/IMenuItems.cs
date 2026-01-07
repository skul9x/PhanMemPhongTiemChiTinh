using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200011E RID: 286
	[Guid("00020867-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IMenuItems : IEnumerable
	{
		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000975 RID: 2421
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000976 RID: 2422
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000977 RID: 2423
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000978 RID: 2424
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MenuItem Add([MarshalAs(UnmanagedType.BStr)] [In] string Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OnAction, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Restore, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StatusBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID);

		// Token: 0x06000979 RID: 2425
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Menu AddMenu([MarshalAs(UnmanagedType.BStr)] [In] string Caption, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Restore);

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x0600097A RID: 2426
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000433 RID: 1075
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x0600097C RID: 2428
		[DispId(170)]
		object Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600097D RID: 2429
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
