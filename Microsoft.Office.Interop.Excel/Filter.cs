using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000299 RID: 665
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024434-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Filter
	{
		// Token: 0x17001B3A RID: 6970
		// (get) Token: 0x06003774 RID: 14196
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B3B RID: 6971
		// (get) Token: 0x06003775 RID: 14197
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B3C RID: 6972
		// (get) Token: 0x06003776 RID: 14198
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B3D RID: 6973
		// (get) Token: 0x06003777 RID: 14199
		[DispId(1618)]
		bool On { [DispId(1618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B3E RID: 6974
		// (get) Token: 0x06003778 RID: 14200
		[DispId(796)]
		object Criteria1 { [DispId(796)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001B3F RID: 6975
		// (get) Token: 0x06003779 RID: 14201
		[DispId(2641)]
		XlAutoFilterOperator _Operator { [TypeLibFunc(1088)] [DispId(2641)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B40 RID: 6976
		// (get) Token: 0x0600377A RID: 14202
		[DispId(798)]
		object Criteria2 { [DispId(798)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001B41 RID: 6977
		// (get) Token: 0x0600377B RID: 14203
		// (set) Token: 0x0600377C RID: 14204
		[DispId(797)]
		XlAutoFilterOperator Operator { [DispId(797)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(797)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B42 RID: 6978
		// (get) Token: 0x0600377D RID: 14205
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
