using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000CC RID: 204
	[Guid("000C036F-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[DefaultMember("Item")]
	[ComImport]
	public interface DiagramNodeChildren : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060006C2 RID: 1730
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060006C3 RID: 1731
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006C4 RID: 1732
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x060006C5 RID: 1733
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x060006C6 RID: 1734
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([MarshalAs(UnmanagedType.Struct)] [In] object Index = -1, [In] MsoDiagramNodeType NodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x060006C7 RID: 1735
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060006C8 RID: 1736
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060006C9 RID: 1737
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060006CA RID: 1738
		[DispId(103)]
		DiagramNode FirstChild { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060006CB RID: 1739
		[DispId(104)]
		DiagramNode LastChild { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
