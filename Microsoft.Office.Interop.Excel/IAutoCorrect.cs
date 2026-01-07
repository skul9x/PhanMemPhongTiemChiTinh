using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200017E RID: 382
	[TypeLibType(4112)]
	[Guid("000208D4-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IAutoCorrect
	{
		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x0600195B RID: 6491
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x0600195C RID: 6492
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x0600195D RID: 6493
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600195E RID: 6494
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What, [MarshalAs(UnmanagedType.BStr)] [In] string Replacement);

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600195F RID: 6495
		// (set) Token: 0x06001960 RID: 6496
		[DispId(1150)]
		bool CapitalizeNamesOfDays { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001961 RID: 6497
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DeleteReplacement([MarshalAs(UnmanagedType.BStr)] [In] string What);

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06001962 RID: 6498
		// (set) Token: 0x06001963 RID: 6499
		[DispId(1151)]
		object ReplacementList { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06001964 RID: 6500
		// (set) Token: 0x06001965 RID: 6501
		[DispId(1148)]
		bool ReplaceText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06001966 RID: 6502
		// (set) Token: 0x06001967 RID: 6503
		[DispId(1149)]
		bool TwoInitialCapitals { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06001968 RID: 6504
		// (set) Token: 0x06001969 RID: 6505
		[DispId(1619)]
		bool CorrectSentenceCap { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x0600196A RID: 6506
		// (set) Token: 0x0600196B RID: 6507
		[DispId(1620)]
		bool CorrectCapsLock { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x0600196C RID: 6508
		// (set) Token: 0x0600196D RID: 6509
		[DispId(1926)]
		bool DisplayAutoCorrectOptions { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600196E RID: 6510
		// (set) Token: 0x0600196F RID: 6511
		[DispId(2294)]
		bool AutoExpandListRange { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06001970 RID: 6512
		// (set) Token: 0x06001971 RID: 6513
		[DispId(2642)]
		bool AutoFillFormulasInLists { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
