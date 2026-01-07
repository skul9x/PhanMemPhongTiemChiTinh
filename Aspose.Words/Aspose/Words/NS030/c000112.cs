using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;
using Aspose.Words.NS033;

namespace Aspose.Words.NS030
{
	// Token: 0x02000313 RID: 787
	internal class c000112
	{
		// Token: 0x06001BDE RID: 7134 RVA: 0x0008BCDC File Offset: 0x00089EDC
		static c000112()
		{
			c0001b7.m0005ff(new object[]
			{
				"blinkBackground",
				TextEffect.BlinkingBackground,
				"lights",
				TextEffect.LasVegasLights,
				"antsBlack",
				TextEffect.MarchingBlackAnts,
				"antsRed",
				TextEffect.MarchingRedAnts,
				"shimmer",
				TextEffect.Shimmer,
				"sparkle",
				TextEffect.SparkleText,
				"none",
				TextEffect.None
			}, c000112.f00051c, c000112.f00051d);
			c0001b7.m0005ff(new object[]
			{
				"single",
				Underline.Single,
				"words",
				Underline.Words,
				"double",
				Underline.Double,
				"thick",
				Underline.Thick,
				"dotted",
				Underline.Dotted,
				"dottedHeavy",
				Underline.DottedHeavy,
				"dash",
				Underline.Dash,
				"dashedHeavy",
				Underline.DashHeavy,
				"dashLong",
				Underline.DashLong,
				"dashLongHeavy",
				Underline.DashLongHeavy,
				"dotDash",
				Underline.DotDash,
				"dashDotHeavy",
				Underline.DotDashHeavy,
				"dotDotDash",
				Underline.DotDotDash,
				"dashDotDotHeavy",
				Underline.DotDotDashHeavy,
				"wave",
				Underline.Wavy,
				"wavyHeavy",
				Underline.WavyHeavy,
				"wavyDouble",
				Underline.WavyDouble,
				"none",
				Underline.None
			}, c000112.f00051e, c000112.f00051f);
			c0001b7.m0005ff(new object[]
			{
				"none",
				enum000049.f00009e,
				"white",
				enum000049.f0000a6,
				"yellow",
				enum000049.f0000a5,
				"green",
				enum000049.f0000a2,
				"cyan",
				enum000049.f0000a1,
				"magenta",
				enum000049.f0000a3,
				"blue",
				enum000049.f0000a0,
				"red",
				enum000049.f0000a4,
				"darkBlue",
				enum000049.f0000a7,
				"darkCyan",
				enum000049.f0000a8,
				"darkGreen",
				enum000049.f0000a9,
				"darkMagenta",
				enum000049.f0000aa,
				"darkRed",
				enum000049.f0000ab,
				"darkYellow",
				enum000049.f0000ac,
				"darkGray",
				enum000049.f0000ad,
				"lightGray",
				enum000049.f0000ae,
				"black",
				enum000049.f00009f
			}, c000112.f000522, c000112.f000523);
			c0001b7.m0005ff(new object[]
			{
				"baseline",
				enum000061.f0000e8,
				"superscript",
				enum000061.f0000e9,
				"subscript",
				enum000061.f0000ea
			}, c000112.f000524, c000112.f000525);
			c0001b7.m0005ff(new object[]
			{
				"page",
				'\f',
				"column",
				'\u000e',
				"textWrapping",
				'\v'
			}, c000112.f00051a, c000112.f00051b);
			c0001b7.m0005ff(new object[]
			{
				"none",
				enum000201.f0000e3,
				"left",
				enum000201.f0007d2,
				"right",
				enum000201.f0007d3,
				"all",
				enum000201.f000ac2
			}, c000112.f000516, c000112.f000517);
			c0001b7.m0005ff(new object[]
			{
				"af-ZA",
				enum000113.f0005c6,
				"sq-AL",
				enum000113.f0005c7,
				"am-ET",
				enum000113.f0005c8,
				"ar-DZ",
				enum000113.f0005c9,
				"ar-BH",
				enum000113.f0005ca,
				"ar-EG",
				enum000113.f0005cb,
				"ar-IQ",
				enum000113.f0005cc,
				"ar-JO",
				enum000113.f0005cd,
				"ar-KW",
				enum000113.f0005ce,
				"ar-LB",
				enum000113.f0005cf,
				"ar-LY",
				enum000113.f0005d0,
				"ar-MA",
				enum000113.f0005d1,
				"ar-OM",
				enum000113.f0005d2,
				"ar-QA",
				enum000113.f0005d3,
				"ar-SA",
				enum000113.f0005d4,
				"ar-SY",
				enum000113.f0005d5,
				"ar-TN",
				enum000113.f0005d6,
				"ar-AE",
				enum000113.f0005d7,
				"ar-YE",
				enum000113.f0005d8,
				"hy-AM",
				enum000113.f0005d9,
				"as-IN",
				enum000113.f0005da,
				"az-Cyrl-AZ",
				enum000113.f0005db,
				"az-Latn-AZ",
				enum000113.f0005dc,
				"eu-ES",
				enum000113.f0005dd,
				"be-BY",
				enum000113.f0005de,
				"bn-IN",
				enum000113.f0005df,
				"bn-BD",
				enum000113.f0005e0,
				"bs-Cyrl-BA",
				enum000113.f0005e1,
				"bs-Latn-BA",
				enum000113.f0005e2,
				"bg-BG",
				enum000113.f0005e3,
				"my-MM",
				enum000113.f0005e4,
				"ca-ES",
				enum000113.f0005e5,
				"chr-US",
				enum000113.f0005e6,
				"zh-HK",
				enum000113.f0005e7,
				"zh-MO",
				enum000113.f0005e8,
				"zh-CN",
				enum000113.f0005e9,
				"zh-SG",
				enum000113.f0005ea,
				"zh-TW",
				enum000113.f0005eb,
				"hr-BA",
				enum000113.f0005ec,
				"hr-HR",
				enum000113.f0005ed,
				"cs-CZ",
				enum000113.f0005ee,
				"da-DK",
				enum000113.f0005ef,
				"dv-MV",
				enum000113.f0005f0,
				"nl-NL",
				enum000113.f0005f2,
				"nl-BE",
				enum000113.f0005f1,
				"bin-NG",
				enum000113.f0005f3,
				"en-AU",
				enum000113.f0005f4,
				"en-BZ",
				enum000113.f0005f5,
				"en-CA",
				enum000113.f0005f6,
				"en-029",
				enum000113.f0005f7,
				"en-HK",
				enum000113.f0005f8,
				"en-IN",
				enum000113.f0005f9,
				"en-ID",
				enum000113.f0005fa,
				"en-IE",
				enum000113.f0005fb,
				"en-JM",
				enum000113.f0005fc,
				"en-MY",
				enum000113.f0005fd,
				"en-NZ",
				enum000113.f0005fe,
				"en-PH",
				enum000113.f0005ff,
				"en-SG",
				enum000113.f000600,
				"en-ZA",
				enum000113.f000601,
				"en-TT",
				enum000113.f000602,
				"en-GB",
				enum000113.f000603,
				"en-US",
				enum000113.f000604,
				"en-ZW",
				enum000113.f000605,
				"et-EE",
				enum000113.f000606,
				"fo-FO",
				enum000113.f000607,
				"fil-PH",
				enum000113.f000608,
				"fi-FI",
				enum000113.f000609,
				"fr-BE",
				enum000113.f00060a,
				"fr-CM",
				enum000113.f00060b,
				"fr-CA",
				enum000113.f00060c,
				"fr-CD",
				enum000113.f00060d,
				"fr-CI",
				enum000113.f00060e,
				"fr-FR",
				enum000113.f00060f,
				"fr-HT",
				enum000113.f000610,
				"fr-LU",
				enum000113.f000611,
				"fr-ML",
				enum000113.f000612,
				"fr-MC",
				enum000113.f000613,
				"fr-MA",
				enum000113.f000614,
				"fr-RE",
				enum000113.f000615,
				"fr-SN",
				enum000113.f000616,
				"fr-CH",
				enum000113.f000617,
				"fr-WINDIES",
				enum000113.f000618,
				"fy-NL",
				enum000113.f000619,
				"ff-NG",
				enum000113.f00061a,
				"gd-GB",
				enum000113.f00061b,
				"gl-ES",
				enum000113.f00061c,
				"ka-GE",
				enum000113.f00061d,
				"de-AT",
				enum000113.f00061e,
				"de-DE",
				enum000113.f00061f,
				"de-LI",
				enum000113.f000620,
				"de-LU",
				enum000113.f000621,
				"de-CH",
				enum000113.f000622,
				"el-GR",
				enum000113.f000623,
				"gn-PY",
				enum000113.f000624,
				"gu-IN",
				enum000113.f000625,
				"ha-Latn-NG",
				enum000113.f000626,
				"haw-US",
				enum000113.f000627,
				"he-IL",
				enum000113.f000628,
				"hi-IN",
				enum000113.f000629,
				"hu-HU",
				enum000113.f00062a,
				"ibb-NG",
				enum000113.f00062b,
				"is-IS",
				enum000113.f00062c,
				"ig-NG",
				enum000113.f00062d,
				"id-ID",
				enum000113.f00062e,
				"iu-Cans-CA",
				enum000113.f00062f,
				"iu-Latn-CA",
				enum000113.f000630,
				"ga-IE",
				enum000113.f000631,
				"it-IT",
				enum000113.f000632,
				"it-CH",
				enum000113.f000633,
				"ja-JP",
				enum000113.f000634,
				"kn-IN",
				enum000113.f000635,
				"kr-NG",
				enum000113.f000636,
				"ks-Deva",
				enum000113.f000637,
				"ks-Arab",
				enum000113.f000638,
				"kk-KZ",
				enum000113.f000639,
				"km-KH",
				enum000113.f00063a,
				"sw-KE",
				enum000113.f00063b,
				"kok-IN",
				enum000113.f00063c,
				"ko-KR",
				enum000113.f00063d,
				"ky-KG",
				enum000113.f00063e,
				"lo-LA",
				enum000113.f00063f,
				"la-Latn",
				enum000113.f000640,
				"lv-LV",
				enum000113.f000641,
				"lt-LT",
				enum000113.f000642,
				"lb-LU",
				enum000113.f000643,
				"mk-MK",
				enum000113.f000644,
				"ms-MY",
				enum000113.f000645,
				"ms-BN",
				enum000113.f000646,
				"ml-IN",
				enum000113.f000647,
				"mt-MT",
				enum000113.f000648,
				"mni-IN",
				enum000113.f000649,
				"mi-NZ",
				enum000113.f00064a,
				"arn-CL",
				enum000113.f00064b,
				"mr-IN",
				enum000113.f00064c,
				"moh-CA",
				enum000113.f00064d,
				"mn-MN",
				enum000113.f00064e,
				"mn-Mong-CN",
				enum000113.f00064f,
				"ne-NP",
				enum000113.f000650,
				"ne-IN",
				enum000113.f000651,
				"nb-NO",
				enum000113.f000652,
				"nn-NO",
				enum000113.f000653,
				"or-IN",
				enum000113.f000654,
				"om-Ethi-ET",
				enum000113.f000655,
				"pap-AN",
				enum000113.f000656,
				"ps-AF",
				enum000113.f000657,
				"fa-IR",
				enum000113.f000658,
				"pl-PL",
				enum000113.f000659,
				"pt-BR",
				enum000113.f00065a,
				"pt-PT",
				enum000113.f00065b,
				"pa-IN",
				enum000113.f00065c,
				"pa-PK",
				enum000113.f00065d,
				"quz-BO",
				enum000113.f00065e,
				"quz-EC",
				enum000113.f00065f,
				"quz-PE",
				enum000113.f000660,
				"ro-MO",
				enum000113.f000661,
				"ro-RO",
				enum000113.f000662,
				"rm-CH",
				enum000113.f000663,
				"ru-MO",
				enum000113.f000664,
				"ru-RU",
				enum000113.f000665,
				"smn-FI",
				enum000113.f000666,
				"smj-NO",
				enum000113.f000667,
				"smj-SE",
				enum000113.f000668,
				"se-FI",
				enum000113.f000669,
				"se-NO",
				enum000113.f00066a,
				"se-SE",
				enum000113.f00066b,
				"sms-FI",
				enum000113.f00066c,
				"sma-NO",
				enum000113.f00066d,
				"sma-SE",
				enum000113.f00066e,
				"sa-IN",
				enum000113.f00066f,
				"nso-ZA",
				enum000113.f000670,
				"sr-Cyrl-BA",
				enum000113.f000671,
				"sr-Cyrl-CS",
				enum000113.f000672,
				"sr-Latn-BA",
				enum000113.f000673,
				"sr-Latn-CS",
				enum000113.f000674,
				"sd-Arab-PK",
				enum000113.f000675,
				"sd-Deva-IN",
				enum000113.f000676,
				"si-LK",
				enum000113.f000677,
				"sk-SK",
				enum000113.f000678,
				"sl-SI",
				enum000113.f000679,
				"so-SO",
				enum000113.f00067a,
				"hsb-DE",
				enum000113.f00067b,
				"es-AR",
				enum000113.f00067c,
				"es-BO",
				enum000113.f00067d,
				"es-CL",
				enum000113.f00067e,
				"es-CO",
				enum000113.f00067f,
				"es-CR",
				enum000113.f000680,
				"es-DO",
				enum000113.f000681,
				"es-EC",
				enum000113.f000682,
				"es-SV",
				enum000113.f000683,
				"es-GT",
				enum000113.f000684,
				"es-HN",
				enum000113.f000685,
				"es-MX",
				enum000113.f000686,
				"es-NI",
				enum000113.f000687,
				"es-PA",
				enum000113.f000688,
				"es-PY",
				enum000113.f000689,
				"es-PE",
				enum000113.f00068a,
				"es-PR",
				enum000113.f00068b,
				"es-ES",
				enum000113.f00068c,
				"es-ES_tradnl",
				enum000113.f00068d,
				"es-UY",
				enum000113.f00068e,
				"es-VE",
				enum000113.f00068f,
				"st-ZA",
				enum000113.f000690,
				"sv-FI",
				enum000113.f000691,
				"sv-SE",
				enum000113.f000692,
				"syr-SY",
				enum000113.f000693,
				"tg-Cyrl-TJ",
				enum000113.f000694,
				"tzm-Arab-MA",
				enum000113.f000695,
				"tzm-Latn-DZ",
				enum000113.f000696,
				"ta-IN",
				enum000113.f000697,
				"tt-RU",
				enum000113.f000698,
				"te-IN",
				enum000113.f000699,
				"th-TH",
				enum000113.f00069a,
				"bo-BT",
				enum000113.f00069b,
				"bo-CN",
				enum000113.f00069c,
				"ti-ER",
				enum000113.f00069d,
				"ti-ET",
				enum000113.f00069e,
				"ts-ZA",
				enum000113.f00069f,
				"tn-ZA",
				enum000113.f0006a0,
				"tr-TR",
				enum000113.f0006a1,
				"tk-TM",
				enum000113.f0006a2,
				"uk-UA",
				enum000113.f0006a3,
				"ur-PK",
				enum000113.f0006a4,
				"uz-Cyrl-UZ",
				enum000113.f0006a5,
				"uz-Latn-UZ",
				enum000113.f0006a6,
				"ve-ZA",
				enum000113.f0006a7,
				"vi-VN",
				enum000113.f0006a8,
				"cy-GB",
				enum000113.f0006a9,
				"xh-ZA",
				enum000113.f0006aa,
				"ii-CN",
				enum000113.f0006ab,
				"yi-Hebr",
				enum000113.f0006ac,
				"yo-NG",
				enum000113.f0006ad,
				"zu-ZA",
				enum000113.f0006ae
			}, c000112.f000514, c000112.f000515);
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x0008DCAC File Offset: 0x0008BEAC
		internal static enum0001b2 m000371(string p0)
		{
			switch (p0)
			{
			case "majorAscii":
				return enum0001b2.f0008ff;
			case "majorBidi":
				return enum0001b2.f000900;
			case "majorEastAsia":
				return enum0001b2.f000901;
			case "majorHAnsi":
				return enum0001b2.f000902;
			case "minorAscii":
				return enum0001b2.f000903;
			case "minorBidi":
				return enum0001b2.f000904;
			case "minorEastAsia":
				return enum0001b2.f000905;
			case "minorHAnsi":
				return enum0001b2.f000906;
			}
			return enum0001b2.f0000e3;
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x0008DD84 File Offset: 0x0008BF84
		internal static string m000372(enum0001b2 p0)
		{
			switch (p0)
			{
			case enum0001b2.f0008ff:
				return "majorAscii";
			case enum0001b2.f000900:
				return "majorBidi";
			case enum0001b2.f000901:
				return "majorEastAsia";
			case enum0001b2.f000902:
				return "majorHAnsi";
			case enum0001b2.f000903:
				return "minorAscii";
			case enum0001b2.f000904:
				return "minorBidi";
			case enum0001b2.f000905:
				return "minorEastAsia";
			case enum0001b2.f000906:
				return "minorHAnsi";
			default:
				return "";
			}
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x0008DDF4 File Offset: 0x0008BFF4
		internal static int m000373(string p0)
		{
			return (int)c0001b7.m000600(c000112.f000514, p0, enum000113.f0006b0);
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x0008DE10 File Offset: 0x0008C010
		internal static string m000374(int p0)
		{
			if (p0 == 1024)
			{
				return null;
			}
			return (string)c0001b7.m000600(c000112.f000515, (enum000113)p0, "");
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0008DE38 File Offset: 0x0008C038
		internal static string m000374(int p0, bool p1)
		{
			if (p0 == 1024 && !p1)
			{
				return "en-US";
			}
			return (string)c0001b7.m000600(c000112.f000515, (enum000113)p0, "");
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x0008DE68 File Offset: 0x0008C068
		internal static enum0001bd m000375(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "eastAsia")
				{
					return enum0001bd.f00092e;
				}
				if (p0 == "cs")
				{
					return enum0001bd.f00092f;
				}
			}
			return enum0001bd.f00092d;
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x0008DE9C File Offset: 0x0008C09C
		internal static string m000376(enum0001bd p0)
		{
			switch (p0)
			{
			case enum0001bd.f00092e:
				return "eastAsia";
			case enum0001bd.f00092f:
				return "cs";
			default:
				return "default";
			}
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x0008DED0 File Offset: 0x0008C0D0
		internal static enum000201 m000377(string p0)
		{
			return (enum000201)c0001b7.m000600(c000112.f000516, p0, enum000201.f0000e3);
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x0008DEE8 File Offset: 0x0008C0E8
		internal static string m000378(enum000201 p0)
		{
			return (string)c0001b7.m000600(c000112.f000517, p0, "");
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x0008DF04 File Offset: 0x0008C104
		internal static char m000379(string p0)
		{
			return (char)c0001b7.m000600(c000112.f00051a, p0, " ");
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x0008DF1C File Offset: 0x0008C11C
		internal static string m00037a(char p0)
		{
			return (string)c0001b7.m000600(c000112.f00051b, p0, "");
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x0008DF38 File Offset: 0x0008C138
		internal static TextEffect m00037b(string p0)
		{
			return (TextEffect)c0001b7.m000600(c000112.f00051c, p0, TextEffect.None);
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x0008DF50 File Offset: 0x0008C150
		internal static string m00037c(TextEffect p0)
		{
			return (string)c0001b7.m000600(c000112.f00051d, p0, "none");
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0008DF6C File Offset: 0x0008C16C
		internal static Underline m00037d(string p0)
		{
			return (Underline)c0001b7.m000600(c000112.f00051e, p0, Underline.None);
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x0008DF84 File Offset: 0x0008C184
		internal static string m00037e(Underline p0)
		{
			return (string)c0001b7.m000600(c000112.f00051f, p0, "none");
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x0008DFA0 File Offset: 0x0008C1A0
		internal static Color m00037f(string p0)
		{
			enum000049 p = (enum000049)c0001b7.m000600(c000112.f000522, p0, enum000049.f00009e);
			return c00004d.m000098(p);
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x0008DFCC File Offset: 0x0008C1CC
		internal static string m000380(Color p0)
		{
			enum000049 @enum = c00004d.m000097(p0);
			return (string)c0001b7.m000600(c000112.f000523, @enum, "none");
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0008DFFC File Offset: 0x0008C1FC
		internal static enum000061 m000381(string p0)
		{
			return (enum000061)c0001b7.m000600(c000112.f000524, p0, enum000061.f0000e8);
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0008E014 File Offset: 0x0008C214
		internal static string m000382(enum000061 p0)
		{
			return (string)c0001b7.m000600(c000112.f000525, p0, "baseline");
		}

		// Token: 0x040018C3 RID: 6339
		private static readonly Hashtable f000514 = new Hashtable();

		// Token: 0x040018C4 RID: 6340
		private static readonly Hashtable f000515 = new Hashtable();

		// Token: 0x040018C5 RID: 6341
		private static readonly Hashtable f000516 = new Hashtable();

		// Token: 0x040018C6 RID: 6342
		private static readonly Hashtable f000517 = new Hashtable();

		// Token: 0x040018C7 RID: 6343
		private static readonly Hashtable f00051a = new Hashtable();

		// Token: 0x040018C8 RID: 6344
		private static readonly Hashtable f00051b = new Hashtable();

		// Token: 0x040018C9 RID: 6345
		private static readonly Hashtable f00051c = new Hashtable();

		// Token: 0x040018CA RID: 6346
		private static readonly Hashtable f00051d = new Hashtable();

		// Token: 0x040018CB RID: 6347
		private static readonly Hashtable f00051e = new Hashtable();

		// Token: 0x040018CC RID: 6348
		private static readonly Hashtable f00051f = new Hashtable();

		// Token: 0x040018CD RID: 6349
		private static readonly Hashtable f000522 = new Hashtable();

		// Token: 0x040018CE RID: 6350
		private static readonly Hashtable f000523 = new Hashtable();

		// Token: 0x040018CF RID: 6351
		private static readonly Hashtable f000524 = new Hashtable();

		// Token: 0x040018D0 RID: 6352
		private static readonly Hashtable f000525 = new Hashtable();
	}
}
