using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200005E RID: 94
	[TypeLibType(4304)]
	[Guid("000C0318-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNode : _IMsoDispObj
	{
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060002BC RID: 700
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060002BD RID: 701
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060002BE RID: 702
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060002BF RID: 703
		[DispId(100)]
		MsoEditingType EditingType { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060002C0 RID: 704
		[DispId(101)]
		object Points { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060002C1 RID: 705
		[DispId(102)]
		MsoSegmentType SegmentType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
