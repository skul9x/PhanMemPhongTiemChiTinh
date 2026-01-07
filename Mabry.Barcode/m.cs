using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000019 RID: 25
internal class m : ak
{
	// Token: 0x0600008F RID: 143 RVA: 0x00007C68 File Offset: 0x00006C68
	public m()
	{
		this.d = this.a.d;
		this.e = this.b;
		this.g = Barcode.ChecksumStyles.Standard;
		this.h = "Extended Code 93";
	}

	// Token: 0x06000090 RID: 144 RVA: 0x00008244 File Offset: 0x00007244
	public override string a(string A_0)
	{
		return base.a(short.MaxValue, ak.a.b) + base.a(A_0) + base.a(32766, ak.a.b);
	}

	// Token: 0x06000091 RID: 145 RVA: 0x00008278 File Offset: 0x00007278
	public override string a(string A_0, Barcode.ChecksumStyles A_1)
	{
		return this.a.a(this.e(A_0), A_1);
	}

	// Token: 0x04000084 RID: 132
	private new ae a = new ae();

	// Token: 0x04000085 RID: 133
	private new h[] b = new h[]
	{
		new h(0, "ÛU"),
		new h(1, "ÚA"),
		new h(2, "ÚB"),
		new h(3, "ÚC"),
		new h(4, "ÚD"),
		new h(5, "ÚE"),
		new h(6, "ÚF"),
		new h(7, "ÚG"),
		new h(8, "ÚH"),
		new h(9, "ÚI"),
		new h(10, "ÚJ"),
		new h(11, "ÚK"),
		new h(12, "ÚL"),
		new h(13, "ÚM"),
		new h(14, "ÚN"),
		new h(15, "ÚO"),
		new h(16, "ÚP"),
		new h(17, "ÚQ"),
		new h(18, "ÚR"),
		new h(19, "ÚS"),
		new h(20, "ÚT"),
		new h(21, "ÚU"),
		new h(22, "ÚV"),
		new h(23, "ÚW"),
		new h(24, "ÚX"),
		new h(25, "ÚY"),
		new h(26, "ÚZ"),
		new h(27, "ÛA"),
		new h(28, "ÛB"),
		new h(29, "ÛC"),
		new h(30, "ÛD"),
		new h(31, "ÛE"),
		new h('!', "ÜA"),
		new h('"', "ÜB"),
		new h('#', "ÜC"),
		new h('$', "ÜD"),
		new h('%', "ÜE"),
		new h('&', "ÜF"),
		new h(39, "ÜG"),
		new h('(', "ÜH"),
		new h(')', "ÜI"),
		new h('*', "ÜJ"),
		new h('+', "ÜK"),
		new h(',', "ÜL"),
		new h('/', "ÜO"),
		new h(':', "ÜZ"),
		new h(';', "ÛF"),
		new h('<', "ÛG"),
		new h('=', "ÛH"),
		new h('>', "ÛI"),
		new h('?', "ÛJ"),
		new h('@', "ÛV"),
		new h('[', "ÛK"),
		new h('\\', "ÛL"),
		new h(']', "ÛM"),
		new h('^', "ÛN"),
		new h('_', "ÛO"),
		new h(96, "ÛW"),
		new h('a', "ÝA"),
		new h('b', "ÝB"),
		new h('c', "ÝC"),
		new h('d', "ÝD"),
		new h('e', "ÝE"),
		new h('f', "ÝF"),
		new h('g', "ÝG"),
		new h('h', "ÝH"),
		new h('i', "ÝI"),
		new h('j', "ÝJ"),
		new h('k', "ÝK"),
		new h('l', "ÝL"),
		new h('m', "ÝM"),
		new h('n', "ÝN"),
		new h('o', "ÝO"),
		new h('p', "ÝP"),
		new h('q', "ÝQ"),
		new h('r', "ÝR"),
		new h('s', "ÝS"),
		new h('t', "ÝT"),
		new h('u', "ÝU"),
		new h('v', "ÝV"),
		new h('w', "ÝW"),
		new h('x', "ÝX"),
		new h('y', "ÝY"),
		new h('z', "ÝZ"),
		new h('{', "ÛP"),
		new h('|', "ÛQ"),
		new h('}', "ÛR"),
		new h('~', "ÛS"),
		new h(127, "ÛT")
	};
}
