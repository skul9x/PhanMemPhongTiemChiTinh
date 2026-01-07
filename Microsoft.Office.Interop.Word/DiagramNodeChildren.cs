using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022F RID: 559
	[Guid("000209EA-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface DiagramNodeChildren : IEnumerable
	{
		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06001C8F RID: 7311
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06001C90 RID: 7312
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001C91 RID: 7313
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06001C92 RID: 7314
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06001C93 RID: 7315
		[DispId(101)]
		int Count { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06001C94 RID: 7316
		[DispId(103)]
		DiagramNode FirstChild { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06001C95 RID: 7317
		[DispId(104)]
		DiagramNode LastChild { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E47 RID: 3655
		[DispId(0)]
		DiagramNode this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06001C97 RID: 7319
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([MarshalAs(UnmanagedType.Struct)] [In] ref object Index = -1, [In] MsoDiagramNodeType NodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x06001C98 RID: 7320
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SelectAll();
	}
}
