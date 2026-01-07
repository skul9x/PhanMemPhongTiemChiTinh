using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS016;

namespace Aspose.Words.NS028
{
	// Token: 0x020002ED RID: 749
	internal class c0000c3
	{
		// Token: 0x06001A8A RID: 6794 RVA: 0x0007BF5C File Offset: 0x0007A15C
		static c0000c3()
		{
			c0001b7.m0005ff(new object[]
			{
				"blink-background",
				TextEffect.BlinkingBackground,
				"lights",
				TextEffect.LasVegasLights,
				"ants-black",
				TextEffect.MarchingBlackAnts,
				"ants-red",
				TextEffect.MarchingRedAnts,
				"shimmer",
				TextEffect.Shimmer,
				"sparkle",
				TextEffect.SparkleText,
				"none",
				TextEffect.None
			}, c0000c3.f00051c, c0000c3.f00051d);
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
				"dotted-heavy",
				Underline.DottedHeavy,
				"dash",
				Underline.Dash,
				"dashed-heavy",
				Underline.DashHeavy,
				"dash-long",
				Underline.DashLong,
				"dash-long-heavy",
				Underline.DashLongHeavy,
				"dot-dash",
				Underline.DotDash,
				"dash-dot-heavy",
				Underline.DotDashHeavy,
				"dot-dot-dash",
				Underline.DotDotDash,
				"dash-dot-dot-heavy",
				Underline.DotDotDashHeavy,
				"wave",
				Underline.Wavy,
				"wavy-heavy",
				Underline.WavyHeavy,
				"wavy-double",
				Underline.WavyDouble,
				"none",
				Underline.None
			}, c0000c3.f00051e, c0000c3.f00051f);
			c0001b7.m0005ff(new object[]
			{
				"none",
				enum0001c0.f0000e3,
				"normal",
				enum0001c0.f00035f,
				"add-before",
				enum0001c0.f000933,
				"change-before",
				enum0001c0.f000934,
				"delete-before",
				enum0001c0.f000935,
				"change-after",
				enum0001c0.f000936,
				"delete-and-change",
				enum0001c0.f000937
			}, c0000c3.f000520, c0000c3.f000521);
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
				"dark-blue",
				enum000049.f0000a7,
				"dark-cyan",
				enum000049.f0000a8,
				"dark-green",
				enum000049.f0000a9,
				"dark-magenta",
				enum000049.f0000aa,
				"dark-red",
				enum000049.f0000ab,
				"dark-yellow",
				enum000049.f0000ac,
				"dark-gray",
				enum000049.f0000ad,
				"light-gray",
				enum000049.f0000ae,
				"black",
				enum000049.f00009f
			}, c0000c3.f000522, c0000c3.f000523);
			c0001b7.m0005ff(new object[]
			{
				"baseline",
				enum000061.f0000e8,
				"superscript",
				enum000061.f0000e9,
				"subscript",
				enum000061.f0000ea
			}, c0000c3.f000524, c0000c3.f000525);
			c0001b7.m0005ff(new object[]
			{
				"page",
				'\f',
				"column",
				'\u000e',
				"text-wrapping",
				'\v'
			}, c0000c3.f00051a, c0000c3.f00051b);
			c0001b7.m0005ff(new object[]
			{
				"Word.Insertion",
				enum0001fa.f000ab5,
				"Word.Deletion",
				enum0001fa.f000ab6
			}, c0000c3.f000518, c0000c3.f000519);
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
			}, c0000c3.f000516, c0000c3.f000517);
			c0001b7.m0005ff(new object[]
			{
				"AF",
				enum000113.f0005c6,
				"SQ",
				enum000113.f0005c7,
				"AMH",
				enum000113.f0005c8,
				"AR-DZ",
				enum000113.f0005c9,
				"AR-BH",
				enum000113.f0005ca,
				"AR-EG",
				enum000113.f0005cb,
				"AR-IQ",
				enum000113.f0005cc,
				"AR-JO",
				enum000113.f0005cd,
				"AR-KW",
				enum000113.f0005ce,
				"AR-LB",
				enum000113.f0005cf,
				"AR-LY",
				enum000113.f0005d0,
				"AR-MA",
				enum000113.f0005d1,
				"AR-OM",
				enum000113.f0005d2,
				"AR-QA",
				enum000113.f0005d3,
				"AR-SA",
				enum000113.f0005d4,
				"AR-SY",
				enum000113.f0005d5,
				"AR-TN",
				enum000113.f0005d6,
				"AR-AE",
				enum000113.f0005d7,
				"AR-YE",
				enum000113.f0005d8,
				"HY",
				enum000113.f0005d9,
				"AS",
				enum000113.f0005da,
				"AZ-CYR",
				enum000113.f0005db,
				"AZ-LATIN",
				enum000113.f0005dc,
				"EU",
				enum000113.f0005dd,
				"BE",
				enum000113.f0005de,
				"BN",
				enum000113.f0005df,
				"0845",
				enum000113.f0005e0,
				"201A",
				enum000113.f0005e1,
				"141A",
				enum000113.f0005e2,
				"BG",
				enum000113.f0005e3,
				"MY",
				enum000113.f0005e4,
				"CA",
				enum000113.f0005e5,
				"CHR",
				enum000113.f0005e6,
				"ZH-HK",
				enum000113.f0005e7,
				"ZH-MO",
				enum000113.f0005e8,
				"ZH-CN",
				enum000113.f0005e9,
				"ZH-SG",
				enum000113.f0005ea,
				"ZH-TW",
				enum000113.f0005eb,
				"SH",
				enum000113.f0005ec,
				"HR",
				enum000113.f0005ed,
				"CS",
				enum000113.f0005ee,
				"DA",
				enum000113.f0005ef,
				"DIV",
				enum000113.f0005f0,
				"NL",
				enum000113.f0005f2,
				"NL-BE",
				enum000113.f0005f1,
				"0466",
				enum000113.f0005f3,
				"EN-AU",
				enum000113.f0005f4,
				"EN-BZ",
				enum000113.f0005f5,
				"EN-CA",
				enum000113.f0005f6,
				"EN-CARRIBEAN",
				enum000113.f0005f7,
				"EN-HK",
				enum000113.f0005f8,
				"EN-IN",
				enum000113.f0005f9,
				"EN-ID",
				enum000113.f0005fa,
				"EN-IE",
				enum000113.f0005fb,
				"EN-JM",
				enum000113.f0005fc,
				"EN-MY",
				enum000113.f0005fd,
				"EN-NZ",
				enum000113.f0005fe,
				"EN-PH",
				enum000113.f0005ff,
				"EN-SG",
				enum000113.f000600,
				"EN-ZA",
				enum000113.f000601,
				"EN-TT",
				enum000113.f000602,
				"EN-GB",
				enum000113.f000603,
				"EN-US",
				enum000113.f000604,
				"EN-ZW",
				enum000113.f000605,
				"ET",
				enum000113.f000606,
				"FO",
				enum000113.f000607,
				"0464",
				enum000113.f000608,
				"FI",
				enum000113.f000609,
				"FR-BE",
				enum000113.f00060a,
				"FR-CM",
				enum000113.f00060b,
				"FR-CA",
				enum000113.f00060c,
				"FR-CD",
				enum000113.f00060d,
				"FR-CI",
				enum000113.f00060e,
				"FR",
				enum000113.f00060f,
				"FR-HT",
				enum000113.f000610,
				"FR-LU",
				enum000113.f000611,
				"FR-ML",
				enum000113.f000612,
				"FR-MC",
				enum000113.f000613,
				"FR-MA",
				enum000113.f000614,
				"FR-RE",
				enum000113.f000615,
				"FR-SN",
				enum000113.f000616,
				"FR-CH",
				enum000113.f000617,
				"FR-WINDIES",
				enum000113.f000618,
				"FY",
				enum000113.f000619,
				"0467",
				enum000113.f00061a,
				"GD",
				enum000113.f00061b,
				"GL",
				enum000113.f00061c,
				"GEO/KAT",
				enum000113.f00061d,
				"DE-AT",
				enum000113.f00061e,
				"DE",
				enum000113.f00061f,
				"DE-LI",
				enum000113.f000620,
				"DE-LU",
				enum000113.f000621,
				"DE-CH",
				enum000113.f000622,
				"EL",
				enum000113.f000623,
				"GN",
				enum000113.f000624,
				"GU",
				enum000113.f000625,
				"HA",
				enum000113.f000626,
				"0475",
				enum000113.f000627,
				"HE",
				enum000113.f000628,
				"HI",
				enum000113.f000629,
				"HU",
				enum000113.f00062a,
				"0469",
				enum000113.f00062b,
				"IS",
				enum000113.f00062c,
				"0470",
				enum000113.f00062d,
				"IN",
				enum000113.f00062e,
				"IKU",
				enum000113.f00062f,
				"085D",
				enum000113.f000630,
				"GA",
				enum000113.f000631,
				"IT",
				enum000113.f000632,
				"IT-CH",
				enum000113.f000633,
				"JA",
				enum000113.f000634,
				"KN",
				enum000113.f000635,
				"0471",
				enum000113.f000636,
				"KS-IN",
				enum000113.f000637,
				"KS",
				enum000113.f000638,
				"KZ",
				enum000113.f000639,
				"KHM",
				enum000113.f00063a,
				"SW",
				enum000113.f00063b,
				"KOK",
				enum000113.f00063c,
				"KO",
				enum000113.f00063d,
				"KY",
				enum000113.f00063e,
				"LAO",
				enum000113.f00063f,
				"LA",
				enum000113.f000640,
				"LV",
				enum000113.f000641,
				"LT",
				enum000113.f000642,
				"046E",
				enum000113.f000643,
				"MK",
				enum000113.f000644,
				"MS",
				enum000113.f000645,
				"MS-BN",
				enum000113.f000646,
				"ML",
				enum000113.f000647,
				"MT",
				enum000113.f000648,
				"MNI",
				enum000113.f000649,
				"0481",
				enum000113.f00064a,
				"047A",
				enum000113.f00064b,
				"MR",
				enum000113.f00064c,
				"047C",
				enum000113.f00064d,
				"MN",
				enum000113.f00064e,
				"MN-MN",
				enum000113.f00064f,
				"NE",
				enum000113.f000650,
				"NE-IN",
				enum000113.f000651,
				"NO-BOK",
				enum000113.f000652,
				"NO-NYN",
				enum000113.f000653,
				"OR",
				enum000113.f000654,
				"OM",
				enum000113.f000655,
				"0479",
				enum000113.f000656,
				"0463",
				enum000113.f000657,
				"FA",
				enum000113.f000658,
				"PL",
				enum000113.f000659,
				"PT-BR",
				enum000113.f00065a,
				"PT",
				enum000113.f00065b,
				"PA",
				enum000113.f00065c,
				"0846",
				enum000113.f00065d,
				"046B",
				enum000113.f00065e,
				"086B",
				enum000113.f00065f,
				"0C6B",
				enum000113.f000660,
				"RO-MO",
				enum000113.f000661,
				"RO",
				enum000113.f000662,
				"RM",
				enum000113.f000663,
				"RU-MO",
				enum000113.f000664,
				"RU",
				enum000113.f000665,
				"243B",
				enum000113.f000666,
				"103B",
				enum000113.f000667,
				"143B",
				enum000113.f000668,
				"0C3B",
				enum000113.f000669,
				"I-SAMI-NO",
				enum000113.f00066a,
				"083B",
				enum000113.f00066b,
				"203B",
				enum000113.f00066c,
				"183B",
				enum000113.f00066d,
				"1C3B",
				enum000113.f00066e,
				"SA",
				enum000113.f00066f,
				"046C",
				enum000113.f000670,
				"1C1A",
				enum000113.f000671,
				"SR-CYR",
				enum000113.f000672,
				"181A",
				enum000113.f000673,
				"SR",
				enum000113.f000674,
				"0859",
				enum000113.f000675,
				"SD",
				enum000113.f000676,
				"045B",
				enum000113.f000677,
				"SK",
				enum000113.f000678,
				"SL",
				enum000113.f000679,
				"SO",
				enum000113.f00067a,
				"SB",
				enum000113.f00067b,
				"ES-AR",
				enum000113.f00067c,
				"ES-BO",
				enum000113.f00067d,
				"ES-CL",
				enum000113.f00067e,
				"ES-CO",
				enum000113.f00067f,
				"ES-CR",
				enum000113.f000680,
				"ES-DO",
				enum000113.f000681,
				"ES-EC",
				enum000113.f000682,
				"ES-SV",
				enum000113.f000683,
				"ES-GT",
				enum000113.f000684,
				"ES-HN",
				enum000113.f000685,
				"ES-MX",
				enum000113.f000686,
				"ES-NI",
				enum000113.f000687,
				"ES-PA",
				enum000113.f000688,
				"ES-PY",
				enum000113.f000689,
				"ES-PE",
				enum000113.f00068a,
				"ES-PR",
				enum000113.f00068b,
				"ES",
				enum000113.f00068c,
				"ES-TRAD",
				enum000113.f00068d,
				"ES-UY",
				enum000113.f00068e,
				"ES-VE",
				enum000113.f00068f,
				"SX",
				enum000113.f000690,
				"SV-FI",
				enum000113.f000691,
				"SV",
				enum000113.f000692,
				"SYR",
				enum000113.f000693,
				"TG",
				enum000113.f000694,
				"045F",
				enum000113.f000695,
				"085F",
				enum000113.f000696,
				"TA",
				enum000113.f000697,
				"TT",
				enum000113.f000698,
				"TE",
				enum000113.f000699,
				"TH",
				enum000113.f00069a,
				"0851",
				enum000113.f00069b,
				"BO",
				enum000113.f00069c,
				"TI-ER",
				enum000113.f00069d,
				"TI-ET",
				enum000113.f00069e,
				"TS",
				enum000113.f00069f,
				"TN",
				enum000113.f0006a0,
				"TR",
				enum000113.f0006a1,
				"TK",
				enum000113.f0006a2,
				"UK",
				enum000113.f0006a3,
				"ER",
				enum000113.f0006a4,
				"UZ-CYR",
				enum000113.f0006a5,
				"UZ",
				enum000113.f0006a6,
				"VEN",
				enum000113.f0006a7,
				"VI",
				enum000113.f0006a8,
				"CY",
				enum000113.f0006a9,
				"XH",
				enum000113.f0006aa,
				"0478",
				enum000113.f0006ab,
				"JI",
				enum000113.f0006ac,
				"YO",
				enum000113.f0006ad,
				"ZU",
				enum000113.f0006ae
			}, c0000c3.f000514, c0000c3.f000515);
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x0007E030 File Offset: 0x0007C230
		internal static int m0001f4(string p0)
		{
			return (int)c0001b7.m000600(c0000c3.f000514, p0, enum000113.f0006b0);
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x0007E04C File Offset: 0x0007C24C
		internal static string m0001f5(int p0)
		{
			if (p0 == 1024)
			{
				return null;
			}
			return (string)c0001b7.m000600(c0000c3.f000515, (enum000113)p0, "");
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x0007E074 File Offset: 0x0007C274
		internal static string m0001f5(int p0, bool p1)
		{
			if (p0 == 1024 && !p1)
			{
				return "EN-US";
			}
			return (string)c0001b7.m000600(c0000c3.f000515, (enum000113)p0, "");
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x0007E0A4 File Offset: 0x0007C2A4
		internal static enum0001bd m0001f6(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "fareast")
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

		// Token: 0x06001A90 RID: 6800 RVA: 0x0007E0D8 File Offset: 0x0007C2D8
		internal static string m0001f7(enum0001bd p0)
		{
			switch (p0)
			{
			case enum0001bd.f00092e:
				return "fareast";
			case enum0001bd.f00092f:
				return "cs";
			default:
				return "default";
			}
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x0007E10C File Offset: 0x0007C30C
		internal static enum000201 m0001f8(string p0)
		{
			return (enum000201)c0001b7.m000600(c0000c3.f000516, p0, enum000201.f0000e3);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x0007E124 File Offset: 0x0007C324
		internal static string m0001f9(enum000201 p0)
		{
			return (string)c0001b7.m000600(c0000c3.f000517, p0, "");
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x0007E140 File Offset: 0x0007C340
		internal static enum0001fa m0001fa(string p0)
		{
			return (enum0001fa)c0001b7.m000600(c0000c3.f000518, p0, enum0001fa.f000ab5);
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0007E158 File Offset: 0x0007C358
		internal static string m0001fb(enum0001fa p0)
		{
			return (string)c0001b7.m000601(c0000c3.f000519, p0);
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x0007E170 File Offset: 0x0007C370
		internal static char m0001fc(string p0)
		{
			return (char)c0001b7.m000600(c0000c3.f00051a, p0, " ");
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0007E188 File Offset: 0x0007C388
		internal static string m0001fd(char p0)
		{
			return (string)c0001b7.m000600(c0000c3.f00051b, p0, "");
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x0007E1A4 File Offset: 0x0007C3A4
		internal static TextEffect m0001fe(string p0)
		{
			return (TextEffect)c0001b7.m000600(c0000c3.f00051c, p0, TextEffect.None);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x0007E1BC File Offset: 0x0007C3BC
		internal static string m0001ff(TextEffect p0)
		{
			return (string)c0001b7.m000600(c0000c3.f00051d, p0, "none");
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x0007E1D8 File Offset: 0x0007C3D8
		internal static Underline m000200(string p0)
		{
			return (Underline)c0001b7.m000600(c0000c3.f00051e, p0, Underline.None);
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x0007E1F0 File Offset: 0x0007C3F0
		internal static string m000201(Underline p0)
		{
			return (string)c0001b7.m000600(c0000c3.f00051f, p0, "none");
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x0007E20C File Offset: 0x0007C40C
		internal static enum0001c0 m000202(string p0)
		{
			return (enum0001c0)c0001b7.m000600(c0000c3.f000520, p0, enum0001c0.f0000e3);
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x0007E224 File Offset: 0x0007C424
		internal static string m000203(enum0001c0 p0)
		{
			return (string)c0001b7.m000600(c0000c3.f000521, p0, "none");
		}

		// Token: 0x06001A9D RID: 6813 RVA: 0x0007E240 File Offset: 0x0007C440
		internal static Color m000204(string p0)
		{
			enum000049 p = (enum000049)c0001b7.m000600(c0000c3.f000522, p0, enum000049.f00009e);
			return c00004d.m000098(p);
		}

		// Token: 0x06001A9E RID: 6814 RVA: 0x0007E26C File Offset: 0x0007C46C
		internal static string m000205(Color p0)
		{
			enum000049 @enum = c00004d.m000097(p0);
			return (string)c0001b7.m000600(c0000c3.f000523, @enum, "none");
		}

		// Token: 0x06001A9F RID: 6815 RVA: 0x0007E29C File Offset: 0x0007C49C
		internal static enum000061 m000206(string p0)
		{
			return (enum000061)c0001b7.m000600(c0000c3.f000524, p0, enum000061.f0000e8);
		}

		// Token: 0x06001AA0 RID: 6816 RVA: 0x0007E2B4 File Offset: 0x0007C4B4
		internal static string m000207(enum000061 p0)
		{
			return (string)c0001b7.m000600(c0000c3.f000525, p0, "baseline");
		}

		// Token: 0x04001821 RID: 6177
		private static Hashtable f000514 = new Hashtable();

		// Token: 0x04001822 RID: 6178
		private static Hashtable f000515 = new Hashtable();

		// Token: 0x04001823 RID: 6179
		private static Hashtable f000516 = new Hashtable();

		// Token: 0x04001824 RID: 6180
		private static Hashtable f000517 = new Hashtable();

		// Token: 0x04001825 RID: 6181
		private static Hashtable f000518 = new Hashtable();

		// Token: 0x04001826 RID: 6182
		private static Hashtable f000519 = new Hashtable();

		// Token: 0x04001827 RID: 6183
		private static Hashtable f00051a = new Hashtable();

		// Token: 0x04001828 RID: 6184
		private static Hashtable f00051b = new Hashtable();

		// Token: 0x04001829 RID: 6185
		private static Hashtable f00051c = new Hashtable();

		// Token: 0x0400182A RID: 6186
		private static Hashtable f00051d = new Hashtable();

		// Token: 0x0400182B RID: 6187
		private static Hashtable f00051e = new Hashtable();

		// Token: 0x0400182C RID: 6188
		private static Hashtable f00051f = new Hashtable();

		// Token: 0x0400182D RID: 6189
		private static Hashtable f000520 = new Hashtable();

		// Token: 0x0400182E RID: 6190
		private static Hashtable f000521 = new Hashtable();

		// Token: 0x0400182F RID: 6191
		private static Hashtable f000522 = new Hashtable();

		// Token: 0x04001830 RID: 6192
		private static Hashtable f000523 = new Hashtable();

		// Token: 0x04001831 RID: 6193
		private static Hashtable f000524 = new Hashtable();

		// Token: 0x04001832 RID: 6194
		private static Hashtable f000525 = new Hashtable();
	}
}
