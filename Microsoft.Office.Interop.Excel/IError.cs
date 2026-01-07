using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C8 RID: 456
	[TypeLibType(4112)]
	[Guid("0002445D-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IError
	{
		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06001FE1 RID: 8161
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06001FE2 RID: 8162
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x06001FE3 RID: 8163
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x06001FE4 RID: 8164
		[DispId(6)]
		bool Value { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x06001FE5 RID: 8165
		// (set) Token: 0x06001FE6 RID: 8166
		[DispId(2210)]
		bool Ignore { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
