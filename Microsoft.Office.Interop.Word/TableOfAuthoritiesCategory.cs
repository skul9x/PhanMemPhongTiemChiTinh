using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200012D RID: 301
	[DefaultMember("Name")]
	[Guid("00020977-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TableOfAuthoritiesCategory
	{
		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06000D9A RID: 3482
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06000D9B RID: 3483
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06000D9C RID: 3484
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06000D9D RID: 3485
		// (set) Token: 0x06000D9E RID: 3486
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06000D9F RID: 3487
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
