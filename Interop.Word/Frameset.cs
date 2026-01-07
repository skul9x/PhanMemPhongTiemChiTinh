using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001DA RID: 474
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[Guid("000209E2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Frameset : IEnumerable
	{
		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x0600155F RID: 5471
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06001560 RID: 5472
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001561 RID: 5473
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001562 RID: 5474
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06001563 RID: 5475
		[DispId(1003)]
		Frameset ParentFrameset { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06001564 RID: 5476
		[DispId(0)]
		[IndexerName("Type")]
		WdFramesetType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001565 RID: 5477
		// (set) Token: 0x06001566 RID: 5478
		[DispId(1)]
		WdFramesetSizeType WidthType { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x06001567 RID: 5479
		// (set) Token: 0x06001568 RID: 5480
		[DispId(2)]
		WdFramesetSizeType HeightType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001569 RID: 5481
		// (set) Token: 0x0600156A RID: 5482
		[DispId(3)]
		int Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x0600156B RID: 5483
		// (set) Token: 0x0600156C RID: 5484
		[DispId(4)]
		int Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x0600156D RID: 5485
		[DispId(5)]
		int ChildFramesetCount { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x0600156E RID: 5486
		[DispId(6)]
		Frameset ChildFramesetItem { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x0600156F RID: 5487
		// (set) Token: 0x06001570 RID: 5488
		[DispId(20)]
		float FramesetBorderWidth { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001571 RID: 5489
		// (set) Token: 0x06001572 RID: 5490
		[DispId(21)]
		WdColor FramesetBorderColor { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06001573 RID: 5491
		// (set) Token: 0x06001574 RID: 5492
		[DispId(30)]
		WdScrollbarType FrameScrollbarType { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06001575 RID: 5493
		// (set) Token: 0x06001576 RID: 5494
		[DispId(31)]
		bool FrameResizable { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06001577 RID: 5495
		// (set) Token: 0x06001578 RID: 5496
		[DispId(34)]
		string FrameName { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06001579 RID: 5497
		// (set) Token: 0x0600157A RID: 5498
		[DispId(35)]
		bool FrameDisplayBorders { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x0600157B RID: 5499
		// (set) Token: 0x0600157C RID: 5500
		[DispId(36)]
		string FrameDefaultURL { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600157D RID: 5501
		// (set) Token: 0x0600157E RID: 5502
		[DispId(37)]
		bool FrameLinkToFile { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600157F RID: 5503
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frameset AddNewFrame([In] WdFramesetNewFrameLocation Where);

		// Token: 0x06001580 RID: 5504
		[DispId(51)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
