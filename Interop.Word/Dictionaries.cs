using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000161 RID: 353
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[Guid("000209AC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Dictionaries : IEnumerable
	{
		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06000EF3 RID: 3827
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06000EF4 RID: 3828
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06000EF5 RID: 3829
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000EF6 RID: 3830
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06000EF7 RID: 3831
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06000EF8 RID: 3832
		[DispId(2)]
		int Maximum { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06000EF9 RID: 3833
		// (set) Token: 0x06000EFA RID: 3834
		[DispId(3)]
		Dictionary ActiveCustomDictionary { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06000EFB RID: 3835
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dictionary Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000EFC RID: 3836
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Dictionary Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000EFD RID: 3837
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearAll();
	}
}
