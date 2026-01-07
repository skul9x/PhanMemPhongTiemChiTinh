using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F9 RID: 505
	[Guid("0002448F-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IAction
	{
		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x0600221C RID: 8732
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x0600221D RID: 8733
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x0600221E RID: 8734
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x0600221F RID: 8735
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06002220 RID: 8736
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06002221 RID: 8737
		[DispId(108)]
		XlActionType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06002222 RID: 8738
		[DispId(2712)]
		string Coordinate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06002223 RID: 8739
		[DispId(2713)]
		string Content { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002224 RID: 8740
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();
	}
}
