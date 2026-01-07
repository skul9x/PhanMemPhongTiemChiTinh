using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000195 RID: 405
	[Guid("000208C1-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISeriesLines
	{
		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06001C12 RID: 7186
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06001C13 RID: 7187
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06001C14 RID: 7188
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06001C15 RID: 7189
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C16 RID: 7190
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06001C17 RID: 7191
		[DispId(128)]
		Border Border { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C18 RID: 7192
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06001C19 RID: 7193
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
