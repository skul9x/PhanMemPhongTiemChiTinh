using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000218 RID: 536
	[Guid("000244AE-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IColorStops : IEnumerable
	{
		// Token: 0x17001221 RID: 4641
		// (get) Token: 0x0600237B RID: 9083
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001222 RID: 4642
		// (get) Token: 0x0600237C RID: 9084
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001223 RID: 4643
		// (get) Token: 0x0600237D RID: 9085
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001224 RID: 4644
		// (get) Token: 0x0600237E RID: 9086
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600237F RID: 9087
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ColorStop Add([In] double Position);

		// Token: 0x06002380 RID: 9088
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ColorStop Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17001225 RID: 4645
		[DispId(0)]
		[IndexerName("_Default")]
		ColorStop this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002382 RID: 9090
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06002383 RID: 9091
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
