using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002EA RID: 746
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024469-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Tab
	{
		// Token: 0x17001F2D RID: 7981
		// (get) Token: 0x06003DEC RID: 15852
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F2E RID: 7982
		// (get) Token: 0x06003DED RID: 15853
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F2F RID: 7983
		// (get) Token: 0x06003DEE RID: 15854
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F30 RID: 7984
		// (get) Token: 0x06003DEF RID: 15855
		// (set) Token: 0x06003DF0 RID: 15856
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001F31 RID: 7985
		// (get) Token: 0x06003DF1 RID: 15857
		// (set) Token: 0x06003DF2 RID: 15858
		[DispId(97)]
		XlColorIndex ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F32 RID: 7986
		// (get) Token: 0x06003DF3 RID: 15859
		// (set) Token: 0x06003DF4 RID: 15860
		[DispId(2365)]
		XlThemeColor ThemeColor { [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F33 RID: 7987
		// (get) Token: 0x06003DF5 RID: 15861
		// (set) Token: 0x06003DF6 RID: 15862
		[DispId(2366)]
		object TintAndShade { [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }
	}
}
