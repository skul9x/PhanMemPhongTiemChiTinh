using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002EB RID: 747
	[Guid("86905AC9-33F3-4A88-96C8-B289B0390BCA")]
	[TypeLibType(4288)]
	[ComImport]
	public interface UpBars
	{
		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x0600220B RID: 8715
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600220C RID: 8716
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x0600220D RID: 8717
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x0600220E RID: 8718
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600220F RID: 8719
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06002210 RID: 8720
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06002211 RID: 8721
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06002212 RID: 8722
		[DispId(1610743815)]
		ChartFormat Format { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06002213 RID: 8723
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06002214 RID: 8724
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
