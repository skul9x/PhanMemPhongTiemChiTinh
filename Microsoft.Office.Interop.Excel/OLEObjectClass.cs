using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200039A RID: 922
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Interop.Excel.OLEObjectEvents\0\0")]
	[Guid("00020818-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ComImport]
	public class OLEObjectClass : _OLEObject, OLEObject, OLEObjectEvents_Event
	{
		// Token: 0x060047C0 RID: 18368
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern OLEObjectClass();

		// Token: 0x170023A6 RID: 9126
		// (get) Token: 0x060047C1 RID: 18369
		[DispId(-2147417964)]
		public virtual extern Application Application { [DispId(-2147417964)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170023A7 RID: 9127
		// (get) Token: 0x060047C2 RID: 18370
		[DispId(-2147417963)]
		public virtual extern XlCreator Creator { [DispId(-2147417963)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170023A8 RID: 9128
		// (get) Token: 0x060047C3 RID: 18371
		[DispId(-2147417962)]
		public virtual extern object Parent { [DispId(-2147417962)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170023A9 RID: 9129
		// (get) Token: 0x060047C4 RID: 18372
		[DispId(-2147417497)]
		public virtual extern Range BottomRightCell { [DispId(-2147417497)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060047C5 RID: 18373
		[DispId(-2147417510)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object BringToFront();

		// Token: 0x060047C6 RID: 18374
		[DispId(-2147417561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Copy();

		// Token: 0x060047C7 RID: 18375
		[DispId(-2147417899)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x060047C8 RID: 18376
		[DispId(-2147417547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Cut();

		// Token: 0x060047C9 RID: 18377
		[DispId(-2147417995)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Delete();

		// Token: 0x060047CA RID: 18378
		[DispId(-2147417073)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Duplicate();

		// Token: 0x170023AA RID: 9130
		// (get) Token: 0x060047CB RID: 18379
		// (set) Token: 0x060047CC RID: 18380
		[DispId(-2147417512)]
		public virtual extern bool Enabled { [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023AB RID: 9131
		// (get) Token: 0x060047CD RID: 18381
		// (set) Token: 0x060047CE RID: 18382
		[DispId(-2147417989)]
		public virtual extern double Height { [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023AC RID: 9132
		// (get) Token: 0x060047CF RID: 18383
		[DispId(-2147417626)]
		public virtual extern int Index { [DispId(-2147417626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170023AD RID: 9133
		// (get) Token: 0x060047D0 RID: 18384
		// (set) Token: 0x060047D1 RID: 18385
		[DispId(-2147417985)]
		public virtual extern double Left { [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023AE RID: 9134
		// (get) Token: 0x060047D2 RID: 18386
		// (set) Token: 0x060047D3 RID: 18387
		[DispId(-2147417843)]
		public virtual extern bool Locked { [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023AF RID: 9135
		// (get) Token: 0x060047D4 RID: 18388
		// (set) Token: 0x060047D5 RID: 18389
		[DispId(-2147418002)]
		public virtual extern string Name { [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170023B0 RID: 9136
		// (get) Token: 0x060047D6 RID: 18390
		// (set) Token: 0x060047D7 RID: 18391
		[DispId(-2147417516)]
		public virtual extern string OnAction { [TypeLibFunc(64)] [DispId(-2147417516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417516)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170023B1 RID: 9137
		// (get) Token: 0x060047D8 RID: 18392
		// (set) Token: 0x060047D9 RID: 18393
		[DispId(-2147417495)]
		public virtual extern object Placement { [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170023B2 RID: 9138
		// (get) Token: 0x060047DA RID: 18394
		// (set) Token: 0x060047DB RID: 18395
		[DispId(-2147417494)]
		public virtual extern bool PrintObject { [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060047DC RID: 18396
		[DispId(-2147417877)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060047DD RID: 18397
		[DispId(-2147417507)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object SendToBack();

		// Token: 0x170023B3 RID: 9139
		// (get) Token: 0x060047DE RID: 18398
		// (set) Token: 0x060047DF RID: 18399
		[DispId(-2147417986)]
		public virtual extern double Top { [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023B4 RID: 9140
		// (get) Token: 0x060047E0 RID: 18400
		[DispId(-2147417492)]
		public virtual extern Range TopLeftCell { [DispId(-2147417492)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170023B5 RID: 9141
		// (get) Token: 0x060047E1 RID: 18401
		// (set) Token: 0x060047E2 RID: 18402
		[DispId(-2147417554)]
		public virtual extern bool Visible { [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023B6 RID: 9142
		// (get) Token: 0x060047E3 RID: 18403
		// (set) Token: 0x060047E4 RID: 18404
		[DispId(-2147417990)]
		public virtual extern double Width { [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023B7 RID: 9143
		// (get) Token: 0x060047E5 RID: 18405
		[DispId(-2147417490)]
		public virtual extern int ZOrder { [DispId(-2147417490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170023B8 RID: 9144
		// (get) Token: 0x060047E6 RID: 18406
		[DispId(-2147416584)]
		public virtual extern ShapeRange ShapeRange { [DispId(-2147416584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170023B9 RID: 9145
		// (get) Token: 0x060047E7 RID: 18407
		[DispId(-2147417984)]
		public virtual extern Border Border { [DispId(-2147417984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170023BA RID: 9146
		// (get) Token: 0x060047E8 RID: 18408
		[DispId(-2147417983)]
		public virtual extern Interior Interior { [DispId(-2147417983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170023BB RID: 9147
		// (get) Token: 0x060047E9 RID: 18409
		// (set) Token: 0x060047EA RID: 18410
		[DispId(-2147418009)]
		public virtual extern bool Shadow { [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060047EB RID: 18411
		[DispId(-2147417808)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Activate();

		// Token: 0x170023BC RID: 9148
		// (get) Token: 0x060047EC RID: 18412
		// (set) Token: 0x060047ED RID: 18413
		[DispId(-2147416926)]
		public virtual extern bool AutoLoad { [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023BD RID: 9149
		// (get) Token: 0x060047EE RID: 18414
		// (set) Token: 0x060047EF RID: 18415
		[DispId(-2147417064)]
		public virtual extern bool AutoUpdate { [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023BE RID: 9150
		// (get) Token: 0x060047F0 RID: 18416
		[DispId(-2147417063)]
		public virtual extern object Object { [DispId(-2147417063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170023BF RID: 9151
		// (get) Token: 0x060047F1 RID: 18417
		[DispId(-2147417058)]
		public virtual extern object OLEType { [DispId(-2147417058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170023C0 RID: 9152
		// (get) Token: 0x060047F2 RID: 18418
		// (set) Token: 0x060047F3 RID: 18419
		[DispId(-2147417391)]
		public virtual extern string SourceName { [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060047F4 RID: 18420
		[DispId(-2147417432)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Update();

		// Token: 0x060047F5 RID: 18421
		[DispId(-2147417506)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Verb([In] XlOLEVerb Verb = XlOLEVerb.xlVerbPrimary);

		// Token: 0x170023C1 RID: 9153
		// (get) Token: 0x060047F6 RID: 18422
		// (set) Token: 0x060047F7 RID: 18423
		[DispId(-2147417054)]
		public virtual extern string LinkedCell { [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170023C2 RID: 9154
		// (get) Token: 0x060047F8 RID: 18424
		// (set) Token: 0x060047F9 RID: 18425
		[DispId(-2147417265)]
		public virtual extern string ListFillRange { [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170023C3 RID: 9155
		// (get) Token: 0x060047FA RID: 18426
		[DispId(-2147416589)]
		public virtual extern string progID { [DispId(-2147416589)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170023C4 RID: 9156
		// (get) Token: 0x060047FB RID: 18427
		// (set) Token: 0x060047FC RID: 18428
		[DispId(-2147416259)]
		public virtual extern string AltHTML { [TypeLibFunc(64)] [DispId(-2147416259)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(-2147416259)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x060047FD RID: 18429
		// (remove) Token: 0x060047FE RID: 18430
		public virtual extern event OLEObjectEvents_GotFocusEventHandler GotFocus;

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x060047FF RID: 18431
		// (remove) Token: 0x06004800 RID: 18432
		public virtual extern event OLEObjectEvents_LostFocusEventHandler LostFocus;
	}
}
