using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E3 RID: 739
	[TypeLibType(4288)]
	[Guid("AB0D33A3-C9EA-485B-9443-4C1BB3656CEA")]
	[ComImport]
	public interface ChartBorder
	{
		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06002193 RID: 8595
		// (set) Token: 0x06002194 RID: 8596
		[DispId(1610743808)]
		object Color { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06002195 RID: 8597
		// (set) Token: 0x06002196 RID: 8598
		[DispId(1610743810)]
		object ColorIndex { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06002197 RID: 8599
		// (set) Token: 0x06002198 RID: 8600
		[DispId(1610743812)]
		object LineStyle { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06002199 RID: 8601
		// (set) Token: 0x0600219A RID: 8602
		[DispId(1610743814)]
		object Weight { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x0600219B RID: 8603
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x0600219C RID: 8604
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x0600219D RID: 8605
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
