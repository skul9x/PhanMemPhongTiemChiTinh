using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200017B RID: 379
	[TypeLibType(4288)]
	[Guid("000209D0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ThreeDFormat
	{
		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x060014FC RID: 5372
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x060014FD RID: 5373
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x060014FE RID: 5374
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x060014FF RID: 5375
		// (set) Token: 0x06001500 RID: 5376
		[DispId(100)]
		float Depth { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06001501 RID: 5377
		[DispId(101)]
		ColorFormat ExtrusionColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06001502 RID: 5378
		// (set) Token: 0x06001503 RID: 5379
		[DispId(102)]
		MsoExtrusionColorType ExtrusionColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06001504 RID: 5380
		// (set) Token: 0x06001505 RID: 5381
		[DispId(103)]
		MsoTriState Perspective { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06001506 RID: 5382
		[DispId(104)]
		MsoPresetExtrusionDirection PresetExtrusionDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06001507 RID: 5383
		// (set) Token: 0x06001508 RID: 5384
		[DispId(105)]
		MsoPresetLightingDirection PresetLightingDirection { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06001509 RID: 5385
		// (set) Token: 0x0600150A RID: 5386
		[DispId(106)]
		MsoPresetLightingSoftness PresetLightingSoftness { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x0600150B RID: 5387
		// (set) Token: 0x0600150C RID: 5388
		[DispId(107)]
		MsoPresetMaterial PresetMaterial { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x0600150D RID: 5389
		[DispId(108)]
		MsoPresetThreeDFormat PresetThreeDFormat { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x0600150E RID: 5390
		// (set) Token: 0x0600150F RID: 5391
		[DispId(109)]
		float RotationX { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06001510 RID: 5392
		// (set) Token: 0x06001511 RID: 5393
		[DispId(110)]
		float RotationY { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06001512 RID: 5394
		// (set) Token: 0x06001513 RID: 5395
		[DispId(111)]
		MsoTriState Visible { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001514 RID: 5396
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationX([In] float Increment);

		// Token: 0x06001515 RID: 5397
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationY([In] float Increment);

		// Token: 0x06001516 RID: 5398
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetRotation();

		// Token: 0x06001517 RID: 5399
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetExtrusionDirection([In] MsoPresetExtrusionDirection PresetExtrusionDirection);

		// Token: 0x06001518 RID: 5400
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetThreeDFormat([In] MsoPresetThreeDFormat PresetThreeDFormat);

		// Token: 0x06001519 RID: 5401
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPresetCamera([In] MsoPresetCamera PresetCamera);

		// Token: 0x0600151A RID: 5402
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationZ([In] float Increment);

		// Token: 0x0600151B RID: 5403
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationHorizontal([In] float Increment);

		// Token: 0x0600151C RID: 5404
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationVertical([In] float Increment);

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x0600151D RID: 5405
		// (set) Token: 0x0600151E RID: 5406
		[DispId(112)]
		MsoLightRigType PresetLighting { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x0600151F RID: 5407
		// (set) Token: 0x06001520 RID: 5408
		[DispId(113)]
		float Z { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001521 RID: 5409
		// (set) Token: 0x06001522 RID: 5410
		[DispId(114)]
		MsoBevelType BevelTopType { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001523 RID: 5411
		// (set) Token: 0x06001524 RID: 5412
		[DispId(115)]
		float BevelTopInset { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06001525 RID: 5413
		// (set) Token: 0x06001526 RID: 5414
		[DispId(116)]
		float BevelTopDepth { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06001527 RID: 5415
		// (set) Token: 0x06001528 RID: 5416
		[DispId(117)]
		MsoBevelType BevelBottomType { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06001529 RID: 5417
		// (set) Token: 0x0600152A RID: 5418
		[DispId(118)]
		float BevelBottomInset { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600152B RID: 5419
		// (set) Token: 0x0600152C RID: 5420
		[DispId(119)]
		float BevelBottomDepth { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600152D RID: 5421
		[DispId(120)]
		MsoPresetCamera PresetCamera { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600152E RID: 5422
		// (set) Token: 0x0600152F RID: 5423
		[DispId(121)]
		float RotationZ { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06001530 RID: 5424
		// (set) Token: 0x06001531 RID: 5425
		[DispId(122)]
		float ContourWidth { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001532 RID: 5426
		[DispId(123)]
		ColorFormat ContourColor { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x06001533 RID: 5427
		// (set) Token: 0x06001534 RID: 5428
		[DispId(124)]
		float FieldOfView { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x06001535 RID: 5429
		// (set) Token: 0x06001536 RID: 5430
		[DispId(125)]
		MsoTriState ProjectText { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x06001537 RID: 5431
		// (set) Token: 0x06001538 RID: 5432
		[DispId(126)]
		float LightAngle { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
