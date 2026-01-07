using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000198 RID: 408
	[Guid("000208C4-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IDropLines
	{
		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06001C2A RID: 7210
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06001C2B RID: 7211
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06001C2C RID: 7212
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06001C2D RID: 7213
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C2E RID: 7214
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06001C2F RID: 7215
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C30 RID: 7216
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06001C31 RID: 7217
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
