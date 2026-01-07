using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002B9 RID: 697
	[Guid("000208C8-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface Walls
	{
		// Token: 0x17001D03 RID: 7427
		// (get) Token: 0x06003A7F RID: 14975
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D04 RID: 7428
		// (get) Token: 0x06003A80 RID: 14976
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D05 RID: 7429
		// (get) Token: 0x06003A81 RID: 14977
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001D06 RID: 7430
		// (get) Token: 0x06003A82 RID: 14978
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003A83 RID: 14979
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001D07 RID: 7431
		// (get) Token: 0x06003A84 RID: 14980
		[DispId(128)]
		Border Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003A85 RID: 14981
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001D08 RID: 7432
		// (get) Token: 0x06003A86 RID: 14982
		[DispId(129)]
		Interior Interior { [DispId(129)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D09 RID: 7433
		// (get) Token: 0x06003A87 RID: 14983
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D0A RID: 7434
		// (get) Token: 0x06003A88 RID: 14984
		// (set) Token: 0x06003A89 RID: 14985
		[DispId(161)]
		object PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06003A8A RID: 14986
		[DispId(211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x17001D0B RID: 7435
		// (get) Token: 0x06003A8B RID: 14987
		// (set) Token: 0x06003A8C RID: 14988
		[DispId(162)]
		object PictureUnit { [DispId(162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001D0C RID: 7436
		// (get) Token: 0x06003A8D RID: 14989
		// (set) Token: 0x06003A8E RID: 14990
		[DispId(2652)]
		int Thickness { [DispId(2652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D0D RID: 7437
		// (get) Token: 0x06003A8F RID: 14991
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
