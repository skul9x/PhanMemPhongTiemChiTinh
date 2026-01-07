using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F3 RID: 243
	[TypeLibType(4288)]
	[Guid("00020944-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface TwoInitialCapsExceptions : IEnumerable
	{
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000749 RID: 1865
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x0600074A RID: 1866
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600074B RID: 1867
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600074C RID: 1868
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x0600074D RID: 1869
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600074E RID: 1870
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TwoInitialCapsException Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x0600074F RID: 1871
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TwoInitialCapsException Add([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
