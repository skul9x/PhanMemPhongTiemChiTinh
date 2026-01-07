using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;
using VBIDE;

namespace Word
{
	// Token: 0x020000C3 RID: 195
	[Guid("000209B9-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _Global
	{
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000BD RID: 189
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000BE RID: 190
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000BF RID: 191
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000C0 RID: 192
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000C1 RID: 193
		[DispId(1)]
		Documents Documents { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000C2 RID: 194
		[DispId(2)]
		Windows Windows { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000C3 RID: 195
		[DispId(3)]
		Document ActiveDocument { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000C4 RID: 196
		[DispId(4)]
		Window ActiveWindow { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000C5 RID: 197
		[DispId(5)]
		Selection Selection { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000C6 RID: 198
		[DispId(6)]
		object WordBasic { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000C7 RID: 199
		// (set) Token: 0x060000C8 RID: 200
		[DispId(27)]
		bool PrintPreview { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000C9 RID: 201
		[DispId(7)]
		RecentFiles RecentFiles { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000CA RID: 202
		[DispId(8)]
		Template NormalTemplate { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000CB RID: 203
		[DispId(9)]
		System System { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000CC RID: 204
		[DispId(10)]
		AutoCorrect AutoCorrect { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000CD RID: 205
		[DispId(11)]
		FontNames FontNames { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000CE RID: 206
		[DispId(12)]
		FontNames LandscapeFontNames { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000CF RID: 207
		[DispId(13)]
		FontNames PortraitFontNames { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000D0 RID: 208
		[DispId(14)]
		Languages Languages { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000D1 RID: 209
		[DispId(15)]
		Assistant Assistant { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000D2 RID: 210
		[DispId(17)]
		FileConverters FileConverters { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000D3 RID: 211
		[DispId(19)]
		Dialogs Dialogs { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000D4 RID: 212
		[DispId(20)]
		CaptionLabels CaptionLabels { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000D5 RID: 213
		[DispId(21)]
		AutoCaptions AutoCaptions { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000D6 RID: 214
		[DispId(22)]
		AddIns AddIns { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000D7 RID: 215
		[DispId(28)]
		Tasks Tasks { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000D8 RID: 216
		[DispId(55)]
		object MacroContainer { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000D9 RID: 217
		[DispId(57)]
		CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000DA RID: 218
		[DispId(59)]
		SynonymInfo SynonymInfo { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000DB RID: 219
		[DispId(61)]
		VBE VBE { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000DC RID: 220
		[DispId(65)]
		ListGalleries ListGalleries { [DispId(65)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060000DD RID: 221
		// (set) Token: 0x060000DE RID: 222
		[DispId(66)]
		string ActivePrinter { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060000DF RID: 223
		[DispId(67)]
		Templates Templates { [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060000E0 RID: 224
		// (set) Token: 0x060000E1 RID: 225
		[DispId(68)]
		object CustomizationContext { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060000E2 RID: 226
		[DispId(69)]
		KeyBindings KeyBindings { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060000E3 RID: 227
		[DispId(70)]
		KeysBoundTo KeysBoundTo { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060000E4 RID: 228
		[DispId(71)]
		KeyBinding FindKey { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060000E5 RID: 229
		[DispId(93)]
		Options Options { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000E6 RID: 230
		[DispId(95)]
		Dictionaries CustomDictionaries { [DispId(95)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000087 RID: 135
		// (set) Token: 0x060000E7 RID: 231
		[DispId(97)]
		string StatusBar { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060000E8 RID: 232
		// (set) Token: 0x060000E9 RID: 233
		[DispId(104)]
		bool ShowVisualBasicEditor { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060000EA RID: 234
		[DispId(109)]
		bool IsObjectValid { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060000EB RID: 235
		[DispId(110)]
		HangulHanjaConversionDictionaries HangulHanjaDictionaries { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060000EC RID: 236
		[DispId(305)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Repeat([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060000ED RID: 237
		[DispId(310)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Command);

		// Token: 0x060000EE RID: 238
		[DispId(311)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x060000EF RID: 239
		[DispId(312)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item, [MarshalAs(UnmanagedType.BStr)] [In] string Data);

		// Token: 0x060000F0 RID: 240
		[DispId(313)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x060000F1 RID: 241
		[DispId(314)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDETerminate([In] int Channel);

		// Token: 0x060000F2 RID: 242
		[DispId(315)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DDETerminateAll();

		// Token: 0x060000F3 RID: 243
		[DispId(316)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int BuildKeyCode([In] WdKey Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Arg4);

		// Token: 0x060000F4 RID: 244
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string KeyString([In] int KeyCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object KeyCode2);

		// Token: 0x060000F5 RID: 245
		[DispId(324)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060000F6 RID: 246
		[DispId(327)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SpellingSuggestions GetSpellingSuggestions([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MainDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SuggestionMode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060000F7 RID: 247
		[DispId(329)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Help([MarshalAs(UnmanagedType.Struct)] [In] ref object HelpType);

		// Token: 0x060000F8 RID: 248
		[DispId(345)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x060000F9 RID: 249
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string CleanString([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060000FA RID: 250
		[DispId(355)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChangeFileOpenDirectory([MarshalAs(UnmanagedType.BStr)] [In] string Path);

		// Token: 0x060000FB RID: 251
		[DispId(370)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float InchesToPoints([In] float Inches);

		// Token: 0x060000FC RID: 252
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float CentimetersToPoints([In] float Centimeters);

		// Token: 0x060000FD RID: 253
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float MillimetersToPoints([In] float Millimeters);

		// Token: 0x060000FE RID: 254
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PicasToPoints([In] float Picas);

		// Token: 0x060000FF RID: 255
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float LinesToPoints([In] float Lines);

		// Token: 0x06000100 RID: 256
		[DispId(380)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToInches([In] float Points);

		// Token: 0x06000101 RID: 257
		[DispId(381)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToCentimeters([In] float Points);

		// Token: 0x06000102 RID: 258
		[DispId(382)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToMillimeters([In] float Points);

		// Token: 0x06000103 RID: 259
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToPicas([In] float Points);

		// Token: 0x06000104 RID: 260
		[DispId(384)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToLines([In] float Points);

		// Token: 0x06000105 RID: 261
		[DispId(385)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PointsToPixels([In] float Points, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x06000106 RID: 262
		[DispId(386)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		float PixelsToPoints([In] float Pixels, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object fVertical);

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000107 RID: 263
		[DispId(111)]
		LanguageSettings LanguageSettings { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000108 RID: 264
		[DispId(112)]
		AnswerWizard AnswerWizard { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
