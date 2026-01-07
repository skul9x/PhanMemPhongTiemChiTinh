using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F0 RID: 240
	[Guid("00020947-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AutoCorrectEntry
	{
		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000731 RID: 1841
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000732 RID: 1842
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000733 RID: 1843
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000734 RID: 1844
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000735 RID: 1845
		// (set) Token: 0x06000736 RID: 1846
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000737 RID: 1847
		// (set) Token: 0x06000738 RID: 1848
		[DispId(3)]
		string Value { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000739 RID: 1849
		[DispId(4)]
		bool RichText { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600073A RID: 1850
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600073B RID: 1851
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply([MarshalAs(UnmanagedType.Interface)] [In] Range Range);
	}
}
