using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200016E RID: 366
	[Guid("00024425-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IFormatCondition
	{
		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x0600182B RID: 6187
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x0600182C RID: 6188
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600182D RID: 6189
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600182E RID: 6190
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Modify([In] XlFormatConditionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x0600182F RID: 6191
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06001830 RID: 6192
		[DispId(797)]
		int Operator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06001831 RID: 6193
		[DispId(1579)]
		string Formula1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06001832 RID: 6194
		[DispId(1580)]
		string Formula2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06001833 RID: 6195
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001834 RID: 6196
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06001835 RID: 6197
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001836 RID: 6198
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001837 RID: 6199
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyEx([In] XlFormatConditionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object String, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator2);

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001838 RID: 6200
		// (set) Token: 0x06001839 RID: 6201
		[DispId(138)]
		string Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x0600183A RID: 6202
		// (set) Token: 0x0600183B RID: 6203
		[DispId(2613)]
		XlContainsOperator TextOperator { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x0600183C RID: 6204
		// (set) Token: 0x0600183D RID: 6205
		[DispId(2614)]
		XlTimePeriods DateOperator { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x0600183E RID: 6206
		// (set) Token: 0x0600183F RID: 6207
		[DispId(193)]
		object NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06001840 RID: 6208
		// (set) Token: 0x06001841 RID: 6209
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06001842 RID: 6210
		// (set) Token: 0x06001843 RID: 6211
		[DispId(2625)]
		bool StopIfTrue { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06001844 RID: 6212
		[DispId(2626)]
		Range AppliesTo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001845 RID: 6213
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x06001846 RID: 6214
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06001847 RID: 6215
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06001848 RID: 6216
		[DispId(2631)]
		bool PTCondition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06001849 RID: 6217
		// (set) Token: 0x0600184A RID: 6218
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
