using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000215 RID: 533
	[TypeLibType(4112)]
	[Guid("000244AB-0001-0000-C000-000000000046")]
	[ComImport]
	public interface ISort
	{
		// Token: 0x1700120E RID: 4622
		// (get) Token: 0x0600235A RID: 9050
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700120F RID: 4623
		// (get) Token: 0x0600235B RID: 9051
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001210 RID: 4624
		// (get) Token: 0x0600235C RID: 9052
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001211 RID: 4625
		// (get) Token: 0x0600235D RID: 9053
		[DispId(2748)]
		Range Rng { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001212 RID: 4626
		// (get) Token: 0x0600235E RID: 9054
		// (set) Token: 0x0600235F RID: 9055
		[DispId(895)]
		XlYesNoGuess Header { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001213 RID: 4627
		// (get) Token: 0x06002360 RID: 9056
		// (set) Token: 0x06002361 RID: 9057
		[DispId(426)]
		bool MatchCase { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001214 RID: 4628
		// (get) Token: 0x06002362 RID: 9058
		// (set) Token: 0x06002363 RID: 9059
		[DispId(134)]
		XlSortOrientation Orientation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001215 RID: 4629
		// (get) Token: 0x06002364 RID: 9060
		// (set) Token: 0x06002365 RID: 9061
		[DispId(897)]
		XlSortMethod SortMethod { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001216 RID: 4630
		// (get) Token: 0x06002366 RID: 9062
		[DispId(2749)]
		SortFields SortFields { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002367 RID: 9063
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetRange([MarshalAs(UnmanagedType.Interface)] [In] Range Rng);

		// Token: 0x06002368 RID: 9064
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Apply();
	}
}
