using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000074 RID: 116
	[Guid("000C0322-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface Assistant : _IMsoDispObj
	{
		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600044D RID: 1101
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600044E RID: 1102
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600044F RID: 1103
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000450 RID: 1104
		[DispId(1610809345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([In] int xLeft, [In] int yTop);

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000452 RID: 1106
		// (set) Token: 0x06000451 RID: 1105
		[DispId(1610809346)]
		int Top { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000454 RID: 1108
		// (set) Token: 0x06000453 RID: 1107
		[DispId(1610809348)]
		int Left { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000455 RID: 1109
		[DispId(1610809350)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help();

		// Token: 0x06000456 RID: 1110
		[DispId(1610809351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int StartWizard([In] bool On, [MarshalAs(UnmanagedType.BStr)] [In] string Callback, [In] int PrivateX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomTeaser, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right);

		// Token: 0x06000457 RID: 1111
		[DispId(1610809352)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EndWizard([In] int WizardID, [In] bool varfSuccess, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation);

		// Token: 0x06000458 RID: 1112
		[DispId(1610809353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateWizard([In] int WizardID, [In] MsoWizardActType act, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Animation);

		// Token: 0x06000459 RID: 1113
		[DispId(1610809354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetTips();

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600045A RID: 1114
		[DispId(1610809355)]
		Balloon NewBalloon { [DispId(1610809355)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600045B RID: 1115
		[DispId(1610809356)]
		MsoBalloonErrorType BalloonError { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600045C RID: 1116
		// (set) Token: 0x0600045D RID: 1117
		[DispId(1610809357)]
		bool Visible { [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x0600045E RID: 1118
		// (set) Token: 0x0600045F RID: 1119
		[DispId(1610809359)]
		MsoAnimationType Animation { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000460 RID: 1120
		// (set) Token: 0x06000461 RID: 1121
		[DispId(1610809361)]
		bool Reduced { [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809361)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000463 RID: 1123
		// (set) Token: 0x06000462 RID: 1122
		[DispId(1610809363)]
		bool AssistWithHelp { [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809363)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000465 RID: 1125
		// (set) Token: 0x06000464 RID: 1124
		[DispId(1610809365)]
		bool AssistWithWizards { [DispId(1610809365)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809365)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000467 RID: 1127
		// (set) Token: 0x06000466 RID: 1126
		[DispId(1610809367)]
		bool AssistWithAlerts { [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809367)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000469 RID: 1129
		// (set) Token: 0x06000468 RID: 1128
		[DispId(1610809369)]
		bool MoveWhenInTheWay { [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600046B RID: 1131
		// (set) Token: 0x0600046A RID: 1130
		[DispId(1610809371)]
		bool Sounds { [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809371)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600046D RID: 1133
		// (set) Token: 0x0600046C RID: 1132
		[DispId(1610809373)]
		bool FeatureTips { [DispId(1610809373)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809373)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600046F RID: 1135
		// (set) Token: 0x0600046E RID: 1134
		[DispId(1610809375)]
		bool MouseTips { [DispId(1610809375)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809375)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000471 RID: 1137
		// (set) Token: 0x06000470 RID: 1136
		[DispId(1610809377)]
		bool KeyboardShortcutTips { [DispId(1610809377)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809377)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000473 RID: 1139
		// (set) Token: 0x06000472 RID: 1138
		[DispId(1610809379)]
		bool HighPriorityTips { [DispId(1610809379)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809379)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000475 RID: 1141
		// (set) Token: 0x06000474 RID: 1140
		[DispId(1610809381)]
		bool TipOfDay { [DispId(1610809381)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809381)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000477 RID: 1143
		// (set) Token: 0x06000476 RID: 1142
		[DispId(1610809383)]
		bool GuessHelp { [DispId(1610809383)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809383)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000479 RID: 1145
		// (set) Token: 0x06000478 RID: 1144
		[DispId(1610809385)]
		bool SearchWhenProgramming { [DispId(1610809385)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809385)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600047A RID: 1146
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600047B RID: 1147
		// (set) Token: 0x0600047C RID: 1148
		[DispId(1610809388)]
		string FileName { [DispId(1610809388)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809388)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x0600047D RID: 1149
		[DispId(1610809390)]
		string Name { [DispId(1610809390)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600047E RID: 1150
		// (set) Token: 0x0600047F RID: 1151
		[DispId(1610809391)]
		bool On { [DispId(1610809391)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809391)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000480 RID: 1152
		[DispId(1610809393)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DoAlert([MarshalAs(UnmanagedType.BStr)] [In] string bstrAlertTitle, [MarshalAs(UnmanagedType.BStr)] [In] string bstrAlertText, [In] MsoAlertButtonType alb, [In] MsoAlertIconType alc, [In] MsoAlertDefaultType ald, [In] MsoAlertCancelType alq, [In] bool varfSysAlert);
	}
}
