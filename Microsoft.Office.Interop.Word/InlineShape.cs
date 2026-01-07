using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015D RID: 349
	[Guid("000209A8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface InlineShape
	{
		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600114F RID: 4431
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06001150 RID: 4432
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06001151 RID: 4433
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06001152 RID: 4434
		// (set) Token: 0x06001153 RID: 4435
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06001154 RID: 4436
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06001155 RID: 4437
		[DispId(3)]
		LinkFormat LinkFormat { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06001156 RID: 4438
		[DispId(4)]
		Field Field { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06001157 RID: 4439
		[DispId(5)]
		OLEFormat OLEFormat { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06001158 RID: 4440
		[DispId(6)]
		WdInlineShapeType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06001159 RID: 4441
		[DispId(7)]
		Hyperlink Hyperlink { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x0600115A RID: 4442
		// (set) Token: 0x0600115B RID: 4443
		[DispId(8)]
		float Height { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x0600115C RID: 4444
		// (set) Token: 0x0600115D RID: 4445
		[DispId(9)]
		float Width { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x0600115E RID: 4446
		// (set) Token: 0x0600115F RID: 4447
		[DispId(10)]
		float ScaleHeight { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06001160 RID: 4448
		// (set) Token: 0x06001161 RID: 4449
		[DispId(11)]
		float ScaleWidth { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06001162 RID: 4450
		// (set) Token: 0x06001163 RID: 4451
		[DispId(12)]
		MsoTriState LockAspectRatio { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06001164 RID: 4452
		[DispId(112)]
		LineFormat Line { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06001165 RID: 4453
		[DispId(107)]
		FillFormat Fill { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06001166 RID: 4454
		// (set) Token: 0x06001167 RID: 4455
		[DispId(118)]
		PictureFormat PictureFormat { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x06001168 RID: 4456
		[DispId(100)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06001169 RID: 4457
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x0600116A RID: 4458
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600116B RID: 4459
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x0600116C RID: 4460
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x0600116D RID: 4461
		[DispId(119)]
		HorizontalLineFormat HorizontalLineFormat { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x0600116E RID: 4462
		[DispId(122)]
		Script Script { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x0600116F RID: 4463
		[DispId(130)]
		int OWSAnchor { [DispId(130)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06001170 RID: 4464
		// (set) Token: 0x06001171 RID: 4465
		[DispId(120)]
		TextEffectFormat TextEffect { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06001172 RID: 4466
		// (set) Token: 0x06001173 RID: 4467
		[DispId(131)]
		string AlternativeText { [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(131)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06001174 RID: 4468
		[DispId(132)]
		bool IsPictureBullet { [DispId(132)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06001175 RID: 4469
		[DispId(133)]
		GroupShapes GroupItems { [DispId(133)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06001176 RID: 4470
		[DispId(148)]
		MsoTriState HasChart { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06001177 RID: 4471
		[DispId(149)]
		Chart Chart { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06001178 RID: 4472
		[DispId(152)]
		SoftEdgeFormat SoftEdge { [DispId(152)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06001179 RID: 4473
		[DispId(153)]
		GlowFormat Glow { [DispId(153)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x0600117A RID: 4474
		[DispId(154)]
		ReflectionFormat Reflection { [DispId(154)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x0600117B RID: 4475
		[DispId(1101)]
		ShadowFormat Shadow { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x0600117C RID: 4476
		[DispId(155)]
		MsoTriState HasSmartArt { [DispId(155)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x0600117D RID: 4477
		[DispId(156)]
		SmartArt SmartArt { [DispId(156)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x0600117E RID: 4478
		// (set) Token: 0x0600117F RID: 4479
		[DispId(158)]
		string Title { [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(158)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06001180 RID: 4480
		[DispId(207)]
		int AnchorID { [DispId(207)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06001181 RID: 4481
		[DispId(208)]
		int EditID { [TypeLibFunc(64)] [DispId(208)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
