using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000178 RID: 376
	[TypeLibType(4288)]
	[Guid("000209CD-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNode
	{
		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060014CF RID: 5327
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060014D0 RID: 5328
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060014D1 RID: 5329
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060014D2 RID: 5330
		[DispId(100)]
		MsoEditingType EditingType { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060014D3 RID: 5331
		[DispId(101)]
		object Points { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060014D4 RID: 5332
		[DispId(102)]
		MsoSegmentType SegmentType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
