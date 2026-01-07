using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000168 RID: 360
	[Guid("000209B7-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Options
	{
		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06000F34 RID: 3892
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06000F35 RID: 3893
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06000F36 RID: 3894
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06000F37 RID: 3895
		// (set) Token: 0x06000F38 RID: 3896
		[DispId(1)]
		bool AllowAccentedUppercase { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06000F39 RID: 3897
		// (set) Token: 0x06000F3A RID: 3898
		[DispId(17)]
		bool WPHelp { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06000F3B RID: 3899
		// (set) Token: 0x06000F3C RID: 3900
		[DispId(18)]
		bool WPDocNavKeys { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06000F3D RID: 3901
		// (set) Token: 0x06000F3E RID: 3902
		[DispId(19)]
		bool Pagination { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06000F3F RID: 3903
		// (set) Token: 0x06000F40 RID: 3904
		[DispId(20)]
		bool BlueScreen { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06000F41 RID: 3905
		// (set) Token: 0x06000F42 RID: 3906
		[DispId(21)]
		bool EnableSound { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06000F43 RID: 3907
		// (set) Token: 0x06000F44 RID: 3908
		[DispId(22)]
		bool ConfirmConversions { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06000F45 RID: 3909
		// (set) Token: 0x06000F46 RID: 3910
		[DispId(23)]
		bool UpdateLinksAtOpen { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06000F47 RID: 3911
		// (set) Token: 0x06000F48 RID: 3912
		[DispId(24)]
		bool SendMailAttach { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06000F49 RID: 3913
		// (set) Token: 0x06000F4A RID: 3914
		[DispId(26)]
		WdMeasurementUnits MeasurementUnit { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06000F4B RID: 3915
		// (set) Token: 0x06000F4C RID: 3916
		[DispId(27)]
		int ButtonFieldClicks { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06000F4D RID: 3917
		// (set) Token: 0x06000F4E RID: 3918
		[DispId(28)]
		bool ShortMenuNames { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06000F4F RID: 3919
		// (set) Token: 0x06000F50 RID: 3920
		[DispId(29)]
		bool RTFInClipboard { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06000F51 RID: 3921
		// (set) Token: 0x06000F52 RID: 3922
		[DispId(30)]
		bool UpdateFieldsAtPrint { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06000F53 RID: 3923
		// (set) Token: 0x06000F54 RID: 3924
		[DispId(31)]
		bool PrintProperties { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06000F55 RID: 3925
		// (set) Token: 0x06000F56 RID: 3926
		[DispId(32)]
		bool PrintFieldCodes { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06000F57 RID: 3927
		// (set) Token: 0x06000F58 RID: 3928
		[DispId(33)]
		bool PrintComments { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06000F59 RID: 3929
		// (set) Token: 0x06000F5A RID: 3930
		[DispId(34)]
		bool PrintHiddenText { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06000F5B RID: 3931
		[DispId(35)]
		bool EnvelopeFeederInstalled { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06000F5C RID: 3932
		// (set) Token: 0x06000F5D RID: 3933
		[DispId(36)]
		bool UpdateLinksAtPrint { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06000F5E RID: 3934
		// (set) Token: 0x06000F5F RID: 3935
		[DispId(37)]
		bool PrintBackground { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06000F60 RID: 3936
		// (set) Token: 0x06000F61 RID: 3937
		[DispId(38)]
		bool PrintDrawingObjects { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x06000F62 RID: 3938
		// (set) Token: 0x06000F63 RID: 3939
		[DispId(39)]
		string DefaultTray { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06000F64 RID: 3940
		// (set) Token: 0x06000F65 RID: 3941
		[DispId(40)]
		int DefaultTrayID { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06000F66 RID: 3942
		// (set) Token: 0x06000F67 RID: 3943
		[DispId(41)]
		bool CreateBackup { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06000F68 RID: 3944
		// (set) Token: 0x06000F69 RID: 3945
		[DispId(42)]
		bool AllowFastSave { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06000F6A RID: 3946
		// (set) Token: 0x06000F6B RID: 3947
		[DispId(43)]
		bool SavePropertiesPrompt { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06000F6C RID: 3948
		// (set) Token: 0x06000F6D RID: 3949
		[DispId(44)]
		bool SaveNormalPrompt { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06000F6E RID: 3950
		// (set) Token: 0x06000F6F RID: 3951
		[DispId(45)]
		int SaveInterval { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06000F70 RID: 3952
		// (set) Token: 0x06000F71 RID: 3953
		[DispId(46)]
		bool BackgroundSave { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06000F72 RID: 3954
		// (set) Token: 0x06000F73 RID: 3955
		[DispId(57)]
		WdInsertedTextMark InsertedTextMark { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06000F74 RID: 3956
		// (set) Token: 0x06000F75 RID: 3957
		[DispId(58)]
		WdDeletedTextMark DeletedTextMark { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06000F76 RID: 3958
		// (set) Token: 0x06000F77 RID: 3959
		[DispId(59)]
		WdRevisedLinesMark RevisedLinesMark { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x06000F78 RID: 3960
		// (set) Token: 0x06000F79 RID: 3961
		[DispId(60)]
		WdColorIndex InsertedTextColor { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06000F7A RID: 3962
		// (set) Token: 0x06000F7B RID: 3963
		[DispId(61)]
		WdColorIndex DeletedTextColor { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x06000F7C RID: 3964
		// (set) Token: 0x06000F7D RID: 3965
		[DispId(62)]
		WdColorIndex RevisedLinesColor { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x06000F7E RID: 3966
		// (set) Token: 0x06000F7F RID: 3967
		[DispId(65)]
		string DefaultFilePath { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06000F80 RID: 3968
		// (set) Token: 0x06000F81 RID: 3969
		[DispId(66)]
		bool Overtype { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06000F82 RID: 3970
		// (set) Token: 0x06000F83 RID: 3971
		[DispId(67)]
		bool ReplaceSelection { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06000F84 RID: 3972
		// (set) Token: 0x06000F85 RID: 3973
		[DispId(68)]
		bool AllowDragAndDrop { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06000F86 RID: 3974
		// (set) Token: 0x06000F87 RID: 3975
		[DispId(69)]
		bool AutoWordSelection { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06000F88 RID: 3976
		// (set) Token: 0x06000F89 RID: 3977
		[DispId(70)]
		bool INSKeyForPaste { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06000F8A RID: 3978
		// (set) Token: 0x06000F8B RID: 3979
		[DispId(71)]
		bool SmartCutPaste { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06000F8C RID: 3980
		// (set) Token: 0x06000F8D RID: 3981
		[DispId(72)]
		bool TabIndentKey { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06000F8E RID: 3982
		// (set) Token: 0x06000F8F RID: 3983
		[DispId(73)]
		string PictureEditor { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06000F90 RID: 3984
		// (set) Token: 0x06000F91 RID: 3985
		[DispId(74)]
		bool AnimateScreenMovements { [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(74)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06000F92 RID: 3986
		// (set) Token: 0x06000F93 RID: 3987
		[DispId(75)]
		bool VirusProtection { [TypeLibFunc(64)] [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06000F94 RID: 3988
		// (set) Token: 0x06000F95 RID: 3989
		[DispId(76)]
		WdRevisedPropertiesMark RevisedPropertiesMark { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06000F96 RID: 3990
		// (set) Token: 0x06000F97 RID: 3991
		[DispId(77)]
		WdColorIndex RevisedPropertiesColor { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06000F98 RID: 3992
		// (set) Token: 0x06000F99 RID: 3993
		[DispId(79)]
		bool SnapToGrid { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06000F9A RID: 3994
		// (set) Token: 0x06000F9B RID: 3995
		[DispId(80)]
		bool SnapToShapes { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06000F9C RID: 3996
		// (set) Token: 0x06000F9D RID: 3997
		[DispId(81)]
		float GridDistanceHorizontal { [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(81)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06000F9E RID: 3998
		// (set) Token: 0x06000F9F RID: 3999
		[DispId(82)]
		float GridDistanceVertical { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06000FA0 RID: 4000
		// (set) Token: 0x06000FA1 RID: 4001
		[DispId(83)]
		float GridOriginHorizontal { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06000FA2 RID: 4002
		// (set) Token: 0x06000FA3 RID: 4003
		[DispId(84)]
		float GridOriginVertical { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06000FA4 RID: 4004
		// (set) Token: 0x06000FA5 RID: 4005
		[DispId(86)]
		bool InlineConversion { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06000FA6 RID: 4006
		// (set) Token: 0x06000FA7 RID: 4007
		[DispId(87)]
		bool IMEAutomaticControl { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06000FA8 RID: 4008
		// (set) Token: 0x06000FA9 RID: 4009
		[DispId(250)]
		bool AutoFormatApplyHeadings { [DispId(250)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(250)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06000FAA RID: 4010
		// (set) Token: 0x06000FAB RID: 4011
		[DispId(251)]
		bool AutoFormatApplyLists { [DispId(251)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(251)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06000FAC RID: 4012
		// (set) Token: 0x06000FAD RID: 4013
		[DispId(252)]
		bool AutoFormatApplyBulletedLists { [DispId(252)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(252)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06000FAE RID: 4014
		// (set) Token: 0x06000FAF RID: 4015
		[DispId(253)]
		bool AutoFormatApplyOtherParas { [DispId(253)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(253)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06000FB0 RID: 4016
		// (set) Token: 0x06000FB1 RID: 4017
		[DispId(254)]
		bool AutoFormatReplaceQuotes { [DispId(254)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(254)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06000FB2 RID: 4018
		// (set) Token: 0x06000FB3 RID: 4019
		[DispId(255)]
		bool AutoFormatReplaceSymbols { [DispId(255)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(255)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06000FB4 RID: 4020
		// (set) Token: 0x06000FB5 RID: 4021
		[DispId(256)]
		bool AutoFormatReplaceOrdinals { [DispId(256)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(256)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06000FB6 RID: 4022
		// (set) Token: 0x06000FB7 RID: 4023
		[DispId(257)]
		bool AutoFormatReplaceFractions { [DispId(257)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(257)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06000FB8 RID: 4024
		// (set) Token: 0x06000FB9 RID: 4025
		[DispId(258)]
		bool AutoFormatReplacePlainTextEmphasis { [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(258)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06000FBA RID: 4026
		// (set) Token: 0x06000FBB RID: 4027
		[DispId(259)]
		bool AutoFormatPreserveStyles { [DispId(259)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(259)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06000FBC RID: 4028
		// (set) Token: 0x06000FBD RID: 4029
		[DispId(260)]
		bool AutoFormatAsYouTypeApplyHeadings { [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(260)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06000FBE RID: 4030
		// (set) Token: 0x06000FBF RID: 4031
		[DispId(261)]
		bool AutoFormatAsYouTypeApplyBorders { [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(261)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06000FC0 RID: 4032
		// (set) Token: 0x06000FC1 RID: 4033
		[DispId(262)]
		bool AutoFormatAsYouTypeApplyBulletedLists { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06000FC2 RID: 4034
		// (set) Token: 0x06000FC3 RID: 4035
		[DispId(263)]
		bool AutoFormatAsYouTypeApplyNumberedLists { [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(263)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06000FC4 RID: 4036
		// (set) Token: 0x06000FC5 RID: 4037
		[DispId(264)]
		bool AutoFormatAsYouTypeReplaceQuotes { [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(264)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06000FC6 RID: 4038
		// (set) Token: 0x06000FC7 RID: 4039
		[DispId(265)]
		bool AutoFormatAsYouTypeReplaceSymbols { [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(265)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06000FC8 RID: 4040
		// (set) Token: 0x06000FC9 RID: 4041
		[DispId(266)]
		bool AutoFormatAsYouTypeReplaceOrdinals { [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(266)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06000FCA RID: 4042
		// (set) Token: 0x06000FCB RID: 4043
		[DispId(267)]
		bool AutoFormatAsYouTypeReplaceFractions { [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(267)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06000FCC RID: 4044
		// (set) Token: 0x06000FCD RID: 4045
		[DispId(268)]
		bool AutoFormatAsYouTypeReplacePlainTextEmphasis { [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(268)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06000FCE RID: 4046
		// (set) Token: 0x06000FCF RID: 4047
		[DispId(269)]
		bool AutoFormatAsYouTypeFormatListItemBeginning { [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06000FD0 RID: 4048
		// (set) Token: 0x06000FD1 RID: 4049
		[DispId(270)]
		bool AutoFormatAsYouTypeDefineStyles { [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(270)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06000FD2 RID: 4050
		// (set) Token: 0x06000FD3 RID: 4051
		[DispId(271)]
		bool AutoFormatPlainTextWordMail { [DispId(271)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(271)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06000FD4 RID: 4052
		// (set) Token: 0x06000FD5 RID: 4053
		[DispId(272)]
		bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(272)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06000FD6 RID: 4054
		// (set) Token: 0x06000FD7 RID: 4055
		[DispId(273)]
		bool AutoFormatReplaceHyperlinks { [DispId(273)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(273)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06000FD8 RID: 4056
		// (set) Token: 0x06000FD9 RID: 4057
		[DispId(274)]
		WdColorIndex DefaultHighlightColorIndex { [DispId(274)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(274)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06000FDA RID: 4058
		// (set) Token: 0x06000FDB RID: 4059
		[DispId(275)]
		WdLineStyle DefaultBorderLineStyle { [DispId(275)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(275)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06000FDC RID: 4060
		// (set) Token: 0x06000FDD RID: 4061
		[DispId(276)]
		bool CheckSpellingAsYouType { [DispId(276)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(276)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06000FDE RID: 4062
		// (set) Token: 0x06000FDF RID: 4063
		[DispId(277)]
		bool CheckGrammarAsYouType { [DispId(277)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(277)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06000FE0 RID: 4064
		// (set) Token: 0x06000FE1 RID: 4065
		[DispId(278)]
		bool IgnoreInternetAndFileAddresses { [DispId(278)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(278)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06000FE2 RID: 4066
		// (set) Token: 0x06000FE3 RID: 4067
		[DispId(279)]
		bool ShowReadabilityStatistics { [DispId(279)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(279)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06000FE4 RID: 4068
		// (set) Token: 0x06000FE5 RID: 4069
		[DispId(280)]
		bool IgnoreUppercase { [DispId(280)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(280)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06000FE6 RID: 4070
		// (set) Token: 0x06000FE7 RID: 4071
		[DispId(281)]
		bool IgnoreMixedDigits { [DispId(281)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(281)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06000FE8 RID: 4072
		// (set) Token: 0x06000FE9 RID: 4073
		[DispId(282)]
		bool SuggestFromMainDictionaryOnly { [DispId(282)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(282)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06000FEA RID: 4074
		// (set) Token: 0x06000FEB RID: 4075
		[DispId(283)]
		bool SuggestSpellingCorrections { [DispId(283)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(283)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06000FEC RID: 4076
		// (set) Token: 0x06000FED RID: 4077
		[DispId(284)]
		WdLineWidth DefaultBorderLineWidth { [DispId(284)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(284)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06000FEE RID: 4078
		// (set) Token: 0x06000FEF RID: 4079
		[DispId(285)]
		bool CheckGrammarWithSpelling { [DispId(285)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(285)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06000FF0 RID: 4080
		// (set) Token: 0x06000FF1 RID: 4081
		[DispId(286)]
		WdOpenFormat DefaultOpenFormat { [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06000FF2 RID: 4082
		// (set) Token: 0x06000FF3 RID: 4083
		[DispId(287)]
		bool PrintDraft { [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(287)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06000FF4 RID: 4084
		// (set) Token: 0x06000FF5 RID: 4085
		[DispId(288)]
		bool PrintReverse { [DispId(288)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(288)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06000FF6 RID: 4086
		// (set) Token: 0x06000FF7 RID: 4087
		[DispId(289)]
		bool MapPaperSize { [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06000FF8 RID: 4088
		// (set) Token: 0x06000FF9 RID: 4089
		[DispId(290)]
		bool AutoFormatAsYouTypeApplyTables { [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(290)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06000FFA RID: 4090
		// (set) Token: 0x06000FFB RID: 4091
		[DispId(291)]
		bool AutoFormatApplyFirstIndents { [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06000FFC RID: 4092
		// (set) Token: 0x06000FFD RID: 4093
		[DispId(294)]
		bool AutoFormatMatchParentheses { [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06000FFE RID: 4094
		// (set) Token: 0x06000FFF RID: 4095
		[DispId(295)]
		bool AutoFormatReplaceFarEastDashes { [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001000 RID: 4096
		// (set) Token: 0x06001001 RID: 4097
		[DispId(296)]
		bool AutoFormatDeleteAutoSpaces { [DispId(296)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(296)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001002 RID: 4098
		// (set) Token: 0x06001003 RID: 4099
		[DispId(297)]
		bool AutoFormatAsYouTypeApplyFirstIndents { [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(297)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001004 RID: 4100
		// (set) Token: 0x06001005 RID: 4101
		[DispId(298)]
		bool AutoFormatAsYouTypeApplyDates { [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001006 RID: 4102
		// (set) Token: 0x06001007 RID: 4103
		[DispId(299)]
		bool AutoFormatAsYouTypeApplyClosings { [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001008 RID: 4104
		// (set) Token: 0x06001009 RID: 4105
		[DispId(300)]
		bool AutoFormatAsYouTypeMatchParentheses { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x0600100A RID: 4106
		// (set) Token: 0x0600100B RID: 4107
		[DispId(301)]
		bool AutoFormatAsYouTypeReplaceFarEastDashes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x0600100C RID: 4108
		// (set) Token: 0x0600100D RID: 4109
		[DispId(302)]
		bool AutoFormatAsYouTypeDeleteAutoSpaces { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x0600100E RID: 4110
		// (set) Token: 0x0600100F RID: 4111
		[DispId(303)]
		bool AutoFormatAsYouTypeInsertClosings { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001010 RID: 4112
		// (set) Token: 0x06001011 RID: 4113
		[DispId(304)]
		bool AutoFormatAsYouTypeAutoLetterWizard { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001012 RID: 4114
		// (set) Token: 0x06001013 RID: 4115
		[DispId(305)]
		bool AutoFormatAsYouTypeInsertOvers { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001014 RID: 4116
		// (set) Token: 0x06001015 RID: 4117
		[DispId(306)]
		bool DisplayGridLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001016 RID: 4118
		// (set) Token: 0x06001017 RID: 4119
		[DispId(309)]
		bool MatchFuzzyCase { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001018 RID: 4120
		// (set) Token: 0x06001019 RID: 4121
		[DispId(310)]
		bool MatchFuzzyByte { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x0600101A RID: 4122
		// (set) Token: 0x0600101B RID: 4123
		[DispId(311)]
		bool MatchFuzzyHiragana { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x0600101C RID: 4124
		// (set) Token: 0x0600101D RID: 4125
		[DispId(312)]
		bool MatchFuzzySmallKana { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x0600101E RID: 4126
		// (set) Token: 0x0600101F RID: 4127
		[DispId(313)]
		bool MatchFuzzyDash { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001020 RID: 4128
		// (set) Token: 0x06001021 RID: 4129
		[DispId(314)]
		bool MatchFuzzyIterationMark { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001022 RID: 4130
		// (set) Token: 0x06001023 RID: 4131
		[DispId(315)]
		bool MatchFuzzyKanji { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001024 RID: 4132
		// (set) Token: 0x06001025 RID: 4133
		[DispId(316)]
		bool MatchFuzzyOldKana { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001026 RID: 4134
		// (set) Token: 0x06001027 RID: 4135
		[DispId(317)]
		bool MatchFuzzyProlongedSoundMark { [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(317)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001028 RID: 4136
		// (set) Token: 0x06001029 RID: 4137
		[DispId(318)]
		bool MatchFuzzyDZ { [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(318)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x0600102A RID: 4138
		// (set) Token: 0x0600102B RID: 4139
		[DispId(319)]
		bool MatchFuzzyBV { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x0600102C RID: 4140
		// (set) Token: 0x0600102D RID: 4141
		[DispId(320)]
		bool MatchFuzzyTC { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x0600102E RID: 4142
		// (set) Token: 0x0600102F RID: 4143
		[DispId(321)]
		bool MatchFuzzyHF { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001030 RID: 4144
		// (set) Token: 0x06001031 RID: 4145
		[DispId(322)]
		bool MatchFuzzyZJ { [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001032 RID: 4146
		// (set) Token: 0x06001033 RID: 4147
		[DispId(323)]
		bool MatchFuzzyAY { [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001034 RID: 4148
		// (set) Token: 0x06001035 RID: 4149
		[DispId(324)]
		bool MatchFuzzyKiKu { [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001036 RID: 4150
		// (set) Token: 0x06001037 RID: 4151
		[DispId(325)]
		bool MatchFuzzyPunctuation { [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(325)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001038 RID: 4152
		// (set) Token: 0x06001039 RID: 4153
		[DispId(326)]
		bool MatchFuzzySpace { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x0600103A RID: 4154
		// (set) Token: 0x0600103B RID: 4155
		[DispId(327)]
		bool ApplyFarEastFontsToAscii { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x0600103C RID: 4156
		// (set) Token: 0x0600103D RID: 4157
		[DispId(328)]
		bool ConvertHighAnsiToFarEast { [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x0600103E RID: 4158
		// (set) Token: 0x0600103F RID: 4159
		[DispId(330)]
		bool PrintOddPagesInAscendingOrder { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06001040 RID: 4160
		// (set) Token: 0x06001041 RID: 4161
		[DispId(331)]
		bool PrintEvenPagesInAscendingOrder { [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06001042 RID: 4162
		// (set) Token: 0x06001043 RID: 4163
		[DispId(337)]
		WdColorIndex DefaultBorderColorIndex { [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06001044 RID: 4164
		// (set) Token: 0x06001045 RID: 4165
		[DispId(338)]
		bool EnableMisusedWordsDictionary { [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001046 RID: 4166
		// (set) Token: 0x06001047 RID: 4167
		[DispId(339)]
		bool AllowCombinedAuxiliaryForms { [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001048 RID: 4168
		// (set) Token: 0x06001049 RID: 4169
		[DispId(340)]
		bool HangulHanjaFastConversion { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x0600104A RID: 4170
		// (set) Token: 0x0600104B RID: 4171
		[DispId(341)]
		bool CheckHangulEndings { [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(341)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x0600104C RID: 4172
		// (set) Token: 0x0600104D RID: 4173
		[DispId(342)]
		bool EnableHangulHanjaRecentOrdering { [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x0600104E RID: 4174
		// (set) Token: 0x0600104F RID: 4175
		[DispId(343)]
		WdMultipleWordConversionsMode MultipleWordConversionsMode { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001050 RID: 4176
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetWPHelpOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CommandKeyHelp, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DocNavigationKeys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MouseSimulation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DemoGuidance, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DemoSpeed, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HelpType);

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001051 RID: 4177
		// (set) Token: 0x06001052 RID: 4178
		[DispId(344)]
		WdColor DefaultBorderColor { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001053 RID: 4179
		// (set) Token: 0x06001054 RID: 4180
		[DispId(345)]
		bool AllowPixelUnits { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001055 RID: 4181
		// (set) Token: 0x06001056 RID: 4182
		[DispId(346)]
		bool UseCharacterUnit { [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001057 RID: 4183
		// (set) Token: 0x06001058 RID: 4184
		[DispId(347)]
		bool AllowCompoundNounProcessing { [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001059 RID: 4185
		// (set) Token: 0x0600105A RID: 4186
		[DispId(399)]
		bool AutoKeyboardSwitching { [DispId(399)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(399)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x0600105B RID: 4187
		// (set) Token: 0x0600105C RID: 4188
		[DispId(400)]
		WdDocumentViewDirection DocumentViewDirection { [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(400)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x0600105D RID: 4189
		// (set) Token: 0x0600105E RID: 4190
		[DispId(401)]
		WdArabicNumeral ArabicNumeral { [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x0600105F RID: 4191
		// (set) Token: 0x06001060 RID: 4192
		[DispId(402)]
		WdMonthNames MonthNames { [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(402)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001061 RID: 4193
		// (set) Token: 0x06001062 RID: 4194
		[DispId(403)]
		WdCursorMovement CursorMovement { [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001063 RID: 4195
		// (set) Token: 0x06001064 RID: 4196
		[DispId(404)]
		WdVisualSelection VisualSelection { [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001065 RID: 4197
		// (set) Token: 0x06001066 RID: 4198
		[DispId(405)]
		bool ShowDiacritics { [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001067 RID: 4199
		// (set) Token: 0x06001068 RID: 4200
		[DispId(406)]
		bool ShowControlCharacters { [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001069 RID: 4201
		// (set) Token: 0x0600106A RID: 4202
		[DispId(407)]
		bool AddControlCharacters { [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600106B RID: 4203
		// (set) Token: 0x0600106C RID: 4204
		[DispId(408)]
		bool AddBiDirectionalMarksWhenSavingTextFile { [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x0600106D RID: 4205
		// (set) Token: 0x0600106E RID: 4206
		[DispId(409)]
		bool StrictInitialAlefHamza { [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(409)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x0600106F RID: 4207
		// (set) Token: 0x06001070 RID: 4208
		[DispId(410)]
		bool StrictFinalYaa { [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(410)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001071 RID: 4209
		// (set) Token: 0x06001072 RID: 4210
		[DispId(411)]
		WdHebSpellStart HebrewMode { [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(411)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001073 RID: 4211
		// (set) Token: 0x06001074 RID: 4212
		[DispId(412)]
		WdAraSpeller ArabicMode { [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(412)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001075 RID: 4213
		// (set) Token: 0x06001076 RID: 4214
		[DispId(413)]
		bool AllowClickAndTypeMouse { [DispId(413)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(413)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001077 RID: 4215
		// (set) Token: 0x06001078 RID: 4216
		[DispId(415)]
		bool UseGermanSpellingReform { [DispId(415)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(415)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001079 RID: 4217
		// (set) Token: 0x0600107A RID: 4218
		[DispId(418)]
		WdHighAnsiText InterpretHighAnsi { [DispId(418)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(418)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x0600107B RID: 4219
		// (set) Token: 0x0600107C RID: 4220
		[DispId(419)]
		bool AddHebDoubleQuote { [DispId(419)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(419)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x0600107D RID: 4221
		// (set) Token: 0x0600107E RID: 4222
		[DispId(420)]
		bool UseDiffDiacColor { [DispId(420)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(420)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x0600107F RID: 4223
		// (set) Token: 0x06001080 RID: 4224
		[DispId(421)]
		WdColor DiacriticColorVal { [DispId(421)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(421)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001081 RID: 4225
		// (set) Token: 0x06001082 RID: 4226
		[DispId(423)]
		bool OptimizeForWord97byDefault { [DispId(423)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(423)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
