using System;
using System.Collections;
using System.Reflection;

// Token: 0x0200004D RID: 77
[DefaultMember("Item")]
internal class bz
{
	// Token: 0x060002DC RID: 732 RVA: 0x0001A7D2 File Offset: 0x000197D2
	public static bz a()
	{
		return bz.a;
	}

	// Token: 0x060002DD RID: 733 RVA: 0x0001A7D9 File Offset: 0x000197D9
	public cc a(ushort A_0)
	{
		return this.b[A_0] as cc;
	}

	// Token: 0x060002DE RID: 734 RVA: 0x0001A7F1 File Offset: 0x000197F1
	public cc b(string A_0)
	{
		return this.c[A_0.ToUpper()] as cc;
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0001A80C File Offset: 0x0001980C
	private bz()
	{
		this.a(0, "COUNT", bo.aj, x.b);
		this.a(1, "IF", bo.ak, x.b);
		this.a(2, "ISNA", bo.ak, x.b, 1);
		this.a(3, "ISERROR", bo.aj, x.b, 1);
		this.a(4, "SUM", bo.aj, x.b);
		this.a(5, "AVERAGE", bo.aj, x.b);
		this.a(6, "MIN", bo.aj, x.b);
		this.a(7, "MAX", bo.aj, x.b);
		this.a(8, "ROW", bo.aj, x.b);
		this.a(9, "COLUMN", bo.aj, x.b, 1);
		this.a(10, "NA", bo.ak, x.b, 0);
		this.a(11, "NPV", bo.ak, x.b);
		this.a(12, "STDEV", bo.aj, x.b);
		this.a(13, "DOLLAR", bo.ak, x.b);
		this.a(15, "SIN", bo.ak, x.b, 1);
		this.a(16, "COS", bo.ak, x.b, 1);
		this.a(17, "TAN", bo.ak, x.b, 1);
		this.a(18, "ARCTAN", bo.ak, x.b, 1);
		this.a(19, "PI", bo.ak, x.b, 0);
		this.a(20, "SQRT", bo.ak, x.b, 1);
		this.a(21, "EXP", bo.ak, x.b, 1);
		this.a(22, "LN", bo.ak, x.b, 1);
		this.a(23, "LOG10", bo.ak, x.b, 1);
		this.a(24, "ABS", bo.ak, x.b, 1);
		this.a(25, "INT", bo.ak, x.b, 1);
		this.a(26, "SIGN", bo.ak, x.b, 1);
		this.a(27, "ROUND", bo.ak, x.b, 2);
		this.a(28, "LOOKUP", bo.ak, x.b);
		this.a(29, "INDEX", bo.aj, x.b);
		this.a(30, "REPT", bo.ak, x.b, 2);
		this.a(31, "MID", bo.ak, x.b, 3);
		this.a(32, "LEN", bo.ak, x.b, 1);
		this.a(33, "VALUE", bo.ak, x.b, 1);
		this.a(34, "TRUE", bo.ak, x.b, 0);
		this.a(35, "FALSE", bo.ak, x.b, 0);
		this.a(36, "AND", bo.aj, x.b);
		this.a(37, "OR", bo.aj, x.b);
		this.a(38, "NOT", bo.ak, x.b, 1);
		this.a(39, "MOD", bo.ak, x.b, 2);
		this.a(40, "DCOUNT", bo.aj, x.b, 3);
		this.a(41, "DSUM", bo.aj, x.b, 3);
		this.a(42, "DAVERAGE", bo.aj, x.b, 3);
		this.a(43, "DMIN", bo.aj, x.b, 3);
		this.a(44, "DMAX", bo.aj, x.b, 3);
		this.a(45, "DSTDEV", bo.aj, x.b, 3);
		this.a(46, "VAR", bo.aj, x.b);
		this.a(47, "DVAR", bo.aj, x.b);
		this.a(48, "TEXT", bo.ak, x.b, 2);
		this.a(49, "LINEST", bo.aj, x.b);
		this.a(50, "TREND", bo.aj, x.b);
		this.a(51, "LOGEST", bo.aj, x.b);
		this.a(52, "GROWTH", bo.aj, x.b);
		this.a(56, "PV", bo.ak, x.b);
		this.a(57, "FV", bo.ak, x.b);
		this.a(58, "NPER", bo.ak, x.b);
		this.a(59, "PMT", bo.ak, x.b);
		this.a(60, "RATE", bo.ak, x.b);
		this.a(61, "MIRR", bo.aj, x.b, 3);
		this.a(62, "IRR", bo.aj, x.b);
		this.a(63, "RAND", bo.ak, x.b, 0);
		this.a(64, "MATCH", bo.ak, x.b);
		this.a(65, "DATE", bo.ak, x.b, 3);
		this.a(66, "TIME", bo.ak, x.b, 3);
		this.a(67, "DAY", bo.ak, x.b, 1);
		this.a(68, "MONTH", bo.ak, x.b, 1);
		this.a(69, "YEAR", bo.ak, x.b, 1);
		this.a(71, "HOUR", bo.ak, x.b, 1);
		this.a(72, "MINUTE", bo.ak, x.b, 1);
		this.a(73, "SECOND", bo.ak, x.b, 1);
		this.a(74, "NOW", bo.ak, x.b, 0);
		this.a(75, "AREAS", bo.aj, x.b, 1);
		this.a(76, "ROWS", bo.aj, x.b, 1);
		this.a(77, "COLUMNS", bo.aj, x.b, 1);
		this.a(78, "OFFSET", bo.aj, x.b);
		this.a(82, "SEARCH", bo.ak, x.b);
		this.a(86, "TYPE", bo.ak, x.b, 1);
		this.a(97, "ATAN2", bo.ak, x.b, 2);
		this.a(98, "ASIN", bo.ak, x.b, 1);
		this.a(99, "ACOS", bo.ak, x.b, 1);
		this.a(100, "CHOOSE", bo.ak, x.b);
		this.a(105, "ISREF", bo.aj, x.b, 1);
		this.a(109, "LOG", bo.ak, x.b);
		this.a(111, "CHAR", bo.ak, x.b, 1);
		this.a(112, "LOWER", bo.ak, x.b, 1);
		this.a(113, "UPPER", bo.ak, x.b, 1);
		this.a(114, "PROPER", bo.ak, x.b, 1);
		this.a(115, "LEFT", bo.ak, x.b);
		this.a(116, "RIGHT", bo.ak, x.b);
		this.a(117, "EXACT", bo.ak, x.b, 2);
		this.a(118, "TRIM", bo.ak, x.b, 1);
		this.a(119, "REPLACE", bo.ak, x.b, 4);
		this.a(120, "SUBSTITUTE", bo.ak, x.b);
		this.a(121, "CODE", bo.ak, x.b, 1);
		this.a(124, "FIND", bo.ak, x.b);
		this.a(126, "ISERR", bo.ak, x.b, 1);
		this.a(127, "ISTEXT", bo.ak, x.b, 1);
		this.a(128, "ISNUMBER", bo.ak, x.b, 1);
		this.a(129, "ISBLANK", bo.ak, x.b, 1);
		this.a(130, "T", bo.aj, x.b, 1);
		this.a(131, "N", bo.aj, x.b, 1);
		this.a(140, "DATEVALUE", bo.ak, x.b, 1);
		this.a(141, "TIMEVALUE", bo.ak, x.b, 1);
		this.a(142, "SLN", bo.ak, x.b, 3);
		this.a(143, "SYD", bo.ak, x.b, 4);
		this.a(144, "DDB", bo.ak, x.b);
		this.a(148, "INDIRECT", bo.ak, x.b);
		this.a(162, "CLEAN", bo.ak, x.b, 1);
		this.a(167, "IPMT", bo.ak, x.b);
		this.a(168, "PPMT", bo.ak, x.b);
		this.a(169, "COUNTA", bo.aj, x.b);
		this.a(183, "PRODUCT", bo.aj, x.b);
		this.a(184, "FACT", bo.ak, x.b, 1);
		this.a(191, "DPRODUCT", bo.aj, x.b, 3);
		this.a(192, "ISNONTEXT", bo.ak, x.b, 1);
		this.a(193, "STDEVP", bo.aj, x.b);
		this.a(194, "VARP", bo.aj, x.b);
		this.a(195, "DSTDEVP", bo.aj, x.b, 3);
		this.a(196, "DVARP", bo.aj, x.b, 3);
		this.a(198, "ISLOGICAL", bo.ak, x.b, 1);
		this.a(199, "DCOUNTA", bo.aj, x.b, 3);
		this.a(204, "USDOLLAR", bo.ak, x.b);
		this.a(205, "FINDB", bo.ak, x.b);
		this.a(206, "SEARCHB", bo.ak, x.b);
		this.a(207, "REPLACEB", bo.ak, x.b, 4);
		this.a(208, "LEFTB", bo.ak, x.b);
		this.a(209, "RIGHTB", bo.ak, x.b);
		this.a(210, "MIDB", bo.ak, x.b, 3);
		this.a(211, "LENB", bo.ak, x.b, 1);
		this.a(212, "ROUNDUP", bo.ak, x.b, 2);
		this.a(213, "ROUNDDOWN", bo.ak, x.b, 2);
		this.a(214, "ASC", bo.ak, x.b, 1);
		this.a(215, "DBSC", bo.ak, x.b, 1);
		this.a(197, "TRUNC", bo.ak, x.b);
		this.a(219, "ADDRESS", bo.ak, x.b);
		this.a(221, "TODAY", bo.ak, x.b, 0);
		this.a(222, "VDB", bo.ak, x.b);
		this.a(227, "MEDIAN", bo.aj, x.b);
		this.a(229, "SINH", bo.ak, x.b, 1);
		this.a(230, "COSH", bo.ak, x.b, 1);
		this.a(231, "TANH", bo.ak, x.b, 1);
		this.a(232, "ASINH", bo.ak, x.b, 1);
		this.a(233, "ACOSH", bo.ak, x.b, 1);
		this.a(234, "ATANH", bo.ak, x.b, 1);
		this.a(235, "DGET", bo.aj, x.b, 3);
		this.a(244, "INFO", bo.ak, x.b, 1);
		this.a(14, "FIXED", bo.ak, x.b, 2);
		this.a(216, "RANK", bo.ak, x.b);
		this.a(247, "DB", bo.ak, x.b);
		this.a(269, "AVEDEV", bo.aj, x.b);
		this.a(270, "BETADIST", bo.ak, x.b);
		this.a(271, "GAMMALN", bo.ak, x.b, 1);
		this.a(272, "BETAINV", bo.ak, x.b);
		this.a(273, "BINOMDIST", bo.ak, x.b, 4);
		this.a(274, "CHIDST", bo.ak, x.b, 2);
		this.a(275, "CHIINV", bo.ak, x.b, 2);
		this.a(276, "COMBIN", bo.ak, x.b, 2);
		this.a(277, "CONFIDENCE", bo.ak, x.b, 3);
		this.a(278, "CRITBINOM", bo.ak, x.b, 3);
		this.a(279, "EVEN", bo.ak, x.b, 1);
		this.a(280, "EXPONDIST", bo.ak, x.b, 3);
		this.a(281, "FDIST", bo.ak, x.b, 3);
		this.a(282, "FINV", bo.ak, x.b, 3);
		this.a(283, "FISHER", bo.ak, x.b, 1);
		this.a(284, "FISHERINV", bo.ak, x.b, 1);
		this.a(285, "FLOOR", bo.ak, x.b, 2);
		this.a(286, "GAMMADIST", bo.ak, x.b, 4);
		this.a(287, "GAMMAINV", bo.ak, x.b, 3);
		this.a(288, "CEILING", bo.ak, x.b, 2);
		this.a(289, "HYPGEOMVERT", bo.ak, x.b, 4);
		this.a(290, "LOGINV", bo.ak, x.b, 3);
		this.a(291, "NEGBINOMDIST", bo.ak, x.b, 3);
		this.a(292, "NORMDIST", bo.ak, x.b, 3);
		this.a(293, "NORMSDIST", bo.ak, x.b, 4);
		this.a(294, "NORMSDIST", bo.ak, x.b, 1);
		this.a(295, "NORMINV", bo.ak, x.b, 3);
		this.a(296, "MNORMSINV", bo.ak, x.b, 1);
		this.a(297, "STANDARDIZE", bo.ak, x.b, 3);
		this.a(298, "ODD", bo.ak, x.b, 1);
		this.a(299, "PERMUT", bo.ak, x.b, 2);
		this.a(300, "POISSON", bo.ak, x.b, 3);
		this.a(301, "TDIST", bo.ak, x.b, 3);
		this.a(302, "WEIBULL", bo.ak, x.b, 4);
		this.a(318, "DEVSQ", bo.aj, x.b);
		this.a(319, "GEOMEAN", bo.aj, x.b);
		this.a(320, "HARMEAN", bo.aj, x.b);
		this.a(321, "SUMSQ", bo.aj, x.b);
		this.a(322, "KURT", bo.aj, x.b);
		this.a(323, "SKEW", bo.aj, x.b);
		this.a(324, "ZTEST", bo.aj, x.b);
		this.a(325, "LARGE", bo.aj, x.b, 2);
		this.a(326, "SMALL", bo.aj, x.b, 2);
		this.a(327, "QUARTILE", bo.aj, x.b, 2);
		this.a(328, "PERCENTILE", bo.aj, x.b, 2);
		this.a(329, "PERCENTRANK", bo.aj, x.b);
		this.a(330, "MODE", bo.aj, x.b);
		this.a(331, "TRIMMEAN", bo.aj, x.b, 2);
		this.a(332, "TINV", bo.ak, x.b, 2);
		this.a(70, "WEEKDAY", bo.ak, x.b);
		this.a(101, "HLOOKUP", bo.ak, x.b);
		this.a(102, "VLOOKUP", bo.ak, x.b);
		this.a(220, "DAYS360", bo.ak, x.b);
		this.a(336, "CONCATENATE", bo.ak, x.b);
		this.a(337, "POWER", bo.ak, x.b, 2);
		this.a(342, "RADIANS", bo.ak, x.b, 1);
		this.a(343, "DEGREES", bo.ak, x.b, 1);
		this.a(344, "SUBTOTAL", bo.ak, x.b);
		this.a(345, "SUMIF", bo.aj, x.b);
		this.a(346, "COUNTIF", bo.aj, x.b, 2);
		this.a(347, "COUNTBLANK", bo.aj, x.b, 1);
		this.a(350, "ISPMT", bo.ak, x.b, 4);
		this.a(351, "DATEDIF", bo.ak, x.b, 3);
		this.a(352, "DATESTRING", bo.ak, x.b, 1);
		this.a(353, "NUMBERSTRING", bo.ak, x.b, 2);
		this.a(354, "ROMAN", bo.ak, x.b);
		this.a(359, "HYPERLINK", bo.ak, x.b);
		this.a(360, "PHONETIC", bo.aj, x.b, 1);
		this.a(361, "AVERAGE", bo.aj, x.b);
		this.a(362, "MAXA", bo.aj, x.b);
		this.a(363, "MINA", bo.aj, x.b);
		this.a(364, "STDEVPA", bo.aj, x.b);
		this.a(365, "VARPA", bo.aj, x.b);
		this.a(366, "STDEVA", bo.aj, x.b);
		this.a(367, "VARA", bo.aj, x.b);
		foreach (object obj in this.b.Values)
		{
			cc cc = obj as cc;
			this.d.Add(cc.d());
		}
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x0001B85E File Offset: 0x0001A85E
	public bool a(string A_0)
	{
		return this.b(A_0) != null;
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x0001B870 File Offset: 0x0001A870
	private void a(ushort A_0, string A_1, bo A_2, x A_3, byte A_4)
	{
		cc value = new cc(A_0, A_1, A_2, A_3, A_4);
		this.b[A_0] = value;
		this.c[A_1] = value;
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x0001B8AC File Offset: 0x0001A8AC
	private void a(ushort A_0, string A_1, bo A_2, x A_3)
	{
		cc value = new cc(A_0, A_1, A_2, A_3);
		this.b[A_0] = value;
		this.c[A_1] = value;
	}

	// Token: 0x0400021F RID: 543
	private static bz a = new bz();

	// Token: 0x04000220 RID: 544
	private readonly Hashtable b = new Hashtable();

	// Token: 0x04000221 RID: 545
	private readonly Hashtable c = new Hashtable();

	// Token: 0x04000222 RID: 546
	private readonly ArrayList d = new ArrayList();
}
