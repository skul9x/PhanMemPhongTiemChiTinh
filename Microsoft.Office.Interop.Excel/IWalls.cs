using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200019D RID: 413
	[TypeLibType(4112)]
	[Guid("000208C8-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IWalls
	{
		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x06001C5C RID: 7260
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x06001C5D RID: 7261
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x06001C5E RID: 7262
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06001C5F RID: 7263
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C60 RID: 7264
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06001C61 RID: 7265
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C62 RID: 7266
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06001C63 RID: 7267
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06001C64 RID: 7268
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06001C65 RID: 7269
		// (set) Token: 0x06001C66 RID: 7270
		[DispId(161)]
		object PictureType { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06001C67 RID: 7271
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06001C68 RID: 7272
		// (set) Token: 0x06001C69 RID: 7273
		[DispId(162)]
		object PictureUnit { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06001C6A RID: 7274
		// (set) Token: 0x06001C6B RID: 7275
		[DispId(2652)]
		int Thickness { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06001C6C RID: 7276
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
