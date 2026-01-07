using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000236 RID: 566
	[TypeLibType(4288)]
	[Guid("000209EF-0000-0000-C000-000000000046")]
	[ComImport]
	public interface StyleSheet
	{
		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06001CCF RID: 7375
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06001CD0 RID: 7376
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06001CD1 RID: 7377
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06001CD2 RID: 7378
		[DispId(1)]
		string FullName { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06001CD3 RID: 7379
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06001CD4 RID: 7380
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06001CD5 RID: 7381
		[DispId(4)]
		string Path { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06001CD6 RID: 7382
		// (set) Token: 0x06001CD7 RID: 7383
		[DispId(5)]
		WdStyleSheetLinkType Type { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06001CD8 RID: 7384
		// (set) Token: 0x06001CD9 RID: 7385
		[DispId(6)]
		string Title { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001CDA RID: 7386
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] WdStyleSheetPrecedence Precedence);

		// Token: 0x06001CDB RID: 7387
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
