using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000155 RID: 341
	[TypeLibType(4288)]
	[Guid("000209B5-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShapeRange : IEnumerable
	{
		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06000F6E RID: 3950
		[DispId(8000)]
		Application Application { [DispId(8000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06000F6F RID: 3951
		[DispId(8001)]
		int Creator { [DispId(8001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06000F70 RID: 3952
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06000F71 RID: 3953
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000F72 RID: 3954
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06000F73 RID: 3955
		[DispId(100)]
		Adjustments Adjustments { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06000F74 RID: 3956
		// (set) Token: 0x06000F75 RID: 3957
		[DispId(101)]
		MsoAutoShapeType AutoShapeType { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06000F76 RID: 3958
		[DispId(103)]
		CalloutFormat Callout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06000F77 RID: 3959
		[DispId(104)]
		int ConnectionSiteCount { [TypeLibFunc(64)] [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06000F78 RID: 3960
		[DispId(105)]
		MsoTriState Connector { [TypeLibFunc(64)] [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06000F79 RID: 3961
		[DispId(106)]
		ConnectorFormat ConnectorFormat { [DispId(106)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06000F7A RID: 3962
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06000F7B RID: 3963
		[DispId(108)]
		GroupShapes GroupItems { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06000F7C RID: 3964
		// (set) Token: 0x06000F7D RID: 3965
		[DispId(109)]
		float Height { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06000F7E RID: 3966
		[DispId(110)]
		MsoTriState HorizontalFlip { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06000F7F RID: 3967
		// (set) Token: 0x06000F80 RID: 3968
		[DispId(111)]
		float Left { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06000F81 RID: 3969
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06000F82 RID: 3970
		// (set) Token: 0x06000F83 RID: 3971
		[DispId(113)]
		MsoTriState LockAspectRatio { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06000F84 RID: 3972
		// (set) Token: 0x06000F85 RID: 3973
		[DispId(115)]
		string Name { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06000F86 RID: 3974
		[DispId(116)]
		ShapeNodes Nodes { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06000F87 RID: 3975
		// (set) Token: 0x06000F88 RID: 3976
		[DispId(117)]
		float Rotation { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06000F89 RID: 3977
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06000F8A RID: 3978
		[DispId(119)]
		ShadowFormat Shadow { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06000F8B RID: 3979
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06000F8C RID: 3980
		[DispId(121)]
		TextFrame TextFrame { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06000F8D RID: 3981
		[DispId(122)]
		ThreeDFormat ThreeD { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06000F8E RID: 3982
		// (set) Token: 0x06000F8F RID: 3983
		[DispId(123)]
		float Top { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06000F90 RID: 3984
		[DispId(124)]
		MsoShapeType Type { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06000F91 RID: 3985
		[DispId(125)]
		MsoTriState VerticalFlip { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06000F92 RID: 3986
		[DispId(126)]
		object Vertices { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06000F93 RID: 3987
		// (set) Token: 0x06000F94 RID: 3988
		[DispId(127)]
		MsoTriState Visible { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06000F95 RID: 3989
		// (set) Token: 0x06000F96 RID: 3990
		[DispId(128)]
		float Width { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06000F97 RID: 3991
		[DispId(129)]
		int ZOrderPosition { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06000F98 RID: 3992
		[DispId(1001)]
		Hyperlink Hyperlink { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06000F99 RID: 3993
		// (set) Token: 0x06000F9A RID: 3994
		[DispId(300)]
		WdRelativeHorizontalPosition RelativeHorizontalPosition { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06000F9B RID: 3995
		// (set) Token: 0x06000F9C RID: 3996
		[DispId(301)]
		WdRelativeVerticalPosition RelativeVerticalPosition { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06000F9D RID: 3997
		// (set) Token: 0x06000F9E RID: 3998
		[DispId(302)]
		int LockAnchor { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06000F9F RID: 3999
		[DispId(303)]
		WrapFormat WrapFormat { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06000FA0 RID: 4000
		[DispId(304)]
		Range Anchor { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000884 RID: 2180
		[DispId(0)]
		Shape this[[MarshalAs(UnmanagedType.Struct)] [In] ref object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000FA2 RID: 4002
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Align([In] MsoAlignCmd Align, [In] int RelativeTo);

		// Token: 0x06000FA3 RID: 4003
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();

		// Token: 0x06000FA4 RID: 4004
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000FA5 RID: 4005
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Distribute([In] MsoDistributeCmd Distribute, [In] int RelativeTo);

		// Token: 0x06000FA6 RID: 4006
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Duplicate();

		// Token: 0x06000FA7 RID: 4007
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Flip([In] MsoFlipCmd FlipCmd);

		// Token: 0x06000FA8 RID: 4008
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementLeft([In] float Increment);

		// Token: 0x06000FA9 RID: 4009
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotation([In] float Increment);

		// Token: 0x06000FAA RID: 4010
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementTop([In] float Increment);

		// Token: 0x06000FAB RID: 4011
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Group();

		// Token: 0x06000FAC RID: 4012
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PickUp();

		// Token: 0x06000FAD RID: 4013
		[TypeLibFunc(64)]
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape Regroup();

		// Token: 0x06000FAE RID: 4014
		[TypeLibFunc(64)]
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RerouteConnections();

		// Token: 0x06000FAF RID: 4015
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleHeight([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000FB0 RID: 4016
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScaleWidth([In] float Factor, [In] MsoTriState RelativeToOriginalSize, [In] MsoScaleFrom Scale = MsoScaleFrom.msoScaleFromTopLeft);

		// Token: 0x06000FB1 RID: 4017
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Replace);

		// Token: 0x06000FB2 RID: 4018
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetShapesDefaultProperties();

		// Token: 0x06000FB3 RID: 4019
		[DispId(27)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ShapeRange Ungroup();

		// Token: 0x06000FB4 RID: 4020
		[DispId(28)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ZOrder([In] MsoZOrderCmd ZOrderCmd);

		// Token: 0x06000FB5 RID: 4021
		[DispId(29)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Frame ConvertToFrame();

		// Token: 0x06000FB6 RID: 4022
		[DispId(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		InlineShape ConvertToInlineShape();

		// Token: 0x06000FB7 RID: 4023
		[DispId(50)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06000FB8 RID: 4024
		// (set) Token: 0x06000FB9 RID: 4025
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06000FBA RID: 4026
		[DispId(132)]
		MsoTriState HasDiagram { [TypeLibFunc(64)] [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06000FBB RID: 4027
		[DispId(133)]
		IMsoDiagram Diagram { [TypeLibFunc(64)] [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06000FBC RID: 4028
		[DispId(134)]
		MsoTriState HasDiagramNode { [TypeLibFunc(64)] [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06000FBD RID: 4029
		[DispId(135)]
		DiagramNode DiagramNode { [DispId(135)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06000FBE RID: 4030
		[DispId(136)]
		MsoTriState Child { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06000FBF RID: 4031
		[DispId(137)]
		Shape ParentGroup { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06000FC0 RID: 4032
		[DispId(138)]
		CanvasShapes CanvasItems { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06000FC1 RID: 4033
		[DispId(139)]
		int ID { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000FC2 RID: 4034
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropLeft([In] float Increment);

		// Token: 0x06000FC3 RID: 4035
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropTop([In] float Increment);

		// Token: 0x06000FC4 RID: 4036
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropRight([In] float Increment);

		// Token: 0x06000FC5 RID: 4037
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CanvasCropBottom([In] float Increment);

		// Token: 0x1700088E RID: 2190
		// (set) Token: 0x06000FC6 RID: 4038
		[DispId(144)]
		string RTF { [DispId(144)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06000FC7 RID: 4039
		// (set) Token: 0x06000FC8 RID: 4040
		[DispId(145)]
		int LayoutInCell { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06000FC9 RID: 4041
		// (set) Token: 0x06000FCA RID: 4042
		[DispId(200)]
		float LeftRelative { [DispId(200)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(200)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06000FCB RID: 4043
		// (set) Token: 0x06000FCC RID: 4044
		[DispId(201)]
		float TopRelative { [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(201)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06000FCD RID: 4045
		// (set) Token: 0x06000FCE RID: 4046
		[DispId(202)]
		float WidthRelative { [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(202)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06000FCF RID: 4047
		// (set) Token: 0x06000FD0 RID: 4048
		[DispId(203)]
		float HeightRelative { [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(203)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06000FD1 RID: 4049
		// (set) Token: 0x06000FD2 RID: 4050
		[DispId(204)]
		WdRelativeHorizontalSize RelativeHorizontalSize { [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06000FD3 RID: 4051
		// (set) Token: 0x06000FD4 RID: 4052
		[DispId(205)]
		WdRelativeVerticalSize RelativeVerticalSize { [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(205)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06000FD5 RID: 4053
		[DispId(152)]
		SoftEdgeFormat SoftEdge { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06000FD6 RID: 4054
		[DispId(153)]
		GlowFormat Glow { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06000FD7 RID: 4055
		[DispId(154)]
		ReflectionFormat Reflection { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06000FD8 RID: 4056
		[DispId(155)]
		TextFrame2 TextFrame2 { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06000FD9 RID: 4057
		// (set) Token: 0x06000FDA RID: 4058
		[DispId(150)]
		MsoShapeStyleIndex ShapeStyle { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06000FDB RID: 4059
		// (set) Token: 0x06000FDC RID: 4060
		[DispId(151)]
		MsoBackgroundStyleIndex BackgroundStyle { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06000FDD RID: 4061
		// (set) Token: 0x06000FDE RID: 4062
		[DispId(206)]
		string Title { [DispId(206)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(206)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
