using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002E6 RID: 742
	[InterfaceType(2)]
	[Guid("00024465-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface SpellingOptions
	{
		// Token: 0x17001F0E RID: 7950
		// (get) Token: 0x06003DBC RID: 15804
		// (set) Token: 0x06003DBD RID: 15805
		[DispId(2220)]
		int DictLang { [DispId(2220)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2220)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F0F RID: 7951
		// (get) Token: 0x06003DBE RID: 15806
		// (set) Token: 0x06003DBF RID: 15807
		[DispId(2221)]
		string UserDict { [DispId(2221)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2221)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001F10 RID: 7952
		// (get) Token: 0x06003DC0 RID: 15808
		// (set) Token: 0x06003DC1 RID: 15809
		[DispId(2222)]
		bool IgnoreCaps { [DispId(2222)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2222)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F11 RID: 7953
		// (get) Token: 0x06003DC2 RID: 15810
		// (set) Token: 0x06003DC3 RID: 15811
		[DispId(2223)]
		bool SuggestMainOnly { [DispId(2223)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2223)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F12 RID: 7954
		// (get) Token: 0x06003DC4 RID: 15812
		// (set) Token: 0x06003DC5 RID: 15813
		[DispId(2224)]
		bool IgnoreMixedDigits { [DispId(2224)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2224)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F13 RID: 7955
		// (get) Token: 0x06003DC6 RID: 15814
		// (set) Token: 0x06003DC7 RID: 15815
		[DispId(2225)]
		bool IgnoreFileNames { [DispId(2225)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2225)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F14 RID: 7956
		// (get) Token: 0x06003DC8 RID: 15816
		// (set) Token: 0x06003DC9 RID: 15817
		[DispId(2226)]
		bool GermanPostReform { [DispId(2226)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2226)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F15 RID: 7957
		// (get) Token: 0x06003DCA RID: 15818
		// (set) Token: 0x06003DCB RID: 15819
		[DispId(2227)]
		bool KoreanCombineAux { [DispId(2227)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2227)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F16 RID: 7958
		// (get) Token: 0x06003DCC RID: 15820
		// (set) Token: 0x06003DCD RID: 15821
		[DispId(2228)]
		bool KoreanUseAutoChangeList { [DispId(2228)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2228)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F17 RID: 7959
		// (get) Token: 0x06003DCE RID: 15822
		// (set) Token: 0x06003DCF RID: 15823
		[DispId(2229)]
		bool KoreanProcessCompound { [DispId(2229)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2229)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F18 RID: 7960
		// (get) Token: 0x06003DD0 RID: 15824
		// (set) Token: 0x06003DD1 RID: 15825
		[DispId(2230)]
		XlHebrewModes HebrewModes { [DispId(2230)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2230)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F19 RID: 7961
		// (get) Token: 0x06003DD2 RID: 15826
		// (set) Token: 0x06003DD3 RID: 15827
		[DispId(2231)]
		XlArabicModes ArabicModes { [DispId(2231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2231)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
