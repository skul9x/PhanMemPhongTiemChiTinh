using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200019C RID: 412
	[TypeLibType(4112)]
	[Guid("000208C7-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFloor
	{
		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06001C4D RID: 7245
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06001C4E RID: 7246
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06001C4F RID: 7247
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06001C50 RID: 7248
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C51 RID: 7249
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06001C52 RID: 7250
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C53 RID: 7251
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06001C54 RID: 7252
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06001C55 RID: 7253
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06001C56 RID: 7254
		// (set) Token: 0x06001C57 RID: 7255
		[DispId(161)]
		object PictureType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001C58 RID: 7256
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06001C59 RID: 7257
		// (set) Token: 0x06001C5A RID: 7258
		[DispId(2652)]
		int Thickness { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x06001C5B RID: 7259
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
