using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000269 RID: 617
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("0002089A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Line
	{
		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x0600302D RID: 12333
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x0600302E RID: 12334
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x0600302F RID: 12335
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x06003030 RID: 12336
		[DispId(615)]
		Range BottomRightCell { [DispId(615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003031 RID: 12337
		[DispId(602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06003032 RID: 12338
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06003033 RID: 12339
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06003034 RID: 12340
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06003035 RID: 12341
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06003036 RID: 12342
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x06003037 RID: 12343
		// (set) Token: 0x06003038 RID: 12344
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x06003039 RID: 12345
		// (set) Token: 0x0600303A RID: 12346
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017B8 RID: 6072
		// (get) Token: 0x0600303B RID: 12347
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017B9 RID: 6073
		// (get) Token: 0x0600303C RID: 12348
		// (set) Token: 0x0600303D RID: 12349
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BA RID: 6074
		// (get) Token: 0x0600303E RID: 12350
		// (set) Token: 0x0600303F RID: 12351
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017BB RID: 6075
		// (get) Token: 0x06003040 RID: 12352
		// (set) Token: 0x06003041 RID: 12353
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017BC RID: 6076
		// (get) Token: 0x06003042 RID: 12354
		// (set) Token: 0x06003043 RID: 12355
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170017BD RID: 6077
		// (get) Token: 0x06003044 RID: 12356
		// (set) Token: 0x06003045 RID: 12357
		[DispId(617)]
		object Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017BE RID: 6078
		// (get) Token: 0x06003046 RID: 12358
		// (set) Token: 0x06003047 RID: 12359
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003048 RID: 12360
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003049 RID: 12361
		[DispId(605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170017BF RID: 6079
		// (get) Token: 0x0600304A RID: 12362
		// (set) Token: 0x0600304B RID: 12363
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C0 RID: 6080
		// (get) Token: 0x0600304C RID: 12364
		[DispId(620)]
		Range TopLeftCell { [DispId(620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017C1 RID: 6081
		// (get) Token: 0x0600304D RID: 12365
		// (set) Token: 0x0600304E RID: 12366
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C2 RID: 6082
		// (get) Token: 0x0600304F RID: 12367
		// (set) Token: 0x06003050 RID: 12368
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170017C3 RID: 6083
		// (get) Token: 0x06003051 RID: 12369
		[DispId(622)]
		int ZOrder { [DispId(622)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170017C4 RID: 6084
		// (get) Token: 0x06003052 RID: 12370
		[DispId(1528)]
		ShapeRange ShapeRange { [DispId(1528)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170017C5 RID: 6085
		// (get) Token: 0x06003053 RID: 12371
		// (set) Token: 0x06003054 RID: 12372
		[DispId(611)]
		object ArrowHeadLength { [DispId(611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017C6 RID: 6086
		// (get) Token: 0x06003055 RID: 12373
		// (set) Token: 0x06003056 RID: 12374
		[DispId(612)]
		object ArrowHeadStyle { [DispId(612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017C7 RID: 6087
		// (get) Token: 0x06003057 RID: 12375
		// (set) Token: 0x06003058 RID: 12376
		[DispId(613)]
		object ArrowHeadWidth { [DispId(613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170017C8 RID: 6088
		// (get) Token: 0x06003059 RID: 12377
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
