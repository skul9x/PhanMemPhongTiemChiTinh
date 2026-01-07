using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002C1 RID: 705
	[Guid("00024439-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Shape
	{
		// Token: 0x17001D6D RID: 7533
		// (get) Token: 0x06003B2B RID: 15147
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D6E RID: 7534
		// (get) Token: 0x06003B2C RID: 15148
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D6F RID: 7535
		// (get) Token: 0x06003B2D RID: 15149
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003B2E RID: 15150
		[DispId(1675)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06003B2F RID: 15151
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003B30 RID: 15152
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x06003B31 RID: 15153
		[DispId(1676)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06003B32 RID: 15154
		[DispId(1678)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06003B33 RID: 15155
		[DispId(1680)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06003B34 RID: 15156
		[DispId(1681)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06003B35 RID: 15157
		[DispId(1682)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06003B36 RID: 15158
		[DispId(1683)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06003B37 RID: 15159
		[DispId(1684)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06003B38 RID: 15160
		[DispId(1688)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scale);

		// Token: 0x06003B39 RID: 15161
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06003B3A RID: 15162
		[DispId(1689)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06003B3B RID: 15163
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06003B3C RID: 15164
		[DispId(622)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x17001D70 RID: 7536
		// (get) Token: 0x06003B3D RID: 15165
		[DispId(1691)]
		Adjustments Adjustments { [DispId(1691)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D71 RID: 7537
		// (get) Token: 0x06003B3E RID: 15166
		[DispId(1692)]
		TextFrame TextFrame { [DispId(1692)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D72 RID: 7538
		// (get) Token: 0x06003B3F RID: 15167
		// (set) Token: 0x06003B40 RID: 15168
		[DispId(1693)]
		MsoAutoShapeType AutoShapeType { [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1693)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D73 RID: 7539
		// (get) Token: 0x06003B41 RID: 15169
		[DispId(1694)]
		CalloutFormat Callout { [DispId(1694)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D74 RID: 7540
		// (get) Token: 0x06003B42 RID: 15170
		[DispId(1695)]
		int ConnectionSiteCount { [DispId(1695)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D75 RID: 7541
		// (get) Token: 0x06003B43 RID: 15171
		[DispId(1696)]
		MsoTriState Connector { [DispId(1696)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D76 RID: 7542
		// (get) Token: 0x06003B44 RID: 15172
		[DispId(1697)]
		ConnectorFormat ConnectorFormat { [DispId(1697)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D77 RID: 7543
		// (get) Token: 0x06003B45 RID: 15173
		[DispId(1663)]
		FillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D78 RID: 7544
		// (get) Token: 0x06003B46 RID: 15174
		[DispId(1698)]
		GroupShapes GroupItems { [DispId(1698)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D79 RID: 7545
		// (get) Token: 0x06003B47 RID: 15175
		// (set) Token: 0x06003B48 RID: 15176
		[DispId(123)]
		float Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D7A RID: 7546
		// (get) Token: 0x06003B49 RID: 15177
		[DispId(1699)]
		MsoTriState HorizontalFlip { [DispId(1699)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D7B RID: 7547
		// (get) Token: 0x06003B4A RID: 15178
		// (set) Token: 0x06003B4B RID: 15179
		[DispId(127)]
		float Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D7C RID: 7548
		// (get) Token: 0x06003B4C RID: 15180
		[DispId(817)]
		LineFormat Line { [DispId(817)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D7D RID: 7549
		// (get) Token: 0x06003B4D RID: 15181
		// (set) Token: 0x06003B4E RID: 15182
		[DispId(1700)]
		MsoTriState LockAspectRatio { [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1700)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D7E RID: 7550
		// (get) Token: 0x06003B4F RID: 15183
		// (set) Token: 0x06003B50 RID: 15184
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D7F RID: 7551
		// (get) Token: 0x06003B51 RID: 15185
		[DispId(1701)]
		ShapeNodes Nodes { [DispId(1701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D80 RID: 7552
		// (get) Token: 0x06003B52 RID: 15186
		// (set) Token: 0x06003B53 RID: 15187
		[DispId(59)]
		float Rotation { [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D81 RID: 7553
		// (get) Token: 0x06003B54 RID: 15188
		[DispId(1631)]
		PictureFormat PictureFormat { [DispId(1631)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D82 RID: 7554
		// (get) Token: 0x06003B55 RID: 15189
		[DispId(103)]
		ShadowFormat Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D83 RID: 7555
		// (get) Token: 0x06003B56 RID: 15190
		[DispId(1702)]
		TextEffectFormat TextEffect { [DispId(1702)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D84 RID: 7556
		// (get) Token: 0x06003B57 RID: 15191
		[DispId(1703)]
		ThreeDFormat ThreeD { [DispId(1703)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D85 RID: 7557
		// (get) Token: 0x06003B58 RID: 15192
		// (set) Token: 0x06003B59 RID: 15193
		[DispId(126)]
		float Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D86 RID: 7558
		// (get) Token: 0x06003B5A RID: 15194
		[DispId(108)]
		MsoShapeType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D87 RID: 7559
		// (get) Token: 0x06003B5B RID: 15195
		[DispId(1704)]
		MsoTriState VerticalFlip { [DispId(1704)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D88 RID: 7560
		// (get) Token: 0x06003B5C RID: 15196
		[DispId(621)]
		object Vertices { [DispId(621)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001D89 RID: 7561
		// (get) Token: 0x06003B5D RID: 15197
		// (set) Token: 0x06003B5E RID: 15198
		[DispId(558)]
		MsoTriState Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D8A RID: 7562
		// (get) Token: 0x06003B5F RID: 15199
		// (set) Token: 0x06003B60 RID: 15200
		[DispId(122)]
		float Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D8B RID: 7563
		// (get) Token: 0x06003B61 RID: 15201
		[DispId(1705)]
		int ZOrderPosition { [DispId(1705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D8C RID: 7564
		// (get) Token: 0x06003B62 RID: 15202
		[DispId(1706)]
		Hyperlink Hyperlink { [DispId(1706)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D8D RID: 7565
		// (get) Token: 0x06003B63 RID: 15203
		// (set) Token: 0x06003B64 RID: 15204
		[DispId(1707)]
		MsoBlackWhiteMode BlackWhiteMode { [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1707)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D8E RID: 7566
		// (get) Token: 0x06003B65 RID: 15205
		[DispId(1708)]
		object DrawingObject { [TypeLibFunc(64)] [DispId(1708)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001D8F RID: 7567
		// (get) Token: 0x06003B66 RID: 15206
		// (set) Token: 0x06003B67 RID: 15207
		[DispId(596)]
		string OnAction { [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D90 RID: 7568
		// (get) Token: 0x06003B68 RID: 15208
		// (set) Token: 0x06003B69 RID: 15209
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D91 RID: 7569
		// (get) Token: 0x06003B6A RID: 15210
		[DispId(620)]
		Range TopLeftCell { [DispId(620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D92 RID: 7570
		// (get) Token: 0x06003B6B RID: 15211
		[DispId(615)]
		Range BottomRightCell { [DispId(615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D93 RID: 7571
		// (get) Token: 0x06003B6C RID: 15212
		// (set) Token: 0x06003B6D RID: 15213
		[DispId(617)]
		XlPlacement Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003B6E RID: 15214
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x06003B6F RID: 15215
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x06003B70 RID: 15216
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CopyPicture([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Appearance, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x17001D94 RID: 7572
		// (get) Token: 0x06003B71 RID: 15217
		[DispId(1709)]
		ControlFormat ControlFormat { [DispId(1709)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D95 RID: 7573
		// (get) Token: 0x06003B72 RID: 15218
		[DispId(1710)]
		LinkFormat LinkFormat { [DispId(1710)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D96 RID: 7574
		// (get) Token: 0x06003B73 RID: 15219
		[DispId(1711)]
		OLEFormat OLEFormat { [DispId(1711)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D97 RID: 7575
		// (get) Token: 0x06003B74 RID: 15220
		[DispId(1712)]
		XlFormControl FormControlType { [DispId(1712)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D98 RID: 7576
		// (get) Token: 0x06003B75 RID: 15221
		// (set) Token: 0x06003B76 RID: 15222
		[DispId(1891)]
		string AlternativeText { [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1891)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001D99 RID: 7577
		// (get) Token: 0x06003B77 RID: 15223
		[DispId(1892)]
		Script Script { [TypeLibFunc(64)] [DispId(1892)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D9A RID: 7578
		// (get) Token: 0x06003B78 RID: 15224
		[DispId(2165)]
		DiagramNode DiagramNode { [TypeLibFunc(64)] [DispId(2165)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D9B RID: 7579
		// (get) Token: 0x06003B79 RID: 15225
		[DispId(2166)]
		MsoTriState HasDiagramNode { [TypeLibFunc(64)] [DispId(2166)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D9C RID: 7580
		// (get) Token: 0x06003B7A RID: 15226
		[DispId(2167)]
		Diagram Diagram { [DispId(2167)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D9D RID: 7581
		// (get) Token: 0x06003B7B RID: 15227
		[DispId(2168)]
		MsoTriState HasDiagram { [DispId(2168)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D9E RID: 7582
		// (get) Token: 0x06003B7C RID: 15228
		[DispId(2169)]
		MsoTriState Child { [DispId(2169)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D9F RID: 7583
		// (get) Token: 0x06003B7D RID: 15229
		[DispId(2170)]
		Shape ParentGroup { [DispId(2170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA0 RID: 7584
		// (get) Token: 0x06003B7E RID: 15230
		[DispId(2171)]
		CanvasShapes CanvasItems { [DispId(2171)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA1 RID: 7585
		// (get) Token: 0x06003B7F RID: 15231
		[DispId(570)]
		int ID { [DispId(570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003B80 RID: 15232
		[TypeLibFunc(64)]
		[DispId(2172)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06003B81 RID: 15233
		[DispId(2173)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06003B82 RID: 15234
		[TypeLibFunc(64)]
		[DispId(2174)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06003B83 RID: 15235
		[TypeLibFunc(64)]
		[DispId(2175)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x17001DA2 RID: 7586
		// (get) Token: 0x06003B84 RID: 15236
		[DispId(7)]
		Chart Chart { [DispId(7)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA3 RID: 7587
		// (get) Token: 0x06003B85 RID: 15237
		[DispId(2658)]
		MsoTriState HasChart { [DispId(2658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DA4 RID: 7588
		// (get) Token: 0x06003B86 RID: 15238
		[DispId(2659)]
		TextFrame2 TextFrame2 { [DispId(2659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA5 RID: 7589
		// (get) Token: 0x06003B87 RID: 15239
		// (set) Token: 0x06003B88 RID: 15240
		[DispId(2660)]
		MsoShapeStyleIndex ShapeStyle { [DispId(2660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DA6 RID: 7590
		// (get) Token: 0x06003B89 RID: 15241
		// (set) Token: 0x06003B8A RID: 15242
		[DispId(2661)]
		MsoBackgroundStyleIndex BackgroundStyle { [DispId(2661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001DA7 RID: 7591
		// (get) Token: 0x06003B8B RID: 15243
		[DispId(2662)]
		SoftEdgeFormat SoftEdge { [DispId(2662)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA8 RID: 7592
		// (get) Token: 0x06003B8C RID: 15244
		[DispId(2663)]
		GlowFormat Glow { [DispId(2663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DA9 RID: 7593
		// (get) Token: 0x06003B8D RID: 15245
		[DispId(2664)]
		ReflectionFormat Reflection { [DispId(2664)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
