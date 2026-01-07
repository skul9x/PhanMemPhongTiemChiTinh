using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200021D RID: 541
	[InterfaceType(2)]
	[Guid("0002084D-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface Font
	{
		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x060023AA RID: 9130
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x060023AB RID: 9131
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x060023AC RID: 9132
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x060023AD RID: 9133
		// (set) Token: 0x060023AE RID: 9134
		[DispId(180)]
		object Background { [DispId(180)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(180)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x060023AF RID: 9135
		// (set) Token: 0x060023B0 RID: 9136
		[DispId(96)]
		object Bold { [DispId(96)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(96)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x060023B1 RID: 9137
		// (set) Token: 0x060023B2 RID: 9138
		[DispId(99)]
		object Color { [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(99)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x060023B3 RID: 9139
		// (set) Token: 0x060023B4 RID: 9140
		[DispId(97)]
		object ColorIndex { [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(97)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x060023B5 RID: 9141
		// (set) Token: 0x060023B6 RID: 9142
		[DispId(177)]
		object FontStyle { [DispId(177)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(177)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x060023B7 RID: 9143
		// (set) Token: 0x060023B8 RID: 9144
		[DispId(101)]
		object Italic { [DispId(101)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(101)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x060023B9 RID: 9145
		// (set) Token: 0x060023BA RID: 9146
		[DispId(110)]
		object Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x060023BB RID: 9147
		// (set) Token: 0x060023BC RID: 9148
		[DispId(221)]
		object OutlineFont { [TypeLibFunc(64)] [DispId(221)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(221)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x060023BD RID: 9149
		// (set) Token: 0x060023BE RID: 9150
		[DispId(103)]
		object Shadow { [DispId(103)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(103)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x060023BF RID: 9151
		// (set) Token: 0x060023C0 RID: 9152
		[DispId(104)]
		object Size { [DispId(104)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(104)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x060023C1 RID: 9153
		// (set) Token: 0x060023C2 RID: 9154
		[DispId(105)]
		object Strikethrough { [DispId(105)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(105)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x060023C3 RID: 9155
		// (set) Token: 0x060023C4 RID: 9156
		[DispId(179)]
		object Subscript { [DispId(179)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(179)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x060023C5 RID: 9157
		// (set) Token: 0x060023C6 RID: 9158
		[DispId(178)]
		object Superscript { [DispId(178)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(178)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x060023C7 RID: 9159
		// (set) Token: 0x060023C8 RID: 9160
		[DispId(106)]
		object Underline { [DispId(106)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(106)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x060023C9 RID: 9161
		// (set) Token: 0x060023CA RID: 9162
		[DispId(2365)]
		object ThemeColor { [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2365)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x060023CB RID: 9163
		// (set) Token: 0x060023CC RID: 9164
		[DispId(2366)]
		object TintAndShade { [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2366)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x060023CD RID: 9165
		// (set) Token: 0x060023CE RID: 9166
		[DispId(2367)]
		XlThemeFont ThemeFont { [DispId(2367)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2367)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
