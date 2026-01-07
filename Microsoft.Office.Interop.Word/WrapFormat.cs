using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200016C RID: 364
	[Guid("000209C3-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface WrapFormat
	{
		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x060013E3 RID: 5091
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x060013E4 RID: 5092
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x060013E5 RID: 5093
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x060013E6 RID: 5094
		// (set) Token: 0x060013E7 RID: 5095
		[DispId(100)]
		WdWrapType Type { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x060013E8 RID: 5096
		// (set) Token: 0x060013E9 RID: 5097
		[DispId(101)]
		WdWrapSideType Side { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x060013EA RID: 5098
		// (set) Token: 0x060013EB RID: 5099
		[DispId(102)]
		float DistanceTop { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x060013EC RID: 5100
		// (set) Token: 0x060013ED RID: 5101
		[DispId(103)]
		float DistanceBottom { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x060013EE RID: 5102
		// (set) Token: 0x060013EF RID: 5103
		[DispId(104)]
		float DistanceLeft { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x060013F0 RID: 5104
		// (set) Token: 0x060013F1 RID: 5105
		[DispId(105)]
		float DistanceRight { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x060013F2 RID: 5106
		// (set) Token: 0x060013F3 RID: 5107
		[DispId(106)]
		int AllowOverlap { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
