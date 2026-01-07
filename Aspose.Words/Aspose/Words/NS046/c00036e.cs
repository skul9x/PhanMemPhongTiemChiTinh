using System;
using System.Drawing;
using System.Text.RegularExpressions;
using Aspose.Words.Drawing;
using Aspose.Words.NS011;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS016;

namespace Aspose.Words.NS046
{
	// Token: 0x020003C7 RID: 967
	internal class c00036e : c00036c
	{
		// Token: 0x06002278 RID: 8824 RVA: 0x000B68FC File Offset: 0x000B4AFC
		internal c00036e(c000395 context, ShapeBase shape) : base(context)
		{
			this.f00012c = shape;
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x000B693C File Offset: 0x000B4B3C
		internal override void m000a4a()
		{
			if (base.p000276.p00000a != enum00039f.f001426)
			{
				return;
			}
			string key;
			switch (key = this.f001392)
			{
			case "shapetype":
				if (!this.f00012c.p0001bb)
				{
					this.f00012c.m001378((ShapeType)this.m00053d());
					return;
				}
				break;
			case "borderleftcolor":
				this.p00027b.SetAttr(924, this.m0002c7());
				return;
			case "borderrightcolor":
				this.p00027b.SetAttr(926, this.m0002c7());
				return;
			case "bordertopcolor":
				this.p00027b.SetAttr(923, this.m0002c7());
				return;
			case "borderbottomcolor":
				this.p00027b.SetAttr(925, this.m0002c7());
				return;
			case "posrelh":
				this.p00027b.SetAttr(912, (RelativeHorizontalPosition)this.m00053d());
				return;
			case "posrelv":
				this.p00027b.SetAttr(914, (RelativeVerticalPosition)this.m00053d());
				return;
			case "posh":
				this.p00027b.SetAttr(911, (HorizontalAlignment)this.m00053d());
				return;
			case "posv":
				this.p00027b.SetAttr(913, (VerticalAlignment)this.m00053d());
				return;
			case "fallowoverlap":
				this.p00027b.SetAttr(950, this.m000a52());
				return;
			case "fisbullet":
				this.p00027b.SetAttr(945, this.m000a52());
				return;
			case "rotation":
				this.p00027b.SetAttr(4, this.m00053d());
				return;
			case "ffliph":
				this.f001394 = this.m000a52();
				return;
			case "fflipv":
				this.f001395 = this.m000a52();
				return;
			case "frelfliph":
				this.f001396 = this.m000a52();
				return;
			case "frelflipv":
				this.f001397 = this.m000a52();
				return;
			case "wzname":
				this.p00027b.SetAttr(896, this.f001393);
				return;
			case "wzdescription":
				this.p00027b.SetAttr(897, this.f001393);
				return;
			case "dxwrapdistleft":
				this.p00027b.SetAttr(900, this.m00053d());
				return;
			case "dxwrapdistright":
				this.p00027b.SetAttr(902, this.m00053d());
				return;
			case "dywrapdisttop":
				this.p00027b.SetAttr(901, this.m00053d());
				return;
			case "dywrapdistbottom":
				this.p00027b.SetAttr(903, this.m00053d());
				return;
			case "fbehinddocument":
				this.p00027b.SetAttr(954, this.m000a52());
				return;
			case "fisbutton":
				this.p00027b.SetAttr(956, this.m000a52());
				return;
			case "fhidden":
				this.p00027b.SetAttr(958, this.m000a52());
				return;
			case "farrowheadsok":
				this.p00027b.SetAttr(507, this.m000a52());
				return;
			case "fdeleteattachedobject":
				this.p00027b.SetAttr(830, this.m000a52());
				return;
			case "feditedwrap":
				this.p00027b.SetAttr(953, this.m000a52());
				return;
			case "fhittestfill":
				this.p00027b.SetAttr(444, this.m000a52());
				return;
			case "fhittestline":
				this.p00027b.SetAttr(509, this.m000a52());
				return;
			case "fnofillhittest":
				this.p00027b.SetAttr(447, this.m000a52());
				return;
			case "fnolinedrawdash":
				this.p00027b.SetAttr(511, this.m000a52());
				return;
			case "foleicon":
				this.p00027b.SetAttr(826, this.m000a52());
				return;
			case "fondblclicknotify":
				this.p00027b.SetAttr(955, this.m000a52());
				return;
			case "foned":
				this.p00027b.SetAttr(957, this.m000a52());
				return;
			case "fpreferrelativeresize":
				this.p00027b.SetAttr(827, this.m000a52());
				return;
			case "fprint":
				this.p00027b.SetAttr(959, this.m000a52());
				return;
			case "hspnext":
			case "fillshadepreset":
				break;
			case "fscriptanchor":
				this.p00027b.SetAttr(952, this.m000a52());
				return;
			case "wzscript":
				this.p00027b.SetAttr(910, this.f001393);
				return;
			case "wzscriptextattr":
				this.p00027b.SetAttr(919, this.f001393);
				return;
			case "scriptlang":
				this.p00027b.SetAttr(920, this.m00053d());
				return;
			case "wzscriptlangattr":
				this.p00027b.SetAttr(922, this.f001393);
				return;
			case "flockrotation":
				this.p00027b.SetAttr(119, this.m000a52());
				return;
			case "flockposition":
				this.p00027b.SetAttr(121, this.m000a52());
				return;
			case "flockaspectratio":
				this.p00027b.SetAttr(120, this.m000a52());
				return;
			case "flockagainstselect":
				this.p00027b.SetAttr(122, this.m000a52());
				return;
			case "flockcropping":
				this.p00027b.SetAttr(123, this.m000a52());
				return;
			case "flockverticies":
				this.p00027b.SetAttr(124, this.m000a52());
				return;
			case "flocktext":
				this.p00027b.SetAttr(125, this.m000a52());
				return;
			case "flockadjusthandles":
				this.p00027b.SetAttr(126, this.m000a52());
				return;
			case "flockagainstgrouping":
				this.p00027b.SetAttr(127, this.m000a52());
				return;
			case "flockshapetype":
				this.p00027b.SetAttr(828, this.m000a52());
				return;
			case "dxtextleft":
				this.p00027b.SetAttr(129, this.m00053d());
				return;
			case "dxtextright":
				this.p00027b.SetAttr(131, this.m00053d());
				return;
			case "dytexttop":
				this.p00027b.SetAttr(130, this.m00053d());
				return;
			case "dytextbottom":
				this.p00027b.SetAttr(132, this.m00053d());
				return;
			case "wraptext":
				this.p00027b.SetAttr(133, (TextBoxWrapMode)this.m00053d());
				return;
			case "anchortext":
				this.p00027b.SetAttr(135, (enum0001a2)this.m00053d());
				return;
			case "txfltextflow":
				this.p00027b.SetAttr(136, (LayoutFlow)this.m00053d());
				return;
			case "cdirfont":
				this.p00027b.SetAttr(137, (enum0001a8)this.m00053d());
				return;
			case "fautotextmargin":
				this.p00027b.SetAttr(188, this.m000a52());
				return;
			case "scaletext":
				this.p00027b.SetAttr(134, this.m00053d());
				return;
			case "ltxid":
				this.p00027b.SetAttr(128, this.m00053d());
				return;
			case "frotatetext":
				this.p00027b.SetAttr(189, this.m000a52());
				return;
			case "fselecttext":
				this.p00027b.SetAttr(187, this.m000a52());
				return;
			case "ffitshapetotext":
				this.p00027b.SetAttr(190, this.m000a52());
				return;
			case "ffittexttoshape":
				this.p00027b.SetAttr(191, this.m000a52());
				return;
			case "gtextunicode":
				this.p00027b.SetAttr(192, this.f001393);
				return;
			case "gtextsize":
				this.p00027b.SetAttr(195, this.m00053d());
				return;
			case "gtextspacing":
				this.p00027b.SetAttr(196, this.m00053d());
				return;
			case "gtextfont":
				this.p00027b.SetAttr(197, this.f001393);
				return;
			case "fgtext":
				this.p00027b.SetAttr(241, this.m000a52());
				return;
			case "gtextfvertical":
				this.p00027b.SetAttr(242, this.m000a52());
				return;
			case "gtextfkern":
				this.p00027b.SetAttr(243, this.m000a52());
				return;
			case "gtextftight":
				this.p00027b.SetAttr(244, this.m000a52());
				return;
			case "gtextfstretch":
				this.p00027b.SetAttr(245, this.m000a52());
				return;
			case "gtextfshrinkfit":
				this.p00027b.SetAttr(246, this.m000a52());
				return;
			case "gtextfbestfit":
				this.p00027b.SetAttr(247, this.m000a52());
				return;
			case "gtextfnormalize":
				this.p00027b.SetAttr(248, this.m000a52());
				return;
			case "gtextfdxmeasure":
				this.p00027b.SetAttr(249, this.m000a52());
				return;
			case "gtextfbold":
				this.p00027b.SetAttr(250, this.m000a52());
				return;
			case "gtextfitalic":
				this.p00027b.SetAttr(251, this.m000a52());
				return;
			case "gtextfunderline":
				this.p00027b.SetAttr(252, this.m000a52());
				return;
			case "gtextfshadow":
				this.p00027b.SetAttr(253, this.m000a52());
				return;
			case "gtextfsmallcaps":
				this.p00027b.SetAttr(254, this.m000a52());
				return;
			case "gtextfstrikethrough":
				this.p00027b.SetAttr(255, this.m000a52());
				return;
			case "gtextfreverserows":
				this.p00027b.SetAttr(240, this.m000a52());
				return;
			case "gtextrtf":
				this.p00027b.SetAttr(193, this.m000a52());
				return;
			case "geoleft":
				this.f00012c.p000629 = this.m00053d();
				return;
			case "geotop":
				this.f00012c.p00062a = this.m00053d();
				return;
			case "georight":
				this.f00012c.m001383(this.m00053d() - this.f00012c.p000629);
				return;
			case "geobottom":
				this.f00012c.m001384(this.m00053d() - this.f00012c.p00062a);
				return;
			case "pverticies":
				this.p00027b.SetAttr(325, this.m000a56());
				return;
			case "psegmentinfo":
				this.p00027b.SetAttr(326, this.m000a53());
				return;
			case "cxk":
				this.p00027b.SetAttr(344, (enum0001ac)this.m00053d());
				return;
			case "pconnectionsites":
				this.p00027b.SetAttr(337, this.m000a56());
				return;
			case "shapepath":
				this.p00027b.SetAttr(324, (enum00023e)this.m00053d());
				return;
			case "padjusthandles":
				this.p00027b.SetAttr(341, this.m000a58());
				return;
			case "pguides":
				this.p00027b.SetAttr(342, this.m00057a());
				return;
			case "pinscribe":
				this.p00027b.SetAttr(343, this.m000a59());
				return;
			case "adjustvalue":
				this.p00027b.SetAttr(327, this.m00053d());
				return;
			case "adjust2value":
				this.p00027b.SetAttr(328, this.m00053d());
				return;
			case "adjust3value":
				this.p00027b.SetAttr(329, this.m00053d());
				return;
			case "adjust4value":
				this.p00027b.SetAttr(330, this.m00053d());
				return;
			case "adjust5value":
				this.p00027b.SetAttr(331, this.m00053d());
				return;
			case "adjust6value":
				this.p00027b.SetAttr(332, this.m00053d());
				return;
			case "adjust7value":
				this.p00027b.SetAttr(333, this.m00053d());
				return;
			case "adjust8value":
				this.p00027b.SetAttr(334, this.m00053d());
				return;
			case "adjust9value":
				this.p00027b.SetAttr(335, this.m00053d());
				return;
			case "adjust10value":
				this.p00027b.SetAttr(336, this.m00053d());
				return;
			case "fgtextok":
				this.p00027b.SetAttr(381, this.m000a52());
				return;
			case "ffillok":
				this.p00027b.SetAttr(383, this.m000a52());
				return;
			case "ffillshadeshapeok":
				this.p00027b.SetAttr(382, this.m000a52());
				return;
			case "flineok":
				this.p00027b.SetAttr(380, this.m000a52());
				return;
			case "fshadowok":
				this.p00027b.SetAttr(378, this.m000a52());
				return;
			case "f3dok":
				this.p00027b.SetAttr(379, this.m000a52());
				return;
			case "xlimo":
				this.p00027b.SetAttr(339, this.m00053d());
				return;
			case "ylimo":
				this.p00027b.SetAttr(340, this.m00053d());
				return;
			case "lidregroup":
				this.p00027b.SetAttr(904, this.m00053d());
				return;
			case "cropfromleft":
				this.p00027b.SetAttr(258, this.m00053d());
				return;
			case "cropfromright":
				this.p00027b.SetAttr(259, this.m00053d());
				return;
			case "cropfromtop":
				this.p00027b.SetAttr(256, this.m00053d());
				return;
			case "cropfrombottom":
				this.p00027b.SetAttr(257, this.m00053d());
				return;
			case "picturetransparent":
				this.p00027b.SetAttr(263, this.m0002c7());
				return;
			case "picturecontrast":
				this.p00027b.SetAttr(264, this.m00053d());
				return;
			case "picturebrightness":
				this.p00027b.SetAttr(265, this.m00053d());
				return;
			case "picturegamma":
				this.p00027b.SetAttr(266, this.m00053d());
				return;
			case "picturegray":
				this.p00027b.SetAttr(317, this.m000a52());
				return;
			case "picturebilevel":
				this.p00027b.SetAttr(318, this.m000a52());
				return;
			case "pictureactive":
				this.p00027b.SetAttr(319, this.m000a52());
				return;
			case "picturedblcrmod":
				this.p00027b.SetAttr(268, this.m00053d());
				return;
			case "picturefillcrmod":
				this.p00027b.SetAttr(269, this.m00053d());
				return;
			case "picturelinecrmod":
				this.p00027b.SetAttr(270, this.m00053d());
				return;
			case "pictureid":
				this.p00027b.SetAttr(267, this.m00053d());
				return;
			case "filltype":
				this.p00027b.SetAttr(384, (enum0001a9)this.m00053d());
				return;
			case "fillcolor":
				this.p00027b.SetAttr(385, this.m0002c7());
				return;
			case "fillopacity":
				this.p00027b.SetAttr(386, this.m00053d());
				return;
			case "fillbackcolor":
				this.p00027b.SetAttr(387, this.m0002c7());
				return;
			case "fillbackopacity":
				this.p00027b.SetAttr(388, this.m00053d());
				return;
			case "fillblipname":
				this.p00027b.SetAttr(391, this.f001393);
				return;
			case "fillangle":
				this.p00027b.SetAttr(395, this.m00053d());
				return;
			case "fillfocus":
				this.p00027b.SetAttr(396, this.m00053d());
				return;
			case "filltoleft":
				this.p00027b.SetAttr(397, this.m00053d());
				return;
			case "filltoright":
				this.p00027b.SetAttr(399, this.m00053d());
				return;
			case "filltotop":
				this.p00027b.SetAttr(398, this.m00053d());
				return;
			case "filltobottom":
				this.p00027b.SetAttr(400, this.m00053d());
				return;
			case "fillshadecolors":
				this.p00027b.SetAttr(407, this.m000a5a());
				return;
			case "fillshadetype":
				this.p00027b.SetAttr(412, (enum0002a5)this.m00053d());
				return;
			case "filloriginx":
				this.p00027b.SetAttr(408, this.m00053d());
				return;
			case "filloriginy":
				this.p00027b.SetAttr(409, this.m00053d());
				return;
			case "fillshapeoriginx":
				this.p00027b.SetAttr(410, this.m00053d());
				return;
			case "fillshapeoriginy":
				this.p00027b.SetAttr(411, this.m00053d());
				return;
			case "ffilled":
				this.p00027b.SetAttr(443, this.m000a52());
				return;
			case "fillcrmod":
				this.p00027b.SetAttr(389, this.m00053d());
				return;
			case "filldztype":
				this.p00027b.SetAttr(405, (enum0001aa)this.m00053d());
				return;
			case "fillshape":
				this.p00027b.SetAttr(445, this.m000a52());
				return;
			case "filluserect":
				this.p00027b.SetAttr(446, this.m000a52());
				return;
			case "frecolorfillaspicture":
				this.p00027b.SetAttr(441, this.m000a52());
				return;
			case "fuseshapeanchor":
				this.p00027b.SetAttr(442, this.m000a52());
				return;
			case "linecolor":
				this.p00027b.SetAttr(448, this.m0002c7());
				return;
			case "lineopacity":
				this.p00027b.SetAttr(449, this.m00053d());
				return;
			case "linebackcolor":
				this.p00027b.SetAttr(450, this.m0002c7());
				return;
			case "linetype":
				this.p00027b.SetAttr(452, (enum000295)this.m00053d());
				return;
			case "linefilldztype":
				this.p00027b.SetAttr(458, (enum0001aa)this.m00053d());
				return;
			case "linewidth":
				this.p00027b.SetAttr(459, this.m00053d());
				return;
			case "linestyle":
				this.p00027b.SetAttr(461, (ShapeLineStyle)this.m00053d());
				return;
			case "linedashing":
				this.p00027b.SetAttr(462, (DashStyle)this.m00053d());
				return;
			case "lineendcapstyle":
				this.p00027b.SetAttr(471, (EndCap)this.m00053d());
				return;
			case "linejoinstyle":
				this.p00027b.SetAttr(470, (JoinStyle)this.m00053d());
				return;
			case "linemiterlimit":
				this.p00027b.SetAttr(460, this.m00053d());
				return;
			case "linefillblipname":
				this.p00027b.SetAttr(454, this.f001393);
				return;
			case "linefillwidth":
				this.p00027b.SetAttr(456, this.m00053d());
				return;
			case "linefillheight":
				this.p00027b.SetAttr(457, this.m00053d());
				return;
			case "fline":
				this.p00027b.SetAttr(508, this.m000a52());
				return;
			case "linestartarrowhead":
				this.p00027b.SetAttr(464, (ArrowType)this.m00053d());
				return;
			case "lineendarrowhead":
				this.p00027b.SetAttr(465, (ArrowType)this.m00053d());
				return;
			case "linestartarrowwidth":
				this.p00027b.SetAttr(466, (ArrowWidth)this.m00053d());
				return;
			case "lineendarrowwidth":
				this.p00027b.SetAttr(468, (ArrowWidth)this.m00053d());
				return;
			case "linestartarrowlength":
				this.p00027b.SetAttr(467, (ArrowLength)this.m00053d());
				return;
			case "lineendarrowlength":
				this.p00027b.SetAttr(469, (ArrowLength)this.m00053d());
				return;
			case "shadowtype":
				this.p00027b.SetAttr(512, (enum000296)this.m00053d());
				return;
			case "shadowcolor":
				this.p00027b.SetAttr(513, this.m0002c7());
				return;
			case "shadowhighlight":
				this.p00027b.SetAttr(514, this.m0002c7());
				return;
			case "shadowopacity":
				this.p00027b.SetAttr(516, this.m00053d());
				return;
			case "shadowoffsetx":
				this.p00027b.SetAttr(517, this.m00053d());
				return;
			case "shadowoffsety":
				this.p00027b.SetAttr(518, this.m00053d());
				return;
			case "shadowsecondoffsetx":
				this.p00027b.SetAttr(519, this.m00053d());
				return;
			case "shadowsecondoffsety":
				this.p00027b.SetAttr(520, this.m00053d());
				return;
			case "shadowscalextox":
				this.p00027b.SetAttr(521, this.m00053d());
				return;
			case "shadowscaleytox":
				this.p00027b.SetAttr(522, this.m00053d());
				return;
			case "shadowscalextoy":
				this.p00027b.SetAttr(523, this.m00053d());
				return;
			case "shadowscaleytoy":
				this.p00027b.SetAttr(524, this.m00053d());
				return;
			case "shadowperspectivex":
				this.p00027b.SetAttr(525, this.m00053d());
				return;
			case "shadowperspectivey":
				this.p00027b.SetAttr(526, this.m00053d());
				return;
			case "shadowweight":
				this.p00027b.SetAttr(527, this.m00053d());
				return;
			case "shadoworiginx":
				this.p00027b.SetAttr(528, this.m00053d());
				return;
			case "shadoworiginy":
				this.p00027b.SetAttr(529, this.m00053d());
				return;
			case "fshadow":
				this.p00027b.SetAttr(574, this.m000a52());
				return;
			case "shadowcrmod":
				this.p00027b.SetAttr(515, this.m00053d());
				return;
			case "fshadowobscured":
				this.p00027b.SetAttr(575, this.m000a52());
				return;
			case "c3dspecularamt":
				this.p00027b.SetAttr(640, this.m00053d());
				return;
			case "c3ddiffuseamt":
				this.p00027b.SetAttr(641, this.m00053d());
				return;
			case "c3dshininess":
				this.p00027b.SetAttr(642, this.m00053d());
				return;
			case "c3dedgethickness":
				this.p00027b.SetAttr(643, this.m00053d());
				return;
			case "c3dextrudeforward":
				this.p00027b.SetAttr(644, this.m00053d());
				return;
			case "c3dextrudebackward":
				this.p00027b.SetAttr(645, this.m00053d());
				return;
			case "c3dextrusioncolor":
				this.p00027b.SetAttr(647, this.m0002c7());
				return;
			case "f3d":
				this.p00027b.SetAttr(700, this.m000a52());
				return;
			case "fc3dmetallic":
				this.p00027b.SetAttr(701, this.m000a52());
				return;
			case "c3dextrudeplane":
				this.p00027b.SetAttr(646, (enum000298)this.m00053d());
				return;
			case "fc3duseextrusioncolor":
				this.p00027b.SetAttr(702, this.m000a52());
				return;
			case "fc3dlightface":
				this.p00027b.SetAttr(703, this.m000a52());
				return;
			case "c3dxrotationangle":
				this.p00027b.SetAttr(705, this.m00053d());
				return;
			case "c3dyrotationangle":
				this.p00027b.SetAttr(704, this.m00053d());
				return;
			case "c3drotationaxisx":
				this.p00027b.SetAttr(706, this.m00053d());
				return;
			case "c3drotationaxisy":
				this.p00027b.SetAttr(707, this.m00053d());
				return;
			case "c3drotationaxisz":
				this.p00027b.SetAttr(708, this.m00053d());
				return;
			case "c3drotationangle":
				this.p00027b.SetAttr(709, this.m00053d());
				return;
			case "fc3drotationcenterauto":
				this.p00027b.SetAttr(764, this.m000a52());
				return;
			case "c3drotationcenterx":
				this.p00027b.SetAttr(710, this.m00053d());
				return;
			case "c3drotationcentery":
				this.p00027b.SetAttr(711, this.m00053d());
				return;
			case "c3drotationcenterz":
				this.p00027b.SetAttr(712, this.m00053d());
				return;
			case "c3drendermode":
				this.p00027b.SetAttr(713, (enum000299)this.m00053d());
				return;
			case "c3dxviewpoint":
				this.p00027b.SetAttr(715, this.m00053d());
				return;
			case "c3dyviewpoint":
				this.p00027b.SetAttr(716, this.m00053d());
				return;
			case "c3dzviewpoint":
				this.p00027b.SetAttr(717, this.m00053d());
				return;
			case "c3doriginx":
				this.p00027b.SetAttr(718, this.m00053d());
				return;
			case "c3doriginy":
				this.p00027b.SetAttr(719, this.m00053d());
				return;
			case "c3dskewangle":
				this.p00027b.SetAttr(720, this.m00053d());
				return;
			case "c3dskewamount":
				this.p00027b.SetAttr(721, this.m00053d());
				return;
			case "c3dambientintensity":
				this.p00027b.SetAttr(722, this.m00053d());
				return;
			case "c3dkeyx":
				this.p00027b.SetAttr(723, this.m00053d());
				return;
			case "c3dkeyy":
				this.p00027b.SetAttr(724, this.m00053d());
				return;
			case "c3dkeyz":
				this.p00027b.SetAttr(725, this.m00053d());
				return;
			case "c3dkeyintensity":
				this.p00027b.SetAttr(726, this.m00053d());
				return;
			case "c3dfillx":
				this.p00027b.SetAttr(727, this.m00053d());
				return;
			case "c3dfilly":
				this.p00027b.SetAttr(728, this.m00053d());
				return;
			case "c3dfillz":
				this.p00027b.SetAttr(729, this.m00053d());
				return;
			case "c3dfillintensity":
				this.p00027b.SetAttr(730, this.m00053d());
				return;
			case "fc3dparallel":
				this.p00027b.SetAttr(765, this.m000a52());
				return;
			case "fc3dkeyharsh":
				this.p00027b.SetAttr(766, this.m000a52());
				return;
			case "fc3dfillharsh":
				this.p00027b.SetAttr(767, this.m000a52());
				return;
			case "c3dcrmod":
				this.p00027b.SetAttr(648, this.m00053d());
				return;
			case "c3dtolerance":
				this.p00027b.SetAttr(714, this.m00053d());
				return;
			case "fc3dconstrainrotation":
				this.p00027b.SetAttr(763, this.m000a52());
				return;
			case "perspectiveoffsetx":
				this.p00027b.SetAttr(577, this.m00053d());
				return;
			case "perspectiveoffsety":
				this.p00027b.SetAttr(578, this.m00053d());
				return;
			case "perspectiveoriginx":
				this.p00027b.SetAttr(586, this.m00053d());
				return;
			case "perspectiveoriginy":
				this.p00027b.SetAttr(587, this.m00053d());
				return;
			case "perspectiveperspectivex":
				this.p00027b.SetAttr(583, this.m00053d());
				return;
			case "perspectiveperspectivey":
				this.p00027b.SetAttr(584, this.m00053d());
				return;
			case "perspectivescalextox":
				this.p00027b.SetAttr(579, this.m00053d());
				return;
			case "perspectivescalextoy":
				this.p00027b.SetAttr(581, this.m00053d());
				return;
			case "perspectivescaleytox":
				this.p00027b.SetAttr(580, this.m00053d());
				return;
			case "perspectivescaleytoy":
				this.p00027b.SetAttr(582, this.m00053d());
				return;
			case "perspectivetype":
				this.p00027b.SetAttr(576, (enum000297)this.m00053d());
				return;
			case "perspectiveweight":
				this.p00027b.SetAttr(585, this.m00053d());
				return;
			case "fperspective":
				this.p00027b.SetAttr(639, this.m000a52());
				return;
			case "spcot":
				this.p00027b.SetAttr(832, (enum00029d)this.m00053d());
				return;
			case "dxycalloutgap":
				this.p00027b.SetAttr(833, this.m00053d());
				return;
			case "spcoa":
				this.p00027b.SetAttr(834, (enum00029e)this.m00053d());
				return;
			case "spcod":
				this.p00027b.SetAttr(835, (enum0001bf)this.m00053d());
				return;
			case "dxycalloutdropspecified":
				this.p00027b.SetAttr(836, this.m00053d());
				return;
			case "dxycalloutlengthspecified":
				this.p00027b.SetAttr(837, this.m00053d());
				return;
			case "fcallout":
				this.p00027b.SetAttr(889, this.m000a52());
				return;
			case "fcalloutaccentbar":
				this.p00027b.SetAttr(890, this.m000a52());
				return;
			case "fcallouttextborder":
				this.p00027b.SetAttr(891, this.m000a52());
				return;
			case "fcalloutdropauto":
				this.p00027b.SetAttr(894, this.m000a52());
				return;
			case "fcalloutlengthspecified":
				this.p00027b.SetAttr(895, this.m000a52());
				return;
			case "fcalloutminusx":
				this.p00027b.SetAttr(892, this.m000a52());
				return;
			case "fcalloutminusy":
				this.p00027b.SetAttr(893, this.m000a52());
				return;
			case "cxstyle":
				this.p00027b.SetAttr(771, (enum0001a3)this.m00053d());
				return;
			case "dgmt":
				this.p00027b.SetAttr(1280, (enum000294)this.m00053d());
				return;
			case "dgmtstyle":
				this.p00027b.SetAttr(1281, this.m00053d());
				return;
			case "prelationtbl":
				this.p00027b.SetAttr(1284, this.m000a5b());
				return;
			case "dgmscalex":
				this.p00027b.SetAttr(1285, this.m00053d());
				return;
			case "dgmscaley":
				this.p00027b.SetAttr(1286, this.m00053d());
				return;
			case "dgmdefaultfontsize":
				this.p00027b.SetAttr(1287, this.m00053d());
				return;
			case "dgmconstrainbounds":
				this.p00027b.SetAttr(1288, this.m000544());
				return;
			case "fdolayout":
				this.p00027b.SetAttr(1342, this.m000a52());
				return;
			case "fdoformat":
				this.p00027b.SetAttr(1340, this.m000a52());
				return;
			case "dgmlayout":
				this.p00027b.SetAttr(777, (enum00029a)this.m00053d());
				return;
			case "dgmnodekind":
				this.p00027b.SetAttr(778, (enum00029b)this.m00053d());
				return;
			case "freverse":
				this.p00027b.SetAttr(1341, this.m000a52());
				return;
			case "bwmode":
				this.p00027b.SetAttr(772, (enum0001a6)this.m00053d());
				return;
			case "bwmodebw":
				this.p00027b.SetAttr(774, (enum0001a6)this.m00053d());
				return;
			case "bwmodepurebw":
				this.p00027b.SetAttr(773, (enum0001a6)this.m00053d());
				return;
			case "fhorizrule":
				this.p00027b.SetAttr(948, this.m000a52());
				return;
			case "dxwidthhr":
				this.f00012c.m001379(c00026e.m000806(this.m00053d()));
				return;
			case "dxheighthr":
				this.f00012c.m00137b(c00026e.m000806(this.m00053d()));
				return;
			case "alignhr":
				this.p00027b.SetAttr(916, (enum000233)this.m00053d());
				return;
			case "fnoshadehr":
				this.p00027b.SetAttr(947, this.m000a52());
				return;
			case "fstandardhr":
				this.p00027b.SetAttr(946, this.m000a52());
				return;
			case "pcthr":
				this.p00027b.SetAttr(915, this.m00053d());
				return;
			case "wztooltip":
				this.p00027b.SetAttr(909, this.f001393);
				return;
			case "flayoutincell":
				this.p00027b.SetAttr(944, this.m000a52());
				return;
			case "groupleft":
				this.f000926 = this.m00053d();
				return;
			case "groupright":
				this.f000928 = this.m00053d();
				return;
			case "grouptop":
				this.f000927 = this.m00053d();
				return;
			case "groupbottom":
				this.f000929 = this.m00053d();
				return;
			case "relleft":
				this.f000926 = this.m00053d();
				return;
			case "relright":
				this.f000928 = this.m00053d();
				return;
			case "reltop":
				this.f000927 = this.m00053d();
				return;
			case "relbottom":
				this.f000929 = this.m00053d();
				return;
			case "pibflags":
				this.f001398 = this.m00053d();
				return;
			case "pibname":
				this.f000175 = this.f001393;
				return;
			case "fpseudoinline":
				this.f001399 = true;
				break;

				return;
			}
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x000BA05C File Offset: 0x000B825C
		internal override void m000a4e(c000389 p0)
		{
			switch (base.p000276.p00000a)
			{
			case enum00039f.f001427:
				this.f001392 = p0.m000a80().ToLower();
				return;
			case enum00039f.f001428:
				this.f001393 = p0.m000a80();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x000BA0A8 File Offset: 0x000B82A8
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			switch (p00000a)
			{
			case enum00039f.f001427:
			case enum00039f.f001428:
				return this;
			case enum00039f.f001429:
				if (!(this.f001392 == "pihlshape"))
				{
					return null;
				}
				return new c00036a(base.p000275, this.f00012c);
			default:
				if (p00000a != enum00039f.f0008eb)
				{
					return null;
				}
				return this.m000a50();
			}
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x000BA108 File Offset: 0x000B8308
		private c00036b m000a50()
		{
			string a;
			if ((a = this.f001392) != null)
			{
				if (a == "pib")
				{
					if (!this.f00012c.p0001bb)
					{
						this.f00012c.m001378(ShapeType.Image);
					}
					return new c00036b(base.p000275, (Shape)this.f00012c);
				}
				if (a == "fillblip")
				{
					return new c00036b(base.p000275, (Shape)this.f00012c, 4111);
				}
				if (a == "linefillblip")
				{
					return new c00036b(base.p000275, (Shape)this.f00012c, 4110);
				}
			}
			return null;
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x000BA1B8 File Offset: 0x000B83B8
		internal void m000a51()
		{
			if (!this.f00012c.IsTopLevel)
			{
				GroupShape groupShape = (GroupShape)this.f00012c.ParentNode;
				bool flag = (groupShape.FlipOrientation & FlipOrientation.Horizontal) != FlipOrientation.None;
				bool flag2 = (groupShape.FlipOrientation & FlipOrientation.Vertical) != FlipOrientation.None;
				this.f001394 = (flag ^ this.f001396);
				this.f001395 = (flag2 ^ this.f001397);
			}
			FlipOrientation flipOrientation = FlipOrientation.None;
			if (this.f001394 && this.f001395)
			{
				flipOrientation = FlipOrientation.Both;
			}
			else if (this.f001394)
			{
				flipOrientation = FlipOrientation.Horizontal;
			}
			else if (this.f001395)
			{
				flipOrientation = FlipOrientation.Vertical;
			}
			this.p00027b.SetAttr(4096, flipOrientation);
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x000BA260 File Offset: 0x000B8460
		private int m00053d()
		{
			int result;
			if (!c0001c3.m000657(this.f001393, out result))
			{
				result = 0;
			}
			return result;
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000BA280 File Offset: 0x000B8480
		private bool m000a52()
		{
			return this.m00053d() != 0;
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000BA290 File Offset: 0x000B8490
		private Color m0002c7()
		{
			return c00004d.m00009d(this.m00053d());
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000BA2A0 File Offset: 0x000B84A0
		private c0002a2[] m000a53()
		{
			MatchCollection matchCollection = c00036e.f00139b.Matches(this.f001393.Trim());
			int num = int.Parse(matchCollection[1].Groups[1].Value);
			c0002a2[] array = new c0002a2[num];
			for (int i = 0; i < num; i++)
			{
				int p = int.Parse(matchCollection[2 + i].Groups[1].Value);
				array[i] = c00026b.m0007ed(p);
			}
			return array;
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000BA328 File Offset: 0x000B8528
		private int[] m000544()
		{
			MatchCollection matchCollection = c00036e.f00139b.Matches(this.f001393.Trim());
			int num = int.Parse(matchCollection[1].Groups[1].Value);
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = int.Parse(matchCollection[2 + i].Groups[1].Value);
			}
			return array;
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000BA3A0 File Offset: 0x000B85A0
		private int[] m000a54()
		{
			MatchCollection matchCollection = c00036e.f00139c.Matches(this.f001393.Trim());
			int num = int.Parse(matchCollection[1].Groups[1].Value);
			int[] array = new int[num * 2];
			for (int i = 0; i < num; i++)
			{
				array[i * 2] = int.Parse(matchCollection[2 + i * 2].Groups[1].Value);
				array[i * 2 + 1] = int.Parse(matchCollection[2 + i * 2 + 1].Groups[1].Value);
			}
			return array;
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000BA444 File Offset: 0x000B8644
		private static int m000a55(c00036f p0)
		{
			int result = (int)p0.m00053f();
			p0.m00053f();
			p0.m00053f();
			return result;
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000BA468 File Offset: 0x000B8668
		private c0002a3[] m000a56()
		{
			int[] array = this.m000a54();
			c0002a3[] array2 = new c0002a3[array.Length / 2];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].f000cdc = c00026a.m0007e6(array[i * 2]);
				array2[i].f000cdd = c00026a.m0007e6(array[i * 2 + 1]);
			}
			return array2;
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x000BA4C4 File Offset: 0x000B86C4
		private void m000a57()
		{
			Match match = c00036e.f00139a.Match(this.f001393);
			this.f001393 = match.Groups[1].Value;
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x000BA4FC File Offset: 0x000B86FC
		private c000191[] m000a58()
		{
			this.m000a57();
			c00036f c00036f = new c00036f(this.f001393);
			int num = c00036e.m000a55(c00036f);
			c000191[] array = new c000191[num];
			for (int i = 0; i < num; i++)
			{
				array[i].m00053c(c00036f.m00053d());
				array[i].f0007dc.f00075f = c00036f.m00053d();
				array[i].f0007dd.f00075f = c00036f.m00053d();
				array[i].f0007de.f00075f = c00036f.m00053d();
				array[i].f0007df.f00075f = c00036f.m00053d();
				array[i].f0007e0.f00075f = c00036f.m00053d();
				array[i].f0007e1.f00075f = c00036f.m00053d();
				array[i].f0007e2.f00075f = c00036f.m00053d();
				array[i].f0007e3.f00075f = c00036f.m00053d();
			}
			return array;
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000BA608 File Offset: 0x000B8808
		private c000193[] m00057a()
		{
			int[] array = this.m000a54();
			c000193[] array2 = new c000193[array.Length / 2];
			for (int i = 0; i < array2.Length; i++)
			{
				int num = array[i * 2];
				array2[i].f000897 = (enum000189)(num & 255);
				array2[i].f000088 = (num >> 8 & 255);
				array2[i].f000898 = (num >> 16 & 65535);
				int num2 = array[i * 2 + 1];
				array2[i].f000899 = (num2 & 65535);
				array2[i].f00089a = (num2 >> 16 & 65535);
			}
			return array2;
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000BA6B4 File Offset: 0x000B88B4
		private c000190 m000a59()
		{
			this.m000a57();
			c00036f c00036f = new c00036f(this.f001393);
			c00036e.m000a55(c00036f);
			return new c000190
			{
				f0007d2 = c00026a.m0007e6(c00036f.m00053d()),
				f000098 = c00026a.m0007e6(c00036f.m00053d()),
				f0007d3 = c00026a.m0007e6(c00036f.m00053d()),
				f0007d4 = c00026a.m0007e6(c00036f.m00053d())
			};
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000BA72C File Offset: 0x000B892C
		private c0002a4[] m000a5a()
		{
			int[] array = this.m000a54();
			c0002a4[] array2 = new c0002a4[array.Length / 2];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].f0008dd = c00004d.m00009d(array[i * 2]);
				array2[i].f000cde = array[i * 2 + 1];
			}
			return array2;
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x000BA784 File Offset: 0x000B8984
		private c0001c6[] m000a5b()
		{
			this.m000a57();
			c00036f c00036f = new c00036f(this.f001393);
			int num = c00036e.m000a55(c00036f);
			c0001c6[] array = new c0001c6[num];
			for (int i = 0; i < num; i++)
			{
				array[i].f000944 = c00036f.m00053d();
				array[i].f000945 = c00036f.m00053d();
				array[i].f000946 = c00036f.m00053d();
			}
			return array;
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x000BA7F4 File Offset: 0x000B89F4
		internal int p000171
		{
			get
			{
				return this.f000926;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x000BA7FC File Offset: 0x000B89FC
		internal int p000172
		{
			get
			{
				return this.f000927;
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x000BA804 File Offset: 0x000B8A04
		internal int p0000e9
		{
			get
			{
				return this.f000928 - this.f000926;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002290 RID: 8848 RVA: 0x000BA814 File Offset: 0x000B8A14
		internal int p0000b3
		{
			get
			{
				return this.f000929 - this.f000927;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002291 RID: 8849 RVA: 0x000BA824 File Offset: 0x000B8A24
		internal bool p000279
		{
			get
			{
				return this.f001398 != 0;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002292 RID: 8850 RVA: 0x000BA834 File Offset: 0x000B8A34
		internal string p00003e
		{
			get
			{
				return this.f000175;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x000BA83C File Offset: 0x000B8A3C
		internal bool p00027a
		{
			get
			{
				return this.f001399;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x000BA844 File Offset: 0x000B8A44
		private c0001be p00027b
		{
			get
			{
				return this.f00012c.p00027b;
			}
		}

		// Token: 0x04001D95 RID: 7573
		private readonly ShapeBase f00012c;

		// Token: 0x04001D96 RID: 7574
		private string f001392;

		// Token: 0x04001D97 RID: 7575
		private string f001393;

		// Token: 0x04001D98 RID: 7576
		private bool f001394;

		// Token: 0x04001D99 RID: 7577
		private bool f001395;

		// Token: 0x04001D9A RID: 7578
		private bool f001396;

		// Token: 0x04001D9B RID: 7579
		private bool f001397;

		// Token: 0x04001D9C RID: 7580
		private int f000926;

		// Token: 0x04001D9D RID: 7581
		private int f000928;

		// Token: 0x04001D9E RID: 7582
		private int f000927;

		// Token: 0x04001D9F RID: 7583
		private int f000929;

		// Token: 0x04001DA0 RID: 7584
		private int f001398;

		// Token: 0x04001DA1 RID: 7585
		private string f000175;

		// Token: 0x04001DA2 RID: 7586
		private bool f001399;

		// Token: 0x04001DA3 RID: 7587
		private static readonly Regex f00139a = new Regex("\\d+;\\d+;(\\w+)");

		// Token: 0x04001DA4 RID: 7588
		private static readonly Regex f00139b = new Regex("(-?\\d+);?");

		// Token: 0x04001DA5 RID: 7589
		private static readonly Regex f00139c = new Regex("(-?\\d+)[;\\(\\),]?");
	}
}
