using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001AE RID: 430
	[TypeLibType(4112)]
	[Guid("00024442-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ILinkFormat
	{
		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06001E3D RID: 7741
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06001E3E RID: 7742
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06001E3F RID: 7743
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06001E40 RID: 7744
		// (set) Token: 0x06001E41 RID: 7745
		[DispId(1048)]
		bool AutoUpdate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06001E42 RID: 7746
		// (set) Token: 0x06001E43 RID: 7747
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001E44 RID: 7748
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Update();
	}
}
