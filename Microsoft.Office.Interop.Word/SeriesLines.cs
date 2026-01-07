using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E8 RID: 744
	[TypeLibType(4288)]
	[Guid("5D7F6C15-36CE-44CC-9692-5A1F8B8C906D")]
	[ComImport]
	public interface SeriesLines
	{
		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x060021F4 RID: 8692
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060021F5 RID: 8693
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x060021F6 RID: 8694
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x060021F7 RID: 8695
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060021F8 RID: 8696
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x060021F9 RID: 8697
		[DispId(1610743813)]
		ChartFormat Format { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x060021FA RID: 8698
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x060021FB RID: 8699
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
