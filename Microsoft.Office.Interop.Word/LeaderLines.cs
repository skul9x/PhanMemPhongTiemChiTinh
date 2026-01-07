using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E9 RID: 745
	[TypeLibType(4288)]
	[Guid("36162C62-B59A-4278-AF3D-F2AC1EB999D9")]
	[ComImport]
	public interface LeaderLines
	{
		// Token: 0x060021FC RID: 8700
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x060021FD RID: 8701
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060021FE RID: 8702
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x060021FF RID: 8703
		[DispId(1610743811)]
		ChartFormat Format { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06002200 RID: 8704
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06002201 RID: 8705
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06002202 RID: 8706
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
