using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D0 RID: 208
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[Guid("00020964-0000-0000-C000-000000000046")]
	[ComImport]
	public interface RecentFile
	{
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000384 RID: 900
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000385 RID: 901
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000386 RID: 902
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000387 RID: 903
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000388 RID: 904
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000389 RID: 905
		// (set) Token: 0x0600038A RID: 906
		[DispId(2)]
		bool ReadOnly { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600038B RID: 907
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600038C RID: 908
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document Open();

		// Token: 0x0600038D RID: 909
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
