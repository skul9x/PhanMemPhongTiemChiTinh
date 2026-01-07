using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001FD RID: 509
	[Guid("00024493-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IColorScale
	{
		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x0600223D RID: 8765
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x0600223E RID: 8766
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x0600223F RID: 8767
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06002240 RID: 8768
		// (set) Token: 0x06002241 RID: 8769
		[DispId(985)]
		int Priority { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06002242 RID: 8770
		[DispId(2625)]
		bool StopIfTrue { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06002243 RID: 8771
		[DispId(2626)]
		Range AppliesTo { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06002244 RID: 8772
		// (set) Token: 0x06002245 RID: 8773
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x06002246 RID: 8774
		[DispId(108)]
		int Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002247 RID: 8775
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstPriority();

		// Token: 0x06002248 RID: 8776
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastPriority();

		// Token: 0x06002249 RID: 8777
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600224A RID: 8778
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ModifyAppliesToRange([MarshalAs(UnmanagedType.Interface)] [In] Range Range);

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x0600224B RID: 8779
		[DispId(2631)]
		bool PTCondition { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x0600224C RID: 8780
		// (set) Token: 0x0600224D RID: 8781
		[DispId(2615)]
		XlPivotConditionScope ScopeType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x0600224E RID: 8782
		[DispId(2716)]
		ColorScaleCriteria ColorScaleCriteria { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
