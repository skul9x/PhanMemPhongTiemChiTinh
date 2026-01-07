using System;
using System.Collections;
using System.Globalization;
using System.Text;

namespace Aspose.Words.NS051
{
	// Token: 0x0200042D RID: 1069
	internal class c0003d5
	{
		// Token: 0x060026A1 RID: 9889 RVA: 0x000D5410 File Offset: 0x000D3610
		private c0003d5()
		{
		}

		// Token: 0x060026A2 RID: 9890 RVA: 0x000D5418 File Offset: 0x000D3618
		static c0003d5()
		{
			c0003d5.f00150e.Add("nbsp", 160);
			c0003d5.f00150d.Add(160, "nbsp");
			c0003d5.f00150e.Add("iexcl", 161);
			c0003d5.f00150d.Add(161, "iexcl");
			c0003d5.f00150e.Add("cent", 162);
			c0003d5.f00150d.Add(162, "cent");
			c0003d5.f00150e.Add("pound", 163);
			c0003d5.f00150d.Add(163, "pound");
			c0003d5.f00150e.Add("curren", 164);
			c0003d5.f00150d.Add(164, "curren");
			c0003d5.f00150e.Add("yen", 165);
			c0003d5.f00150d.Add(165, "yen");
			c0003d5.f00150e.Add("brvbar", 166);
			c0003d5.f00150d.Add(166, "brvbar");
			c0003d5.f00150e.Add("sect", 167);
			c0003d5.f00150d.Add(167, "sect");
			c0003d5.f00150e.Add("uml", 168);
			c0003d5.f00150d.Add(168, "uml");
			c0003d5.f00150e.Add("copy", 169);
			c0003d5.f00150d.Add(169, "copy");
			c0003d5.f00150e.Add("ordf", 170);
			c0003d5.f00150d.Add(170, "ordf");
			c0003d5.f00150e.Add("laquo", 171);
			c0003d5.f00150d.Add(171, "laquo");
			c0003d5.f00150e.Add("not", 172);
			c0003d5.f00150d.Add(172, "not");
			c0003d5.f00150e.Add("shy", 173);
			c0003d5.f00150d.Add(173, "shy");
			c0003d5.f00150e.Add("reg", 174);
			c0003d5.f00150d.Add(174, "reg");
			c0003d5.f00150e.Add("macr", 175);
			c0003d5.f00150d.Add(175, "macr");
			c0003d5.f00150e.Add("deg", 176);
			c0003d5.f00150d.Add(176, "deg");
			c0003d5.f00150e.Add("plusmn", 177);
			c0003d5.f00150d.Add(177, "plusmn");
			c0003d5.f00150e.Add("sup2", 178);
			c0003d5.f00150d.Add(178, "sup2");
			c0003d5.f00150e.Add("sup3", 179);
			c0003d5.f00150d.Add(179, "sup3");
			c0003d5.f00150e.Add("acute", 180);
			c0003d5.f00150d.Add(180, "acute");
			c0003d5.f00150e.Add("micro", 181);
			c0003d5.f00150d.Add(181, "micro");
			c0003d5.f00150e.Add("para", 182);
			c0003d5.f00150d.Add(182, "para");
			c0003d5.f00150e.Add("middot", 183);
			c0003d5.f00150d.Add(183, "middot");
			c0003d5.f00150e.Add("cedil", 184);
			c0003d5.f00150d.Add(184, "cedil");
			c0003d5.f00150e.Add("sup1", 185);
			c0003d5.f00150d.Add(185, "sup1");
			c0003d5.f00150e.Add("ordm", 186);
			c0003d5.f00150d.Add(186, "ordm");
			c0003d5.f00150e.Add("raquo", 187);
			c0003d5.f00150d.Add(187, "raquo");
			c0003d5.f00150e.Add("frac14", 188);
			c0003d5.f00150d.Add(188, "frac14");
			c0003d5.f00150e.Add("frac12", 189);
			c0003d5.f00150d.Add(189, "frac12");
			c0003d5.f00150e.Add("frac34", 190);
			c0003d5.f00150d.Add(190, "frac34");
			c0003d5.f00150e.Add("iquest", 191);
			c0003d5.f00150d.Add(191, "iquest");
			c0003d5.f00150e.Add("Agrave", 192);
			c0003d5.f00150d.Add(192, "Agrave");
			c0003d5.f00150e.Add("Aacute", 193);
			c0003d5.f00150d.Add(193, "Aacute");
			c0003d5.f00150e.Add("Acirc", 194);
			c0003d5.f00150d.Add(194, "Acirc");
			c0003d5.f00150e.Add("Atilde", 195);
			c0003d5.f00150d.Add(195, "Atilde");
			c0003d5.f00150e.Add("Auml", 196);
			c0003d5.f00150d.Add(196, "Auml");
			c0003d5.f00150e.Add("Aring", 197);
			c0003d5.f00150d.Add(197, "Aring");
			c0003d5.f00150e.Add("AElig", 198);
			c0003d5.f00150d.Add(198, "AElig");
			c0003d5.f00150e.Add("Ccedil", 199);
			c0003d5.f00150d.Add(199, "Ccedil");
			c0003d5.f00150e.Add("Egrave", 200);
			c0003d5.f00150d.Add(200, "Egrave");
			c0003d5.f00150e.Add("Eacute", 201);
			c0003d5.f00150d.Add(201, "Eacute");
			c0003d5.f00150e.Add("Ecirc", 202);
			c0003d5.f00150d.Add(202, "Ecirc");
			c0003d5.f00150e.Add("Euml", 203);
			c0003d5.f00150d.Add(203, "Euml");
			c0003d5.f00150e.Add("Igrave", 204);
			c0003d5.f00150d.Add(204, "Igrave");
			c0003d5.f00150e.Add("Iacute", 205);
			c0003d5.f00150d.Add(205, "Iacute");
			c0003d5.f00150e.Add("Icirc", 206);
			c0003d5.f00150d.Add(206, "Icirc");
			c0003d5.f00150e.Add("Iuml", 207);
			c0003d5.f00150d.Add(207, "Iuml");
			c0003d5.f00150e.Add("ETH", 208);
			c0003d5.f00150d.Add(208, "ETH");
			c0003d5.f00150e.Add("Ntilde", 209);
			c0003d5.f00150d.Add(209, "Ntilde");
			c0003d5.f00150e.Add("Ograve", 210);
			c0003d5.f00150d.Add(210, "Ograve");
			c0003d5.f00150e.Add("Oacute", 211);
			c0003d5.f00150d.Add(211, "Oacute");
			c0003d5.f00150e.Add("Ocirc", 212);
			c0003d5.f00150d.Add(212, "Ocirc");
			c0003d5.f00150e.Add("Otilde", 213);
			c0003d5.f00150d.Add(213, "Otilde");
			c0003d5.f00150e.Add("Ouml", 214);
			c0003d5.f00150d.Add(214, "Ouml");
			c0003d5.f00150e.Add("times", 215);
			c0003d5.f00150d.Add(215, "times");
			c0003d5.f00150e.Add("Oslash", 216);
			c0003d5.f00150d.Add(216, "Oslash");
			c0003d5.f00150e.Add("Ugrave", 217);
			c0003d5.f00150d.Add(217, "Ugrave");
			c0003d5.f00150e.Add("Uacute", 218);
			c0003d5.f00150d.Add(218, "Uacute");
			c0003d5.f00150e.Add("Ucirc", 219);
			c0003d5.f00150d.Add(219, "Ucirc");
			c0003d5.f00150e.Add("Uuml", 220);
			c0003d5.f00150d.Add(220, "Uuml");
			c0003d5.f00150e.Add("Yacute", 221);
			c0003d5.f00150d.Add(221, "Yacute");
			c0003d5.f00150e.Add("THORN", 222);
			c0003d5.f00150d.Add(222, "THORN");
			c0003d5.f00150e.Add("szlig", 223);
			c0003d5.f00150d.Add(223, "szlig");
			c0003d5.f00150e.Add("agrave", 224);
			c0003d5.f00150d.Add(224, "agrave");
			c0003d5.f00150e.Add("aacute", 225);
			c0003d5.f00150d.Add(225, "aacute");
			c0003d5.f00150e.Add("acirc", 226);
			c0003d5.f00150d.Add(226, "acirc");
			c0003d5.f00150e.Add("atilde", 227);
			c0003d5.f00150d.Add(227, "atilde");
			c0003d5.f00150e.Add("auml", 228);
			c0003d5.f00150d.Add(228, "auml");
			c0003d5.f00150e.Add("aring", 229);
			c0003d5.f00150d.Add(229, "aring");
			c0003d5.f00150e.Add("aelig", 230);
			c0003d5.f00150d.Add(230, "aelig");
			c0003d5.f00150e.Add("ccedil", 231);
			c0003d5.f00150d.Add(231, "ccedil");
			c0003d5.f00150e.Add("egrave", 232);
			c0003d5.f00150d.Add(232, "egrave");
			c0003d5.f00150e.Add("eacute", 233);
			c0003d5.f00150d.Add(233, "eacute");
			c0003d5.f00150e.Add("ecirc", 234);
			c0003d5.f00150d.Add(234, "ecirc");
			c0003d5.f00150e.Add("euml", 235);
			c0003d5.f00150d.Add(235, "euml");
			c0003d5.f00150e.Add("igrave", 236);
			c0003d5.f00150d.Add(236, "igrave");
			c0003d5.f00150e.Add("iacute", 237);
			c0003d5.f00150d.Add(237, "iacute");
			c0003d5.f00150e.Add("icirc", 238);
			c0003d5.f00150d.Add(238, "icirc");
			c0003d5.f00150e.Add("iuml", 239);
			c0003d5.f00150d.Add(239, "iuml");
			c0003d5.f00150e.Add("eth", 240);
			c0003d5.f00150d.Add(240, "eth");
			c0003d5.f00150e.Add("ntilde", 241);
			c0003d5.f00150d.Add(241, "ntilde");
			c0003d5.f00150e.Add("ograve", 242);
			c0003d5.f00150d.Add(242, "ograve");
			c0003d5.f00150e.Add("oacute", 243);
			c0003d5.f00150d.Add(243, "oacute");
			c0003d5.f00150e.Add("ocirc", 244);
			c0003d5.f00150d.Add(244, "ocirc");
			c0003d5.f00150e.Add("otilde", 245);
			c0003d5.f00150d.Add(245, "otilde");
			c0003d5.f00150e.Add("ouml", 246);
			c0003d5.f00150d.Add(246, "ouml");
			c0003d5.f00150e.Add("divide", 247);
			c0003d5.f00150d.Add(247, "divide");
			c0003d5.f00150e.Add("oslash", 248);
			c0003d5.f00150d.Add(248, "oslash");
			c0003d5.f00150e.Add("ugrave", 249);
			c0003d5.f00150d.Add(249, "ugrave");
			c0003d5.f00150e.Add("uacute", 250);
			c0003d5.f00150d.Add(250, "uacute");
			c0003d5.f00150e.Add("ucirc", 251);
			c0003d5.f00150d.Add(251, "ucirc");
			c0003d5.f00150e.Add("uuml", 252);
			c0003d5.f00150d.Add(252, "uuml");
			c0003d5.f00150e.Add("yacute", 253);
			c0003d5.f00150d.Add(253, "yacute");
			c0003d5.f00150e.Add("thorn", 254);
			c0003d5.f00150d.Add(254, "thorn");
			c0003d5.f00150e.Add("yuml", 255);
			c0003d5.f00150d.Add(255, "yuml");
			c0003d5.f00150e.Add("fnof", 402);
			c0003d5.f00150d.Add(402, "fnof");
			c0003d5.f00150e.Add("Alpha", 913);
			c0003d5.f00150d.Add(913, "Alpha");
			c0003d5.f00150e.Add("Beta", 914);
			c0003d5.f00150d.Add(914, "Beta");
			c0003d5.f00150e.Add("Gamma", 915);
			c0003d5.f00150d.Add(915, "Gamma");
			c0003d5.f00150e.Add("Delta", 916);
			c0003d5.f00150d.Add(916, "Delta");
			c0003d5.f00150e.Add("Epsilon", 917);
			c0003d5.f00150d.Add(917, "Epsilon");
			c0003d5.f00150e.Add("Zeta", 918);
			c0003d5.f00150d.Add(918, "Zeta");
			c0003d5.f00150e.Add("Eta", 919);
			c0003d5.f00150d.Add(919, "Eta");
			c0003d5.f00150e.Add("Theta", 920);
			c0003d5.f00150d.Add(920, "Theta");
			c0003d5.f00150e.Add("Iota", 921);
			c0003d5.f00150d.Add(921, "Iota");
			c0003d5.f00150e.Add("Kappa", 922);
			c0003d5.f00150d.Add(922, "Kappa");
			c0003d5.f00150e.Add("Lambda", 923);
			c0003d5.f00150d.Add(923, "Lambda");
			c0003d5.f00150e.Add("Mu", 924);
			c0003d5.f00150d.Add(924, "Mu");
			c0003d5.f00150e.Add("Nu", 925);
			c0003d5.f00150d.Add(925, "Nu");
			c0003d5.f00150e.Add("Xi", 926);
			c0003d5.f00150d.Add(926, "Xi");
			c0003d5.f00150e.Add("Omicron", 927);
			c0003d5.f00150d.Add(927, "Omicron");
			c0003d5.f00150e.Add("Pi", 928);
			c0003d5.f00150d.Add(928, "Pi");
			c0003d5.f00150e.Add("Rho", 929);
			c0003d5.f00150d.Add(929, "Rho");
			c0003d5.f00150e.Add("Sigma", 931);
			c0003d5.f00150d.Add(931, "Sigma");
			c0003d5.f00150e.Add("Tau", 932);
			c0003d5.f00150d.Add(932, "Tau");
			c0003d5.f00150e.Add("Upsilon", 933);
			c0003d5.f00150d.Add(933, "Upsilon");
			c0003d5.f00150e.Add("Phi", 934);
			c0003d5.f00150d.Add(934, "Phi");
			c0003d5.f00150e.Add("Chi", 935);
			c0003d5.f00150d.Add(935, "Chi");
			c0003d5.f00150e.Add("Psi", 936);
			c0003d5.f00150d.Add(936, "Psi");
			c0003d5.f00150e.Add("Omega", 937);
			c0003d5.f00150d.Add(937, "Omega");
			c0003d5.f00150e.Add("alpha", 945);
			c0003d5.f00150d.Add(945, "alpha");
			c0003d5.f00150e.Add("beta", 946);
			c0003d5.f00150d.Add(946, "beta");
			c0003d5.f00150e.Add("gamma", 947);
			c0003d5.f00150d.Add(947, "gamma");
			c0003d5.f00150e.Add("delta", 948);
			c0003d5.f00150d.Add(948, "delta");
			c0003d5.f00150e.Add("epsilon", 949);
			c0003d5.f00150d.Add(949, "epsilon");
			c0003d5.f00150e.Add("zeta", 950);
			c0003d5.f00150d.Add(950, "zeta");
			c0003d5.f00150e.Add("eta", 951);
			c0003d5.f00150d.Add(951, "eta");
			c0003d5.f00150e.Add("theta", 952);
			c0003d5.f00150d.Add(952, "theta");
			c0003d5.f00150e.Add("iota", 953);
			c0003d5.f00150d.Add(953, "iota");
			c0003d5.f00150e.Add("kappa", 954);
			c0003d5.f00150d.Add(954, "kappa");
			c0003d5.f00150e.Add("lambda", 955);
			c0003d5.f00150d.Add(955, "lambda");
			c0003d5.f00150e.Add("mu", 956);
			c0003d5.f00150d.Add(956, "mu");
			c0003d5.f00150e.Add("nu", 957);
			c0003d5.f00150d.Add(957, "nu");
			c0003d5.f00150e.Add("xi", 958);
			c0003d5.f00150d.Add(958, "xi");
			c0003d5.f00150e.Add("omicron", 959);
			c0003d5.f00150d.Add(959, "omicron");
			c0003d5.f00150e.Add("pi", 960);
			c0003d5.f00150d.Add(960, "pi");
			c0003d5.f00150e.Add("rho", 961);
			c0003d5.f00150d.Add(961, "rho");
			c0003d5.f00150e.Add("sigmaf", 962);
			c0003d5.f00150d.Add(962, "sigmaf");
			c0003d5.f00150e.Add("sigma", 963);
			c0003d5.f00150d.Add(963, "sigma");
			c0003d5.f00150e.Add("tau", 964);
			c0003d5.f00150d.Add(964, "tau");
			c0003d5.f00150e.Add("upsilon", 965);
			c0003d5.f00150d.Add(965, "upsilon");
			c0003d5.f00150e.Add("phi", 966);
			c0003d5.f00150d.Add(966, "phi");
			c0003d5.f00150e.Add("chi", 967);
			c0003d5.f00150d.Add(967, "chi");
			c0003d5.f00150e.Add("psi", 968);
			c0003d5.f00150d.Add(968, "psi");
			c0003d5.f00150e.Add("omega", 969);
			c0003d5.f00150d.Add(969, "omega");
			c0003d5.f00150e.Add("thetasym", 977);
			c0003d5.f00150d.Add(977, "thetasym");
			c0003d5.f00150e.Add("upsih", 978);
			c0003d5.f00150d.Add(978, "upsih");
			c0003d5.f00150e.Add("piv", 982);
			c0003d5.f00150d.Add(982, "piv");
			c0003d5.f00150e.Add("bull", 8226);
			c0003d5.f00150d.Add(8226, "bull");
			c0003d5.f00150e.Add("hellip", 8230);
			c0003d5.f00150d.Add(8230, "hellip");
			c0003d5.f00150e.Add("prime", 8242);
			c0003d5.f00150d.Add(8242, "prime");
			c0003d5.f00150e.Add("Prime", 8243);
			c0003d5.f00150d.Add(8243, "Prime");
			c0003d5.f00150e.Add("oline", 8254);
			c0003d5.f00150d.Add(8254, "oline");
			c0003d5.f00150e.Add("frasl", 8260);
			c0003d5.f00150d.Add(8260, "frasl");
			c0003d5.f00150e.Add("weierp", 8472);
			c0003d5.f00150d.Add(8472, "weierp");
			c0003d5.f00150e.Add("image", 8465);
			c0003d5.f00150d.Add(8465, "image");
			c0003d5.f00150e.Add("real", 8476);
			c0003d5.f00150d.Add(8476, "real");
			c0003d5.f00150e.Add("trade", 8482);
			c0003d5.f00150d.Add(8482, "trade");
			c0003d5.f00150e.Add("alefsym", 8501);
			c0003d5.f00150d.Add(8501, "alefsym");
			c0003d5.f00150e.Add("larr", 8592);
			c0003d5.f00150d.Add(8592, "larr");
			c0003d5.f00150e.Add("uarr", 8593);
			c0003d5.f00150d.Add(8593, "uarr");
			c0003d5.f00150e.Add("rarr", 8594);
			c0003d5.f00150d.Add(8594, "rarr");
			c0003d5.f00150e.Add("darr", 8595);
			c0003d5.f00150d.Add(8595, "darr");
			c0003d5.f00150e.Add("harr", 8596);
			c0003d5.f00150d.Add(8596, "harr");
			c0003d5.f00150e.Add("crarr", 8629);
			c0003d5.f00150d.Add(8629, "crarr");
			c0003d5.f00150e.Add("lArr", 8656);
			c0003d5.f00150d.Add(8656, "lArr");
			c0003d5.f00150e.Add("uArr", 8657);
			c0003d5.f00150d.Add(8657, "uArr");
			c0003d5.f00150e.Add("rArr", 8658);
			c0003d5.f00150d.Add(8658, "rArr");
			c0003d5.f00150e.Add("dArr", 8659);
			c0003d5.f00150d.Add(8659, "dArr");
			c0003d5.f00150e.Add("hArr", 8660);
			c0003d5.f00150d.Add(8660, "hArr");
			c0003d5.f00150e.Add("forall", 8704);
			c0003d5.f00150d.Add(8704, "forall");
			c0003d5.f00150e.Add("part", 8706);
			c0003d5.f00150d.Add(8706, "part");
			c0003d5.f00150e.Add("exist", 8707);
			c0003d5.f00150d.Add(8707, "exist");
			c0003d5.f00150e.Add("empty", 8709);
			c0003d5.f00150d.Add(8709, "empty");
			c0003d5.f00150e.Add("nabla", 8711);
			c0003d5.f00150d.Add(8711, "nabla");
			c0003d5.f00150e.Add("isin", 8712);
			c0003d5.f00150d.Add(8712, "isin");
			c0003d5.f00150e.Add("notin", 8713);
			c0003d5.f00150d.Add(8713, "notin");
			c0003d5.f00150e.Add("ni", 8715);
			c0003d5.f00150d.Add(8715, "ni");
			c0003d5.f00150e.Add("prod", 8719);
			c0003d5.f00150d.Add(8719, "prod");
			c0003d5.f00150e.Add("sum", 8721);
			c0003d5.f00150d.Add(8721, "sum");
			c0003d5.f00150e.Add("minus", 8722);
			c0003d5.f00150d.Add(8722, "minus");
			c0003d5.f00150e.Add("lowast", 8727);
			c0003d5.f00150d.Add(8727, "lowast");
			c0003d5.f00150e.Add("radic", 8730);
			c0003d5.f00150d.Add(8730, "radic");
			c0003d5.f00150e.Add("prop", 8733);
			c0003d5.f00150d.Add(8733, "prop");
			c0003d5.f00150e.Add("infin", 8734);
			c0003d5.f00150d.Add(8734, "infin");
			c0003d5.f00150e.Add("ang", 8736);
			c0003d5.f00150d.Add(8736, "ang");
			c0003d5.f00150e.Add("and", 8743);
			c0003d5.f00150d.Add(8743, "and");
			c0003d5.f00150e.Add("or", 8744);
			c0003d5.f00150d.Add(8744, "or");
			c0003d5.f00150e.Add("cap", 8745);
			c0003d5.f00150d.Add(8745, "cap");
			c0003d5.f00150e.Add("cup", 8746);
			c0003d5.f00150d.Add(8746, "cup");
			c0003d5.f00150e.Add("int", 8747);
			c0003d5.f00150d.Add(8747, "int");
			c0003d5.f00150e.Add("there4", 8756);
			c0003d5.f00150d.Add(8756, "there4");
			c0003d5.f00150e.Add("sim", 8764);
			c0003d5.f00150d.Add(8764, "sim");
			c0003d5.f00150e.Add("cong", 8773);
			c0003d5.f00150d.Add(8773, "cong");
			c0003d5.f00150e.Add("asymp", 8776);
			c0003d5.f00150d.Add(8776, "asymp");
			c0003d5.f00150e.Add("ne", 8800);
			c0003d5.f00150d.Add(8800, "ne");
			c0003d5.f00150e.Add("equiv", 8801);
			c0003d5.f00150d.Add(8801, "equiv");
			c0003d5.f00150e.Add("le", 8804);
			c0003d5.f00150d.Add(8804, "le");
			c0003d5.f00150e.Add("ge", 8805);
			c0003d5.f00150d.Add(8805, "ge");
			c0003d5.f00150e.Add("sub", 8834);
			c0003d5.f00150d.Add(8834, "sub");
			c0003d5.f00150e.Add("sup", 8835);
			c0003d5.f00150d.Add(8835, "sup");
			c0003d5.f00150e.Add("nsub", 8836);
			c0003d5.f00150d.Add(8836, "nsub");
			c0003d5.f00150e.Add("sube", 8838);
			c0003d5.f00150d.Add(8838, "sube");
			c0003d5.f00150e.Add("supe", 8839);
			c0003d5.f00150d.Add(8839, "supe");
			c0003d5.f00150e.Add("oplus", 8853);
			c0003d5.f00150d.Add(8853, "oplus");
			c0003d5.f00150e.Add("otimes", 8855);
			c0003d5.f00150d.Add(8855, "otimes");
			c0003d5.f00150e.Add("perp", 8869);
			c0003d5.f00150d.Add(8869, "perp");
			c0003d5.f00150e.Add("sdot", 8901);
			c0003d5.f00150d.Add(8901, "sdot");
			c0003d5.f00150e.Add("lceil", 8968);
			c0003d5.f00150d.Add(8968, "lceil");
			c0003d5.f00150e.Add("rceil", 8969);
			c0003d5.f00150d.Add(8969, "rceil");
			c0003d5.f00150e.Add("lfloor", 8970);
			c0003d5.f00150d.Add(8970, "lfloor");
			c0003d5.f00150e.Add("rfloor", 8971);
			c0003d5.f00150d.Add(8971, "rfloor");
			c0003d5.f00150e.Add("lang", 9001);
			c0003d5.f00150d.Add(9001, "lang");
			c0003d5.f00150e.Add("rang", 9002);
			c0003d5.f00150d.Add(9002, "rang");
			c0003d5.f00150e.Add("loz", 9674);
			c0003d5.f00150d.Add(9674, "loz");
			c0003d5.f00150e.Add("spades", 9824);
			c0003d5.f00150d.Add(9824, "spades");
			c0003d5.f00150e.Add("clubs", 9827);
			c0003d5.f00150d.Add(9827, "clubs");
			c0003d5.f00150e.Add("hearts", 9829);
			c0003d5.f00150d.Add(9829, "hearts");
			c0003d5.f00150e.Add("diams", 9830);
			c0003d5.f00150d.Add(9830, "diams");
			c0003d5.f00150e.Add("quot", 34);
			c0003d5.f00150d.Add(34, "quot");
			c0003d5.f00150e.Add("amp", 38);
			c0003d5.f00150d.Add(38, "amp");
			c0003d5.f00150e.Add("lt", 60);
			c0003d5.f00150d.Add(60, "lt");
			c0003d5.f00150e.Add("gt", 62);
			c0003d5.f00150d.Add(62, "gt");
			c0003d5.f00150e.Add("OElig", 338);
			c0003d5.f00150d.Add(338, "OElig");
			c0003d5.f00150e.Add("oelig", 339);
			c0003d5.f00150d.Add(339, "oelig");
			c0003d5.f00150e.Add("Scaron", 352);
			c0003d5.f00150d.Add(352, "Scaron");
			c0003d5.f00150e.Add("scaron", 353);
			c0003d5.f00150d.Add(353, "scaron");
			c0003d5.f00150e.Add("Yuml", 376);
			c0003d5.f00150d.Add(376, "Yuml");
			c0003d5.f00150e.Add("circ", 710);
			c0003d5.f00150d.Add(710, "circ");
			c0003d5.f00150e.Add("tilde", 732);
			c0003d5.f00150d.Add(732, "tilde");
			c0003d5.f00150e.Add("ensp", 8194);
			c0003d5.f00150d.Add(8194, "ensp");
			c0003d5.f00150e.Add("emsp", 8195);
			c0003d5.f00150d.Add(8195, "emsp");
			c0003d5.f00150e.Add("thinsp", 8201);
			c0003d5.f00150d.Add(8201, "thinsp");
			c0003d5.f00150e.Add("zwnj", 8204);
			c0003d5.f00150d.Add(8204, "zwnj");
			c0003d5.f00150e.Add("zwj", 8205);
			c0003d5.f00150d.Add(8205, "zwj");
			c0003d5.f00150e.Add("lrm", 8206);
			c0003d5.f00150d.Add(8206, "lrm");
			c0003d5.f00150e.Add("rlm", 8207);
			c0003d5.f00150d.Add(8207, "rlm");
			c0003d5.f00150e.Add("ndash", 8211);
			c0003d5.f00150d.Add(8211, "ndash");
			c0003d5.f00150e.Add("mdash", 8212);
			c0003d5.f00150d.Add(8212, "mdash");
			c0003d5.f00150e.Add("lsquo", 8216);
			c0003d5.f00150d.Add(8216, "lsquo");
			c0003d5.f00150e.Add("rsquo", 8217);
			c0003d5.f00150d.Add(8217, "rsquo");
			c0003d5.f00150e.Add("sbquo", 8218);
			c0003d5.f00150d.Add(8218, "sbquo");
			c0003d5.f00150e.Add("ldquo", 8220);
			c0003d5.f00150d.Add(8220, "ldquo");
			c0003d5.f00150e.Add("rdquo", 8221);
			c0003d5.f00150d.Add(8221, "rdquo");
			c0003d5.f00150e.Add("bdquo", 8222);
			c0003d5.f00150d.Add(8222, "bdquo");
			c0003d5.f00150e.Add("dagger", 8224);
			c0003d5.f00150d.Add(8224, "dagger");
			c0003d5.f00150e.Add("Dagger", 8225);
			c0003d5.f00150d.Add(8225, "Dagger");
			c0003d5.f00150e.Add("permil", 8240);
			c0003d5.f00150d.Add(8240, "permil");
			c0003d5.f00150e.Add("lsaquo", 8249);
			c0003d5.f00150d.Add(8249, "lsaquo");
			c0003d5.f00150e.Add("rsaquo", 8250);
			c0003d5.f00150d.Add(8250, "rsaquo");
			c0003d5.f00150e.Add("euro", 8364);
			c0003d5.f00150d.Add(8364, "euro");
			c0003d5.f00150f = 9;
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x000D8560 File Offset: 0x000D6760
		internal static Hashtable p0002b9
		{
			get
			{
				return c0003d5.f00150d;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x060026A4 RID: 9892 RVA: 0x000D8568 File Offset: 0x000D6768
		internal static Hashtable p0002ba
		{
			get
			{
				return c0003d5.f00150e;
			}
		}

		// Token: 0x060026A5 RID: 9893 RVA: 0x000D8570 File Offset: 0x000D6770
		internal static c0003d3 m000bb2(c0003d3 p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("node");
			}
			c0003d3 c0003d = p0.m000b84(true);
			if (c0003d.p0002af)
			{
				c0003d5.m000bb2(c0003d.p0002b2);
			}
			if (c0003d.p0002b1)
			{
				c0003d5.m000bb2(c0003d.p0002ae);
			}
			else if (c0003d.p0002ab == enum0003d1.f000aba)
			{
				((c0003db)c0003d).p00007c = c0003d5.m000bb2(((c0003db)c0003d).p00007c, true, true);
			}
			return c0003d;
		}

		// Token: 0x060026A6 RID: 9894 RVA: 0x000D85E4 File Offset: 0x000D67E4
		private static void m000bb2(c0003e1 p0)
		{
			foreach (object obj in p0)
			{
				c0003da c0003da = (c0003da)obj;
				c0003da.p000158 = c0003d5.m000bb2(c0003da.p000158);
			}
		}

		// Token: 0x060026A7 RID: 9895 RVA: 0x000D8644 File Offset: 0x000D6844
		private static void m000bb2(c0003df p0)
		{
			foreach (object obj in p0)
			{
				c0003d3 c0003d = (c0003d3)obj;
				if (c0003d.p0002af)
				{
					c0003d5.m000bb2(c0003d.p0002b2);
				}
				if (c0003d.p0002b1)
				{
					c0003d5.m000bb2(c0003d.p0002ae);
				}
				else if (c0003d.p0002ab == enum0003d1.f000aba)
				{
					((c0003db)c0003d).p00007c = c0003d5.m000bb2(((c0003db)c0003d).p00007c, true, true);
				}
			}
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x000D86E0 File Offset: 0x000D68E0
		internal static string m000bb2(string p0)
		{
			return c0003d5.m000bb2(p0, true);
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x000D86EC File Offset: 0x000D68EC
		internal static string m000bb2(string p0, bool p1)
		{
			return c0003d5.m000bb2(p0, p1, false);
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x000D86F8 File Offset: 0x000D68F8
		internal static string m000bb2(string p0, bool p1, bool p2)
		{
			if (p0 == null)
			{
				return null;
			}
			if (p0.Length == 0)
			{
				return p0;
			}
			StringBuilder stringBuilder = new StringBuilder(p0.Length);
			for (int i = 0; i < p0.Length; i++)
			{
				int num = (int)p0[i];
				if (num > 127 || (p2 && (num == 34 || num == 38 || num == 60 || num == 62)))
				{
					string text = c0003d5.f00150d[num] as string;
					if (text == null || !p1)
					{
						stringBuilder.Append("&#" + num + ";");
					}
					else
					{
						stringBuilder.Append("&" + text + ";");
					}
				}
				else
				{
					stringBuilder.Append(p0[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000D87C4 File Offset: 0x000D69C4
		internal static string m000bb3(string p0)
		{
			if (p0 == null)
			{
				return null;
			}
			if (p0.Length == 0)
			{
				return p0;
			}
			StringBuilder stringBuilder = new StringBuilder(p0.Length);
			c0003d5.enum0003d8 enum0003d = c0003d5.enum0003d8.f000aba;
			StringBuilder stringBuilder2 = new StringBuilder(10);
			for (int i = 0; i < p0.Length; i++)
			{
				switch (enum0003d)
				{
				case c0003d5.enum0003d8.f000aba:
				{
					char c = p0[i];
					if (c == '&')
					{
						enum0003d = c0003d5.enum0003d8.f00151c;
					}
					else
					{
						stringBuilder.Append(p0[i]);
					}
					break;
				}
				case c0003d5.enum0003d8.f00151c:
				{
					char c2 = p0[i];
					if (c2 != '&')
					{
						if (c2 == ';')
						{
							if (stringBuilder2.Length == 0)
							{
								stringBuilder.Append("&;");
							}
							else
							{
								if (stringBuilder2[0] == '#')
								{
									try
									{
										if (stringBuilder2[1] == 'x' || stringBuilder2[1] == 'X')
										{
											string s = stringBuilder2.ToString(2, stringBuilder2.Length - 2);
											int value = int.Parse(s, NumberStyles.AllowHexSpecifier);
											stringBuilder.Append(Convert.ToChar(value));
										}
										else
										{
											string s2 = stringBuilder2.ToString(1, stringBuilder2.Length - 1);
											int value2 = int.Parse(s2);
											stringBuilder.Append(Convert.ToChar(value2));
										}
										goto IL_182;
									}
									catch
									{
										stringBuilder.Append("&" + stringBuilder2.ToString() + ";");
										goto IL_182;
									}
									goto IL_13C;
								}
								goto IL_13C;
								IL_182:
								stringBuilder2.Remove(0, stringBuilder2.Length);
								goto IL_190;
								IL_13C:
								object obj = c0003d5.f00150e[stringBuilder2.ToString()];
								if (obj == null)
								{
									stringBuilder.Append("&" + stringBuilder2 + ";");
									goto IL_182;
								}
								int value3 = (int)obj;
								stringBuilder.Append(Convert.ToChar(value3));
								goto IL_182;
							}
							IL_190:
							enum0003d = c0003d5.enum0003d8.f000aba;
						}
						else
						{
							stringBuilder2.Append(p0[i]);
							if (stringBuilder2.Length > c0003d5.f00150f)
							{
								enum0003d = c0003d5.enum0003d8.f000aba;
								stringBuilder.Append("&" + stringBuilder2);
								stringBuilder2.Remove(0, stringBuilder2.Length);
							}
						}
					}
					else
					{
						stringBuilder.Append("&" + stringBuilder2);
						stringBuilder2.Remove(0, stringBuilder2.Length);
					}
					break;
				}
				}
			}
			if (enum0003d == c0003d5.enum0003d8.f00151c)
			{
				stringBuilder.Append("&" + stringBuilder2);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400200D RID: 8205
		private static Hashtable f00150d = new Hashtable();

		// Token: 0x0400200E RID: 8206
		private static Hashtable f00150e = new Hashtable();

		// Token: 0x0400200F RID: 8207
		private static readonly int f00150f;

		// Token: 0x0200042E RID: 1070
		private enum enum0003d8
		{
			// Token: 0x04002011 RID: 8209
			f000aba,
			// Token: 0x04002012 RID: 8210
			f00151c
		}
	}
}
