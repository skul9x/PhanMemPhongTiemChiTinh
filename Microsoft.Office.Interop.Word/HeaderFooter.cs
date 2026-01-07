using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200013B RID: 315
	[Guid("00020985-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Range")]
	[ComImport]
	public interface HeaderFooter
	{
		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06000E39 RID: 3641
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06000E3A RID: 3642
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06000E3B RID: 3643
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06000E3C RID: 3644
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06000E3D RID: 3645
		[DispId(2)]
		WdHeaderFooterIndex Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06000E3E RID: 3646
		[DispId(3)]
		bool IsHeader { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06000E3F RID: 3647
		// (set) Token: 0x06000E40 RID: 3648
		[DispId(4)]
		bool Exists { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06000E41 RID: 3649
		[DispId(5)]
		PageNumbers PageNumbers { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06000E42 RID: 3650
		// (set) Token: 0x06000E43 RID: 3651
		[DispId(6)]
		bool LinkToPrevious { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06000E44 RID: 3652
		[DispId(7)]
		Shapes Shapes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
