using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000135 RID: 309
	[Guid("0002097F-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AddIns : IEnumerable
	{
		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000C04 RID: 3076
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000C05 RID: 3077
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000C06 RID: 3078
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C07 RID: 3079
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000C08 RID: 3080
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000C09 RID: 3081
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AddIn Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000C0A RID: 3082
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		AddIn Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Install);

		// Token: 0x06000C0B RID: 3083
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unload([In] bool RemoveFromList);
	}
}
