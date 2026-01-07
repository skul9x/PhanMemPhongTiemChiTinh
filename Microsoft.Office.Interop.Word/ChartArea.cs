using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002E7 RID: 743
	[TypeLibType(4288)]
	[Guid("C75AD98A-74E9-49FE-8BF1-544839CC08A5")]
	[ComImport]
	public interface ChartArea
	{
		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x060021DA RID: 8666
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060021DB RID: 8667
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x060021DC RID: 8668
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x060021DD RID: 8669
		[DispId(128)]
		ChartBorder Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060021DE RID: 8670
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x060021DF RID: 8671
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x060021E0 RID: 8672
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x060021E1 RID: 8673
		[DispId(146)]
		ChartFont Font { [DispId(146)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x060021E2 RID: 8674
		// (set) Token: 0x060021E3 RID: 8675
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060021E4 RID: 8676
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x060021E5 RID: 8677
		// (set) Token: 0x060021E6 RID: 8678
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x060021E7 RID: 8679
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x060021E8 RID: 8680
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x060021E9 RID: 8681
		// (set) Token: 0x060021EA RID: 8682
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x060021EB RID: 8683
		// (set) Token: 0x060021EC RID: 8684
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x060021ED RID: 8685
		// (set) Token: 0x060021EE RID: 8686
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x060021EF RID: 8687
		// (set) Token: 0x060021F0 RID: 8688
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x060021F1 RID: 8689
		[DispId(1610743831)]
		ChartFormat Format { [DispId(1610743831)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x060021F2 RID: 8690
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x060021F3 RID: 8691
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
