using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200015B RID: 347
	[TypeLibType(4288)]
	[Guid("000209A6-0000-0000-C000-000000000046")]
	[DefaultMember("Percentage")]
	[ComImport]
	public interface Zoom
	{
		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06000EA7 RID: 3751
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06000EA8 RID: 3752
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06000EA9 RID: 3753
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06000EAA RID: 3754
		// (set) Token: 0x06000EAB RID: 3755
		[DispId(0)]
		[IndexerName("Percentage")]
		int Percentage { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06000EAC RID: 3756
		// (set) Token: 0x06000EAD RID: 3757
		[DispId(1)]
		WdPageFit PageFit { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06000EAE RID: 3758
		// (set) Token: 0x06000EAF RID: 3759
		[DispId(2)]
		int PageRows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06000EB0 RID: 3760
		// (set) Token: 0x06000EB1 RID: 3761
		[DispId(3)]
		int PageColumns { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
