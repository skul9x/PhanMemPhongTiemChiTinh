using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001CF RID: 463
	[TypeLibType(4112)]
	[Guid("00024464-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISmartTagOptions
	{
		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06002024 RID: 8228
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06002025 RID: 8229
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06002026 RID: 8230
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06002027 RID: 8231
		// (set) Token: 0x06002028 RID: 8232
		[DispId(2218)]
		XlSmartTagDisplayMode DisplaySmartTags { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06002029 RID: 8233
		// (set) Token: 0x0600202A RID: 8234
		[DispId(2219)]
		bool EmbedSmartTags { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
