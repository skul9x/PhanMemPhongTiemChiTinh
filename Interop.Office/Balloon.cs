using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200006D RID: 109
	[TypeLibType(4288)]
	[Guid("000C0324-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Balloon : _IMsoDispObj
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x060003DB RID: 987
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x060003DC RID: 988
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x060003DD RID: 989
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060003DE RID: 990
		[DispId(1610809345)]
		object Checkboxes { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060003DF RID: 991
		[DispId(1610809346)]
		object Labels { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x060003E1 RID: 993
		// (set) Token: 0x060003E0 RID: 992
		[DispId(1610809347)]
		MsoBalloonType BalloonType { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x060003E3 RID: 995
		// (set) Token: 0x060003E2 RID: 994
		[DispId(1610809349)]
		MsoIconType Icon { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x060003E5 RID: 997
		// (set) Token: 0x060003E4 RID: 996
		[DispId(1610809351)]
		string Heading { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060003E7 RID: 999
		// (set) Token: 0x060003E6 RID: 998
		[DispId(1610809353)]
		string Text { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060003E9 RID: 1001
		// (set) Token: 0x060003E8 RID: 1000
		[DispId(1610809355)]
		MsoModeType Mode { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060003EB RID: 1003
		// (set) Token: 0x060003EA RID: 1002
		[DispId(1610809357)]
		MsoAnimationType Animation { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060003ED RID: 1005
		// (set) Token: 0x060003EC RID: 1004
		[DispId(1610809359)]
		MsoButtonSetType Button { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060003EF RID: 1007
		// (set) Token: 0x060003EE RID: 1006
		[DispId(1610809361)]
		string Callback { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060003F1 RID: 1009
		// (set) Token: 0x060003F0 RID: 1008
		[DispId(1610809363)]
		int Private { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060003F2 RID: 1010
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAvoidRectangle([In] int Left, [In] int Top, [In] int Right, [In] int Bottom);

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060003F3 RID: 1011
		[DispId(1610809366)]
		string Name { [DispId(1610809366)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060003F4 RID: 1012
		[DispId(1610809367)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		MsoBalloonButtonType Show();

		// Token: 0x060003F5 RID: 1013
		[DispId(1610809368)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();
	}
}
