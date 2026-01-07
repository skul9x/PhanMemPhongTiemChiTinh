using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E4 RID: 740
	[Guid("A2E94180-7564-4D97-806B-BBC0D0A1350C")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Walls
	{
		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x0600219E RID: 8606
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600219F RID: 8607
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x060021A0 RID: 8608
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x060021A1 RID: 8609
		[DispId(128)]
		ChartBorder Border { [TypeLibFunc(64)] [DispId(128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060021A2 RID: 8610
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x060021A3 RID: 8611
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700115B RID: 4443
		// (get) Token: 0x060021A4 RID: 8612
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700115C RID: 4444
		// (get) Token: 0x060021A5 RID: 8613
		// (set) Token: 0x060021A6 RID: 8614
		[DispId(161)]
		object PictureType { [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(161)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060021A7 RID: 8615
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste();

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x060021A8 RID: 8616
		// (set) Token: 0x060021A9 RID: 8617
		[DispId(162)]
		object PictureUnit { [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(162)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x060021AA RID: 8618
		// (set) Token: 0x060021AB RID: 8619
		[DispId(2419)]
		int Thickness { [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x060021AC RID: 8620
		[DispId(1610743822)]
		ChartFormat Format { [DispId(1610743822)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x060021AD RID: 8621
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x060021AE RID: 8622
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
