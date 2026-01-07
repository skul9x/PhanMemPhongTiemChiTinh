using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000197 RID: 407
	[TypeLibType(2)]
	[ClassInterface(0)]
	[Guid("000209F5-0000-0000-C000-000000000046")]
	[ComImport]
	public class FontClass : _Font, Font
	{
		// Token: 0x0600140D RID: 5133
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FontClass();

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x0600140E RID: 5134
		[DispId(1000)]
		public virtual extern Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600140F RID: 5135
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06001410 RID: 5136
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06001411 RID: 5137
		[DispId(10)]
		public virtual extern Font Duplicate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06001412 RID: 5138
		// (set) Token: 0x06001413 RID: 5139
		[DispId(130)]
		public virtual extern int Bold { [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(130)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06001414 RID: 5140
		// (set) Token: 0x06001415 RID: 5141
		[DispId(131)]
		public virtual extern int Italic { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06001416 RID: 5142
		// (set) Token: 0x06001417 RID: 5143
		[DispId(132)]
		public virtual extern int Hidden { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06001418 RID: 5144
		// (set) Token: 0x06001419 RID: 5145
		[DispId(133)]
		public virtual extern int SmallCaps { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x0600141A RID: 5146
		// (set) Token: 0x0600141B RID: 5147
		[DispId(134)]
		public virtual extern int AllCaps { [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x0600141C RID: 5148
		// (set) Token: 0x0600141D RID: 5149
		[DispId(135)]
		public virtual extern int StrikeThrough { [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(135)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600141E RID: 5150
		// (set) Token: 0x0600141F RID: 5151
		[DispId(136)]
		public virtual extern int DoubleStrikeThrough { [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(136)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06001420 RID: 5152
		// (set) Token: 0x06001421 RID: 5153
		[DispId(137)]
		public virtual extern WdColorIndex ColorIndex { [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(137)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06001422 RID: 5154
		// (set) Token: 0x06001423 RID: 5155
		[DispId(138)]
		public virtual extern int Subscript { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06001424 RID: 5156
		// (set) Token: 0x06001425 RID: 5157
		[DispId(139)]
		public virtual extern int Superscript { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06001426 RID: 5158
		// (set) Token: 0x06001427 RID: 5159
		[DispId(140)]
		public virtual extern WdUnderline Underline { [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(140)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06001428 RID: 5160
		// (set) Token: 0x06001429 RID: 5161
		[DispId(141)]
		public virtual extern float Size { [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(141)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x0600142A RID: 5162
		// (set) Token: 0x0600142B RID: 5163
		[DispId(142)]
		public virtual extern string Name { [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(142)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x0600142C RID: 5164
		// (set) Token: 0x0600142D RID: 5165
		[DispId(143)]
		public virtual extern int Position { [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(143)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x0600142E RID: 5166
		// (set) Token: 0x0600142F RID: 5167
		[DispId(144)]
		public virtual extern float Spacing { [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(144)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06001430 RID: 5168
		// (set) Token: 0x06001431 RID: 5169
		[DispId(145)]
		public virtual extern int Scaling { [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(145)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06001432 RID: 5170
		// (set) Token: 0x06001433 RID: 5171
		[DispId(146)]
		public virtual extern int Shadow { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06001434 RID: 5172
		// (set) Token: 0x06001435 RID: 5173
		[DispId(147)]
		public virtual extern int Outline { [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06001436 RID: 5174
		// (set) Token: 0x06001437 RID: 5175
		[DispId(148)]
		public virtual extern int Emboss { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06001438 RID: 5176
		// (set) Token: 0x06001439 RID: 5177
		[DispId(149)]
		public virtual extern float Kerning { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x0600143A RID: 5178
		// (set) Token: 0x0600143B RID: 5179
		[DispId(150)]
		public virtual extern int Engrave { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x0600143C RID: 5180
		// (set) Token: 0x0600143D RID: 5181
		[DispId(151)]
		public virtual extern WdAnimation Animation { [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(151)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x0600143E RID: 5182
		// (set) Token: 0x0600143F RID: 5183
		[DispId(1100)]
		public virtual extern Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06001440 RID: 5184
		[DispId(153)]
		public virtual extern Shading Shading { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06001441 RID: 5185
		// (set) Token: 0x06001442 RID: 5186
		[DispId(154)]
		public virtual extern WdEmphasisMark EmphasisMark { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x06001443 RID: 5187
		// (set) Token: 0x06001444 RID: 5188
		[DispId(155)]
		public virtual extern bool DisableCharacterSpaceGrid { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x06001445 RID: 5189
		// (set) Token: 0x06001446 RID: 5190
		[DispId(156)]
		public virtual extern string NameFarEast { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x06001447 RID: 5191
		// (set) Token: 0x06001448 RID: 5192
		[DispId(157)]
		public virtual extern string NameAscii { [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(157)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06001449 RID: 5193
		// (set) Token: 0x0600144A RID: 5194
		[DispId(158)]
		public virtual extern string NameOther { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600144B RID: 5195
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Grow();

		// Token: 0x0600144C RID: 5196
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Shrink();

		// Token: 0x0600144D RID: 5197
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reset();

		// Token: 0x0600144E RID: 5198
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetAsTemplateDefault();

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x0600144F RID: 5199
		// (set) Token: 0x06001450 RID: 5200
		[DispId(159)]
		public virtual extern WdColor Color { [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(159)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001451 RID: 5201
		// (set) Token: 0x06001452 RID: 5202
		[DispId(160)]
		public virtual extern int BoldBi { [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(160)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001453 RID: 5203
		// (set) Token: 0x06001454 RID: 5204
		[DispId(161)]
		public virtual extern int ItalicBi { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001455 RID: 5205
		// (set) Token: 0x06001456 RID: 5206
		[DispId(162)]
		public virtual extern float SizeBi { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001457 RID: 5207
		// (set) Token: 0x06001458 RID: 5208
		[DispId(163)]
		public virtual extern string NameBi { [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(163)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06001459 RID: 5209
		// (set) Token: 0x0600145A RID: 5210
		[DispId(164)]
		public virtual extern WdColorIndex ColorIndexBi { [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(164)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x0600145B RID: 5211
		// (set) Token: 0x0600145C RID: 5212
		[DispId(165)]
		public virtual extern WdColor DiacriticColor { [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(165)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x0600145D RID: 5213
		// (set) Token: 0x0600145E RID: 5214
		[DispId(166)]
		public virtual extern WdColor UnderlineColor { [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(166)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
