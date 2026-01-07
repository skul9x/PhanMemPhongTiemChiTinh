using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000CE RID: 206
	[TypeLibType(4288)]
	[Guid("00020966-0000-0000-C000-000000000046")]
	[DefaultMember("Value")]
	[ComImport]
	public interface Variable
	{
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000375 RID: 885
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000376 RID: 886
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000377 RID: 887
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000378 RID: 888
		[DispId(1)]
		string Name { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000379 RID: 889
		// (set) Token: 0x0600037A RID: 890
		[DispId(0)]
		[IndexerName("Value")]
		string Value { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600037B RID: 891
		[DispId(2)]
		int Index { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600037C RID: 892
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
