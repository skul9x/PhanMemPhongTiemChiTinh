using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000178 RID: 376
	[TypeLibType(4288)]
	[Guid("000209CD-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeNode
	{
		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001161 RID: 4449
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001162 RID: 4450
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001163 RID: 4451
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001164 RID: 4452
		[DispId(100)]
		MsoEditingType EditingType { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001165 RID: 4453
		[DispId(101)]
		object Points { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06001166 RID: 4454
		[DispId(102)]
		MsoSegmentType SegmentType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
