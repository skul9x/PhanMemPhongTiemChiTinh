using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000166 RID: 358
	[DefaultMember("Item")]
	[Guid("000209B3-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Versions : IEnumerable
	{
		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06000F21 RID: 3873
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06000F22 RID: 3874
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06000F23 RID: 3875
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000F24 RID: 3876
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06000F25 RID: 3877
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06000F26 RID: 3878
		// (set) Token: 0x06000F27 RID: 3879
		[DispId(3)]
		WdAutoVersions AutoVersion { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000F28 RID: 3880
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Version Item([In] int Index);

		// Token: 0x06000F29 RID: 3881
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Comment);
	}
}
