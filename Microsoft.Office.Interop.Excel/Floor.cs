using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002B8 RID: 696
	[Guid("000208C7-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Floor
	{
		// Token: 0x17001CF9 RID: 7417
		// (get) Token: 0x06003A70 RID: 14960
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CFA RID: 7418
		// (get) Token: 0x06003A71 RID: 14961
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001CFB RID: 7419
		// (get) Token: 0x06003A72 RID: 14962
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001CFC RID: 7420
		// (get) Token: 0x06003A73 RID: 14963
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003A74 RID: 14964
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001CFD RID: 7421
		// (get) Token: 0x06003A75 RID: 14965
		[DispId(128)]
		Border Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003A76 RID: 14966
		[DispId(112)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001CFE RID: 7422
		// (get) Token: 0x06003A77 RID: 14967
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001CFF RID: 7423
		// (get) Token: 0x06003A78 RID: 14968
		[DispId(1663)]
		ChartFillFormat Fill { [TypeLibFunc(64)] [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D00 RID: 7424
		// (get) Token: 0x06003A79 RID: 14969
		// (set) Token: 0x06003A7A RID: 14970
		[DispId(161)]
		object PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(161)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06003A7B RID: 14971
		[DispId(211)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x17001D01 RID: 7425
		// (get) Token: 0x06003A7C RID: 14972
		// (set) Token: 0x06003A7D RID: 14973
		[DispId(2652)]
		int Thickness { [DispId(2652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D02 RID: 7426
		// (get) Token: 0x06003A7E RID: 14974
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
