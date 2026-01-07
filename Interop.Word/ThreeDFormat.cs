using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x0200017B RID: 379
	[TypeLibType(4288)]
	[Guid("000209D0-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ThreeDFormat
	{
		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600118E RID: 4494
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x0600118F RID: 4495
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001190 RID: 4496
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06001191 RID: 4497
		// (set) Token: 0x06001192 RID: 4498
		[DispId(100)]
		float Depth { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06001193 RID: 4499
		[DispId(101)]
		ColorFormat ExtrusionColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06001194 RID: 4500
		// (set) Token: 0x06001195 RID: 4501
		[DispId(102)]
		MsoExtrusionColorType ExtrusionColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06001196 RID: 4502
		// (set) Token: 0x06001197 RID: 4503
		[DispId(103)]
		MsoTriState Perspective { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06001198 RID: 4504
		[DispId(104)]
		MsoPresetExtrusionDirection PresetExtrusionDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06001199 RID: 4505
		// (set) Token: 0x0600119A RID: 4506
		[DispId(105)]
		MsoPresetLightingDirection PresetLightingDirection { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x0600119B RID: 4507
		// (set) Token: 0x0600119C RID: 4508
		[DispId(106)]
		MsoPresetLightingSoftness PresetLightingSoftness { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x0600119D RID: 4509
		// (set) Token: 0x0600119E RID: 4510
		[DispId(107)]
		MsoPresetMaterial PresetMaterial { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x0600119F RID: 4511
		[DispId(108)]
		MsoPresetThreeDFormat PresetThreeDFormat { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060011A0 RID: 4512
		// (set) Token: 0x060011A1 RID: 4513
		[DispId(109)]
		float RotationX { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060011A2 RID: 4514
		// (set) Token: 0x060011A3 RID: 4515
		[DispId(110)]
		float RotationY { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060011A4 RID: 4516
		// (set) Token: 0x060011A5 RID: 4517
		[DispId(111)]
		MsoTriState Visible { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060011A6 RID: 4518
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationX([In] float Increment);

		// Token: 0x060011A7 RID: 4519
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationY([In] float Increment);

		// Token: 0x060011A8 RID: 4520
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetRotation();

		// Token: 0x060011A9 RID: 4521
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetExtrusionDirection([In] MsoPresetExtrusionDirection PresetExtrusionDirection);

		// Token: 0x060011AA RID: 4522
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetThreeDFormat([In] MsoPresetThreeDFormat PresetThreeDFormat);
	}
}
