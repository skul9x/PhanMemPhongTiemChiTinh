using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000131 RID: 305
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("0002097B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AutoCaption
	{
		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06000DBF RID: 3519
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06000DC0 RID: 3520
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06000DC1 RID: 3521
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06000DC2 RID: 3522
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06000DC3 RID: 3523
		// (set) Token: 0x06000DC4 RID: 3524
		[DispId(1)]
		bool AutoInsert { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06000DC5 RID: 3525
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06000DC6 RID: 3526
		// (set) Token: 0x06000DC7 RID: 3527
		[DispId(3)]
		object CaptionLabel { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
