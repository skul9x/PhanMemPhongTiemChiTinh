using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000114 RID: 276
	[Guid("0002085E-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IToolbarButton
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060007FC RID: 2044
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060007FD RID: 2045
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060007FE RID: 2046
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060007FF RID: 2047
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000800 RID: 2048
		// (set) Token: 0x06000801 RID: 2049
		[DispId(554)]
		bool BuiltInFace { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000802 RID: 2050
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x06000803 RID: 2051
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyFace();

		// Token: 0x06000804 RID: 2052
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000805 RID: 2053
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000806 RID: 2054
		// (set) Token: 0x06000807 RID: 2055
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000808 RID: 2056
		// (set) Token: 0x06000809 RID: 2057
		[DispId(355)]
		int HelpContextID { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600080A RID: 2058
		// (set) Token: 0x0600080B RID: 2059
		[DispId(360)]
		string HelpFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600080C RID: 2060
		[DispId(570)]
		int ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600080D RID: 2061
		[DispId(561)]
		bool IsGap { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600080E RID: 2062
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x0600080F RID: 2063
		// (set) Token: 0x06000810 RID: 2064
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000811 RID: 2065
		// (set) Token: 0x06000812 RID: 2066
		[DispId(596)]
		string OnAction { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000813 RID: 2067
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteFace();

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000814 RID: 2068
		// (set) Token: 0x06000815 RID: 2069
		[DispId(560)]
		bool Pushed { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000816 RID: 2070
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000817 RID: 2071
		// (set) Token: 0x06000818 RID: 2072
		[DispId(386)]
		string StatusBar { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000819 RID: 2073
		// (set) Token: 0x0600081A RID: 2074
		[DispId(122)]
		int Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
