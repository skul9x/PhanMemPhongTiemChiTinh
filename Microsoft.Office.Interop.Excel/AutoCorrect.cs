using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200029A RID: 666
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("000208D4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AutoCorrect
	{
		// Token: 0x17001B43 RID: 6979
		// (get) Token: 0x0600377E RID: 14206
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B44 RID: 6980
		// (get) Token: 0x0600377F RID: 14207
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B45 RID: 6981
		// (get) Token: 0x06003780 RID: 14208
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003781 RID: 14209
		[DispId(1146)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What, [MarshalAs(UnmanagedType.BStr)] [In] string Replacement);

		// Token: 0x17001B46 RID: 6982
		// (get) Token: 0x06003782 RID: 14210
		// (set) Token: 0x06003783 RID: 14211
		[DispId(1150)]
		bool CapitalizeNamesOfDays { [DispId(1150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003784 RID: 14212
		[DispId(1147)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DeleteReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What);

		// Token: 0x17001B47 RID: 6983
		// (get) Token: 0x06003785 RID: 14213
		// (set) Token: 0x06003786 RID: 14214
		[DispId(1151)]
		object ReplacementList { [DispId(1151)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1151)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17001B48 RID: 6984
		// (get) Token: 0x06003787 RID: 14215
		// (set) Token: 0x06003788 RID: 14216
		[DispId(1148)]
		bool ReplaceText { [DispId(1148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B49 RID: 6985
		// (get) Token: 0x06003789 RID: 14217
		// (set) Token: 0x0600378A RID: 14218
		[DispId(1149)]
		bool TwoInitialCapitals { [DispId(1149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B4A RID: 6986
		// (get) Token: 0x0600378B RID: 14219
		// (set) Token: 0x0600378C RID: 14220
		[DispId(1619)]
		bool CorrectSentenceCap { [DispId(1619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B4B RID: 6987
		// (get) Token: 0x0600378D RID: 14221
		// (set) Token: 0x0600378E RID: 14222
		[DispId(1620)]
		bool CorrectCapsLock { [DispId(1620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B4C RID: 6988
		// (get) Token: 0x0600378F RID: 14223
		// (set) Token: 0x06003790 RID: 14224
		[DispId(1926)]
		bool DisplayAutoCorrectOptions { [DispId(1926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1926)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B4D RID: 6989
		// (get) Token: 0x06003791 RID: 14225
		// (set) Token: 0x06003792 RID: 14226
		[DispId(2294)]
		bool AutoExpandListRange { [DispId(2294)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2294)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B4E RID: 6990
		// (get) Token: 0x06003793 RID: 14227
		// (set) Token: 0x06003794 RID: 14228
		[DispId(2642)]
		bool AutoFillFormulasInLists { [DispId(2642)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2642)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
