using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000145 RID: 325
	[Guid("0002098F-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ListTemplate
	{
		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06000EB9 RID: 3769
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06000EBA RID: 3770
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06000EBB RID: 3771
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06000EBC RID: 3772
		// (set) Token: 0x06000EBD RID: 3773
		[DispId(1)]
		bool OutlineNumbered { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06000EBE RID: 3774
		// (set) Token: 0x06000EBF RID: 3775
		[DispId(3)]
		string Name { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06000EC0 RID: 3776
		[DispId(2)]
		ListLevels ListLevels { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000EC1 RID: 3777
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListTemplate Convert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);
	}
}
