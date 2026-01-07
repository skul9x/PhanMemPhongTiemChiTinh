using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000111 RID: 273
	[TypeLibType(4288)]
	[Guid("00020924-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface ListEntries : IEnumerable
	{
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600093A RID: 2362
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600093B RID: 2363
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x0600093C RID: 2364
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600093D RID: 2365
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x0600093E RID: 2366
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600093F RID: 2367
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListEntry Item([MarshalAs(UnmanagedType.Struct)] [In] ref object Index);

		// Token: 0x06000940 RID: 2368
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListEntry Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Index);

		// Token: 0x06000941 RID: 2369
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Clear();
	}
}
