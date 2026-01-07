using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002F1 RID: 753
	[TypeLibType(4288)]
	[Guid("DD8F80B8-9B80-4E89-9BEC-F12DF35E43B3")]
	[ComImport]
	public interface ChartColorFormat
	{
		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x0600226D RID: 8813
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x0600226E RID: 8814
		// (set) Token: 0x0600226F RID: 8815
		[DispId(1646)]
		int SchemeColor { [DispId(1646)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1646)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x06002270 RID: 8816
		[DispId(1055)]
		int RGB { [DispId(1055)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x06002271 RID: 8817
		[DispId(1610743813)]
		int _Default { [DispId(1610743813)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E0 RID: 4576
		// (get) Token: 0x06002272 RID: 8818
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011E1 RID: 4577
		// (get) Token: 0x06002273 RID: 8819
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011E2 RID: 4578
		// (get) Token: 0x06002274 RID: 8820
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
