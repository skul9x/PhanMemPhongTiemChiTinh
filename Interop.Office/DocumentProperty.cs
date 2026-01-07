using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000075 RID: 117
	[TypeLibType(4096)]
	[DefaultMember("Value")]
	[Guid("2DF8D04E-5BFA-101B-BDE5-00AA0044DE52")]
	[ComImport]
	public interface DocumentProperty
	{
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000456 RID: 1110
		[DispId(1)]
		object Parent { [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000457 RID: 1111
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000458 RID: 1112
		// (set) Token: 0x06000459 RID: 1113
		[DispId(3)]
		string Name { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x0600045A RID: 1114
		// (set) Token: 0x0600045B RID: 1115
		[DispId(0)]
		[IndexerName("Value")]
		object Value { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600045C RID: 1116
		// (set) Token: 0x0600045D RID: 1117
		[DispId(5)]
		MsoDocProperties Type { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600045E RID: 1118
		// (set) Token: 0x0600045F RID: 1119
		[DispId(6)]
		bool LinkToContent { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000460 RID: 1120
		// (set) Token: 0x06000461 RID: 1121
		[DispId(7)]
		string LinkSource { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000462 RID: 1122
		[DispId(1610743820)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000463 RID: 1123
		[DispId(1610743821)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
