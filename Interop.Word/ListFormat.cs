using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000D7 RID: 215
	[Guid("000209C0-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ListFormat
	{
		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060003CA RID: 970
		// (set) Token: 0x060003CB RID: 971
		[DispId(68)]
		int ListLevelNumber { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060003CC RID: 972
		[DispId(69)]
		List List { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060003CD RID: 973
		[DispId(70)]
		ListTemplate ListTemplate { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060003CE RID: 974
		[DispId(71)]
		int ListValue { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060003CF RID: 975
		[DispId(72)]
		bool SingleList { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060003D0 RID: 976
		[DispId(73)]
		bool SingleListTemplate { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060003D1 RID: 977
		[DispId(74)]
		WdListType ListType { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060003D2 RID: 978
		[DispId(75)]
		string ListString { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060003D3 RID: 979
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060003D4 RID: 980
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060003D5 RID: 981
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060003D6 RID: 982
		[DispId(184)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		WdContinue CanContinuePreviousList([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate);

		// Token: 0x060003D7 RID: 983
		[DispId(185)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060003D8 RID: 984
		[DispId(186)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060003D9 RID: 985
		[DispId(187)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x060003DA RID: 986
		[DispId(188)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyBulletDefaultOld();

		// Token: 0x060003DB RID: 987
		[TypeLibFunc(64)]
		[DispId(189)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyNumberDefaultOld();

		// Token: 0x060003DC RID: 988
		[TypeLibFunc(64)]
		[DispId(190)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyOutlineNumberDefaultOld();

		// Token: 0x060003DD RID: 989
		[DispId(191)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplateOld([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyTo);

		// Token: 0x060003DE RID: 990
		[DispId(210)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListOutdent();

		// Token: 0x060003DF RID: 991
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ListIndent();

		// Token: 0x060003E0 RID: 992
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyBulletDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x060003E1 RID: 993
		[DispId(213)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyNumberDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x060003E2 RID: 994
		[DispId(214)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyOutlineNumberDefault([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);

		// Token: 0x060003E3 RID: 995
		[DispId(215)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyListTemplate([MarshalAs(UnmanagedType.Interface)] [In] ListTemplate ListTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ContinuePreviousList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ApplyTo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DefaultListBehavior);
	}
}
