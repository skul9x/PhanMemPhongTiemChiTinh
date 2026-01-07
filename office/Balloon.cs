using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006D RID: 109
	[Guid("000C0324-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Balloon : _IMsoDispObj
	{
		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000405 RID: 1029
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000406 RID: 1030
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000407 RID: 1031
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000408 RID: 1032
		[DispId(1610809345)]
		object Checkboxes { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000409 RID: 1033
		[DispId(1610809346)]
		object Labels { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600040B RID: 1035
		// (set) Token: 0x0600040A RID: 1034
		[DispId(1610809347)]
		MsoBalloonType BalloonType { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600040D RID: 1037
		// (set) Token: 0x0600040C RID: 1036
		[DispId(1610809349)]
		MsoIconType Icon { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600040F RID: 1039
		// (set) Token: 0x0600040E RID: 1038
		[DispId(1610809351)]
		string Heading { [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809351)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000411 RID: 1041
		// (set) Token: 0x06000410 RID: 1040
		[DispId(1610809353)]
		string Text { [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809353)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000413 RID: 1043
		// (set) Token: 0x06000412 RID: 1042
		[DispId(1610809355)]
		MsoModeType Mode { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000415 RID: 1045
		// (set) Token: 0x06000414 RID: 1044
		[DispId(1610809357)]
		MsoAnimationType Animation { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000417 RID: 1047
		// (set) Token: 0x06000416 RID: 1046
		[DispId(1610809359)]
		MsoButtonSetType Button { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000419 RID: 1049
		// (set) Token: 0x06000418 RID: 1048
		[DispId(1610809361)]
		string Callback { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600041B RID: 1051
		// (set) Token: 0x0600041A RID: 1050
		[DispId(1610809363)]
		int Private { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600041C RID: 1052
		[DispId(1610809365)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAvoidRectangle([In] int Left, [In] int Top, [In] int Right, [In] int Bottom);

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600041D RID: 1053
		[DispId(1610809366)]
		string Name { [DispId(1610809366)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600041E RID: 1054
		[DispId(1610809367)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		MsoBalloonButtonType Show();

		// Token: 0x0600041F RID: 1055
		[DispId(1610809368)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close();
	}
}
