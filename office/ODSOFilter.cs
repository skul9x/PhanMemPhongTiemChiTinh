using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D5 RID: 213
	[Guid("000C1533-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ODSOFilter : _IMsoDispObj
	{
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600070B RID: 1803
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600070C RID: 1804
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x0600070D RID: 1805
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x0600070E RID: 1806
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600070F RID: 1807
		// (set) Token: 0x06000710 RID: 1808
		[DispId(3)]
		string Column { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000711 RID: 1809
		// (set) Token: 0x06000712 RID: 1810
		[DispId(4)]
		MsoFilterComparison Comparison { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000713 RID: 1811
		// (set) Token: 0x06000714 RID: 1812
		[DispId(5)]
		string CompareTo { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000715 RID: 1813
		// (set) Token: 0x06000716 RID: 1814
		[DispId(6)]
		MsoFilterConjunction Conjunction { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
