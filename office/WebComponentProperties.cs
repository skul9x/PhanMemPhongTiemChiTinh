using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E2 RID: 226
	[TypeLibType(4304)]
	[Guid("000C0373-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebComponentProperties
	{
		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060007CC RID: 1996
		[DispId(1)]
		object Shape { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060007CD RID: 1997
		// (set) Token: 0x060007CE RID: 1998
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060007CF RID: 1999
		// (set) Token: 0x060007D0 RID: 2000
		[DispId(3)]
		string URL { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060007D1 RID: 2001
		// (set) Token: 0x060007D2 RID: 2002
		[DispId(4)]
		string HTML { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060007D3 RID: 2003
		// (set) Token: 0x060007D4 RID: 2004
		[DispId(5)]
		string PreviewGraphic { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060007D5 RID: 2005
		// (set) Token: 0x060007D6 RID: 2006
		[DispId(6)]
		string PreviewHTML { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060007D7 RID: 2007
		// (set) Token: 0x060007D8 RID: 2008
		[DispId(7)]
		int Width { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060007D9 RID: 2009
		// (set) Token: 0x060007DA RID: 2010
		[DispId(8)]
		int Height { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060007DB RID: 2011
		// (set) Token: 0x060007DC RID: 2012
		[DispId(9)]
		string Tag { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
