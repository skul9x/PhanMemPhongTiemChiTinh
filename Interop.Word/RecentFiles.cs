using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000D1 RID: 209
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("00020963-0000-0000-C000-000000000046")]
	[ComImport]
	public interface RecentFiles : IEnumerable
	{
		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000293 RID: 659
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000294 RID: 660
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000295 RID: 661
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000296 RID: 662
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000297 RID: 663
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000298 RID: 664
		// (set) Token: 0x06000299 RID: 665
		[DispId(2)]
		int Maximum { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600029A RID: 666
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RecentFile Item([In] int Index);

		// Token: 0x0600029B RID: 667
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RecentFile Add([MarshalAs(UnmanagedType.Struct)] [In] ref object Document, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly);
	}
}
