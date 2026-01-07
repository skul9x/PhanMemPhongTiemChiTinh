using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B1 RID: 433
	[Guid("00024445-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IOLEDBError
	{
		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06001E60 RID: 7776
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06001E61 RID: 7777
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06001E62 RID: 7778
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06001E63 RID: 7779
		[DispId(1603)]
		string SqlState { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06001E64 RID: 7780
		[DispId(1490)]
		string ErrorString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06001E65 RID: 7781
		[DispId(1897)]
		int Native { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06001E66 RID: 7782
		[DispId(451)]
		int Number { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06001E67 RID: 7783
		[DispId(1898)]
		int Stage { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
