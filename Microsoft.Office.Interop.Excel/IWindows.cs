using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000FC RID: 252
	[Guid("00020892-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IWindows : IEnumerable
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060001EE RID: 494
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060001EF RID: 495
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060001F0 RID: 496
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001F1 RID: 497
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Arrange([In] XlArrangeStyle ArrangeStyle = XlArrangeStyle.xlArrangeStyleTiled, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActiveWorkbook, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncHorizontal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncVertical);

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060001F2 RID: 498
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060001F3 RID: 499
		[DispId(170)]
		Window Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001F4 RID: 500
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700010D RID: 269
		[DispId(0)]
		[IndexerName("_Default")]
		Window this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x060001F6 RID: 502
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CompareSideBySideWith([MarshalAs(UnmanagedType.Struct)] [In] object WindowName);

		// Token: 0x060001F7 RID: 503
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool BreakSideBySide();

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060001F8 RID: 504
		// (set) Token: 0x060001F9 RID: 505
		[DispId(2249)]
		bool SyncScrollingSideBySide { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001FA RID: 506
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetPositionsSideBySide();
	}
}
