using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200013E RID: 318
	[Guid("00020988-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface Subdocuments : IEnumerable
	{
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06000C6E RID: 3182
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06000C6F RID: 3183
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000C70 RID: 3184
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000C71 RID: 3185
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C72 RID: 3186
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000C73 RID: 3187
		// (set) Token: 0x06000C74 RID: 3188
		[DispId(2)]
		bool Expanded { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000C75 RID: 3189
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Subdocument Item([In] int Index);

		// Token: 0x06000C76 RID: 3190
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Subdocument AddFromFile([MarshalAs(UnmanagedType.Struct)] [In] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate);

		// Token: 0x06000C77 RID: 3191
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Subdocument AddFromRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06000C78 RID: 3192
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FirstSubdocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LastSubdocument);

		// Token: 0x06000C79 RID: 3193
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000C7A RID: 3194
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();
	}
}
