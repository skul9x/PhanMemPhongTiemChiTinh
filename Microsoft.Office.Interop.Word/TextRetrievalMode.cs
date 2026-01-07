using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000FE RID: 254
	[Guid("00020939-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("ViewType")]
	[ComImport]
	public interface TextRetrievalMode
	{
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x0600097B RID: 2427
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x0600097C RID: 2428
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x0600097D RID: 2429
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x0600097E RID: 2430
		// (set) Token: 0x0600097F RID: 2431
		[DispId(0)]
		[IndexerName("ViewType")]
		WdViewType ViewType { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000980 RID: 2432
		[DispId(1)]
		TextRetrievalMode Duplicate { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000981 RID: 2433
		// (set) Token: 0x06000982 RID: 2434
		[DispId(2)]
		bool IncludeHiddenText { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000983 RID: 2435
		// (set) Token: 0x06000984 RID: 2436
		[DispId(3)]
		bool IncludeFieldCodes { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
