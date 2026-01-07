using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000069 RID: 105
	[Guid("000C031F-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface TextEffectFormat : _IMsoDispObj
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060003BD RID: 957
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060003BE RID: 958
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060003BF RID: 959
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060003C0 RID: 960
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleVerticalText();

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x060003C1 RID: 961
		// (set) Token: 0x060003C2 RID: 962
		[DispId(100)]
		MsoTextEffectAlignment Alignment { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x060003C3 RID: 963
		// (set) Token: 0x060003C4 RID: 964
		[DispId(101)]
		MsoTriState FontBold { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x060003C5 RID: 965
		// (set) Token: 0x060003C6 RID: 966
		[DispId(102)]
		MsoTriState FontItalic { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x060003C7 RID: 967
		// (set) Token: 0x060003C8 RID: 968
		[DispId(103)]
		string FontName { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x060003C9 RID: 969
		// (set) Token: 0x060003CA RID: 970
		[DispId(104)]
		float FontSize { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060003CB RID: 971
		// (set) Token: 0x060003CC RID: 972
		[DispId(105)]
		MsoTriState KernedPairs { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060003CD RID: 973
		// (set) Token: 0x060003CE RID: 974
		[DispId(106)]
		MsoTriState NormalizedHeight { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060003CF RID: 975
		// (set) Token: 0x060003D0 RID: 976
		[DispId(107)]
		MsoPresetTextEffectShape PresetShape { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x060003D1 RID: 977
		// (set) Token: 0x060003D2 RID: 978
		[DispId(108)]
		MsoPresetTextEffect PresetTextEffect { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x060003D3 RID: 979
		// (set) Token: 0x060003D4 RID: 980
		[DispId(109)]
		MsoTriState RotatedChars { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060003D5 RID: 981
		// (set) Token: 0x060003D6 RID: 982
		[DispId(110)]
		string Text { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060003D7 RID: 983
		// (set) Token: 0x060003D8 RID: 984
		[DispId(111)]
		float Tracking { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
