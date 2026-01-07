using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000110 RID: 272
	[TypeLibType(4112)]
	[Guid("00020857-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IAddIn
	{
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060007C7 RID: 1991
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060007C8 RID: 1992
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060007C9 RID: 1993
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060007CA RID: 1994
		[DispId(574)]
		string Author { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060007CB RID: 1995
		[DispId(575)]
		string Comments { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060007CC RID: 1996
		[DispId(289)]
		string FullName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060007CD RID: 1997
		// (set) Token: 0x060007CE RID: 1998
		[DispId(550)]
		bool Installed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060007CF RID: 1999
		[DispId(577)]
		string Keywords { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060007D0 RID: 2000
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060007D1 RID: 2001
		[DispId(291)]
		string Path { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060007D2 RID: 2002
		[DispId(953)]
		string Subject { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060007D3 RID: 2003
		[DispId(199)]
		string Title { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060007D4 RID: 2004
		[DispId(1523)]
		string progID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060007D5 RID: 2005
		[DispId(2043)]
		string CLSID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
