using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000131 RID: 305
	[TypeLibType(4112)]
	[Guid("0002087B-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISoundNote
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000C1B RID: 3099
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000C1C RID: 3100
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06000C1D RID: 3101
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000C1E RID: 3102
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06000C1F RID: 3103
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Import([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06000C20 RID: 3104
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Play();

		// Token: 0x06000C21 RID: 3105
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Record();
	}
}
