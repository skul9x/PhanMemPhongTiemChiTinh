using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B7 RID: 439
	[TypeLibType(4288)]
	[Guid("0002444B-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TreeviewControl
	{
		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06001ED5 RID: 7893
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F00 RID: 3840
		// (get) Token: 0x06001ED6 RID: 7894
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F01 RID: 3841
		// (get) Token: 0x06001ED7 RID: 7895
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x06001ED8 RID: 7896
		// (set) Token: 0x06001ED9 RID: 7897
		[DispId(268)]
		object Hidden { [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x06001EDA RID: 7898
		// (set) Token: 0x06001EDB RID: 7899
		[DispId(1917)]
		object Drilled { [DispId(1917)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1917)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
