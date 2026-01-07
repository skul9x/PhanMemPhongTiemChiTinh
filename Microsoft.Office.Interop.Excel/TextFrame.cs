using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002C5 RID: 709
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002443D-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextFrame
	{
		// Token: 0x17001DE6 RID: 7654
		// (get) Token: 0x06003C08 RID: 15368
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DE7 RID: 7655
		// (get) Token: 0x06003C09 RID: 15369
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DE8 RID: 7656
		// (get) Token: 0x06003C0A RID: 15370
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001DE9 RID: 7657
		// (get) Token: 0x06003C0B RID: 15371
		// (set) Token: 0x06003C0C RID: 15372
		[DispId(1745)]
		float MarginBottom { [DispId(1745)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1745)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DEA RID: 7658
		// (get) Token: 0x06003C0D RID: 15373
		// (set) Token: 0x06003C0E RID: 15374
		[DispId(1746)]
		float MarginLeft { [DispId(1746)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1746)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DEB RID: 7659
		// (get) Token: 0x06003C0F RID: 15375
		// (set) Token: 0x06003C10 RID: 15376
		[DispId(1747)]
		float MarginRight { [DispId(1747)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1747)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DEC RID: 7660
		// (get) Token: 0x06003C11 RID: 15377
		// (set) Token: 0x06003C12 RID: 15378
		[DispId(1748)]
		float MarginTop { [DispId(1748)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1748)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DED RID: 7661
		// (get) Token: 0x06003C13 RID: 15379
		// (set) Token: 0x06003C14 RID: 15380
		[DispId(134)]
		MsoTextOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003C15 RID: 15381
		[DispId(603)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Characters Characters([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x17001DEE RID: 7662
		// (get) Token: 0x06003C16 RID: 15382
		// (set) Token: 0x06003C17 RID: 15383
		[DispId(136)]
		XlHAlign HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DEF RID: 7663
		// (get) Token: 0x06003C18 RID: 15384
		// (set) Token: 0x06003C19 RID: 15385
		[DispId(137)]
		XlVAlign VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DF0 RID: 7664
		// (get) Token: 0x06003C1A RID: 15386
		// (set) Token: 0x06003C1B RID: 15387
		[DispId(614)]
		bool AutoSize { [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DF1 RID: 7665
		// (get) Token: 0x06003C1C RID: 15388
		// (set) Token: 0x06003C1D RID: 15389
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DF2 RID: 7666
		// (get) Token: 0x06003C1E RID: 15390
		// (set) Token: 0x06003C1F RID: 15391
		[DispId(1749)]
		bool AutoMargins { [DispId(1749)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1749)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
