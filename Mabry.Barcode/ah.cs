using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000013 RID: 19
internal class ah : ak
{
	// Token: 0x06000080 RID: 128 RVA: 0x00005C48 File Offset: 0x00004C48
	public ah()
	{
		this.d = this.b;
		this.f = this.a;
		this.g = Barcode.ChecksumStyles.Standard;
		this.h = "Code 128C";
	}

	// Token: 0x06000081 RID: 129 RVA: 0x00006A54 File Offset: 0x00005A54
	public override string b(string A_0)
	{
		if (A_0 == null)
		{
			return "";
		}
		string text = base.c(A_0);
		if (text.Length % 2 == 1)
		{
			text = "0" + text;
		}
		int i = 0;
		string text2 = "";
		while (i < text.Length)
		{
			text2 += text.Substring(i, 2);
			i += 2;
		}
		return text2;
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00006ACC File Offset: 0x00005ACC
	public override string a(string A_0)
	{
		return base.a('\u008a', ak.a.b) + base.a(A_0) + base.a('\u008b', ak.a.b);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00006B00 File Offset: 0x00005B00
	public override string a(string A_0, Barcode.ChecksumStyles A_1)
	{
		return base.d('\u008a'.ToString() + A_0).Substring(1);
	}

	// Token: 0x0400007A RID: 122
	private new l[] a = new l[]
	{
		new l(0, "00"),
		new l(1, "01"),
		new l(2, "02"),
		new l(3, "03"),
		new l(4, "04"),
		new l(5, "05"),
		new l(6, "06"),
		new l(7, "07"),
		new l(8, "08"),
		new l(9, "09"),
		new l(10, "10"),
		new l(11, "11"),
		new l(12, "12"),
		new l(13, "13"),
		new l(14, "14"),
		new l(15, "15"),
		new l(16, "16"),
		new l(17, "17"),
		new l(18, "18"),
		new l(19, "19"),
		new l(20, "20"),
		new l(21, "21"),
		new l(22, "22"),
		new l(23, "23"),
		new l(24, "24"),
		new l(25, "25"),
		new l(26, "26"),
		new l(27, "27"),
		new l(28, "28"),
		new l(29, "29"),
		new l(30, "30"),
		new l(31, "31"),
		new l(32, "32"),
		new l(33, "33"),
		new l(34, "34"),
		new l(35, "35"),
		new l(36, "36"),
		new l(37, "37"),
		new l(38, "38"),
		new l(39, "39"),
		new l(40, "40"),
		new l(41, "41"),
		new l(42, "42"),
		new l(43, "43"),
		new l(44, "44"),
		new l(45, "45"),
		new l(46, "46"),
		new l(47, "47"),
		new l(48, "48"),
		new l(49, "49"),
		new l(50, "50"),
		new l(51, "51"),
		new l(52, "52"),
		new l(53, "53"),
		new l(54, "54"),
		new l(55, "55"),
		new l(56, "56"),
		new l(57, "57"),
		new l(58, "58"),
		new l(59, "59"),
		new l(60, "60"),
		new l(61, "61"),
		new l(62, "62"),
		new l(63, "63"),
		new l(64, "64"),
		new l(65, "65"),
		new l(66, "66"),
		new l(67, "67"),
		new l(68, "68"),
		new l(69, "69"),
		new l(70, "70"),
		new l(71, "71"),
		new l(72, "72"),
		new l(73, "73"),
		new l(74, "74"),
		new l(75, "75"),
		new l(76, "76"),
		new l(77, "77"),
		new l(78, "78"),
		new l(79, "79"),
		new l(80, "80"),
		new l(81, "81"),
		new l(82, "82"),
		new l(83, "83"),
		new l(84, "84"),
		new l(85, "85"),
		new l(86, "86"),
		new l(87, "87"),
		new l(88, "88"),
		new l(89, "89"),
		new l(90, "90"),
		new l(91, "91"),
		new l(92, "92"),
		new l(93, "93"),
		new l(94, "94"),
		new l(95, "95"),
		new l(96, "96"),
		new l(97, "97"),
		new l(98, "98"),
		new l(99, "99")
	};

	// Token: 0x0400007B RID: 123
	private new p[] b = new p[]
	{
		new p(0, "212222", 0),
		new p(1, "222122", 1),
		new p(2, "222221", 2),
		new p(3, "121223", 3),
		new p(4, "121322", 4),
		new p(5, "131222", 5),
		new p(6, "122213", 6),
		new p(7, "122312", 7),
		new p(8, "132212", 8),
		new p(9, "221213", 9),
		new p(10, "221312", 10),
		new p(11, "231212", 11),
		new p(12, "112232", 12),
		new p(13, "122132", 13),
		new p(14, "122231", 14),
		new p(15, "113222", 15),
		new p(16, "123122", 16),
		new p(17, "123221", 17),
		new p(18, "223211", 18),
		new p(19, "221132", 19),
		new p(20, "221231", 20),
		new p(21, "213212", 21),
		new p(22, "223112", 22),
		new p(23, "312131", 23),
		new p(24, "311222", 24),
		new p(25, "321122", 25),
		new p(26, "321221", 26),
		new p(27, "312212", 27),
		new p(28, "322112", 28),
		new p(29, "322211", 29),
		new p(30, "212123", 30),
		new p(31, "212321", 31),
		new p(32, "232121", 32),
		new p(33, "111323", 33),
		new p(34, "131123", 34),
		new p(35, "131321", 35),
		new p(36, "112313", 36),
		new p(37, "132113", 37),
		new p(38, "132311", 38),
		new p(39, "211313", 39),
		new p(40, "231113", 40),
		new p(41, "231311", 41),
		new p(42, "112133", 42),
		new p(43, "112331", 43),
		new p(44, "132131", 44),
		new p(45, "113123", 45),
		new p(46, "113321", 46),
		new p(47, "133121", 47),
		new p(48, "313121", 48),
		new p(49, "211331", 49),
		new p(50, "231131", 50),
		new p(51, "213113", 51),
		new p(52, "213311", 52),
		new p(53, "213131", 53),
		new p(54, "311123", 54),
		new p(55, "311321", 55),
		new p(56, "331121", 56),
		new p(57, "312113", 57),
		new p(58, "312311", 58),
		new p(59, "332111", 59),
		new p(60, "314111", 60),
		new p(61, "221411", 61),
		new p(62, "431111", 62),
		new p(63, "111224", 63),
		new p(64, "111422", 64),
		new p(65, "121124", 65),
		new p(66, "121421", 66),
		new p(67, "141122", 67),
		new p(68, "141221", 68),
		new p(69, "112214", 69),
		new p(70, "112412", 70),
		new p(71, "122114", 71),
		new p(72, "122411", 72),
		new p(73, "142112", 73),
		new p(74, "142211", 74),
		new p(75, "241211", 75),
		new p(76, "221114", 76),
		new p(77, "413111", 77),
		new p(78, "241112", 78),
		new p(79, "134111", 79),
		new p(80, "111242", 80),
		new p(81, "121142", 81),
		new p(82, "121241", 82),
		new p(83, "114212", 83),
		new p(84, "124112", 84),
		new p(85, "124211", 85),
		new p(86, "411212", 86),
		new p(87, "421112", 87),
		new p(88, "421211", 88),
		new p(89, "212141", 89),
		new p(90, "214121", 90),
		new p(91, "412121", 91),
		new p(92, "111143", 92),
		new p(93, "111341", 93),
		new p(94, "131141", 94),
		new p(95, "114113", 95),
		new p(96, "114311", 96),
		new p(97, "411113", 97),
		new p(98, "411311", 98),
		new p(99, "113141", 99),
		new p('\u0086', "114131", 100),
		new p('\u0085', "311141", 101),
		new p('\u0080', "411131", 102),
		new p('\u0088', "211412", 103),
		new p('\u0089', "211214", 104),
		new p('\u008a', "211232", 105),
		new p('\u008b', "2331112", 106)
	};
}
