using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000074 RID: 116
	[DefaultMember("Item")]
	[Guid("000C0322-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Assistant : _IMsoDispObj
	{
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000423 RID: 1059
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000424 RID: 1060
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000425 RID: 1061
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000426 RID: 1062
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] int xLeft, [In] int yTop);

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000428 RID: 1064
		// (set) Token: 0x06000427 RID: 1063
		[DispId(1610809346)]
		int Top { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600042A RID: 1066
		// (set) Token: 0x06000429 RID: 1065
		[DispId(1610809348)]
		int Left { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600042B RID: 1067
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x0600042C RID: 1068
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartWizard([In] bool On, [MarshalAs(UnmanagedType.BStr)] [In] string Callback, [In] int PrivateX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomTeaser, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right);

		// Token: 0x0600042D RID: 1069
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndWizard([In] int WizardID, [In] bool varfSuccess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation);

		// Token: 0x0600042E RID: 1070
		[DispId(1610809353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateWizard([In] int WizardID, [In] MsoWizardActType act, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation);

		// Token: 0x0600042F RID: 1071
		[DispId(1610809354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTips();

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000430 RID: 1072
		[DispId(1610809355)]
		Balloon NewBalloon { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000431 RID: 1073
		[DispId(1610809356)]
		MsoBalloonErrorType BalloonError { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000432 RID: 1074
		// (set) Token: 0x06000433 RID: 1075
		[DispId(1610809357)]
		bool Visible { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000434 RID: 1076
		// (set) Token: 0x06000435 RID: 1077
		[DispId(1610809359)]
		MsoAnimationType Animation { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000436 RID: 1078
		// (set) Token: 0x06000437 RID: 1079
		[DispId(1610809361)]
		bool Reduced { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000439 RID: 1081
		// (set) Token: 0x06000438 RID: 1080
		[DispId(1610809363)]
		bool AssistWithHelp { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600043B RID: 1083
		// (set) Token: 0x0600043A RID: 1082
		[DispId(1610809365)]
		bool AssistWithWizards { [DispId(1610809365)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809365)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600043D RID: 1085
		// (set) Token: 0x0600043C RID: 1084
		[DispId(1610809367)]
		bool AssistWithAlerts { [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600043F RID: 1087
		// (set) Token: 0x0600043E RID: 1086
		[DispId(1610809369)]
		bool MoveWhenInTheWay { [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000441 RID: 1089
		// (set) Token: 0x06000440 RID: 1088
		[DispId(1610809371)]
		bool Sounds { [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000443 RID: 1091
		// (set) Token: 0x06000442 RID: 1090
		[DispId(1610809373)]
		bool FeatureTips { [DispId(1610809373)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809373)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000445 RID: 1093
		// (set) Token: 0x06000444 RID: 1092
		[DispId(1610809375)]
		bool MouseTips { [DispId(1610809375)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809375)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000447 RID: 1095
		// (set) Token: 0x06000446 RID: 1094
		[DispId(1610809377)]
		bool KeyboardShortcutTips { [DispId(1610809377)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809377)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000449 RID: 1097
		// (set) Token: 0x06000448 RID: 1096
		[DispId(1610809379)]
		bool HighPriorityTips { [DispId(1610809379)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809379)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600044B RID: 1099
		// (set) Token: 0x0600044A RID: 1098
		[DispId(1610809381)]
		bool TipOfDay { [DispId(1610809381)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809381)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600044D RID: 1101
		// (set) Token: 0x0600044C RID: 1100
		[DispId(1610809383)]
		bool GuessHelp { [DispId(1610809383)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809383)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600044F RID: 1103
		// (set) Token: 0x0600044E RID: 1102
		[DispId(1610809385)]
		bool SearchWhenProgramming { [DispId(1610809385)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809385)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000450 RID: 1104
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000451 RID: 1105
		// (set) Token: 0x06000452 RID: 1106
		[DispId(1610809388)]
		string FileName { [DispId(1610809388)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809388)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000453 RID: 1107
		[DispId(1610809390)]
		string Name { [DispId(1610809390)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000454 RID: 1108
		// (set) Token: 0x06000455 RID: 1109
		[DispId(1610809391)]
		bool On { [DispId(1610809391)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809391)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
