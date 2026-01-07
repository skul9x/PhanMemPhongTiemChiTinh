using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000157 RID: 343
	[TypeLibType(4288)]
	[Guid("000209A0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Shape
	{
		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06000FE6 RID: 4070
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06000FE7 RID: 4071
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06000FE8 RID: 4072
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06000FE9 RID: 4073
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06000FEA RID: 4074
		// (set) Token: 0x06000FEB RID: 4075
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06000FEC RID: 4076
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06000FED RID: 4077
		[DispId(104)]
		int ConnectionSiteCount { [TypeLibFunc(64)] [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06000FEE RID: 4078
		[DispId(105)]
		MsoTriState Connector { [TypeLibFunc(64)] [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06000FEF RID: 4079
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [DispId(106)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06000FF0 RID: 4080
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06000FF1 RID: 4081
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06000FF2 RID: 4082
		// (set) Token: 0x06000FF3 RID: 4083
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06000FF4 RID: 4084
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06000FF5 RID: 4085
		// (set) Token: 0x06000FF6 RID: 4086
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06000FF7 RID: 4087
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06000FF8 RID: 4088
		// (set) Token: 0x06000FF9 RID: 4089
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06000FFA RID: 4090
		// (set) Token: 0x06000FFB RID: 4091
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06000FFC RID: 4092
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06000FFD RID: 4093
		// (set) Token: 0x06000FFE RID: 4094
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06000FFF RID: 4095
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001000 RID: 4096
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001001 RID: 4097
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001002 RID: 4098
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001003 RID: 4099
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001004 RID: 4100
		// (set) Token: 0x06001005 RID: 4101
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06001006 RID: 4102
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001007 RID: 4103
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001008 RID: 4104
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001009 RID: 4105
		// (set) Token: 0x0600100A RID: 4106
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x0600100B RID: 4107
		// (set) Token: 0x0600100C RID: 4108
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x0600100D RID: 4109
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x0600100E RID: 4110
		[DispId(1001)]
		Hyperlink Hyperlink { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600100F RID: 4111
		// (set) Token: 0x06001010 RID: 4112
		[DispId(300)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001011 RID: 4113
		// (set) Token: 0x06001012 RID: 4114
		[DispId(301)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001013 RID: 4115
		// (set) Token: 0x06001014 RID: 4116
		[DispId(302)]
		int LockAnchor { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001015 RID: 4117
		[DispId(303)]
		WrapFormat WrapFormat { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001016 RID: 4118
		[DispId(500)]
		OLEFormat OLEFormat { [DispId(500)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001017 RID: 4119
		[DispId(501)]
		Range Anchor { [DispId(501)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001018 RID: 4120
		[DispId(502)]
		LinkFormat LinkFormat { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001019 RID: 4121
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x0600101A RID: 4122
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600101B RID: 4123
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Duplicate();

		// Token: 0x0600101C RID: 4124
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x0600101D RID: 4125
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x0600101E RID: 4126
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x0600101F RID: 4127
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06001020 RID: 4128
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06001021 RID: 4129
		[TypeLibFunc(64)]
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06001022 RID: 4130
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06001023 RID: 4131
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06001024 RID: 4132
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x06001025 RID: 4133
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06001026 RID: 4134
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06001027 RID: 4135
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x06001028 RID: 4136
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape ConvertToInlineShape();

		// Token: 0x06001029 RID: 4137
		[TypeLibFunc(64)]
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frame ConvertToFrame();

		// Token: 0x0600102A RID: 4138
		[TypeLibFunc(64)]
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600102B RID: 4139
		// (set) Token: 0x0600102C RID: 4140
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x0600102D RID: 4141
		[DispId(503)]
		Script Script { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x0600102E RID: 4142
		[DispId(132)]
		MsoTriState HasDiagram { [DispId(132)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600102F RID: 4143
		[DispId(133)]
		IMsoDiagram Diagram { [DispId(133)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001030 RID: 4144
		[DispId(134)]
		MsoTriState HasDiagramNode { [TypeLibFunc(64)] [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001031 RID: 4145
		[DispId(135)]
		DiagramNode DiagramNode { [DispId(135)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001032 RID: 4146
		[DispId(136)]
		MsoTriState Child { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001033 RID: 4147
		[DispId(137)]
		Shape ParentGroup { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001034 RID: 4148
		[DispId(138)]
		CanvasShapes CanvasItems { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001035 RID: 4149
		[DispId(139)]
		int ID { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001036 RID: 4150
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06001037 RID: 4151
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06001038 RID: 4152
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06001039 RID: 4153
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x170008D3 RID: 2259
		// (set) Token: 0x0600103A RID: 4154
		[DispId(144)]
		string RTF { [TypeLibFunc(64)] [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x0600103B RID: 4155
		// (set) Token: 0x0600103C RID: 4156
		[DispId(145)]
		int LayoutInCell { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x0600103D RID: 4157
		[DispId(148)]
		MsoTriState HasChart { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600103E RID: 4158
		[DispId(149)]
		Chart Chart { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600103F RID: 4159
		// (set) Token: 0x06001040 RID: 4160
		[DispId(200)]
		float LeftRelative { [DispId(200)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(200)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001041 RID: 4161
		// (set) Token: 0x06001042 RID: 4162
		[DispId(201)]
		float TopRelative { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001043 RID: 4163
		// (set) Token: 0x06001044 RID: 4164
		[DispId(202)]
		float WidthRelative { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001045 RID: 4165
		// (set) Token: 0x06001046 RID: 4166
		[DispId(203)]
		float HeightRelative { [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001047 RID: 4167
		// (set) Token: 0x06001048 RID: 4168
		[DispId(204)]
		WdRelativeHorizontalSize RelativeHorizontalSize { [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001049 RID: 4169
		// (set) Token: 0x0600104A RID: 4170
		[DispId(205)]
		WdRelativeVerticalSize RelativeVerticalSize { [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x0600104B RID: 4171
		[DispId(152)]
		SoftEdgeFormat SoftEdge { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x0600104C RID: 4172
		[DispId(153)]
		GlowFormat Glow { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600104D RID: 4173
		[DispId(154)]
		ReflectionFormat Reflection { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x0600104E RID: 4174
		[DispId(155)]
		TextFrame2 TextFrame2 { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x0600104F RID: 4175
		[DispId(206)]
		MsoTriState HasSmartArt { [DispId(206)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06001050 RID: 4176
		[DispId(156)]
		SmartArt SmartArt { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06001051 RID: 4177
		// (set) Token: 0x06001052 RID: 4178
		[DispId(150)]
		MsoShapeStyleIndex ShapeStyle { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06001053 RID: 4179
		// (set) Token: 0x06001054 RID: 4180
		[DispId(151)]
		MsoBackgroundStyleIndex BackgroundStyle { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06001055 RID: 4181
		// (set) Token: 0x06001056 RID: 4182
		[DispId(158)]
		string Title { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06001057 RID: 4183
		[DispId(207)]
		int AnchorID { [DispId(207)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06001058 RID: 4184
		[DispId(208)]
		int EditID { [DispId(208)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
