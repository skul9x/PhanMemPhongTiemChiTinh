using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000308 RID: 776
	[TypeLibType(4288)]
	[Guid("FF06FEF2-DA89-41C0-A0A8-5CD434E210AD")]
	[ComImport]
	public interface ChartCharacters
	{
		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x06002558 RID: 9560
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001395 RID: 5013
		// (get) Token: 0x06002559 RID: 9561
		// (set) Token: 0x0600255A RID: 9562
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001396 RID: 5014
		// (get) Token: 0x0600255B RID: 9563
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600255C RID: 9564
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x0600255D RID: 9565
		[DispId(146)]
		ChartFont Font { [DispId(146)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600255E RID: 9566
		[DispId(252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x0600255F RID: 9567
		// (set) Token: 0x06002560 RID: 9568
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x06002561 RID: 9569
		// (set) Token: 0x06002562 RID: 9570
		[DispId(1522)]
		string PhoneticCharacters { [DispId(1522)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1522)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x06002563 RID: 9571
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06002564 RID: 9572
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
