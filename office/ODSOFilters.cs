using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000D6 RID: 214
	[TypeLibType(4288)]
	[Guid("000C1534-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ODSOFilters : _IMsoDispObj
	{
		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000717 RID: 1815
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000718 RID: 1816
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000719 RID: 1817
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x0600071A RID: 1818
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600071B RID: 1819
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([In] int Index);

		// Token: 0x0600071C RID: 1820
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string Column, [In] MsoFilterComparison Comparison, [In] MsoFilterConjunction Conjunction, [MarshalAs(UnmanagedType.BStr)] [In] string bstrCompareTo = "", [In] bool DeferUpdate = false);

		// Token: 0x0600071D RID: 1821
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] int Index, [In] bool DeferUpdate = false);
	}
}
