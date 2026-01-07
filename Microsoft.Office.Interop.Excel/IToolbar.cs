using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000112 RID: 274
	[TypeLibType(4112)]
	[Guid("0002085C-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IToolbar
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060007DE RID: 2014
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060007DF RID: 2015
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060007E0 RID: 2016
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060007E1 RID: 2017
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007E2 RID: 2018
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060007E3 RID: 2019
		// (set) Token: 0x060007E4 RID: 2020
		[DispId(123)]
		int Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060007E5 RID: 2021
		// (set) Token: 0x060007E6 RID: 2022
		[DispId(127)]
		int Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060007E7 RID: 2023
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060007E8 RID: 2024
		// (set) Token: 0x060007E9 RID: 2025
		[DispId(133)]
		int Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060007EA RID: 2026
		// (set) Token: 0x060007EB RID: 2027
		[DispId(176)]
		XlToolbarProtection Protection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007EC RID: 2028
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060007ED RID: 2029
		[DispId(964)]
		ToolbarButtons ToolbarButtons { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060007EE RID: 2030
		// (set) Token: 0x060007EF RID: 2031
		[DispId(126)]
		int Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060007F0 RID: 2032
		// (set) Token: 0x060007F1 RID: 2033
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060007F2 RID: 2034
		// (set) Token: 0x060007F3 RID: 2035
		[DispId(122)]
		int Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
