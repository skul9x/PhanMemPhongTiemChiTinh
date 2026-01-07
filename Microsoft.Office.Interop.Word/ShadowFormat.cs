using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000177 RID: 375
	[TypeLibType(4288)]
	[Guid("000209CC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ShadowFormat
	{
		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060014B5 RID: 5301
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060014B6 RID: 5302
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060014B7 RID: 5303
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060014B8 RID: 5304
		[DispId(100)]
		ColorFormat ForeColor { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060014B9 RID: 5305
		// (set) Token: 0x060014BA RID: 5306
		[DispId(101)]
		MsoTriState Obscured { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060014BB RID: 5307
		// (set) Token: 0x060014BC RID: 5308
		[DispId(102)]
		float OffsetX { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060014BD RID: 5309
		// (set) Token: 0x060014BE RID: 5310
		[DispId(103)]
		float OffsetY { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060014BF RID: 5311
		// (set) Token: 0x060014C0 RID: 5312
		[DispId(104)]
		float Transparency { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060014C1 RID: 5313
		// (set) Token: 0x060014C2 RID: 5314
		[DispId(105)]
		MsoShadowType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060014C3 RID: 5315
		// (set) Token: 0x060014C4 RID: 5316
		[DispId(106)]
		MsoTriState Visible { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060014C5 RID: 5317
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetX([In] float Increment);

		// Token: 0x060014C6 RID: 5318
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementOffsetY([In] float Increment);

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060014C7 RID: 5319
		// (set) Token: 0x060014C8 RID: 5320
		[DispId(107)]
		MsoShadowStyle Style { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060014C9 RID: 5321
		// (set) Token: 0x060014CA RID: 5322
		[DispId(108)]
		float Blur { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060014CB RID: 5323
		// (set) Token: 0x060014CC RID: 5324
		[DispId(109)]
		float Size { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060014CD RID: 5325
		// (set) Token: 0x060014CE RID: 5326
		[DispId(110)]
		MsoTriState RotateWithShape { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
