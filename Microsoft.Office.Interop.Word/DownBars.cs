using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002EC RID: 748
	[Guid("84A6A663-AEF4-4FCD-83FD-9BB707F157CA")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DownBars
	{
		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06002215 RID: 8725
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002216 RID: 8726
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06002217 RID: 8727
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06002218 RID: 8728
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002219 RID: 8729
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x0600221A RID: 8730
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x0600221B RID: 8731
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x0600221C RID: 8732
		[DispId(1610743815)]
		ChartFormat Format { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x0600221D RID: 8733
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x0600221E RID: 8734
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
