using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001AD RID: 429
	[TypeLibType(4112)]
	[Guid("00024441-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IOLEFormat
	{
		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06001E36 RID: 7734
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06001E37 RID: 7735
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06001E38 RID: 7736
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E39 RID: 7737
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06001E3A RID: 7738
		[DispId(1049)]
		object Object { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06001E3B RID: 7739
		[DispId(1523)]
		string progID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001E3C RID: 7740
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Verb([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Verb);
	}
}
