using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002FE RID: 766
	[Guid("7EBC66BD-F788-42C3-91F4-E8C841A69005")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Axis
	{
		// Token: 0x170012C6 RID: 4806
		// (get) Token: 0x06002405 RID: 9221
		// (set) Token: 0x06002406 RID: 9222
		[DispId(1610743808)]
		bool AxisBetweenCategories { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012C7 RID: 4807
		// (get) Token: 0x06002407 RID: 9223
		[DispId(1610743810)]
		XlAxisGroup AxisGroup { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012C8 RID: 4808
		// (get) Token: 0x06002408 RID: 9224
		[DispId(1610743811)]
		AxisTitle AxisTitle { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012C9 RID: 4809
		// (get) Token: 0x06002409 RID: 9225
		// (set) Token: 0x0600240A RID: 9226
		[DispId(1610743812)]
		object CategoryNames { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170012CA RID: 4810
		// (get) Token: 0x0600240B RID: 9227
		// (set) Token: 0x0600240C RID: 9228
		[DispId(1610743814)]
		XlAxisCrosses Crosses { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012CB RID: 4811
		// (get) Token: 0x0600240D RID: 9229
		// (set) Token: 0x0600240E RID: 9230
		[DispId(1610743816)]
		double CrossesAt { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600240F RID: 9231
		[DispId(1610743818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170012CC RID: 4812
		// (get) Token: 0x06002410 RID: 9232
		// (set) Token: 0x06002411 RID: 9233
		[DispId(1610743819)]
		bool HasMajorGridlines { [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743819)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012CD RID: 4813
		// (get) Token: 0x06002412 RID: 9234
		// (set) Token: 0x06002413 RID: 9235
		[DispId(1610743821)]
		bool HasMinorGridlines { [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743821)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012CE RID: 4814
		// (get) Token: 0x06002414 RID: 9236
		// (set) Token: 0x06002415 RID: 9237
		[DispId(1610743823)]
		bool HasTitle { [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743823)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012CF RID: 4815
		// (get) Token: 0x06002416 RID: 9238
		[DispId(1610743825)]
		Gridlines MajorGridlines { [DispId(1610743825)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012D0 RID: 4816
		// (get) Token: 0x06002417 RID: 9239
		// (set) Token: 0x06002418 RID: 9240
		[DispId(1610743826)]
		XlTickMark MajorTickMark { [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743826)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D1 RID: 4817
		// (get) Token: 0x06002419 RID: 9241
		// (set) Token: 0x0600241A RID: 9242
		[DispId(1610743828)]
		double MajorUnit { [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743828)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x0600241B RID: 9243
		// (set) Token: 0x0600241C RID: 9244
		[DispId(1610743830)]
		double LogBase { [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743830)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x0600241D RID: 9245
		// (set) Token: 0x0600241E RID: 9246
		[DispId(1610743832)]
		bool TickLabelSpacingIsAuto { [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743832)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D4 RID: 4820
		// (get) Token: 0x0600241F RID: 9247
		// (set) Token: 0x06002420 RID: 9248
		[DispId(1610743834)]
		bool MajorUnitIsAuto { [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743834)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D5 RID: 4821
		// (get) Token: 0x06002421 RID: 9249
		// (set) Token: 0x06002422 RID: 9250
		[DispId(1610743836)]
		double MaximumScale { [DispId(1610743836)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743836)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D6 RID: 4822
		// (get) Token: 0x06002423 RID: 9251
		// (set) Token: 0x06002424 RID: 9252
		[DispId(1610743838)]
		bool MaximumScaleIsAuto { [DispId(1610743838)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743838)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D7 RID: 4823
		// (get) Token: 0x06002425 RID: 9253
		// (set) Token: 0x06002426 RID: 9254
		[DispId(1610743840)]
		double MinimumScale { [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743840)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D8 RID: 4824
		// (get) Token: 0x06002427 RID: 9255
		// (set) Token: 0x06002428 RID: 9256
		[DispId(1610743842)]
		bool MinimumScaleIsAuto { [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743842)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012D9 RID: 4825
		// (get) Token: 0x06002429 RID: 9257
		[DispId(1610743844)]
		Gridlines MinorGridlines { [DispId(1610743844)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012DA RID: 4826
		// (get) Token: 0x0600242A RID: 9258
		// (set) Token: 0x0600242B RID: 9259
		[DispId(1610743845)]
		XlTickMark MinorTickMark { [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743845)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012DB RID: 4827
		// (get) Token: 0x0600242C RID: 9260
		// (set) Token: 0x0600242D RID: 9261
		[DispId(1610743847)]
		double MinorUnit { [DispId(1610743847)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743847)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012DC RID: 4828
		// (get) Token: 0x0600242E RID: 9262
		// (set) Token: 0x0600242F RID: 9263
		[DispId(1610743849)]
		bool MinorUnitIsAuto { [DispId(1610743849)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743849)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012DD RID: 4829
		// (get) Token: 0x06002430 RID: 9264
		// (set) Token: 0x06002431 RID: 9265
		[DispId(1610743851)]
		bool ReversePlotOrder { [DispId(1610743851)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743851)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012DE RID: 4830
		// (get) Token: 0x06002432 RID: 9266
		// (set) Token: 0x06002433 RID: 9267
		[DispId(1610743853)]
		XlScaleType ScaleType { [DispId(1610743853)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743853)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002434 RID: 9268
		[DispId(1610743855)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06002435 RID: 9269
		// (set) Token: 0x06002436 RID: 9270
		[DispId(1610743856)]
		XlTickLabelPosition TickLabelPosition { [DispId(1610743856)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743856)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E0 RID: 4832
		// (get) Token: 0x06002437 RID: 9271
		[DispId(1610743858)]
		TickLabels TickLabels { [DispId(1610743858)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012E1 RID: 4833
		// (get) Token: 0x06002438 RID: 9272
		// (set) Token: 0x06002439 RID: 9273
		[DispId(1610743859)]
		int TickLabelSpacing { [DispId(1610743859)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743859)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E2 RID: 4834
		// (get) Token: 0x0600243A RID: 9274
		// (set) Token: 0x0600243B RID: 9275
		[DispId(1610743861)]
		int TickMarkSpacing { [DispId(1610743861)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743861)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E3 RID: 4835
		// (get) Token: 0x0600243C RID: 9276
		// (set) Token: 0x0600243D RID: 9277
		[DispId(1610743863)]
		XlAxisType Type { [DispId(1610743863)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743863)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E4 RID: 4836
		// (get) Token: 0x0600243E RID: 9278
		// (set) Token: 0x0600243F RID: 9279
		[DispId(1610743865)]
		XlTimeUnit BaseUnit { [DispId(1610743865)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743865)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E5 RID: 4837
		// (get) Token: 0x06002440 RID: 9280
		// (set) Token: 0x06002441 RID: 9281
		[DispId(1610743867)]
		bool BaseUnitIsAuto { [DispId(1610743867)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743867)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E6 RID: 4838
		// (get) Token: 0x06002442 RID: 9282
		// (set) Token: 0x06002443 RID: 9283
		[DispId(1610743869)]
		XlTimeUnit MajorUnitScale { [DispId(1610743869)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743869)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E7 RID: 4839
		// (get) Token: 0x06002444 RID: 9284
		// (set) Token: 0x06002445 RID: 9285
		[DispId(1610743871)]
		XlTimeUnit MinorUnitScale { [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743871)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E8 RID: 4840
		// (get) Token: 0x06002446 RID: 9286
		// (set) Token: 0x06002447 RID: 9287
		[DispId(1610743873)]
		XlCategoryType CategoryType { [DispId(1610743873)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743873)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012E9 RID: 4841
		// (get) Token: 0x06002448 RID: 9288
		[DispId(1610743875)]
		double Left { [DispId(1610743875)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06002449 RID: 9289
		[DispId(1610743876)]
		double Top { [DispId(1610743876)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x0600244A RID: 9290
		[DispId(1610743877)]
		double Width { [DispId(1610743877)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x0600244B RID: 9291
		[DispId(1610743878)]
		double Height { [DispId(1610743878)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x0600244C RID: 9292
		// (set) Token: 0x0600244D RID: 9293
		[DispId(1610743879)]
		XlDisplayUnit DisplayUnit { [DispId(1610743879)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743879)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x0600244E RID: 9294
		// (set) Token: 0x0600244F RID: 9295
		[DispId(1610743881)]
		double DisplayUnitCustom { [DispId(1610743881)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743881)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06002450 RID: 9296
		// (set) Token: 0x06002451 RID: 9297
		[DispId(1610743883)]
		bool HasDisplayUnitLabel { [DispId(1610743883)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610743883)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06002452 RID: 9298
		[DispId(1610743885)]
		DisplayUnitLabel DisplayUnitLabel { [DispId(1610743885)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012F1 RID: 4849
		// (get) Token: 0x06002453 RID: 9299
		[DispId(1610743886)]
		ChartBorder Border { [DispId(1610743886)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012F2 RID: 4850
		// (get) Token: 0x06002454 RID: 9300
		[DispId(1610743888)]
		ChartFormat Format { [DispId(1610743888)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170012F3 RID: 4851
		// (get) Token: 0x06002455 RID: 9301
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170012F4 RID: 4852
		// (get) Token: 0x06002456 RID: 9302
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06002457 RID: 9303
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
