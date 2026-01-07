using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200010E RID: 270
	[DefaultMember("Valid")]
	[TypeLibType(4288)]
	[Guid("00020927-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextInput
	{
		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000AAC RID: 2732
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000AAD RID: 2733
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000AAE RID: 2734
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000AAF RID: 2735
		[DispId(0)]
		[IndexerName("Valid")]
		bool Valid { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000AB0 RID: 2736
		// (set) Token: 0x06000AB1 RID: 2737
		[DispId(1)]
		string Default { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000AB2 RID: 2738
		[DispId(2)]
		WdTextFormFieldType Type { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000AB3 RID: 2739
		[DispId(3)]
		string Format { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000AB4 RID: 2740
		// (set) Token: 0x06000AB5 RID: 2741
		[DispId(4)]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AB6 RID: 2742
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();

		// Token: 0x06000AB7 RID: 2743
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditType([In] WdTextFormFieldType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Enabled);
	}
}
