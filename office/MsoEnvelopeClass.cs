using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000B4 RID: 180
	[Guid("0006F01A-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Core.IMsoEnvelopeVBEvents\0\0")]
	[ComImport]
	public class MsoEnvelopeClass : IMsoEnvelopeVB, MsoEnvelope, IMsoEnvelopeVBEvents_Event
	{
		// Token: 0x0600067A RID: 1658
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern MsoEnvelopeClass();

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x0600067B RID: 1659
		// (set) Token: 0x0600067C RID: 1660
		[DispId(1)]
		public virtual extern string Introduction { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x0600067D RID: 1661
		[DispId(2)]
		public virtual extern object Item { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x0600067E RID: 1662
		[DispId(3)]
		public virtual extern object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x0600067F RID: 1663
		[DispId(4)]
		public virtual extern object CommandBars { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000680 RID: 1664
		// (remove) Token: 0x06000681 RID: 1665
		public virtual extern event IMsoEnvelopeVBEvents_EnvelopeShowEventHandler EnvelopeShow;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000682 RID: 1666
		// (remove) Token: 0x06000683 RID: 1667
		public virtual extern event IMsoEnvelopeVBEvents_EnvelopeHideEventHandler EnvelopeHide;
	}
}
