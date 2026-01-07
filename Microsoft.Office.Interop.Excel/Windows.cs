using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200021F RID: 543
	[Guid("00020892-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Windows
	{
		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x06002437 RID: 9271
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x06002438 RID: 9272
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06002439 RID: 9273
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600243A RID: 9274
		[DispId(638)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Arrange([In] XlArrangeStyle ArrangeStyle = XlArrangeStyle.xlArrangeStyleTiled, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActiveWorkbook, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncHorizontal, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SyncVertical);

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x0600243B RID: 9275
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x0600243C RID: 9276
		[DispId(170)]
		Window Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600243D RID: 9277
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001293 RID: 4755
		[DispId(0)]
		[IndexerName("_Default")]
		Window this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600243F RID: 9279
		[DispId(2246)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool CompareSideBySideWith([MarshalAs(UnmanagedType.Struct)] [In] object WindowName);

		// Token: 0x06002440 RID: 9280
		[DispId(2248)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool BreakSideBySide();

		// Token: 0x17001294 RID: 4756
		// (get) Token: 0x06002441 RID: 9281
		// (set) Token: 0x06002442 RID: 9282
		[DispId(2249)]
		bool SyncScrollingSideBySide { [DispId(2249)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2249)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002443 RID: 9283
		[DispId(2250)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ResetPositionsSideBySide();
	}
}
