using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000C0 RID: 192
	[TypeLibType(4160)]
	[Guid("000C036A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SearchFolders : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000693 RID: 1683
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000694 RID: 1684
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003A4 RID: 932
		[DispId(0)]
		ScopeFolder this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000696 RID: 1686
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000697 RID: 1687
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] ScopeFolder ScopeFolder);

		// Token: 0x06000698 RID: 1688
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int Index);

		// Token: 0x06000699 RID: 1689
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
