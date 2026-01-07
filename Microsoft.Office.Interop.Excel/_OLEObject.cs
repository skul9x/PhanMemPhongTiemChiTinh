using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000272 RID: 626
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000208A2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface _OLEObject
	{
		// Token: 0x170018A6 RID: 6310
		// (get) Token: 0x0600322D RID: 12845
		[DispId(-2147417964)]
		Application Application { [DispId(-2147417964)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018A7 RID: 6311
		// (get) Token: 0x0600322E RID: 12846
		[DispId(-2147417963)]
		XlCreator Creator { [DispId(-2147417963)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018A8 RID: 6312
		// (get) Token: 0x0600322F RID: 12847
		[DispId(-2147417962)]
		object Parent { [DispId(-2147417962)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170018A9 RID: 6313
		// (get) Token: 0x06003230 RID: 12848
		[DispId(-2147417497)]
		Range BottomRightCell { [DispId(-2147417497)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003231 RID: 12849
		[DispId(-2147417510)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06003232 RID: 12850
		[DispId(-2147417561)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06003233 RID: 12851
		[DispId(-2147417899)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06003234 RID: 12852
		[DispId(-2147417547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06003235 RID: 12853
		[DispId(-2147417995)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06003236 RID: 12854
		[DispId(-2147417073)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170018AA RID: 6314
		// (get) Token: 0x06003237 RID: 12855
		// (set) Token: 0x06003238 RID: 12856
		[DispId(-2147417512)]
		bool Enabled { [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417512)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018AB RID: 6315
		// (get) Token: 0x06003239 RID: 12857
		// (set) Token: 0x0600323A RID: 12858
		[DispId(-2147417989)]
		double Height { [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417989)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018AC RID: 6316
		// (get) Token: 0x0600323B RID: 12859
		[DispId(-2147417626)]
		int Index { [DispId(-2147417626)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018AD RID: 6317
		// (get) Token: 0x0600323C RID: 12860
		// (set) Token: 0x0600323D RID: 12861
		[DispId(-2147417985)]
		double Left { [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018AE RID: 6318
		// (get) Token: 0x0600323E RID: 12862
		// (set) Token: 0x0600323F RID: 12863
		[DispId(-2147417843)]
		bool Locked { [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018AF RID: 6319
		// (get) Token: 0x06003240 RID: 12864
		// (set) Token: 0x06003241 RID: 12865
		[DispId(-2147418002)]
		string Name { [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418002)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018B0 RID: 6320
		// (get) Token: 0x06003242 RID: 12866
		// (set) Token: 0x06003243 RID: 12867
		[DispId(-2147417516)]
		string OnAction { [DispId(-2147417516)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(-2147417516)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018B1 RID: 6321
		// (get) Token: 0x06003244 RID: 12868
		// (set) Token: 0x06003245 RID: 12869
		[DispId(-2147417495)]
		object Placement { [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(-2147417495)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170018B2 RID: 6322
		// (get) Token: 0x06003246 RID: 12870
		// (set) Token: 0x06003247 RID: 12871
		[DispId(-2147417494)]
		bool PrintObject { [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417494)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003248 RID: 12872
		[DispId(-2147417877)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003249 RID: 12873
		[DispId(-2147417507)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170018B3 RID: 6323
		// (get) Token: 0x0600324A RID: 12874
		// (set) Token: 0x0600324B RID: 12875
		[DispId(-2147417986)]
		double Top { [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417986)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018B4 RID: 6324
		// (get) Token: 0x0600324C RID: 12876
		[DispId(-2147417492)]
		Range TopLeftCell { [DispId(-2147417492)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018B5 RID: 6325
		// (get) Token: 0x0600324D RID: 12877
		// (set) Token: 0x0600324E RID: 12878
		[DispId(-2147417554)]
		bool Visible { [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018B6 RID: 6326
		// (get) Token: 0x0600324F RID: 12879
		// (set) Token: 0x06003250 RID: 12880
		[DispId(-2147417990)]
		double Width { [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417990)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018B7 RID: 6327
		// (get) Token: 0x06003251 RID: 12881
		[DispId(-2147417490)]
		int ZOrder { [DispId(-2147417490)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018B8 RID: 6328
		// (get) Token: 0x06003252 RID: 12882
		[DispId(-2147416584)]
		ShapeRange ShapeRange { [DispId(-2147416584)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018B9 RID: 6329
		// (get) Token: 0x06003253 RID: 12883
		[DispId(-2147417984)]
		Border Border { [DispId(-2147417984)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018BA RID: 6330
		// (get) Token: 0x06003254 RID: 12884
		[DispId(-2147417983)]
		Interior Interior { [DispId(-2147417983)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018BB RID: 6331
		// (get) Token: 0x06003255 RID: 12885
		// (set) Token: 0x06003256 RID: 12886
		[DispId(-2147418009)]
		bool Shadow { [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147418009)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003257 RID: 12887
		[DispId(-2147417808)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x170018BC RID: 6332
		// (get) Token: 0x06003258 RID: 12888
		// (set) Token: 0x06003259 RID: 12889
		[DispId(-2147416926)]
		bool AutoLoad { [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147416926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018BD RID: 6333
		// (get) Token: 0x0600325A RID: 12890
		// (set) Token: 0x0600325B RID: 12891
		[DispId(-2147417064)]
		bool AutoUpdate { [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(-2147417064)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018BE RID: 6334
		// (get) Token: 0x0600325C RID: 12892
		[DispId(-2147417063)]
		object Object { [DispId(-2147417063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x0600325D RID: 12893
		[DispId(-2147417058)]
		object OLEType { [DispId(-2147417058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170018C0 RID: 6336
		// (get) Token: 0x0600325E RID: 12894
		// (set) Token: 0x0600325F RID: 12895
		[DispId(-2147417391)]
		string SourceName { [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417391)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06003260 RID: 12896
		[DispId(-2147417432)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Update();

		// Token: 0x06003261 RID: 12897
		[DispId(-2147417506)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Verb([In] XlOLEVerb Verb = XlOLEVerb.xlVerbPrimary);

		// Token: 0x170018C1 RID: 6337
		// (get) Token: 0x06003262 RID: 12898
		// (set) Token: 0x06003263 RID: 12899
		[DispId(-2147417054)]
		string LinkedCell { [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417054)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018C2 RID: 6338
		// (get) Token: 0x06003264 RID: 12900
		// (set) Token: 0x06003265 RID: 12901
		[DispId(-2147417265)]
		string ListFillRange { [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147417265)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170018C3 RID: 6339
		// (get) Token: 0x06003266 RID: 12902
		[DispId(-2147416589)]
		string progID { [DispId(-2147416589)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170018C4 RID: 6340
		// (get) Token: 0x06003267 RID: 12903
		// (set) Token: 0x06003268 RID: 12904
		[DispId(-2147416259)]
		string AltHTML { [TypeLibFunc(64)] [DispId(-2147416259)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(-2147416259)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
