using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002CA RID: 714
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024442-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LinkFormat
	{
		// Token: 0x17001E18 RID: 7704
		// (get) Token: 0x06003C60 RID: 15456
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E19 RID: 7705
		// (get) Token: 0x06003C61 RID: 15457
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E1A RID: 7706
		// (get) Token: 0x06003C62 RID: 15458
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E1B RID: 7707
		// (get) Token: 0x06003C63 RID: 15459
		// (set) Token: 0x06003C64 RID: 15460
		[DispId(1048)]
		bool AutoUpdate { [DispId(1048)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1048)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E1C RID: 7708
		// (get) Token: 0x06003C65 RID: 15461
		// (set) Token: 0x06003C66 RID: 15462
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003C67 RID: 15463
		[DispId(680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Update();
	}
}
