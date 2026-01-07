using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000129 RID: 297
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[Guid("00020973-0000-0000-C000-000000000046")]
	[ComImport]
	public interface TextColumns : IEnumerable
	{
		// Token: 0x06000ADA RID: 2778
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06000ADB RID: 2779
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000ADC RID: 2780
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000ADD RID: 2781
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000ADE RID: 2782
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000ADF RID: 2783
		// (set) Token: 0x06000AE0 RID: 2784
		[DispId(100)]
		int EvenlySpaced { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000AE1 RID: 2785
		// (set) Token: 0x06000AE2 RID: 2786
		[DispId(101)]
		int LineBetween { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000AE3 RID: 2787
		// (set) Token: 0x06000AE4 RID: 2788
		[DispId(102)]
		float Width { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000AE5 RID: 2789
		// (set) Token: 0x06000AE6 RID: 2790
		[DispId(103)]
		float Spacing { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000AE7 RID: 2791
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextColumn Item([In] int Index);

		// Token: 0x06000AE8 RID: 2792
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TextColumn Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Width, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Spacing, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EvenlySpaced);

		// Token: 0x06000AE9 RID: 2793
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCount([In] int NumColumns);

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000AEA RID: 2794
		// (set) Token: 0x06000AEB RID: 2795
		[DispId(104)]
		WdFlowDirection FlowDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
