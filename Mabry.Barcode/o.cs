using System;
using Mabry.Windows.Forms.Barcode;

// Token: 0x02000016 RID: 22
internal class o : ak
{
	// Token: 0x06000088 RID: 136 RVA: 0x00007064 File Offset: 0x00006064
	public o()
	{
		this.d = this.a.d;
		this.e = this.b;
		this.g = Barcode.ChecksumStyles.MOD43;
		this.h = "Extended Code 39";
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00007640 File Offset: 0x00006640
	public override string a(string A_0)
	{
		return base.a(short.MaxValue, this.a.e, ak.a.b) + base.a(A_0) + base.a(32766, this.a.e, ak.a.b);
	}

	// Token: 0x0400007F RID: 127
	private new w a = new w();

	// Token: 0x04000080 RID: 128
	public new h[] b = new h[]
	{
		new h(0, "%U"),
		new h(1, "$A"),
		new h(2, "$B"),
		new h(3, "$C"),
		new h(4, "$D"),
		new h(5, "$E"),
		new h(6, "$F"),
		new h(7, "$G"),
		new h(8, "$H"),
		new h(9, "$I"),
		new h(10, "$J"),
		new h(11, "$K"),
		new h(12, "$L"),
		new h(13, "$M"),
		new h(14, "$N"),
		new h(15, "$O"),
		new h(16, "$P"),
		new h(17, "$Q"),
		new h(18, "$R"),
		new h(19, "$S"),
		new h(20, "$T"),
		new h(21, "$U"),
		new h(22, "$V"),
		new h(23, "$W"),
		new h(24, "$X"),
		new h(25, "$Y"),
		new h(26, "$Z"),
		new h(27, "%A"),
		new h(28, "%B"),
		new h(29, "%C"),
		new h(30, "%D"),
		new h(31, "%E"),
		new h('!', "/A"),
		new h('"', "/B"),
		new h('#', "/C"),
		new h('$', "/D"),
		new h('%', "/E"),
		new h('&', "/F"),
		new h(39, "/G"),
		new h('(', "/H"),
		new h(')', "/I"),
		new h('*', "/J"),
		new h('+', "/K"),
		new h(',', "/L"),
		new h('/', "/O"),
		new h(':', "/Z"),
		new h(';', "%F"),
		new h('<', "%G"),
		new h('=', "%H"),
		new h('>', "%I"),
		new h('?', "%J"),
		new h('@', "%V"),
		new h('[', "%K"),
		new h('\\', "%L"),
		new h(']', "%M"),
		new h('^', "%N"),
		new h('_', "%O"),
		new h(96, "%W"),
		new h('a', "+A"),
		new h('b', "+B"),
		new h('c', "+C"),
		new h('d', "+D"),
		new h('e', "+E"),
		new h('f', "+F"),
		new h('g', "+G"),
		new h('h', "+H"),
		new h('i', "+I"),
		new h('j', "+J"),
		new h('k', "+K"),
		new h('l', "+L"),
		new h('m', "+M"),
		new h('n', "+N"),
		new h('o', "+O"),
		new h('p', "+P"),
		new h('q', "+Q"),
		new h('r', "+R"),
		new h('s', "+S"),
		new h('t', "+T"),
		new h('u', "+U"),
		new h('v', "+V"),
		new h('w', "+W"),
		new h('x', "+X"),
		new h('y', "+Y"),
		new h('z', "+Z"),
		new h('{', "%P"),
		new h('|', "%Q"),
		new h('}', "%R"),
		new h('~', "%S"),
		new h(127, "%T")
	};
}
