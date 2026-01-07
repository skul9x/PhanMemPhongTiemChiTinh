using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000143 RID: 323
	[Guid("0002098D-0000-0000-C000-000000000046")]
	[DefaultMember("ApplyPictureBullet")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ListLevel
	{
		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06000E95 RID: 3733
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06000E96 RID: 3734
		// (set) Token: 0x06000E97 RID: 3735
		[DispId(2)]
		string NumberFormat { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06000E98 RID: 3736
		// (set) Token: 0x06000E99 RID: 3737
		[DispId(3)]
		WdTrailingCharacter TrailingCharacter { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06000E9A RID: 3738
		// (set) Token: 0x06000E9B RID: 3739
		[DispId(4)]
		WdListNumberStyle NumberStyle { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06000E9C RID: 3740
		// (set) Token: 0x06000E9D RID: 3741
		[DispId(5)]
		float NumberPosition { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06000E9E RID: 3742
		// (set) Token: 0x06000E9F RID: 3743
		[DispId(6)]
		WdListLevelAlignment Alignment { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06000EA0 RID: 3744
		// (set) Token: 0x06000EA1 RID: 3745
		[DispId(7)]
		float TextPosition { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06000EA2 RID: 3746
		// (set) Token: 0x06000EA3 RID: 3747
		[DispId(8)]
		float TabPosition { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06000EA4 RID: 3748
		// (set) Token: 0x06000EA5 RID: 3749
		[DispId(9)]
		bool ResetOnHigherOld { [DispId(9)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06000EA6 RID: 3750
		// (set) Token: 0x06000EA7 RID: 3751
		[DispId(10)]
		int StartAt { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06000EA8 RID: 3752
		// (set) Token: 0x06000EA9 RID: 3753
		[DispId(11)]
		string LinkedStyle { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06000EAA RID: 3754
		// (set) Token: 0x06000EAB RID: 3755
		[DispId(12)]
		Font Font { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06000EAC RID: 3756
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06000EAD RID: 3757
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06000EAE RID: 3758
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06000EAF RID: 3759
		// (set) Token: 0x06000EB0 RID: 3760
		[DispId(13)]
		int ResetOnHigher { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06000EB1 RID: 3761
		[DispId(14)]
		InlineShape PictureBullet { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000EB2 RID: 3762
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape ApplyPictureBullet([MarshalAs(UnmanagedType.BStr)] [In] string FileName);
	}
}
