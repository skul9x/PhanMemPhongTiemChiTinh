using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200022D RID: 557
	[Guid("00020855-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Borders
	{
		// Token: 0x17001342 RID: 4930
		// (get) Token: 0x060026DE RID: 9950
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001343 RID: 4931
		// (get) Token: 0x060026DF RID: 9951
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001344 RID: 4932
		// (get) Token: 0x060026E0 RID: 9952
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001345 RID: 4933
		// (get) Token: 0x060026E1 RID: 9953
		// (set) Token: 0x060026E2 RID: 9954
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001346 RID: 4934
		// (get) Token: 0x060026E3 RID: 9955
		// (set) Token: 0x060026E4 RID: 9956
		[DispId(97)]
		object ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001347 RID: 4935
		// (get) Token: 0x060026E5 RID: 9957
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001348 RID: 4936
		// (get) Token: 0x060026E6 RID: 9958
		[DispId(170)]
		Border Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001349 RID: 4937
		// (get) Token: 0x060026E7 RID: 9959
		// (set) Token: 0x060026E8 RID: 9960
		[DispId(119)]
		object LineStyle { [DispId(119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060026E9 RID: 9961
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700134A RID: 4938
		// (get) Token: 0x060026EA RID: 9962
		// (set) Token: 0x060026EB RID: 9963
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700134B RID: 4939
		// (get) Token: 0x060026EC RID: 9964
		// (set) Token: 0x060026ED RID: 9965
		[DispId(120)]
		object Weight { [DispId(120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(120)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700134C RID: 4940
		[DispId(0)]
		[IndexerName("_Default")]
		Border this[[In] XlBordersIndex Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x1700134D RID: 4941
		// (get) Token: 0x060026EF RID: 9967
		// (set) Token: 0x060026F0 RID: 9968
		[DispId(2365)]
		object ThemeColor { [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700134E RID: 4942
		// (get) Token: 0x060026F1 RID: 9969
		// (set) Token: 0x060026F2 RID: 9970
		[DispId(2366)]
		object TintAndShade { [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
