using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000225 RID: 549
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[Guid("000209E2-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Frameset : IEnumerable
	{
		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06001BE7 RID: 7143
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06001BE8 RID: 7144
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06001BE9 RID: 7145
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001BEA RID: 7146
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06001BEB RID: 7147
		[DispId(1003)]
		Frameset ParentFrameset { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06001BEC RID: 7148
		[DispId(0)]
		[IndexerName("Type")]
		WdFramesetType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06001BED RID: 7149
		// (set) Token: 0x06001BEE RID: 7150
		[DispId(1)]
		WdFramesetSizeType WidthType { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06001BEF RID: 7151
		// (set) Token: 0x06001BF0 RID: 7152
		[DispId(2)]
		WdFramesetSizeType HeightType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06001BF1 RID: 7153
		// (set) Token: 0x06001BF2 RID: 7154
		[DispId(3)]
		int Width { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06001BF3 RID: 7155
		// (set) Token: 0x06001BF4 RID: 7156
		[DispId(4)]
		int Height { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06001BF5 RID: 7157
		[DispId(5)]
		int ChildFramesetCount { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06001BF6 RID: 7158
		[DispId(6)]
		Frameset ChildFramesetItem { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06001BF7 RID: 7159
		// (set) Token: 0x06001BF8 RID: 7160
		[DispId(20)]
		float FramesetBorderWidth { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06001BF9 RID: 7161
		// (set) Token: 0x06001BFA RID: 7162
		[DispId(21)]
		WdColor FramesetBorderColor { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06001BFB RID: 7163
		// (set) Token: 0x06001BFC RID: 7164
		[DispId(30)]
		WdScrollbarType FrameScrollbarType { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06001BFD RID: 7165
		// (set) Token: 0x06001BFE RID: 7166
		[DispId(31)]
		bool FrameResizable { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06001BFF RID: 7167
		// (set) Token: 0x06001C00 RID: 7168
		[DispId(34)]
		string FrameName { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06001C01 RID: 7169
		// (set) Token: 0x06001C02 RID: 7170
		[DispId(35)]
		bool FrameDisplayBorders { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06001C03 RID: 7171
		// (set) Token: 0x06001C04 RID: 7172
		[DispId(36)]
		string FrameDefaultURL { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06001C05 RID: 7173
		// (set) Token: 0x06001C06 RID: 7174
		[DispId(37)]
		bool FrameLinkToFile { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001C07 RID: 7175
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frameset AddNewFrame([In] WdFramesetNewFrameLocation Where);

		// Token: 0x06001C08 RID: 7176
		[DispId(51)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
