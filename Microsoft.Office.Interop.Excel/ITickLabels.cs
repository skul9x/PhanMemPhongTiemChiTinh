using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200019E RID: 414
	[Guid("000208C9-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITickLabels
	{
		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06001C6D RID: 7277
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06001C6E RID: 7278
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06001C6F RID: 7279
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001C70 RID: 7280
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06001C71 RID: 7281
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06001C72 RID: 7282
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06001C73 RID: 7283
		// (set) Token: 0x06001C74 RID: 7284
		[DispId(193)]
		string NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06001C75 RID: 7285
		// (set) Token: 0x06001C76 RID: 7286
		[DispId(194)]
		bool NumberFormatLinked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06001C77 RID: 7287
		// (set) Token: 0x06001C78 RID: 7288
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06001C79 RID: 7289
		// (set) Token: 0x06001C7A RID: 7290
		[DispId(134)]
		XlTickLabelOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001C7B RID: 7291
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06001C7C RID: 7292
		// (set) Token: 0x06001C7D RID: 7293
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06001C7E RID: 7294
		// (set) Token: 0x06001C7F RID: 7295
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06001C80 RID: 7296
		[DispId(1890)]
		int Depth { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06001C81 RID: 7297
		// (set) Token: 0x06001C82 RID: 7298
		[DispId(254)]
		int Offset { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06001C83 RID: 7299
		// (set) Token: 0x06001C84 RID: 7300
		[DispId(453)]
		int Alignment { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06001C85 RID: 7301
		// (set) Token: 0x06001C86 RID: 7302
		[DispId(2653)]
		bool MultiLevel { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06001C87 RID: 7303
		[DispId(116)]
		ChartFormat Format { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
