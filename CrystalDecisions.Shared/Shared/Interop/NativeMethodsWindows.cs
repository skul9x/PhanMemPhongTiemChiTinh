using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace CrystalDecisions.Shared.Interop
{
	// Token: 0x02000019 RID: 25
	internal class NativeMethodsWindows
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x0000674C File Offset: 0x0000574C
		public static int MAKELANGID(int primary, int sub)
		{
			return (int)((short)sub) << 10 | (int)((short)primary);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006768 File Offset: 0x00005768
		public static int MAKELCID(int lgid)
		{
			return NativeMethodsWindows.MAKELCID(lgid, 0);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006784 File Offset: 0x00005784
		public static int MAKELCID(int lgid, int sort)
		{
			return (65535 & lgid) | (15 & sort) << 16;
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000067A8 File Offset: 0x000057A8
		public static bool Succeeded(int hr)
		{
			return hr >= 0;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000067C4 File Offset: 0x000057C4
		public static bool Failed(int hr)
		{
			return hr < 0;
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000067DC File Offset: 0x000057DC
		public static int WM_MOUSEENTER
		{
			get
			{
				if (NativeMethodsWindows.wmMouseEnterMessage == -1)
				{
					NativeMethodsWindows.wmMouseEnterMessage = SafeNativeMethods.RegisterWindowMessage("WinFormsMouseEnter");
				}
				return NativeMethodsWindows.wmMouseEnterMessage;
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006814 File Offset: 0x00005814
		static NativeMethodsWindows()
		{
			if (Marshal.SystemDefaultCharSize == 1)
			{
				NativeMethodsWindows.CBEM_GETITEM = 1028;
				NativeMethodsWindows.CBEM_SETITEM = 1029;
				NativeMethodsWindows.CBEN_ENDEDIT = -805;
				NativeMethodsWindows.CBEM_INSERTITEM = 1025;
				NativeMethodsWindows.LVM_GETITEMTEXT = 4141;
				NativeMethodsWindows.LVM_SETITEMTEXT = 4142;
				NativeMethodsWindows.ACM_OPEN = 1124;
				NativeMethodsWindows.DTM_SETFORMAT = 4101;
				NativeMethodsWindows.DTN_USERSTRING = -758;
				NativeMethodsWindows.DTN_WMKEYDOWN = -757;
				NativeMethodsWindows.DTN_FORMAT = -756;
				NativeMethodsWindows.DTN_FORMATQUERY = -755;
				NativeMethodsWindows.EMR_POLYTEXTOUT = 96;
				NativeMethodsWindows.HDM_INSERTITEM = 4609;
				NativeMethodsWindows.HDM_GETITEM = 4611;
				NativeMethodsWindows.HDM_SETITEM = 4612;
				NativeMethodsWindows.HDN_ITEMCHANGING = -300;
				NativeMethodsWindows.HDN_ITEMCHANGED = -301;
				NativeMethodsWindows.HDN_ITEMCLICK = -302;
				NativeMethodsWindows.HDN_ITEMDBLCLICK = -303;
				NativeMethodsWindows.HDN_DIVIDERDBLCLICK = -305;
				NativeMethodsWindows.HDN_BEGINTRACK = -306;
				NativeMethodsWindows.HDN_ENDTRACK = -307;
				NativeMethodsWindows.HDN_TRACK = -308;
				NativeMethodsWindows.HDN_GETDISPINFO = -309;
				NativeMethodsWindows.LVM_GETITEM = 4101;
				NativeMethodsWindows.LVM_SETITEM = 4102;
				NativeMethodsWindows.LVM_INSERTITEM = 4103;
				NativeMethodsWindows.LVM_FINDITEM = 4109;
				NativeMethodsWindows.LVM_GETSTRINGWIDTH = 4113;
				NativeMethodsWindows.LVM_EDITLABEL = 4119;
				NativeMethodsWindows.LVM_GETCOLUMN = 4121;
				NativeMethodsWindows.LVM_SETCOLUMN = 4122;
				NativeMethodsWindows.LVM_GETISEARCHSTRING = 4148;
				NativeMethodsWindows.LVM_INSERTCOLUMN = 4123;
				NativeMethodsWindows.LVN_BEGINLABELEDIT = -105;
				NativeMethodsWindows.LVN_ENDLABELEDIT = -106;
				NativeMethodsWindows.LVN_ODFINDITEM = -152;
				NativeMethodsWindows.LVN_GETDISPINFO = -150;
				NativeMethodsWindows.LVN_SETDISPINFO = -151;
				NativeMethodsWindows.PSM_SETTITLE = 1135;
				NativeMethodsWindows.PSM_SETFINISHTEXT = 1139;
				NativeMethodsWindows.RB_INSERTBAND = 1025;
				NativeMethodsWindows.SB_SETTEXT = 1025;
				NativeMethodsWindows.SB_GETTEXT = 1026;
				NativeMethodsWindows.SB_GETTEXTLENGTH = 1027;
				NativeMethodsWindows.SB_SETTIPTEXT = 1040;
				NativeMethodsWindows.SB_GETTIPTEXT = 1042;
				NativeMethodsWindows.TB_SAVERESTORE = 1050;
				NativeMethodsWindows.TB_ADDSTRING = 1052;
				NativeMethodsWindows.TB_GETBUTTONTEXT = 1069;
				NativeMethodsWindows.TB_MAPACCELERATOR = 1102;
				NativeMethodsWindows.TB_GETBUTTONINFO = 1089;
				NativeMethodsWindows.TB_SETBUTTONINFO = 1090;
				NativeMethodsWindows.TB_INSERTBUTTON = 1045;
				NativeMethodsWindows.TB_ADDBUTTONS = 1044;
				NativeMethodsWindows.TBN_GETBUTTONINFO = -700;
				NativeMethodsWindows.TBN_GETINFOTIP = -718;
				NativeMethodsWindows.TBN_GETDISPINFO = -716;
				NativeMethodsWindows.TTM_ADDTOOL = 1028;
				NativeMethodsWindows.TTM_SETTITLE = 1056;
				NativeMethodsWindows.TTM_DELTOOL = 1029;
				NativeMethodsWindows.TTM_NEWTOOLRECT = 1030;
				NativeMethodsWindows.TTM_GETTOOLINFO = 1032;
				NativeMethodsWindows.TTM_SETTOOLINFO = 1033;
				NativeMethodsWindows.TTM_HITTEST = 1034;
				NativeMethodsWindows.TTM_GETTEXT = 1035;
				NativeMethodsWindows.TTM_UPDATETIPTEXT = 1036;
				NativeMethodsWindows.TTM_ENUMTOOLS = 1038;
				NativeMethodsWindows.TTM_GETCURRENTTOOL = 1039;
				NativeMethodsWindows.TTN_GETDISPINFO = -520;
				NativeMethodsWindows.TTN_NEEDTEXT = -520;
				NativeMethodsWindows.TVM_INSERTITEM = 4352;
				NativeMethodsWindows.TVM_GETITEM = 4364;
				NativeMethodsWindows.TVM_SETITEM = 4365;
				NativeMethodsWindows.TVM_EDITLABEL = 4366;
				NativeMethodsWindows.TVM_GETISEARCHSTRING = 4375;
				NativeMethodsWindows.TVN_SELCHANGING = -401;
				NativeMethodsWindows.TVN_SELCHANGED = -402;
				NativeMethodsWindows.TVN_GETDISPINFO = -403;
				NativeMethodsWindows.TVN_SETDISPINFO = -404;
				NativeMethodsWindows.TVN_ITEMEXPANDING = -405;
				NativeMethodsWindows.TVN_ITEMEXPANDED = -406;
				NativeMethodsWindows.TVN_BEGINDRAG = -407;
				NativeMethodsWindows.TVN_BEGINRDRAG = -408;
				NativeMethodsWindows.TVN_BEGINLABELEDIT = -410;
				NativeMethodsWindows.TVN_ENDLABELEDIT = -411;
				NativeMethodsWindows.TCM_GETITEM = 4869;
				NativeMethodsWindows.TCM_SETITEM = 4870;
				NativeMethodsWindows.TCM_INSERTITEM = 4871;
			}
			else
			{
				NativeMethodsWindows.CBEM_GETITEM = 1037;
				NativeMethodsWindows.CBEM_SETITEM = 1036;
				NativeMethodsWindows.CBEN_ENDEDIT = -806;
				NativeMethodsWindows.CBEM_INSERTITEM = 1035;
				NativeMethodsWindows.LVM_GETITEMTEXT = 4211;
				NativeMethodsWindows.LVM_SETITEMTEXT = 4212;
				NativeMethodsWindows.ACM_OPEN = 1127;
				NativeMethodsWindows.DTM_SETFORMAT = 4146;
				NativeMethodsWindows.DTN_USERSTRING = -745;
				NativeMethodsWindows.DTN_WMKEYDOWN = -744;
				NativeMethodsWindows.DTN_FORMAT = -743;
				NativeMethodsWindows.DTN_FORMATQUERY = -742;
				NativeMethodsWindows.EMR_POLYTEXTOUT = 97;
				NativeMethodsWindows.HDM_INSERTITEM = 4618;
				NativeMethodsWindows.HDM_GETITEM = 4619;
				NativeMethodsWindows.HDM_SETITEM = 4620;
				NativeMethodsWindows.HDN_ITEMCHANGING = -320;
				NativeMethodsWindows.HDN_ITEMCHANGED = -321;
				NativeMethodsWindows.HDN_ITEMCLICK = -322;
				NativeMethodsWindows.HDN_ITEMDBLCLICK = -323;
				NativeMethodsWindows.HDN_DIVIDERDBLCLICK = -325;
				NativeMethodsWindows.HDN_BEGINTRACK = -326;
				NativeMethodsWindows.HDN_ENDTRACK = -327;
				NativeMethodsWindows.HDN_TRACK = -328;
				NativeMethodsWindows.HDN_GETDISPINFO = -329;
				NativeMethodsWindows.LVM_GETITEM = 4171;
				NativeMethodsWindows.LVM_SETITEM = 4172;
				NativeMethodsWindows.LVM_INSERTITEM = 4173;
				NativeMethodsWindows.LVM_FINDITEM = 4179;
				NativeMethodsWindows.LVM_GETSTRINGWIDTH = 4183;
				NativeMethodsWindows.LVM_EDITLABEL = 4214;
				NativeMethodsWindows.LVM_GETCOLUMN = 4191;
				NativeMethodsWindows.LVM_SETCOLUMN = 4192;
				NativeMethodsWindows.LVM_GETISEARCHSTRING = 4213;
				NativeMethodsWindows.LVM_INSERTCOLUMN = 4193;
				NativeMethodsWindows.LVN_BEGINLABELEDIT = -175;
				NativeMethodsWindows.LVN_ENDLABELEDIT = -176;
				NativeMethodsWindows.LVN_ODFINDITEM = -179;
				NativeMethodsWindows.LVN_GETDISPINFO = -177;
				NativeMethodsWindows.LVN_SETDISPINFO = -178;
				NativeMethodsWindows.PSM_SETTITLE = 1144;
				NativeMethodsWindows.PSM_SETFINISHTEXT = 1145;
				NativeMethodsWindows.RB_INSERTBAND = 1034;
				NativeMethodsWindows.SB_SETTEXT = 1035;
				NativeMethodsWindows.SB_GETTEXT = 1037;
				NativeMethodsWindows.SB_GETTEXTLENGTH = 1036;
				NativeMethodsWindows.SB_SETTIPTEXT = 1041;
				NativeMethodsWindows.SB_GETTIPTEXT = 1043;
				NativeMethodsWindows.TB_SAVERESTORE = 1100;
				NativeMethodsWindows.TB_ADDSTRING = 1101;
				NativeMethodsWindows.TB_GETBUTTONTEXT = 1099;
				NativeMethodsWindows.TB_MAPACCELERATOR = 1114;
				NativeMethodsWindows.TB_GETBUTTONINFO = 1087;
				NativeMethodsWindows.TB_SETBUTTONINFO = 1088;
				NativeMethodsWindows.TB_INSERTBUTTON = 1091;
				NativeMethodsWindows.TB_ADDBUTTONS = 1092;
				NativeMethodsWindows.TBN_GETBUTTONINFO = -720;
				NativeMethodsWindows.TBN_GETINFOTIP = -719;
				NativeMethodsWindows.TBN_GETDISPINFO = -717;
				NativeMethodsWindows.TTM_ADDTOOL = 1074;
				NativeMethodsWindows.TTM_SETTITLE = 1057;
				NativeMethodsWindows.TTM_DELTOOL = 1075;
				NativeMethodsWindows.TTM_NEWTOOLRECT = 1076;
				NativeMethodsWindows.TTM_GETTOOLINFO = 1077;
				NativeMethodsWindows.TTM_SETTOOLINFO = 1078;
				NativeMethodsWindows.TTM_HITTEST = 1079;
				NativeMethodsWindows.TTM_GETTEXT = 1080;
				NativeMethodsWindows.TTM_UPDATETIPTEXT = 1081;
				NativeMethodsWindows.TTM_ENUMTOOLS = 1082;
				NativeMethodsWindows.TTM_GETCURRENTTOOL = 1083;
				NativeMethodsWindows.TTN_GETDISPINFO = -530;
				NativeMethodsWindows.TTN_NEEDTEXT = -530;
				NativeMethodsWindows.TVM_INSERTITEM = 4402;
				NativeMethodsWindows.TVM_GETITEM = 4414;
				NativeMethodsWindows.TVM_SETITEM = 4415;
				NativeMethodsWindows.TVM_EDITLABEL = 4417;
				NativeMethodsWindows.TVM_GETISEARCHSTRING = 4416;
				NativeMethodsWindows.TVN_SELCHANGING = -450;
				NativeMethodsWindows.TVN_SELCHANGED = -451;
				NativeMethodsWindows.TVN_GETDISPINFO = -452;
				NativeMethodsWindows.TVN_SETDISPINFO = -453;
				NativeMethodsWindows.TVN_ITEMEXPANDING = -454;
				NativeMethodsWindows.TVN_ITEMEXPANDED = -455;
				NativeMethodsWindows.TVN_BEGINDRAG = -456;
				NativeMethodsWindows.TVN_BEGINRDRAG = -457;
				NativeMethodsWindows.TVN_BEGINLABELEDIT = -459;
				NativeMethodsWindows.TVN_ENDLABELEDIT = -460;
				NativeMethodsWindows.TCM_GETITEM = 4924;
				NativeMethodsWindows.TCM_SETITEM = 4925;
				NativeMethodsWindows.TCM_INSERTITEM = 4926;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006F6C File Offset: 0x00005F6C
		public static int SignedHIWORD(int n)
		{
			return (int)((short)(n >> 16 & 65535));
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00006F8C File Offset: 0x00005F8C
		public static int SignedLOWORD(int n)
		{
			return (int)((short)(n & 65535));
		}

		// Token: 0x0400008D RID: 141
		public const int BITMAPINFO_MAX_COLORSIZE = 256;

		// Token: 0x0400008E RID: 142
		public const int BI_BITFIELDS = 3;

		// Token: 0x0400008F RID: 143
		public const int ARW_BOTTOMLEFT = 0;

		// Token: 0x04000090 RID: 144
		public const int ARW_BOTTOMRIGHT = 1;

		// Token: 0x04000091 RID: 145
		public const int ARW_TOPLEFT = 2;

		// Token: 0x04000092 RID: 146
		public const int ARW_TOPRIGHT = 3;

		// Token: 0x04000093 RID: 147
		public const int ARW_LEFT = 0;

		// Token: 0x04000094 RID: 148
		public const int ARW_RIGHT = 0;

		// Token: 0x04000095 RID: 149
		public const int ARW_UP = 4;

		// Token: 0x04000096 RID: 150
		public const int ARW_DOWN = 4;

		// Token: 0x04000097 RID: 151
		public const int ARW_HIDE = 8;

		// Token: 0x04000098 RID: 152
		public const int ACM_OPENA = 1124;

		// Token: 0x04000099 RID: 153
		public const int ACM_OPENW = 1127;

		// Token: 0x0400009A RID: 154
		public const int ADVF_ONLYONCE = 2;

		// Token: 0x0400009B RID: 155
		public const int ADVF_PRIMEFIRST = 4;

		// Token: 0x0400009C RID: 156
		public const int BI_RGB = 0;

		// Token: 0x0400009D RID: 157
		public const int BS_PATTERN = 3;

		// Token: 0x0400009E RID: 158
		public const int BITSPIXEL = 12;

		// Token: 0x0400009F RID: 159
		public const int BDR_RAISEDOUTER = 1;

		// Token: 0x040000A0 RID: 160
		public const int BDR_SUNKENOUTER = 2;

		// Token: 0x040000A1 RID: 161
		public const int BDR_RAISEDINNER = 4;

		// Token: 0x040000A2 RID: 162
		public const int BDR_SUNKENINNER = 8;

		// Token: 0x040000A3 RID: 163
		public const int BDR_RAISED = 5;

		// Token: 0x040000A4 RID: 164
		public const int BDR_SUNKEN = 10;

		// Token: 0x040000A5 RID: 165
		public const int BF_LEFT = 1;

		// Token: 0x040000A6 RID: 166
		public const int BF_TOP = 2;

		// Token: 0x040000A7 RID: 167
		public const int BF_RIGHT = 4;

		// Token: 0x040000A8 RID: 168
		public const int BF_BOTTOM = 8;

		// Token: 0x040000A9 RID: 169
		public const int BF_ADJUST = 8192;

		// Token: 0x040000AA RID: 170
		public const int BF_FLAT = 16384;

		// Token: 0x040000AB RID: 171
		public const int BF_MIDDLE = 2048;

		// Token: 0x040000AC RID: 172
		public const int BS_PUSHBUTTON = 0;

		// Token: 0x040000AD RID: 173
		public const int BS_DEFPUSHBUTTON = 1;

		// Token: 0x040000AE RID: 174
		public const int BS_MULTILINE = 8192;

		// Token: 0x040000AF RID: 175
		public const int BS_PUSHLIKE = 4096;

		// Token: 0x040000B0 RID: 176
		public const int BS_OWNERDRAW = 11;

		// Token: 0x040000B1 RID: 177
		public const int BS_RADIOBUTTON = 4;

		// Token: 0x040000B2 RID: 178
		public const int BS_3STATE = 5;

		// Token: 0x040000B3 RID: 179
		public const int BS_GROUPBOX = 7;

		// Token: 0x040000B4 RID: 180
		public const int BS_LEFT = 256;

		// Token: 0x040000B5 RID: 181
		public const int BS_RIGHT = 512;

		// Token: 0x040000B6 RID: 182
		public const int BS_CENTER = 768;

		// Token: 0x040000B7 RID: 183
		public const int BS_TOP = 1024;

		// Token: 0x040000B8 RID: 184
		public const int BS_BOTTOM = 2048;

		// Token: 0x040000B9 RID: 185
		public const int BS_VCENTER = 3072;

		// Token: 0x040000BA RID: 186
		public const int BS_RIGHTBUTTON = 32;

		// Token: 0x040000BB RID: 187
		public const int BN_CLICKED = 0;

		// Token: 0x040000BC RID: 188
		public const int BM_SETCHECK = 241;

		// Token: 0x040000BD RID: 189
		public const int BM_SETSTATE = 243;

		// Token: 0x040000BE RID: 190
		public const int CDERR_DIALOGFAILURE = 65535;

		// Token: 0x040000BF RID: 191
		public const int CDERR_STRUCTSIZE = 1;

		// Token: 0x040000C0 RID: 192
		public const int CDERR_INITIALIZATION = 2;

		// Token: 0x040000C1 RID: 193
		public const int CDERR_NOTEMPLATE = 3;

		// Token: 0x040000C2 RID: 194
		public const int CDERR_NOHINSTANCE = 4;

		// Token: 0x040000C3 RID: 195
		public const int CDERR_LOADSTRFAILURE = 5;

		// Token: 0x040000C4 RID: 196
		public const int CDERR_FINDRESFAILURE = 6;

		// Token: 0x040000C5 RID: 197
		public const int CDERR_LOADRESFAILURE = 7;

		// Token: 0x040000C6 RID: 198
		public const int CDERR_LOCKRESFAILURE = 8;

		// Token: 0x040000C7 RID: 199
		public const int CDERR_MEMALLOCFAILURE = 9;

		// Token: 0x040000C8 RID: 200
		public const int CDERR_MEMLOCKFAILURE = 10;

		// Token: 0x040000C9 RID: 201
		public const int CDERR_NOHOOK = 11;

		// Token: 0x040000CA RID: 202
		public const int CDERR_REGISTERMSGFAIL = 12;

		// Token: 0x040000CB RID: 203
		public const int CFERR_NOFONTS = 8193;

		// Token: 0x040000CC RID: 204
		public const int CFERR_MAXLESSTHANMIN = 8194;

		// Token: 0x040000CD RID: 205
		public const int CC_RGBINIT = 1;

		// Token: 0x040000CE RID: 206
		public const int CC_FULLOPEN = 2;

		// Token: 0x040000CF RID: 207
		public const int CC_PREVENTFULLOPEN = 4;

		// Token: 0x040000D0 RID: 208
		public const int CC_SHOWHELP = 8;

		// Token: 0x040000D1 RID: 209
		public const int CC_ENABLEHOOK = 16;

		// Token: 0x040000D2 RID: 210
		public const int CC_SOLIDCOLOR = 128;

		// Token: 0x040000D3 RID: 211
		public const int CC_ANYCOLOR = 256;

		// Token: 0x040000D4 RID: 212
		public const int CF_SCREENFONTS = 1;

		// Token: 0x040000D5 RID: 213
		public const int CF_SHOWHELP = 4;

		// Token: 0x040000D6 RID: 214
		public const int CF_ENABLEHOOK = 8;

		// Token: 0x040000D7 RID: 215
		public const int CF_INITTOLOGFONTSTRUCT = 64;

		// Token: 0x040000D8 RID: 216
		public const int CF_EFFECTS = 256;

		// Token: 0x040000D9 RID: 217
		public const int CF_APPLY = 512;

		// Token: 0x040000DA RID: 218
		public const int CF_SCRIPTSONLY = 1024;

		// Token: 0x040000DB RID: 219
		public const int CF_NOVECTORFONTS = 2048;

		// Token: 0x040000DC RID: 220
		public const int CF_NOSIMULATIONS = 4096;

		// Token: 0x040000DD RID: 221
		public const int CF_LIMITSIZE = 8192;

		// Token: 0x040000DE RID: 222
		public const int CF_FIXEDPITCHONLY = 16384;

		// Token: 0x040000DF RID: 223
		public const int CF_FORCEFONTEXIST = 65536;

		// Token: 0x040000E0 RID: 224
		public const int CF_TTONLY = 262144;

		// Token: 0x040000E1 RID: 225
		public const int CF_SELECTSCRIPT = 4194304;

		// Token: 0x040000E2 RID: 226
		public const int CF_NOVERTFONTS = 16777216;

		// Token: 0x040000E3 RID: 227
		public const int CP_WINANSI = 1004;

		// Token: 0x040000E4 RID: 228
		public const int cmb4 = 1139;

		// Token: 0x040000E5 RID: 229
		public const int CS_DBLCLKS = 8;

		// Token: 0x040000E6 RID: 230
		public const int CF_TEXT = 1;

		// Token: 0x040000E7 RID: 231
		public const int CF_BITMAP = 2;

		// Token: 0x040000E8 RID: 232
		public const int CF_METAFILEPICT = 3;

		// Token: 0x040000E9 RID: 233
		public const int CF_SYLK = 4;

		// Token: 0x040000EA RID: 234
		public const int CF_DIF = 5;

		// Token: 0x040000EB RID: 235
		public const int CF_TIFF = 6;

		// Token: 0x040000EC RID: 236
		public const int CF_OEMTEXT = 7;

		// Token: 0x040000ED RID: 237
		public const int CF_DIB = 8;

		// Token: 0x040000EE RID: 238
		public const int CF_PALETTE = 9;

		// Token: 0x040000EF RID: 239
		public const int CF_PENDATA = 10;

		// Token: 0x040000F0 RID: 240
		public const int CF_RIFF = 11;

		// Token: 0x040000F1 RID: 241
		public const int CF_WAVE = 12;

		// Token: 0x040000F2 RID: 242
		public const int CF_UNICODETEXT = 13;

		// Token: 0x040000F3 RID: 243
		public const int CF_ENHMETAFILE = 14;

		// Token: 0x040000F4 RID: 244
		public const int CF_HDROP = 15;

		// Token: 0x040000F5 RID: 245
		public const int CF_LOCALE = 16;

		// Token: 0x040000F6 RID: 246
		public const int CW_USEDEFAULT = -2147483648;

		// Token: 0x040000F7 RID: 247
		public const int CWP_SKIPINVISIBLE = 1;

		// Token: 0x040000F8 RID: 248
		public const int COLOR_WINDOW = 5;

		// Token: 0x040000F9 RID: 249
		public const int CB_ERR = -1;

		// Token: 0x040000FA RID: 250
		public const int CBN_SELCHANGE = 1;

		// Token: 0x040000FB RID: 251
		public const int CBN_DBLCLK = 2;

		// Token: 0x040000FC RID: 252
		public const int CBN_EDITCHANGE = 5;

		// Token: 0x040000FD RID: 253
		public const int CBN_DROPDOWN = 7;

		// Token: 0x040000FE RID: 254
		public const int CBN_SELENDOK = 9;

		// Token: 0x040000FF RID: 255
		public const int CBS_SIMPLE = 1;

		// Token: 0x04000100 RID: 256
		public const int CBS_DROPDOWN = 2;

		// Token: 0x04000101 RID: 257
		public const int CBS_DROPDOWNLIST = 3;

		// Token: 0x04000102 RID: 258
		public const int CBS_OWNERDRAWFIXED = 16;

		// Token: 0x04000103 RID: 259
		public const int CBS_OWNERDRAWVARIABLE = 32;

		// Token: 0x04000104 RID: 260
		public const int CBS_AUTOHSCROLL = 64;

		// Token: 0x04000105 RID: 261
		public const int CBS_HASSTRINGS = 512;

		// Token: 0x04000106 RID: 262
		public const int CBS_NOINTEGRALHEIGHT = 1024;

		// Token: 0x04000107 RID: 263
		public const int CB_GETEDITSEL = 320;

		// Token: 0x04000108 RID: 264
		public const int CB_LIMITTEXT = 321;

		// Token: 0x04000109 RID: 265
		public const int CB_SETEDITSEL = 322;

		// Token: 0x0400010A RID: 266
		public const int CB_ADDSTRING = 323;

		// Token: 0x0400010B RID: 267
		public const int CB_DELETESTRING = 324;

		// Token: 0x0400010C RID: 268
		public const int CB_GETCURSEL = 327;

		// Token: 0x0400010D RID: 269
		public const int CB_INSERTSTRING = 330;

		// Token: 0x0400010E RID: 270
		public const int CB_RESETCONTENT = 331;

		// Token: 0x0400010F RID: 271
		public const int CB_FINDSTRING = 332;

		// Token: 0x04000110 RID: 272
		public const int CB_SETCURSEL = 334;

		// Token: 0x04000111 RID: 273
		public const int CB_SHOWDROPDOWN = 335;

		// Token: 0x04000112 RID: 274
		public const int CB_GETITEMDATA = 336;

		// Token: 0x04000113 RID: 275
		public const int CB_SETITEMHEIGHT = 339;

		// Token: 0x04000114 RID: 276
		public const int CB_GETITEMHEIGHT = 340;

		// Token: 0x04000115 RID: 277
		public const int CB_GETDROPPEDSTATE = 343;

		// Token: 0x04000116 RID: 278
		public const int CB_FINDSTRINGEXACT = 344;

		// Token: 0x04000117 RID: 279
		public const int CB_SETDROPPEDWIDTH = 352;

		// Token: 0x04000118 RID: 280
		public const int CDRF_DODEFAULT = 0;

		// Token: 0x04000119 RID: 281
		public const int CDRF_NEWFONT = 2;

		// Token: 0x0400011A RID: 282
		public const int CDRF_SKIPDEFAULT = 4;

		// Token: 0x0400011B RID: 283
		public const int CDRF_NOTIFYPOSTPAINT = 16;

		// Token: 0x0400011C RID: 284
		public const int CDRF_NOTIFYITEMDRAW = 32;

		// Token: 0x0400011D RID: 285
		public const int CDRF_NOTIFYSUBITEMDRAW = 32;

		// Token: 0x0400011E RID: 286
		public const int CDDS_PREPAINT = 1;

		// Token: 0x0400011F RID: 287
		public const int CDDS_POSTPAINT = 2;

		// Token: 0x04000120 RID: 288
		public const int CDDS_ITEM = 65536;

		// Token: 0x04000121 RID: 289
		public const int CDDS_SUBITEM = 131072;

		// Token: 0x04000122 RID: 290
		public const int CDDS_ITEMPREPAINT = 65537;

		// Token: 0x04000123 RID: 291
		public const int CDIS_SELECTED = 1;

		// Token: 0x04000124 RID: 292
		public const int CDIS_GRAYED = 2;

		// Token: 0x04000125 RID: 293
		public const int CDIS_DISABLED = 4;

		// Token: 0x04000126 RID: 294
		public const int CDIS_CHECKED = 8;

		// Token: 0x04000127 RID: 295
		public const int CDIS_FOCUS = 16;

		// Token: 0x04000128 RID: 296
		public const int CDIS_DEFAULT = 32;

		// Token: 0x04000129 RID: 297
		public const int CDIS_HOT = 64;

		// Token: 0x0400012A RID: 298
		public const int CDIS_MARKED = 128;

		// Token: 0x0400012B RID: 299
		public const int CDIS_INDETERMINATE = 256;

		// Token: 0x0400012C RID: 300
		public const int CLR_NONE = -1;

		// Token: 0x0400012D RID: 301
		public const int CLR_DEFAULT = -16777216;

		// Token: 0x0400012E RID: 302
		public const int CCS_NORESIZE = 4;

		// Token: 0x0400012F RID: 303
		public const int CCS_NOPARENTALIGN = 8;

		// Token: 0x04000130 RID: 304
		public const int CCS_NODIVIDER = 64;

		// Token: 0x04000131 RID: 305
		public const int CBEM_INSERTITEMA = 1025;

		// Token: 0x04000132 RID: 306
		public const int CBEM_GETITEMA = 1028;

		// Token: 0x04000133 RID: 307
		public const int CBEM_SETITEMA = 1029;

		// Token: 0x04000134 RID: 308
		public const int CBEM_INSERTITEMW = 1035;

		// Token: 0x04000135 RID: 309
		public const int CBEM_SETITEMW = 1036;

		// Token: 0x04000136 RID: 310
		public const int CBEM_GETITEMW = 1037;

		// Token: 0x04000137 RID: 311
		public const int CBEN_ENDEDITA = -805;

		// Token: 0x04000138 RID: 312
		public const int CBEN_ENDEDITW = -806;

		// Token: 0x04000139 RID: 313
		public const int CONNECT_E_NOCONNECTION = -2147220992;

		// Token: 0x0400013A RID: 314
		public const int CONNECT_E_CANNOTCONNECT = -2147220990;

		// Token: 0x0400013B RID: 315
		public const int CTRLINFO_EATS_RETURN = 1;

		// Token: 0x0400013C RID: 316
		public const int CTRLINFO_EATS_ESCAPE = 2;

		// Token: 0x0400013D RID: 317
		public const int CSIDL_DESKTOP = 0;

		// Token: 0x0400013E RID: 318
		public const int CSIDL_INTERNET = 1;

		// Token: 0x0400013F RID: 319
		public const int CSIDL_PROGRAMS = 2;

		// Token: 0x04000140 RID: 320
		public const int CSIDL_PERSONAL = 5;

		// Token: 0x04000141 RID: 321
		public const int CSIDL_FAVORITES = 6;

		// Token: 0x04000142 RID: 322
		public const int CSIDL_STARTUP = 7;

		// Token: 0x04000143 RID: 323
		public const int CSIDL_RECENT = 8;

		// Token: 0x04000144 RID: 324
		public const int CSIDL_SENDTO = 9;

		// Token: 0x04000145 RID: 325
		public const int CSIDL_STARTMENU = 11;

		// Token: 0x04000146 RID: 326
		public const int CSIDL_DESKTOPDIRECTORY = 16;

		// Token: 0x04000147 RID: 327
		public const int CSIDL_TEMPLATES = 21;

		// Token: 0x04000148 RID: 328
		public const int CSIDL_APPDATA = 26;

		// Token: 0x04000149 RID: 329
		public const int CSIDL_LOCAL_APPDATA = 28;

		// Token: 0x0400014A RID: 330
		public const int CSIDL_INTERNET_CACHE = 32;

		// Token: 0x0400014B RID: 331
		public const int CSIDL_COOKIES = 33;

		// Token: 0x0400014C RID: 332
		public const int CSIDL_HISTORY = 34;

		// Token: 0x0400014D RID: 333
		public const int CSIDL_COMMON_APPDATA = 35;

		// Token: 0x0400014E RID: 334
		public const int CSIDL_SYSTEM = 37;

		// Token: 0x0400014F RID: 335
		public const int CSIDL_PROGRAM_FILES = 38;

		// Token: 0x04000150 RID: 336
		public const int CSIDL_PROGRAM_FILES_COMMON = 43;

		// Token: 0x04000151 RID: 337
		public const int DUPLICATE = 6;

		// Token: 0x04000152 RID: 338
		public const int DISPID_UNKNOWN = -1;

		// Token: 0x04000153 RID: 339
		public const int DISPID_PROPERTYPUT = -3;

		// Token: 0x04000154 RID: 340
		public const int DISPATCH_METHOD = 1;

		// Token: 0x04000155 RID: 341
		public const int DISPATCH_PROPERTYGET = 2;

		// Token: 0x04000156 RID: 342
		public const int DISPATCH_PROPERTYPUT = 4;

		// Token: 0x04000157 RID: 343
		public const int DV_E_DVASPECT = -2147221397;

		// Token: 0x04000158 RID: 344
		public const int DISP_E_MEMBERNOTFOUND = -2147352573;

		// Token: 0x04000159 RID: 345
		public const int DISP_E_PARAMNOTFOUND = -2147352572;

		// Token: 0x0400015A RID: 346
		public const int DISP_E_EXCEPTION = -2147352567;

		// Token: 0x0400015B RID: 347
		public const int DEFAULT_GUI_FONT = 17;

		// Token: 0x0400015C RID: 348
		public const int DIB_RGB_COLORS = 0;

		// Token: 0x0400015D RID: 349
		public const int DRAGDROP_E_NOTREGISTERED = -2147221248;

		// Token: 0x0400015E RID: 350
		public const int DRAGDROP_E_ALREADYREGISTERED = -2147221247;

		// Token: 0x0400015F RID: 351
		public const int DUPLICATE_SAME_ACCESS = 2;

		// Token: 0x04000160 RID: 352
		public const int DFC_CAPTION = 1;

		// Token: 0x04000161 RID: 353
		public const int DFC_MENU = 2;

		// Token: 0x04000162 RID: 354
		public const int DFC_SCROLL = 3;

		// Token: 0x04000163 RID: 355
		public const int DFC_BUTTON = 4;

		// Token: 0x04000164 RID: 356
		public const int DFCS_CAPTIONCLOSE = 0;

		// Token: 0x04000165 RID: 357
		public const int DFCS_CAPTIONMIN = 1;

		// Token: 0x04000166 RID: 358
		public const int DFCS_CAPTIONMAX = 2;

		// Token: 0x04000167 RID: 359
		public const int DFCS_CAPTIONRESTORE = 3;

		// Token: 0x04000168 RID: 360
		public const int DFCS_CAPTIONHELP = 4;

		// Token: 0x04000169 RID: 361
		public const int DFCS_MENUARROW = 0;

		// Token: 0x0400016A RID: 362
		public const int DFCS_MENUCHECK = 1;

		// Token: 0x0400016B RID: 363
		public const int DFCS_MENUBULLET = 2;

		// Token: 0x0400016C RID: 364
		public const int DFCS_SCROLLUP = 0;

		// Token: 0x0400016D RID: 365
		public const int DFCS_SCROLLDOWN = 1;

		// Token: 0x0400016E RID: 366
		public const int DFCS_SCROLLLEFT = 2;

		// Token: 0x0400016F RID: 367
		public const int DFCS_SCROLLRIGHT = 3;

		// Token: 0x04000170 RID: 368
		public const int DFCS_SCROLLCOMBOBOX = 5;

		// Token: 0x04000171 RID: 369
		public const int DFCS_BUTTONCHECK = 0;

		// Token: 0x04000172 RID: 370
		public const int DFCS_BUTTONRADIO = 4;

		// Token: 0x04000173 RID: 371
		public const int DFCS_BUTTON3STATE = 8;

		// Token: 0x04000174 RID: 372
		public const int DFCS_BUTTONPUSH = 16;

		// Token: 0x04000175 RID: 373
		public const int DFCS_INACTIVE = 256;

		// Token: 0x04000176 RID: 374
		public const int DFCS_PUSHED = 512;

		// Token: 0x04000177 RID: 375
		public const int DFCS_CHECKED = 1024;

		// Token: 0x04000178 RID: 376
		public const int DFCS_FLAT = 16384;

		// Token: 0x04000179 RID: 377
		public const int DT_LEFT = 0;

		// Token: 0x0400017A RID: 378
		public const int DT_RIGHT = 2;

		// Token: 0x0400017B RID: 379
		public const int DT_VCENTER = 4;

		// Token: 0x0400017C RID: 380
		public const int DT_SINGLELINE = 32;

		// Token: 0x0400017D RID: 381
		public const int DT_NOCLIP = 256;

		// Token: 0x0400017E RID: 382
		public const int DT_CALCRECT = 1024;

		// Token: 0x0400017F RID: 383
		public const int DT_NOPREFIX = 2048;

		// Token: 0x04000180 RID: 384
		public const int DT_EDITCONTROL = 8192;

		// Token: 0x04000181 RID: 385
		public const int DT_EXPANDTABS = 64;

		// Token: 0x04000182 RID: 386
		public const int DT_END_ELLIPSIS = 32768;

		// Token: 0x04000183 RID: 387
		public const int DT_RTLREADING = 131072;

		// Token: 0x04000184 RID: 388
		public const int DCX_WINDOW = 1;

		// Token: 0x04000185 RID: 389
		public const int DCX_CACHE = 2;

		// Token: 0x04000186 RID: 390
		public const int DCX_LOCKWINDOWUPDATE = 1024;

		// Token: 0x04000187 RID: 391
		public const int DI_NORMAL = 3;

		// Token: 0x04000188 RID: 392
		public const int DLGC_WANTARROWS = 1;

		// Token: 0x04000189 RID: 393
		public const int DLGC_WANTTAB = 2;

		// Token: 0x0400018A RID: 394
		public const int DLGC_WANTALLKEYS = 4;

		// Token: 0x0400018B RID: 395
		public const int DLGC_WANTCHARS = 128;

		// Token: 0x0400018C RID: 396
		public const int DTM_SETSYSTEMTIME = 4098;

		// Token: 0x0400018D RID: 397
		public const int DTM_SETRANGE = 4100;

		// Token: 0x0400018E RID: 398
		public const int DTM_SETFORMATA = 4101;

		// Token: 0x0400018F RID: 399
		public const int DTM_SETFORMATW = 4146;

		// Token: 0x04000190 RID: 400
		public const int DTM_SETMCCOLOR = 4102;

		// Token: 0x04000191 RID: 401
		public const int DTM_SETMCFONT = 4105;

		// Token: 0x04000192 RID: 402
		public const int DTS_UPDOWN = 1;

		// Token: 0x04000193 RID: 403
		public const int DTS_SHOWNONE = 2;

		// Token: 0x04000194 RID: 404
		public const int DTS_LONGDATEFORMAT = 4;

		// Token: 0x04000195 RID: 405
		public const int DTS_TIMEFORMAT = 9;

		// Token: 0x04000196 RID: 406
		public const int DTS_RIGHTALIGN = 32;

		// Token: 0x04000197 RID: 407
		public const int DTN_DATETIMECHANGE = -759;

		// Token: 0x04000198 RID: 408
		public const int DTN_USERSTRINGA = -758;

		// Token: 0x04000199 RID: 409
		public const int DTN_USERSTRINGW = -745;

		// Token: 0x0400019A RID: 410
		public const int DTN_WMKEYDOWNA = -757;

		// Token: 0x0400019B RID: 411
		public const int DTN_WMKEYDOWNW = -744;

		// Token: 0x0400019C RID: 412
		public const int DTN_FORMATA = -756;

		// Token: 0x0400019D RID: 413
		public const int DTN_FORMATW = -743;

		// Token: 0x0400019E RID: 414
		public const int DTN_FORMATQUERYA = -755;

		// Token: 0x0400019F RID: 415
		public const int DTN_FORMATQUERYW = -742;

		// Token: 0x040001A0 RID: 416
		public const int DTN_DROPDOWN = -754;

		// Token: 0x040001A1 RID: 417
		public const int DTN_CLOSEUP = -753;

		// Token: 0x040001A2 RID: 418
		public const int DVASPECT_CONTENT = 1;

		// Token: 0x040001A3 RID: 419
		public const int DVASPECT_TRANSPARENT = 32;

		// Token: 0x040001A4 RID: 420
		public const int DVASPECT_OPAQUE = 16;

		// Token: 0x040001A5 RID: 421
		public const int E_NOTIMPL = -2147467263;

		// Token: 0x040001A6 RID: 422
		public const int E_OUTOFMEMORY = -2147024882;

		// Token: 0x040001A7 RID: 423
		public const int E_INVALIDARG = -2147024809;

		// Token: 0x040001A8 RID: 424
		public const int E_NOINTERFACE = -2147467262;

		// Token: 0x040001A9 RID: 425
		public const int E_FAIL = -2147467259;

		// Token: 0x040001AA RID: 426
		public const int E_ABORT = -2147467260;

		// Token: 0x040001AB RID: 427
		public const int E_UNEXPECTED = -2147418113;

		// Token: 0x040001AC RID: 428
		public const int ETO_OPAQUE = 2;

		// Token: 0x040001AD RID: 429
		public const int ETO_CLIPPED = 4;

		// Token: 0x040001AE RID: 430
		public const int EMR_POLYTEXTOUTA = 96;

		// Token: 0x040001AF RID: 431
		public const int EMR_POLYTEXTOUTW = 97;

		// Token: 0x040001B0 RID: 432
		public const int EDGE_RAISED = 5;

		// Token: 0x040001B1 RID: 433
		public const int EDGE_SUNKEN = 10;

		// Token: 0x040001B2 RID: 434
		public const int EDGE_ETCHED = 6;

		// Token: 0x040001B3 RID: 435
		public const int EDGE_BUMP = 9;

		// Token: 0x040001B4 RID: 436
		public const int ES_LEFT = 0;

		// Token: 0x040001B5 RID: 437
		public const int ES_CENTER = 1;

		// Token: 0x040001B6 RID: 438
		public const int ES_RIGHT = 2;

		// Token: 0x040001B7 RID: 439
		public const int ES_MULTILINE = 4;

		// Token: 0x040001B8 RID: 440
		public const int ES_UPPERCASE = 8;

		// Token: 0x040001B9 RID: 441
		public const int ES_LOWERCASE = 16;

		// Token: 0x040001BA RID: 442
		public const int ES_AUTOVSCROLL = 64;

		// Token: 0x040001BB RID: 443
		public const int ES_AUTOHSCROLL = 128;

		// Token: 0x040001BC RID: 444
		public const int ES_NOHIDESEL = 256;

		// Token: 0x040001BD RID: 445
		public const int ES_READONLY = 2048;

		// Token: 0x040001BE RID: 446
		public const int EN_CHANGE = 768;

		// Token: 0x040001BF RID: 447
		public const int EN_HSCROLL = 1537;

		// Token: 0x040001C0 RID: 448
		public const int EN_VSCROLL = 1538;

		// Token: 0x040001C1 RID: 449
		public const int EN_ALIGN_LTR_EC = 1792;

		// Token: 0x040001C2 RID: 450
		public const int EN_ALIGN_RTL_EC = 1793;

		// Token: 0x040001C3 RID: 451
		public const int EC_LEFTMARGIN = 1;

		// Token: 0x040001C4 RID: 452
		public const int EC_RIGHTMARGIN = 2;

		// Token: 0x040001C5 RID: 453
		public const int EM_GETSEL = 176;

		// Token: 0x040001C6 RID: 454
		public const int EM_SETSEL = 177;

		// Token: 0x040001C7 RID: 455
		public const int EM_SCROLL = 181;

		// Token: 0x040001C8 RID: 456
		public const int EM_SCROLLCARET = 183;

		// Token: 0x040001C9 RID: 457
		public const int EM_GETMODIFY = 184;

		// Token: 0x040001CA RID: 458
		public const int EM_SETMODIFY = 185;

		// Token: 0x040001CB RID: 459
		public const int EM_GETLINECOUNT = 186;

		// Token: 0x040001CC RID: 460
		public const int EM_REPLACESEL = 194;

		// Token: 0x040001CD RID: 461
		public const int EM_GETLINE = 196;

		// Token: 0x040001CE RID: 462
		public const int EM_LIMITTEXT = 197;

		// Token: 0x040001CF RID: 463
		public const int EM_CANUNDO = 198;

		// Token: 0x040001D0 RID: 464
		public const int EM_UNDO = 199;

		// Token: 0x040001D1 RID: 465
		public const int EM_SETPASSWORDCHAR = 204;

		// Token: 0x040001D2 RID: 466
		public const int EM_EMPTYUNDOBUFFER = 205;

		// Token: 0x040001D3 RID: 467
		public const int EM_SETREADONLY = 207;

		// Token: 0x040001D4 RID: 468
		public const int EM_SETMARGINS = 211;

		// Token: 0x040001D5 RID: 469
		public const int EM_POSFROMCHAR = 214;

		// Token: 0x040001D6 RID: 470
		public const int EM_CHARFROMPOS = 215;

		// Token: 0x040001D7 RID: 471
		public const int FNERR_SUBCLASSFAILURE = 12289;

		// Token: 0x040001D8 RID: 472
		public const int FNERR_INVALIDFILENAME = 12290;

		// Token: 0x040001D9 RID: 473
		public const int FNERR_BUFFERTOOSMALL = 12291;

		// Token: 0x040001DA RID: 474
		public const int FRERR_BUFFERLENGTHZERO = 16385;

		// Token: 0x040001DB RID: 475
		public const int FADF_BSTR = 256;

		// Token: 0x040001DC RID: 476
		public const int FADF_UNKNOWN = 512;

		// Token: 0x040001DD RID: 477
		public const int FADF_DISPATCH = 1024;

		// Token: 0x040001DE RID: 478
		public const int FADF_VARIANT = 2048;

		// Token: 0x040001DF RID: 479
		public const int FORMAT_MESSAGE_FROM_SYSTEM = 4096;

		// Token: 0x040001E0 RID: 480
		public const int FORMAT_MESSAGE_IGNORE_INSERTS = 512;

		// Token: 0x040001E1 RID: 481
		public const int FVIRTKEY = 1;

		// Token: 0x040001E2 RID: 482
		public const int FSHIFT = 4;

		// Token: 0x040001E3 RID: 483
		public const int FALT = 16;

		// Token: 0x040001E4 RID: 484
		public const int GMEM_MOVEABLE = 2;

		// Token: 0x040001E5 RID: 485
		public const int GMEM_ZEROINIT = 64;

		// Token: 0x040001E6 RID: 486
		public const int GMEM_DDESHARE = 8192;

		// Token: 0x040001E7 RID: 487
		public const int GWL_WNDPROC = -4;

		// Token: 0x040001E8 RID: 488
		public const int GWL_HWNDPARENT = -8;

		// Token: 0x040001E9 RID: 489
		public const int GWL_STYLE = -16;

		// Token: 0x040001EA RID: 490
		public const int GWL_EXSTYLE = -20;

		// Token: 0x040001EB RID: 491
		public const int GWL_ID = -12;

		// Token: 0x040001EC RID: 492
		public const int GW_HWNDNEXT = 2;

		// Token: 0x040001ED RID: 493
		public const int GW_HWNDPREV = 3;

		// Token: 0x040001EE RID: 494
		public const int GW_CHILD = 5;

		// Token: 0x040001EF RID: 495
		public const int GMR_VISIBLE = 0;

		// Token: 0x040001F0 RID: 496
		public const int GMR_DAYSTATE = 1;

		// Token: 0x040001F1 RID: 497
		public const int GDI_ERROR = -1;

		// Token: 0x040001F2 RID: 498
		public const int GDTR_MIN = 1;

		// Token: 0x040001F3 RID: 499
		public const int GDTR_MAX = 2;

		// Token: 0x040001F4 RID: 500
		public const int GDT_VALID = 0;

		// Token: 0x040001F5 RID: 501
		public const int GDT_NONE = 1;

		// Token: 0x040001F6 RID: 502
		public const int HOLLOW_BRUSH = 5;

		// Token: 0x040001F7 RID: 503
		public const int HC_ACTION = 0;

		// Token: 0x040001F8 RID: 504
		public const int HC_GETNEXT = 1;

		// Token: 0x040001F9 RID: 505
		public const int HC_SKIP = 2;

		// Token: 0x040001FA RID: 506
		public const int HTNOWHERE = 0;

		// Token: 0x040001FB RID: 507
		public const int HTCLIENT = 1;

		// Token: 0x040001FC RID: 508
		public const int HTBOTTOM = 15;

		// Token: 0x040001FD RID: 509
		public const int HTBOTTOMRIGHT = 17;

		// Token: 0x040001FE RID: 510
		public const int HELPINFO_WINDOW = 1;

		// Token: 0x040001FF RID: 511
		public const int HCF_HIGHCONTRASTON = 1;

		// Token: 0x04000200 RID: 512
		public const int HDM_GETITEMCOUNT = 4608;

		// Token: 0x04000201 RID: 513
		public const int HDM_INSERTITEMA = 4609;

		// Token: 0x04000202 RID: 514
		public const int HDM_INSERTITEMW = 4618;

		// Token: 0x04000203 RID: 515
		public const int HDM_GETITEMA = 4611;

		// Token: 0x04000204 RID: 516
		public const int HDM_GETITEMW = 4619;

		// Token: 0x04000205 RID: 517
		public const int HDM_SETITEMA = 4612;

		// Token: 0x04000206 RID: 518
		public const int HDM_SETITEMW = 4620;

		// Token: 0x04000207 RID: 519
		public const int HDN_ITEMCHANGINGA = -300;

		// Token: 0x04000208 RID: 520
		public const int HDN_ITEMCHANGINGW = -320;

		// Token: 0x04000209 RID: 521
		public const int HDN_ITEMCHANGEDA = -301;

		// Token: 0x0400020A RID: 522
		public const int HDN_ITEMCHANGEDW = -321;

		// Token: 0x0400020B RID: 523
		public const int HDN_ITEMCLICKA = -302;

		// Token: 0x0400020C RID: 524
		public const int HDN_ITEMCLICKW = -322;

		// Token: 0x0400020D RID: 525
		public const int HDN_ITEMDBLCLICKA = -303;

		// Token: 0x0400020E RID: 526
		public const int HDN_ITEMDBLCLICKW = -323;

		// Token: 0x0400020F RID: 527
		public const int HDN_DIVIDERDBLCLICKA = -305;

		// Token: 0x04000210 RID: 528
		public const int HDN_DIVIDERDBLCLICKW = -325;

		// Token: 0x04000211 RID: 529
		public const int HDN_BEGINTRACKA = -306;

		// Token: 0x04000212 RID: 530
		public const int HDN_BEGINTRACKW = -326;

		// Token: 0x04000213 RID: 531
		public const int HDN_ENDTRACKA = -307;

		// Token: 0x04000214 RID: 532
		public const int HDN_ENDTRACKW = -327;

		// Token: 0x04000215 RID: 533
		public const int HDN_TRACKA = -308;

		// Token: 0x04000216 RID: 534
		public const int HDN_TRACKW = -328;

		// Token: 0x04000217 RID: 535
		public const int HDN_GETDISPINFOA = -309;

		// Token: 0x04000218 RID: 536
		public const int HDN_GETDISPINFOW = -329;

		// Token: 0x04000219 RID: 537
		public const int HWND_TOP = 0;

		// Token: 0x0400021A RID: 538
		public const int HWND_BOTTOM = 1;

		// Token: 0x0400021B RID: 539
		public const int HWND_TOPMOST = -1;

		// Token: 0x0400021C RID: 540
		public const int HWND_NOTOPMOST = -2;

		// Token: 0x0400021D RID: 541
		public const int IME_CMODE_NATIVE = 1;

		// Token: 0x0400021E RID: 542
		public const int IME_CMODE_KATAKANA = 2;

		// Token: 0x0400021F RID: 543
		public const int IME_CMODE_FULLSHAPE = 8;

		// Token: 0x04000220 RID: 544
		public const int INPLACE_E_NOTOOLSPACE = -2147221087;

		// Token: 0x04000221 RID: 545
		public const int ICON_SMALL = 0;

		// Token: 0x04000222 RID: 546
		public const int ICON_BIG = 1;

		// Token: 0x04000223 RID: 547
		public const int IDC_ARROW = 32512;

		// Token: 0x04000224 RID: 548
		public const int IDC_IBEAM = 32513;

		// Token: 0x04000225 RID: 549
		public const int IDC_WAIT = 32514;

		// Token: 0x04000226 RID: 550
		public const int IDC_CROSS = 32515;

		// Token: 0x04000227 RID: 551
		public const int IDC_SIZEALL = 32646;

		// Token: 0x04000228 RID: 552
		public const int IDC_SIZENWSE = 32642;

		// Token: 0x04000229 RID: 553
		public const int IDC_SIZENESW = 32643;

		// Token: 0x0400022A RID: 554
		public const int IDC_SIZEWE = 32644;

		// Token: 0x0400022B RID: 555
		public const int IDC_SIZENS = 32645;

		// Token: 0x0400022C RID: 556
		public const int IDC_UPARROW = 32516;

		// Token: 0x0400022D RID: 557
		public const int IDC_NO = 32648;

		// Token: 0x0400022E RID: 558
		public const int IDC_APPSTARTING = 32650;

		// Token: 0x0400022F RID: 559
		public const int IDC_HELP = 32651;

		// Token: 0x04000230 RID: 560
		public const int IMAGE_ICON = 1;

		// Token: 0x04000231 RID: 561
		public const int IMAGE_CURSOR = 2;

		// Token: 0x04000232 RID: 562
		public const int ICC_LISTVIEW_CLASSES = 1;

		// Token: 0x04000233 RID: 563
		public const int ICC_TREEVIEW_CLASSES = 2;

		// Token: 0x04000234 RID: 564
		public const int ICC_BAR_CLASSES = 4;

		// Token: 0x04000235 RID: 565
		public const int ICC_TAB_CLASSES = 8;

		// Token: 0x04000236 RID: 566
		public const int ICC_PROGRESS_CLASS = 32;

		// Token: 0x04000237 RID: 567
		public const int ICC_DATE_CLASSES = 256;

		// Token: 0x04000238 RID: 568
		public const int ILC_MASK = 1;

		// Token: 0x04000239 RID: 569
		public const int ILC_COLOR = 0;

		// Token: 0x0400023A RID: 570
		public const int ILC_COLOR4 = 4;

		// Token: 0x0400023B RID: 571
		public const int ILC_COLOR8 = 8;

		// Token: 0x0400023C RID: 572
		public const int ILC_COLOR16 = 16;

		// Token: 0x0400023D RID: 573
		public const int ILC_COLOR24 = 24;

		// Token: 0x0400023E RID: 574
		public const int ILC_COLOR32 = 32;

		// Token: 0x0400023F RID: 575
		public const int ILD_NORMAL = 0;

		// Token: 0x04000240 RID: 576
		public const int ILD_TRANSPARENT = 1;

		// Token: 0x04000241 RID: 577
		public const int ILD_MASK = 16;

		// Token: 0x04000242 RID: 578
		public const int ILD_ROP = 64;

		// Token: 0x04000243 RID: 579
		public const int KEYEVENTF_KEYUP = 2;

		// Token: 0x04000244 RID: 580
		public const int LOGPIXELSX = 88;

		// Token: 0x04000245 RID: 581
		public const int LOGPIXELSY = 90;

		// Token: 0x04000246 RID: 582
		public const int LB_ERR = -1;

		// Token: 0x04000247 RID: 583
		public const int LB_ERRSPACE = -2;

		// Token: 0x04000248 RID: 584
		public const int LBN_SELCHANGE = 1;

		// Token: 0x04000249 RID: 585
		public const int LBN_DBLCLK = 2;

		// Token: 0x0400024A RID: 586
		public const int LB_ADDSTRING = 384;

		// Token: 0x0400024B RID: 587
		public const int LB_INSERTSTRING = 385;

		// Token: 0x0400024C RID: 588
		public const int LB_DELETESTRING = 386;

		// Token: 0x0400024D RID: 589
		public const int LB_RESETCONTENT = 388;

		// Token: 0x0400024E RID: 590
		public const int LB_SETSEL = 389;

		// Token: 0x0400024F RID: 591
		public const int LB_SETCURSEL = 390;

		// Token: 0x04000250 RID: 592
		public const int LB_GETSEL = 391;

		// Token: 0x04000251 RID: 593
		public const int LB_GETCARETINDEX = 415;

		// Token: 0x04000252 RID: 594
		public const int LB_GETCURSEL = 392;

		// Token: 0x04000253 RID: 595
		public const int LB_GETTEXT = 393;

		// Token: 0x04000254 RID: 596
		public const int LB_GETTEXTLEN = 394;

		// Token: 0x04000255 RID: 597
		public const int LB_GETTOPINDEX = 398;

		// Token: 0x04000256 RID: 598
		public const int LB_FINDSTRING = 399;

		// Token: 0x04000257 RID: 599
		public const int LB_GETSELCOUNT = 400;

		// Token: 0x04000258 RID: 600
		public const int LB_GETSELITEMS = 401;

		// Token: 0x04000259 RID: 601
		public const int LB_SETHORIZONTALEXTENT = 404;

		// Token: 0x0400025A RID: 602
		public const int LB_SETCOLUMNWIDTH = 405;

		// Token: 0x0400025B RID: 603
		public const int LB_SETTOPINDEX = 407;

		// Token: 0x0400025C RID: 604
		public const int LB_GETITEMRECT = 408;

		// Token: 0x0400025D RID: 605
		public const int LB_SETITEMHEIGHT = 416;

		// Token: 0x0400025E RID: 606
		public const int LB_GETITEMHEIGHT = 417;

		// Token: 0x0400025F RID: 607
		public const int LB_FINDSTRINGEXACT = 418;

		// Token: 0x04000260 RID: 608
		public const int LB_ITEMFROMPOINT = 425;

		// Token: 0x04000261 RID: 609
		public const int LB_SETLOCALE = 421;

		// Token: 0x04000262 RID: 610
		public const int LBS_NOTIFY = 1;

		// Token: 0x04000263 RID: 611
		public const int LBS_MULTIPLESEL = 8;

		// Token: 0x04000264 RID: 612
		public const int LBS_OWNERDRAWFIXED = 16;

		// Token: 0x04000265 RID: 613
		public const int LBS_OWNERDRAWVARIABLE = 32;

		// Token: 0x04000266 RID: 614
		public const int LBS_HASSTRINGS = 64;

		// Token: 0x04000267 RID: 615
		public const int LBS_USETABSTOPS = 128;

		// Token: 0x04000268 RID: 616
		public const int LBS_NOINTEGRALHEIGHT = 256;

		// Token: 0x04000269 RID: 617
		public const int LBS_MULTICOLUMN = 512;

		// Token: 0x0400026A RID: 618
		public const int LBS_WANTKEYBOARDINPUT = 1024;

		// Token: 0x0400026B RID: 619
		public const int LBS_EXTENDEDSEL = 2048;

		// Token: 0x0400026C RID: 620
		public const int LBS_DISABLENOSCROLL = 4096;

		// Token: 0x0400026D RID: 621
		public const int LBS_NOSEL = 16384;

		// Token: 0x0400026E RID: 622
		public const int LOCK_WRITE = 1;

		// Token: 0x0400026F RID: 623
		public const int LOCK_EXCLUSIVE = 2;

		// Token: 0x04000270 RID: 624
		public const int LOCK_ONLYONCE = 4;

		// Token: 0x04000271 RID: 625
		public const int LVS_ICON = 0;

		// Token: 0x04000272 RID: 626
		public const int LVS_REPORT = 1;

		// Token: 0x04000273 RID: 627
		public const int LVS_SMALLICON = 2;

		// Token: 0x04000274 RID: 628
		public const int LVS_LIST = 3;

		// Token: 0x04000275 RID: 629
		public const int LVS_SINGLESEL = 4;

		// Token: 0x04000276 RID: 630
		public const int LVS_SHOWSELALWAYS = 8;

		// Token: 0x04000277 RID: 631
		public const int LVS_SORTASCENDING = 16;

		// Token: 0x04000278 RID: 632
		public const int LVS_SORTDESCENDING = 32;

		// Token: 0x04000279 RID: 633
		public const int LVS_SHAREIMAGELISTS = 64;

		// Token: 0x0400027A RID: 634
		public const int LVS_NOLABELWRAP = 128;

		// Token: 0x0400027B RID: 635
		public const int LVS_AUTOARRANGE = 256;

		// Token: 0x0400027C RID: 636
		public const int LVS_EDITLABELS = 512;

		// Token: 0x0400027D RID: 637
		public const int LVS_NOSCROLL = 8192;

		// Token: 0x0400027E RID: 638
		public const int LVS_ALIGNTOP = 0;

		// Token: 0x0400027F RID: 639
		public const int LVS_ALIGNLEFT = 2048;

		// Token: 0x04000280 RID: 640
		public const int LVS_NOCOLUMNHEADER = 16384;

		// Token: 0x04000281 RID: 641
		public const int LVS_NOSORTHEADER = 32768;

		// Token: 0x04000282 RID: 642
		public const int LVM_SETBKCOLOR = 4097;

		// Token: 0x04000283 RID: 643
		public const int LVSIL_NORMAL = 0;

		// Token: 0x04000284 RID: 644
		public const int LVSIL_SMALL = 1;

		// Token: 0x04000285 RID: 645
		public const int LVSIL_STATE = 2;

		// Token: 0x04000286 RID: 646
		public const int LVM_SETIMAGELIST = 4099;

		// Token: 0x04000287 RID: 647
		public const int LVIF_TEXT = 1;

		// Token: 0x04000288 RID: 648
		public const int LVIF_IMAGE = 2;

		// Token: 0x04000289 RID: 649
		public const int LVIF_PARAM = 4;

		// Token: 0x0400028A RID: 650
		public const int LVIF_STATE = 8;

		// Token: 0x0400028B RID: 651
		public const int LVIS_FOCUSED = 1;

		// Token: 0x0400028C RID: 652
		public const int LVIS_SELECTED = 2;

		// Token: 0x0400028D RID: 653
		public const int LVIS_CUT = 4;

		// Token: 0x0400028E RID: 654
		public const int LVIS_DROPHILITED = 8;

		// Token: 0x0400028F RID: 655
		public const int LVIS_OVERLAYMASK = 3840;

		// Token: 0x04000290 RID: 656
		public const int LVIS_STATEIMAGEMASK = 61440;

		// Token: 0x04000291 RID: 657
		public const int LVM_GETITEMA = 4101;

		// Token: 0x04000292 RID: 658
		public const int LVM_GETITEMW = 4171;

		// Token: 0x04000293 RID: 659
		public const int LVM_SETITEMA = 4102;

		// Token: 0x04000294 RID: 660
		public const int LVM_SETITEMW = 4172;

		// Token: 0x04000295 RID: 661
		public const int LVM_INSERTITEMA = 4103;

		// Token: 0x04000296 RID: 662
		public const int LVM_INSERTITEMW = 4173;

		// Token: 0x04000297 RID: 663
		public const int LVM_DELETEITEM = 4104;

		// Token: 0x04000298 RID: 664
		public const int LVM_DELETECOLUMN = 4124;

		// Token: 0x04000299 RID: 665
		public const int LVM_DELETEALLITEMS = 4105;

		// Token: 0x0400029A RID: 666
		public const int LVNI_FOCUSED = 1;

		// Token: 0x0400029B RID: 667
		public const int LVNI_SELECTED = 2;

		// Token: 0x0400029C RID: 668
		public const int LVM_GETNEXTITEM = 4108;

		// Token: 0x0400029D RID: 669
		public const int LVFI_PARAM = 1;

		// Token: 0x0400029E RID: 670
		public const int LVM_FINDITEMA = 4109;

		// Token: 0x0400029F RID: 671
		public const int LVM_FINDITEMW = 4179;

		// Token: 0x040002A0 RID: 672
		public const int LVIR_BOUNDS = 0;

		// Token: 0x040002A1 RID: 673
		public const int LVIR_ICON = 1;

		// Token: 0x040002A2 RID: 674
		public const int LVIR_LABEL = 2;

		// Token: 0x040002A3 RID: 675
		public const int LVIR_SELECTBOUNDS = 3;

		// Token: 0x040002A4 RID: 676
		public const int LVM_GETITEMRECT = 4110;

		// Token: 0x040002A5 RID: 677
		public const int LVM_GETSTRINGWIDTHA = 4113;

		// Token: 0x040002A6 RID: 678
		public const int LVM_GETSTRINGWIDTHW = 4183;

		// Token: 0x040002A7 RID: 679
		public const int LVHT_ONITEM = 14;

		// Token: 0x040002A8 RID: 680
		public const int LVHT_ONITEMSTATEICON = 8;

		// Token: 0x040002A9 RID: 681
		public const int LVM_HITTEST = 4114;

		// Token: 0x040002AA RID: 682
		public const int LVM_ENSUREVISIBLE = 4115;

		// Token: 0x040002AB RID: 683
		public const int LVA_DEFAULT = 0;

		// Token: 0x040002AC RID: 684
		public const int LVA_ALIGNLEFT = 1;

		// Token: 0x040002AD RID: 685
		public const int LVA_ALIGNTOP = 2;

		// Token: 0x040002AE RID: 686
		public const int LVA_SNAPTOGRID = 5;

		// Token: 0x040002AF RID: 687
		public const int LVM_ARRANGE = 4118;

		// Token: 0x040002B0 RID: 688
		public const int LVM_EDITLABELA = 4119;

		// Token: 0x040002B1 RID: 689
		public const int LVM_EDITLABELW = 4214;

		// Token: 0x040002B2 RID: 690
		public const int LVCF_FMT = 1;

		// Token: 0x040002B3 RID: 691
		public const int LVCF_WIDTH = 2;

		// Token: 0x040002B4 RID: 692
		public const int LVCF_TEXT = 4;

		// Token: 0x040002B5 RID: 693
		public const int LVCF_IMAGE = 16;

		// Token: 0x040002B6 RID: 694
		public const int LVCF_ORDER = 32;

		// Token: 0x040002B7 RID: 695
		public const int LVM_GETCOLUMNA = 4121;

		// Token: 0x040002B8 RID: 696
		public const int LVM_GETCOLUMNW = 4191;

		// Token: 0x040002B9 RID: 697
		public const int LVM_SETCOLUMNA = 4122;

		// Token: 0x040002BA RID: 698
		public const int LVM_SETCOLUMNW = 4192;

		// Token: 0x040002BB RID: 699
		public const int LVM_INSERTCOLUMNA = 4123;

		// Token: 0x040002BC RID: 700
		public const int LVM_INSERTCOLUMNW = 4193;

		// Token: 0x040002BD RID: 701
		public const int LVM_GETCOLUMNWIDTH = 4125;

		// Token: 0x040002BE RID: 702
		public const int LVM_SETCOLUMNWIDTH = 4126;

		// Token: 0x040002BF RID: 703
		public const int LVM_GETHEADER = 4127;

		// Token: 0x040002C0 RID: 704
		public const int LVM_SETTEXTCOLOR = 4132;

		// Token: 0x040002C1 RID: 705
		public const int LVM_SETTEXTBKCOLOR = 4134;

		// Token: 0x040002C2 RID: 706
		public const int LVM_GETTOPINDEX = 4135;

		// Token: 0x040002C3 RID: 707
		public const int LVM_SETITEMSTATE = 4139;

		// Token: 0x040002C4 RID: 708
		public const int LVM_GETITEMSTATE = 4140;

		// Token: 0x040002C5 RID: 709
		public const int LVM_GETITEMTEXTA = 4141;

		// Token: 0x040002C6 RID: 710
		public const int LVM_GETITEMTEXTW = 4211;

		// Token: 0x040002C7 RID: 711
		public const int LVM_GETHOTITEM = 4157;

		// Token: 0x040002C8 RID: 712
		public const int LVM_SETITEMTEXTA = 4142;

		// Token: 0x040002C9 RID: 713
		public const int LVM_SETITEMTEXTW = 4212;

		// Token: 0x040002CA RID: 714
		public const int LVM_SETITEMCOUNT = 4143;

		// Token: 0x040002CB RID: 715
		public const int LVM_SORTITEMS = 4144;

		// Token: 0x040002CC RID: 716
		public const int LVM_GETSELECTEDCOUNT = 4146;

		// Token: 0x040002CD RID: 717
		public const int LVM_GETISEARCHSTRINGA = 4148;

		// Token: 0x040002CE RID: 718
		public const int LVM_GETISEARCHSTRINGW = 4213;

		// Token: 0x040002CF RID: 719
		public const int LVM_SETEXTENDEDLISTVIEWSTYLE = 4150;

		// Token: 0x040002D0 RID: 720
		public const int LVS_EX_GRIDLINES = 1;

		// Token: 0x040002D1 RID: 721
		public const int LVS_EX_CHECKBOXES = 4;

		// Token: 0x040002D2 RID: 722
		public const int LVS_EX_TRACKSELECT = 8;

		// Token: 0x040002D3 RID: 723
		public const int LVS_EX_HEADERDRAGDROP = 16;

		// Token: 0x040002D4 RID: 724
		public const int LVS_EX_FULLROWSELECT = 32;

		// Token: 0x040002D5 RID: 725
		public const int LVS_EX_ONECLICKACTIVATE = 64;

		// Token: 0x040002D6 RID: 726
		public const int LVS_EX_TWOCLICKACTIVATE = 128;

		// Token: 0x040002D7 RID: 727
		public const int LVN_ITEMCHANGING = -100;

		// Token: 0x040002D8 RID: 728
		public const int LVN_ITEMCHANGED = -101;

		// Token: 0x040002D9 RID: 729
		public const int LVN_BEGINLABELEDITA = -105;

		// Token: 0x040002DA RID: 730
		public const int LVN_BEGINLABELEDITW = -175;

		// Token: 0x040002DB RID: 731
		public const int LVN_ENDLABELEDITA = -106;

		// Token: 0x040002DC RID: 732
		public const int LVN_ENDLABELEDITW = -176;

		// Token: 0x040002DD RID: 733
		public const int LVN_COLUMNCLICK = -108;

		// Token: 0x040002DE RID: 734
		public const int LVN_BEGINDRAG = -109;

		// Token: 0x040002DF RID: 735
		public const int LVN_BEGINRDRAG = -111;

		// Token: 0x040002E0 RID: 736
		public const int LVN_ODFINDITEMA = -152;

		// Token: 0x040002E1 RID: 737
		public const int LVN_ODFINDITEMW = -179;

		// Token: 0x040002E2 RID: 738
		public const int LVN_ITEMACTIVATE = -114;

		// Token: 0x040002E3 RID: 739
		public const int LVN_GETDISPINFOA = -150;

		// Token: 0x040002E4 RID: 740
		public const int LVN_GETDISPINFOW = -177;

		// Token: 0x040002E5 RID: 741
		public const int LVN_SETDISPINFOA = -151;

		// Token: 0x040002E6 RID: 742
		public const int LVN_SETDISPINFOW = -178;

		// Token: 0x040002E7 RID: 743
		public const int LVN_KEYDOWN = -155;

		// Token: 0x040002E8 RID: 744
		public const int LWA_COLORKEY = 1;

		// Token: 0x040002E9 RID: 745
		public const int LWA_ALPHA = 2;

		// Token: 0x040002EA RID: 746
		public const int LANG_NEUTRAL = 0;

		// Token: 0x040002EB RID: 747
		public const int LOCALE_IFIRSTDAYOFWEEK = 4108;

		// Token: 0x040002EC RID: 748
		public const int MEMBERID_NIL = -1;

		// Token: 0x040002ED RID: 749
		public const int MAX_PATH = 260;

		// Token: 0x040002EE RID: 750
		public const int MM_TEXT = 1;

		// Token: 0x040002EF RID: 751
		public const int MM_ANISOTROPIC = 8;

		// Token: 0x040002F0 RID: 752
		public const int MK_LBUTTON = 1;

		// Token: 0x040002F1 RID: 753
		public const int MK_RBUTTON = 2;

		// Token: 0x040002F2 RID: 754
		public const int MK_SHIFT = 4;

		// Token: 0x040002F3 RID: 755
		public const int MK_CONTROL = 8;

		// Token: 0x040002F4 RID: 756
		public const int MK_MBUTTON = 16;

		// Token: 0x040002F5 RID: 757
		public const int MNC_EXECUTE = 2;

		// Token: 0x040002F6 RID: 758
		public const int MIIM_STATE = 1;

		// Token: 0x040002F7 RID: 759
		public const int MIIM_ID = 2;

		// Token: 0x040002F8 RID: 760
		public const int MIIM_SUBMENU = 4;

		// Token: 0x040002F9 RID: 761
		public const int MIIM_TYPE = 16;

		// Token: 0x040002FA RID: 762
		public const int MIIM_DATA = 32;

		// Token: 0x040002FB RID: 763
		public const int MB_OK = 0;

		// Token: 0x040002FC RID: 764
		public const int MF_BYCOMMAND = 0;

		// Token: 0x040002FD RID: 765
		public const int MF_BYPOSITION = 1024;

		// Token: 0x040002FE RID: 766
		public const int MF_ENABLED = 0;

		// Token: 0x040002FF RID: 767
		public const int MF_GRAYED = 1;

		// Token: 0x04000300 RID: 768
		public const int MF_POPUP = 16;

		// Token: 0x04000301 RID: 769
		public const int MF_SYSMENU = 8192;

		// Token: 0x04000302 RID: 770
		public const int MFT_MENUBREAK = 64;

		// Token: 0x04000303 RID: 771
		public const int MFT_SEPARATOR = 2048;

		// Token: 0x04000304 RID: 772
		public const int MFT_RIGHTORDER = 8192;

		// Token: 0x04000305 RID: 773
		public const int MFT_RIGHTJUSTIFY = 16384;

		// Token: 0x04000306 RID: 774
		public const int MDITILE_VERTICAL = 0;

		// Token: 0x04000307 RID: 775
		public const int MDITILE_HORIZONTAL = 1;

		// Token: 0x04000308 RID: 776
		public const int MCM_SETMAXSELCOUNT = 4100;

		// Token: 0x04000309 RID: 777
		public const int MCM_SETSELRANGE = 4102;

		// Token: 0x0400030A RID: 778
		public const int MCM_GETMONTHRANGE = 4103;

		// Token: 0x0400030B RID: 779
		public const int MCM_GETMINREQRECT = 4105;

		// Token: 0x0400030C RID: 780
		public const int MCM_SETCOLOR = 4106;

		// Token: 0x0400030D RID: 781
		public const int MCM_SETTODAY = 4108;

		// Token: 0x0400030E RID: 782
		public const int MCM_GETTODAY = 4109;

		// Token: 0x0400030F RID: 783
		public const int MCM_HITTEST = 4110;

		// Token: 0x04000310 RID: 784
		public const int MCM_SETFIRSTDAYOFWEEK = 4111;

		// Token: 0x04000311 RID: 785
		public const int MCM_SETRANGE = 4114;

		// Token: 0x04000312 RID: 786
		public const int MCM_SETMONTHDELTA = 4116;

		// Token: 0x04000313 RID: 787
		public const int MCM_GETMAXTODAYWIDTH = 4117;

		// Token: 0x04000314 RID: 788
		public const int MCHT_TITLE = 65536;

		// Token: 0x04000315 RID: 789
		public const int MCHT_CALENDAR = 131072;

		// Token: 0x04000316 RID: 790
		public const int MCHT_TODAYLINK = 196608;

		// Token: 0x04000317 RID: 791
		public const int MCHT_TITLEBK = 65536;

		// Token: 0x04000318 RID: 792
		public const int MCHT_TITLEMONTH = 65537;

		// Token: 0x04000319 RID: 793
		public const int MCHT_TITLEYEAR = 65538;

		// Token: 0x0400031A RID: 794
		public const int MCHT_TITLEBTNNEXT = 16842755;

		// Token: 0x0400031B RID: 795
		public const int MCHT_TITLEBTNPREV = 33619971;

		// Token: 0x0400031C RID: 796
		public const int MCHT_CALENDARBK = 131072;

		// Token: 0x0400031D RID: 797
		public const int MCHT_CALENDARDATE = 131073;

		// Token: 0x0400031E RID: 798
		public const int MCHT_CALENDARDATENEXT = 16908289;

		// Token: 0x0400031F RID: 799
		public const int MCHT_CALENDARDATEPREV = 33685505;

		// Token: 0x04000320 RID: 800
		public const int MCHT_CALENDARDAY = 131074;

		// Token: 0x04000321 RID: 801
		public const int MCHT_CALENDARWEEKNUM = 131075;

		// Token: 0x04000322 RID: 802
		public const int MCSC_TEXT = 1;

		// Token: 0x04000323 RID: 803
		public const int MCSC_TITLEBK = 2;

		// Token: 0x04000324 RID: 804
		public const int MCSC_TITLETEXT = 3;

		// Token: 0x04000325 RID: 805
		public const int MCSC_MONTHBK = 4;

		// Token: 0x04000326 RID: 806
		public const int MCSC_TRAILINGTEXT = 5;

		// Token: 0x04000327 RID: 807
		public const int MCN_SELCHANGE = -749;

		// Token: 0x04000328 RID: 808
		public const int MCN_GETDAYSTATE = -747;

		// Token: 0x04000329 RID: 809
		public const int MCN_SELECT = -746;

		// Token: 0x0400032A RID: 810
		public const int MCS_DAYSTATE = 1;

		// Token: 0x0400032B RID: 811
		public const int MCS_MULTISELECT = 2;

		// Token: 0x0400032C RID: 812
		public const int MCS_WEEKNUMBERS = 4;

		// Token: 0x0400032D RID: 813
		public const int MCS_NOTODAYCIRCLE = 8;

		// Token: 0x0400032E RID: 814
		public const int MCS_NOTODAY = 16;

		// Token: 0x0400032F RID: 815
		public const int NIM_ADD = 0;

		// Token: 0x04000330 RID: 816
		public const int NIM_MODIFY = 1;

		// Token: 0x04000331 RID: 817
		public const int NIM_DELETE = 2;

		// Token: 0x04000332 RID: 818
		public const int NIF_MESSAGE = 1;

		// Token: 0x04000333 RID: 819
		public const int NIF_ICON = 2;

		// Token: 0x04000334 RID: 820
		public const int NIF_TIP = 4;

		// Token: 0x04000335 RID: 821
		public const int NFR_ANSI = 1;

		// Token: 0x04000336 RID: 822
		public const int NFR_UNICODE = 2;

		// Token: 0x04000337 RID: 823
		public const int NM_CLICK = -2;

		// Token: 0x04000338 RID: 824
		public const int NM_DBLCLK = -3;

		// Token: 0x04000339 RID: 825
		public const int NM_RCLICK = -5;

		// Token: 0x0400033A RID: 826
		public const int NM_RDBLCLK = -6;

		// Token: 0x0400033B RID: 827
		public const int NM_CUSTOMDRAW = -12;

		// Token: 0x0400033C RID: 828
		public const int NM_RELEASEDCAPTURE = -16;

		// Token: 0x0400033D RID: 829
		public const int OFN_READONLY = 1;

		// Token: 0x0400033E RID: 830
		public const int OFN_OVERWRITEPROMPT = 2;

		// Token: 0x0400033F RID: 831
		public const int OFN_HIDEREADONLY = 4;

		// Token: 0x04000340 RID: 832
		public const int OFN_NOCHANGEDIR = 8;

		// Token: 0x04000341 RID: 833
		public const int OFN_SHOWHELP = 16;

		// Token: 0x04000342 RID: 834
		public const int OFN_ENABLEHOOK = 32;

		// Token: 0x04000343 RID: 835
		public const int OFN_NOVALIDATE = 256;

		// Token: 0x04000344 RID: 836
		public const int OFN_ALLOWMULTISELECT = 512;

		// Token: 0x04000345 RID: 837
		public const int OFN_PATHMUSTEXIST = 2048;

		// Token: 0x04000346 RID: 838
		public const int OFN_FILEMUSTEXIST = 4096;

		// Token: 0x04000347 RID: 839
		public const int OFN_CREATEPROMPT = 8192;

		// Token: 0x04000348 RID: 840
		public const int OFN_EXPLORER = 524288;

		// Token: 0x04000349 RID: 841
		public const int OFN_NODEREFERENCELINKS = 1048576;

		// Token: 0x0400034A RID: 842
		public const int OFN_ENABLESIZING = 8388608;

		// Token: 0x0400034B RID: 843
		public const int OFN_USESHELLITEM = 16777216;

		// Token: 0x0400034C RID: 844
		public const int OLEIVERB_PRIMARY = 0;

		// Token: 0x0400034D RID: 845
		public const int OLEIVERB_SHOW = -1;

		// Token: 0x0400034E RID: 846
		public const int OLEIVERB_HIDE = -3;

		// Token: 0x0400034F RID: 847
		public const int OLEIVERB_UIACTIVATE = -4;

		// Token: 0x04000350 RID: 848
		public const int OLEIVERB_INPLACEACTIVATE = -5;

		// Token: 0x04000351 RID: 849
		public const int OLEIVERB_PROPERTIES = -7;

		// Token: 0x04000352 RID: 850
		public const int OLE_E_NOCONNECTION = -2147221500;

		// Token: 0x04000353 RID: 851
		public const int OLE_E_PROMPTSAVECANCELLED = -2147221492;

		// Token: 0x04000354 RID: 852
		public const int OLEMISC_RECOMPOSEONRESIZE = 1;

		// Token: 0x04000355 RID: 853
		public const int OLEMISC_INSIDEOUT = 128;

		// Token: 0x04000356 RID: 854
		public const int OLEMISC_ACTIVATEWHENVISIBLE = 256;

		// Token: 0x04000357 RID: 855
		public const int OLEMISC_ACTSLIKEBUTTON = 4096;

		// Token: 0x04000358 RID: 856
		public const int OLEMISC_SETCLIENTSITEFIRST = 131072;

		// Token: 0x04000359 RID: 857
		public const int OBJ_PEN = 1;

		// Token: 0x0400035A RID: 858
		public const int OBJ_BRUSH = 2;

		// Token: 0x0400035B RID: 859
		public const int OBJ_DC = 3;

		// Token: 0x0400035C RID: 860
		public const int OBJ_METADC = 4;

		// Token: 0x0400035D RID: 861
		public const int OBJ_PAL = 5;

		// Token: 0x0400035E RID: 862
		public const int OBJ_FONT = 6;

		// Token: 0x0400035F RID: 863
		public const int OBJ_BITMAP = 7;

		// Token: 0x04000360 RID: 864
		public const int OBJ_REGION = 8;

		// Token: 0x04000361 RID: 865
		public const int OBJ_METAFILE = 9;

		// Token: 0x04000362 RID: 866
		public const int OBJ_MEMDC = 10;

		// Token: 0x04000363 RID: 867
		public const int OBJ_EXTPEN = 11;

		// Token: 0x04000364 RID: 868
		public const int OBJ_ENHMETADC = 12;

		// Token: 0x04000365 RID: 869
		public const int ODS_CHECKED = 8;

		// Token: 0x04000366 RID: 870
		public const int ODS_COMBOBOXEDIT = 4096;

		// Token: 0x04000367 RID: 871
		public const int ODS_DEFAULT = 32;

		// Token: 0x04000368 RID: 872
		public const int ODS_DISABLED = 4;

		// Token: 0x04000369 RID: 873
		public const int ODS_FOCUS = 16;

		// Token: 0x0400036A RID: 874
		public const int ODS_GRAYED = 2;

		// Token: 0x0400036B RID: 875
		public const int ODS_HOTLIGHT = 64;

		// Token: 0x0400036C RID: 876
		public const int ODS_INACTIVE = 128;

		// Token: 0x0400036D RID: 877
		public const int ODS_NOACCEL = 256;

		// Token: 0x0400036E RID: 878
		public const int ODS_NOFOCUSRECT = 512;

		// Token: 0x0400036F RID: 879
		public const int ODS_SELECTED = 1;

		// Token: 0x04000370 RID: 880
		public const int OLECLOSE_SAVEIFDIRTY = 0;

		// Token: 0x04000371 RID: 881
		public const int OLECLOSE_PROMPTSAVE = 2;

		// Token: 0x04000372 RID: 882
		public const int PDERR_SETUPFAILURE = 4097;

		// Token: 0x04000373 RID: 883
		public const int PDERR_PARSEFAILURE = 4098;

		// Token: 0x04000374 RID: 884
		public const int PDERR_RETDEFFAILURE = 4099;

		// Token: 0x04000375 RID: 885
		public const int PDERR_LOADDRVFAILURE = 4100;

		// Token: 0x04000376 RID: 886
		public const int PDERR_GETDEVMODEFAIL = 4101;

		// Token: 0x04000377 RID: 887
		public const int PDERR_INITFAILURE = 4102;

		// Token: 0x04000378 RID: 888
		public const int PDERR_NODEVICES = 4103;

		// Token: 0x04000379 RID: 889
		public const int PDERR_NODEFAULTPRN = 4104;

		// Token: 0x0400037A RID: 890
		public const int PDERR_DNDMMISMATCH = 4105;

		// Token: 0x0400037B RID: 891
		public const int PDERR_CREATEICFAILURE = 4106;

		// Token: 0x0400037C RID: 892
		public const int PDERR_PRINTERNOTFOUND = 4107;

		// Token: 0x0400037D RID: 893
		public const int PDERR_DEFAULTDIFFERENT = 4108;

		// Token: 0x0400037E RID: 894
		public const int PD_NOSELECTION = 4;

		// Token: 0x0400037F RID: 895
		public const int PD_NOPAGENUMS = 8;

		// Token: 0x04000380 RID: 896
		public const int PD_NOCURRENTPAGE = 8388608;

		// Token: 0x04000381 RID: 897
		public const int PD_COLLATE = 16;

		// Token: 0x04000382 RID: 898
		public const int PD_PRINTTOFILE = 32;

		// Token: 0x04000383 RID: 899
		public const int PD_SHOWHELP = 2048;

		// Token: 0x04000384 RID: 900
		public const int PD_ENABLEPRINTHOOK = 4096;

		// Token: 0x04000385 RID: 901
		public const int PD_DISABLEPRINTTOFILE = 524288;

		// Token: 0x04000386 RID: 902
		public const int PD_NONETWORKBUTTON = 2097152;

		// Token: 0x04000387 RID: 903
		public const int PSD_MINMARGINS = 1;

		// Token: 0x04000388 RID: 904
		public const int PSD_MARGINS = 2;

		// Token: 0x04000389 RID: 905
		public const int PSD_INHUNDREDTHSOFMILLIMETERS = 8;

		// Token: 0x0400038A RID: 906
		public const int PSD_DISABLEMARGINS = 16;

		// Token: 0x0400038B RID: 907
		public const int PSD_DISABLEPRINTER = 32;

		// Token: 0x0400038C RID: 908
		public const int PSD_DISABLEORIENTATION = 256;

		// Token: 0x0400038D RID: 909
		public const int PSD_DISABLEPAPER = 512;

		// Token: 0x0400038E RID: 910
		public const int PSD_SHOWHELP = 2048;

		// Token: 0x0400038F RID: 911
		public const int PSD_ENABLEPAGESETUPHOOK = 8192;

		// Token: 0x04000390 RID: 912
		public const int PSD_NONETWORKBUTTON = 2097152;

		// Token: 0x04000391 RID: 913
		public const int PS_SOLID = 0;

		// Token: 0x04000392 RID: 914
		public const int PS_DOT = 2;

		// Token: 0x04000393 RID: 915
		public const int PLANES = 14;

		// Token: 0x04000394 RID: 916
		public const int PRF_CHECKVISIBLE = 1;

		// Token: 0x04000395 RID: 917
		public const int PRF_NONCLIENT = 2;

		// Token: 0x04000396 RID: 918
		public const int PRF_CLIENT = 4;

		// Token: 0x04000397 RID: 919
		public const int PRF_ERASEBKGND = 8;

		// Token: 0x04000398 RID: 920
		public const int PRF_CHILDREN = 16;

		// Token: 0x04000399 RID: 921
		public const int PM_NOREMOVE = 0;

		// Token: 0x0400039A RID: 922
		public const int PM_REMOVE = 1;

		// Token: 0x0400039B RID: 923
		public const int PM_NOYIELD = 2;

		// Token: 0x0400039C RID: 924
		public const int PBM_SETRANGE = 1025;

		// Token: 0x0400039D RID: 925
		public const int PBM_SETPOS = 1026;

		// Token: 0x0400039E RID: 926
		public const int PBM_SETSTEP = 1028;

		// Token: 0x0400039F RID: 927
		public const int PBM_SETRANGE32 = 1030;

		// Token: 0x040003A0 RID: 928
		public const int PSM_SETTITLEA = 1135;

		// Token: 0x040003A1 RID: 929
		public const int PSM_SETTITLEW = 1144;

		// Token: 0x040003A2 RID: 930
		public const int PSM_SETFINISHTEXTA = 1139;

		// Token: 0x040003A3 RID: 931
		public const int PSM_SETFINISHTEXTW = 1145;

		// Token: 0x040003A4 RID: 932
		public const int PATCOPY = 15728673;

		// Token: 0x040003A5 RID: 933
		public const int PATINVERT = 5898313;

		// Token: 0x040003A6 RID: 934
		public const int QS_KEY = 1;

		// Token: 0x040003A7 RID: 935
		public const int QS_MOUSEMOVE = 2;

		// Token: 0x040003A8 RID: 936
		public const int QS_MOUSEBUTTON = 4;

		// Token: 0x040003A9 RID: 937
		public const int QS_POSTMESSAGE = 8;

		// Token: 0x040003AA RID: 938
		public const int QS_TIMER = 16;

		// Token: 0x040003AB RID: 939
		public const int QS_PAINT = 32;

		// Token: 0x040003AC RID: 940
		public const int QS_SENDMESSAGE = 64;

		// Token: 0x040003AD RID: 941
		public const int QS_HOTKEY = 128;

		// Token: 0x040003AE RID: 942
		public const int QS_ALLPOSTMESSAGE = 256;

		// Token: 0x040003AF RID: 943
		public const int QS_MOUSE = 6;

		// Token: 0x040003B0 RID: 944
		public const int QS_INPUT = 7;

		// Token: 0x040003B1 RID: 945
		public const int QS_ALLEVENTS = 191;

		// Token: 0x040003B2 RID: 946
		public const int QS_ALLINPUT = 255;

		// Token: 0x040003B3 RID: 947
		public const int RECO_DROP = 1;

		// Token: 0x040003B4 RID: 948
		public const int RPC_E_CHANGED_MODE = -2147417850;

		// Token: 0x040003B5 RID: 949
		public const int RGN_DIFF = 4;

		// Token: 0x040003B6 RID: 950
		public const int RDW_INVALIDATE = 1;

		// Token: 0x040003B7 RID: 951
		public const int RDW_ERASE = 4;

		// Token: 0x040003B8 RID: 952
		public const int RDW_ALLCHILDREN = 128;

		// Token: 0x040003B9 RID: 953
		public const int RDW_FRAME = 1024;

		// Token: 0x040003BA RID: 954
		public const int RB_INSERTBANDA = 1025;

		// Token: 0x040003BB RID: 955
		public const int RB_INSERTBANDW = 1034;

		// Token: 0x040003BC RID: 956
		public const int stc4 = 1091;

		// Token: 0x040003BD RID: 957
		public const int SHGFP_TYPE_CURRENT = 0;

		// Token: 0x040003BE RID: 958
		public const int STGM_READ = 0;

		// Token: 0x040003BF RID: 959
		public const int STGM_WRITE = 1;

		// Token: 0x040003C0 RID: 960
		public const int STGM_READWRITE = 2;

		// Token: 0x040003C1 RID: 961
		public const int STGM_SHARE_EXCLUSIVE = 16;

		// Token: 0x040003C2 RID: 962
		public const int STGM_CREATE = 4096;

		// Token: 0x040003C3 RID: 963
		public const int STARTF_USESHOWWINDOW = 1;

		// Token: 0x040003C4 RID: 964
		public const int SB_HORZ = 0;

		// Token: 0x040003C5 RID: 965
		public const int SB_VERT = 1;

		// Token: 0x040003C6 RID: 966
		public const int SB_CTL = 2;

		// Token: 0x040003C7 RID: 967
		public const int SB_LINEUP = 0;

		// Token: 0x040003C8 RID: 968
		public const int SB_LINELEFT = 0;

		// Token: 0x040003C9 RID: 969
		public const int SB_LINEDOWN = 1;

		// Token: 0x040003CA RID: 970
		public const int SB_LINERIGHT = 1;

		// Token: 0x040003CB RID: 971
		public const int SB_PAGEUP = 2;

		// Token: 0x040003CC RID: 972
		public const int SB_PAGELEFT = 2;

		// Token: 0x040003CD RID: 973
		public const int SB_PAGEDOWN = 3;

		// Token: 0x040003CE RID: 974
		public const int SB_PAGERIGHT = 3;

		// Token: 0x040003CF RID: 975
		public const int SB_THUMBPOSITION = 4;

		// Token: 0x040003D0 RID: 976
		public const int SB_THUMBTRACK = 5;

		// Token: 0x040003D1 RID: 977
		public const int SB_LEFT = 6;

		// Token: 0x040003D2 RID: 978
		public const int SB_RIGHT = 7;

		// Token: 0x040003D3 RID: 979
		public const int SB_ENDSCROLL = 8;

		// Token: 0x040003D4 RID: 980
		public const int SB_TOP = 6;

		// Token: 0x040003D5 RID: 981
		public const int SB_BOTTOM = 7;

		// Token: 0x040003D6 RID: 982
		public const int SORT_DEFAULT = 0;

		// Token: 0x040003D7 RID: 983
		public const int SUBLANG_DEFAULT = 1;

		// Token: 0x040003D8 RID: 984
		public const int SW_HIDE = 0;

		// Token: 0x040003D9 RID: 985
		public const int SW_NORMAL = 1;

		// Token: 0x040003DA RID: 986
		public const int SW_SHOWMINIMIZED = 2;

		// Token: 0x040003DB RID: 987
		public const int SW_SHOWMAXIMIZED = 3;

		// Token: 0x040003DC RID: 988
		public const int SW_MAXIMIZE = 3;

		// Token: 0x040003DD RID: 989
		public const int SW_SHOWNOACTIVATE = 4;

		// Token: 0x040003DE RID: 990
		public const int SW_SHOW = 5;

		// Token: 0x040003DF RID: 991
		public const int SW_MINIMIZE = 6;

		// Token: 0x040003E0 RID: 992
		public const int SW_SHOWMINNOACTIVE = 7;

		// Token: 0x040003E1 RID: 993
		public const int SW_SHOWNA = 8;

		// Token: 0x040003E2 RID: 994
		public const int SW_RESTORE = 9;

		// Token: 0x040003E3 RID: 995
		public const int SW_MAX = 10;

		// Token: 0x040003E4 RID: 996
		public const int SWP_NOSIZE = 1;

		// Token: 0x040003E5 RID: 997
		public const int SWP_NOMOVE = 2;

		// Token: 0x040003E6 RID: 998
		public const int SWP_NOZORDER = 4;

		// Token: 0x040003E7 RID: 999
		public const int SWP_NOACTIVATE = 16;

		// Token: 0x040003E8 RID: 1000
		public const int SWP_SHOWWINDOW = 64;

		// Token: 0x040003E9 RID: 1001
		public const int SWP_HIDEWINDOW = 128;

		// Token: 0x040003EA RID: 1002
		public const int SWP_DRAWFRAME = 32;

		// Token: 0x040003EB RID: 1003
		public const int SM_CXSCREEN = 0;

		// Token: 0x040003EC RID: 1004
		public const int SM_CYSCREEN = 1;

		// Token: 0x040003ED RID: 1005
		public const int SM_CXVSCROLL = 2;

		// Token: 0x040003EE RID: 1006
		public const int SM_CYHSCROLL = 3;

		// Token: 0x040003EF RID: 1007
		public const int SM_CYCAPTION = 4;

		// Token: 0x040003F0 RID: 1008
		public const int SM_CXBORDER = 5;

		// Token: 0x040003F1 RID: 1009
		public const int SM_CYBORDER = 6;

		// Token: 0x040003F2 RID: 1010
		public const int SM_CYVTHUMB = 9;

		// Token: 0x040003F3 RID: 1011
		public const int SM_CXHTHUMB = 10;

		// Token: 0x040003F4 RID: 1012
		public const int SM_CXICON = 11;

		// Token: 0x040003F5 RID: 1013
		public const int SM_CYICON = 12;

		// Token: 0x040003F6 RID: 1014
		public const int SM_CXCURSOR = 13;

		// Token: 0x040003F7 RID: 1015
		public const int SM_CYCURSOR = 14;

		// Token: 0x040003F8 RID: 1016
		public const int SM_CYMENU = 15;

		// Token: 0x040003F9 RID: 1017
		public const int SM_CYKANJIWINDOW = 18;

		// Token: 0x040003FA RID: 1018
		public const int SM_MOUSEPRESENT = 19;

		// Token: 0x040003FB RID: 1019
		public const int SM_CYVSCROLL = 20;

		// Token: 0x040003FC RID: 1020
		public const int SM_CXHSCROLL = 21;

		// Token: 0x040003FD RID: 1021
		public const int SM_DEBUG = 22;

		// Token: 0x040003FE RID: 1022
		public const int SM_SWAPBUTTON = 23;

		// Token: 0x040003FF RID: 1023
		public const int SM_CXMIN = 28;

		// Token: 0x04000400 RID: 1024
		public const int SM_CYMIN = 29;

		// Token: 0x04000401 RID: 1025
		public const int SM_CXSIZE = 30;

		// Token: 0x04000402 RID: 1026
		public const int SM_CYSIZE = 31;

		// Token: 0x04000403 RID: 1027
		public const int SM_CXFRAME = 32;

		// Token: 0x04000404 RID: 1028
		public const int SM_CYFRAME = 33;

		// Token: 0x04000405 RID: 1029
		public const int SM_CXMINTRACK = 34;

		// Token: 0x04000406 RID: 1030
		public const int SM_CYMINTRACK = 35;

		// Token: 0x04000407 RID: 1031
		public const int SM_CXDOUBLECLK = 36;

		// Token: 0x04000408 RID: 1032
		public const int SM_CYDOUBLECLK = 37;

		// Token: 0x04000409 RID: 1033
		public const int SM_CXICONSPACING = 38;

		// Token: 0x0400040A RID: 1034
		public const int SM_CYICONSPACING = 39;

		// Token: 0x0400040B RID: 1035
		public const int SM_MENUDROPALIGNMENT = 40;

		// Token: 0x0400040C RID: 1036
		public const int SM_PENWINDOWS = 41;

		// Token: 0x0400040D RID: 1037
		public const int SM_DBCSENABLED = 42;

		// Token: 0x0400040E RID: 1038
		public const int SM_CMOUSEBUTTONS = 43;

		// Token: 0x0400040F RID: 1039
		public const int SM_CXFIXEDFRAME = 7;

		// Token: 0x04000410 RID: 1040
		public const int SM_CYFIXEDFRAME = 8;

		// Token: 0x04000411 RID: 1041
		public const int SM_SECURE = 44;

		// Token: 0x04000412 RID: 1042
		public const int SM_CXEDGE = 45;

		// Token: 0x04000413 RID: 1043
		public const int SM_CYEDGE = 46;

		// Token: 0x04000414 RID: 1044
		public const int SM_CXMINSPACING = 47;

		// Token: 0x04000415 RID: 1045
		public const int SM_CYMINSPACING = 48;

		// Token: 0x04000416 RID: 1046
		public const int SM_CXSMICON = 49;

		// Token: 0x04000417 RID: 1047
		public const int SM_CYSMICON = 50;

		// Token: 0x04000418 RID: 1048
		public const int SM_CYSMCAPTION = 51;

		// Token: 0x04000419 RID: 1049
		public const int SM_CXSMSIZE = 52;

		// Token: 0x0400041A RID: 1050
		public const int SM_CYSMSIZE = 53;

		// Token: 0x0400041B RID: 1051
		public const int SM_CXMENUSIZE = 54;

		// Token: 0x0400041C RID: 1052
		public const int SM_CYMENUSIZE = 55;

		// Token: 0x0400041D RID: 1053
		public const int SM_ARRANGE = 56;

		// Token: 0x0400041E RID: 1054
		public const int SM_CXMINIMIZED = 57;

		// Token: 0x0400041F RID: 1055
		public const int SM_CYMINIMIZED = 58;

		// Token: 0x04000420 RID: 1056
		public const int SM_CXMAXTRACK = 59;

		// Token: 0x04000421 RID: 1057
		public const int SM_CYMAXTRACK = 60;

		// Token: 0x04000422 RID: 1058
		public const int SM_CXMAXIMIZED = 61;

		// Token: 0x04000423 RID: 1059
		public const int SM_CYMAXIMIZED = 62;

		// Token: 0x04000424 RID: 1060
		public const int SM_NETWORK = 63;

		// Token: 0x04000425 RID: 1061
		public const int SM_CLEANBOOT = 67;

		// Token: 0x04000426 RID: 1062
		public const int SM_CXDRAG = 68;

		// Token: 0x04000427 RID: 1063
		public const int SM_CYDRAG = 69;

		// Token: 0x04000428 RID: 1064
		public const int SM_SHOWSOUNDS = 70;

		// Token: 0x04000429 RID: 1065
		public const int SM_CXMENUCHECK = 71;

		// Token: 0x0400042A RID: 1066
		public const int SM_CYMENUCHECK = 72;

		// Token: 0x0400042B RID: 1067
		public const int SM_MIDEASTENABLED = 74;

		// Token: 0x0400042C RID: 1068
		public const int SM_MOUSEWHEELPRESENT = 75;

		// Token: 0x0400042D RID: 1069
		public const int SM_XVIRTUALSCREEN = 76;

		// Token: 0x0400042E RID: 1070
		public const int SM_YVIRTUALSCREEN = 77;

		// Token: 0x0400042F RID: 1071
		public const int SM_CXVIRTUALSCREEN = 78;

		// Token: 0x04000430 RID: 1072
		public const int SM_CYVIRTUALSCREEN = 79;

		// Token: 0x04000431 RID: 1073
		public const int SM_CMONITORS = 80;

		// Token: 0x04000432 RID: 1074
		public const int SM_SAMEDISPLAYFORMAT = 81;

		// Token: 0x04000433 RID: 1075
		public const int SM_REMOTESESSION = 4096;

		// Token: 0x04000434 RID: 1076
		public const int SW_SCROLLCHILDREN = 1;

		// Token: 0x04000435 RID: 1077
		public const int SW_INVALIDATE = 2;

		// Token: 0x04000436 RID: 1078
		public const int SW_ERASE = 4;

		// Token: 0x04000437 RID: 1079
		public const int SC_SIZE = 61440;

		// Token: 0x04000438 RID: 1080
		public const int SC_MINIMIZE = 61472;

		// Token: 0x04000439 RID: 1081
		public const int SC_MAXIMIZE = 61488;

		// Token: 0x0400043A RID: 1082
		public const int SC_CLOSE = 61536;

		// Token: 0x0400043B RID: 1083
		public const int SC_KEYMENU = 61696;

		// Token: 0x0400043C RID: 1084
		public const int SC_RESTORE = 61728;

		// Token: 0x0400043D RID: 1085
		public const int SS_LEFT = 0;

		// Token: 0x0400043E RID: 1086
		public const int SS_OWNERDRAW = 13;

		// Token: 0x0400043F RID: 1087
		public const int SS_NOPREFIX = 128;

		// Token: 0x04000440 RID: 1088
		public const int SS_SUNKEN = 4096;

		// Token: 0x04000441 RID: 1089
		public const int SBS_HORZ = 0;

		// Token: 0x04000442 RID: 1090
		public const int SBS_VERT = 1;

		// Token: 0x04000443 RID: 1091
		public const int SIF_RANGE = 1;

		// Token: 0x04000444 RID: 1092
		public const int SIF_PAGE = 2;

		// Token: 0x04000445 RID: 1093
		public const int SIF_POS = 4;

		// Token: 0x04000446 RID: 1094
		public const int SIF_TRACKPOS = 16;

		// Token: 0x04000447 RID: 1095
		public const int SIF_ALL = 23;

		// Token: 0x04000448 RID: 1096
		public const int SPI_GETDRAGFULLWINDOWS = 38;

		// Token: 0x04000449 RID: 1097
		public const int SPI_GETNONCLIENTMETRICS = 41;

		// Token: 0x0400044A RID: 1098
		public const int SPI_GETWORKAREA = 48;

		// Token: 0x0400044B RID: 1099
		public const int SPI_GETHIGHCONTRAST = 66;

		// Token: 0x0400044C RID: 1100
		public const int SPI_GETDEFAULTINPUTLANG = 89;

		// Token: 0x0400044D RID: 1101
		public const int SPI_GETSNAPTODEFBUTTON = 95;

		// Token: 0x0400044E RID: 1102
		public const int SPI_GETWHEELSCROLLLINES = 104;

		// Token: 0x0400044F RID: 1103
		public const int SBARS_SIZEGRIP = 256;

		// Token: 0x04000450 RID: 1104
		public const int SB_SETTEXTA = 1025;

		// Token: 0x04000451 RID: 1105
		public const int SB_SETTEXTW = 1035;

		// Token: 0x04000452 RID: 1106
		public const int SB_GETTEXTA = 1026;

		// Token: 0x04000453 RID: 1107
		public const int SB_GETTEXTW = 1037;

		// Token: 0x04000454 RID: 1108
		public const int SB_GETTEXTLENGTHA = 1027;

		// Token: 0x04000455 RID: 1109
		public const int SB_GETTEXTLENGTHW = 1036;

		// Token: 0x04000456 RID: 1110
		public const int SB_SETPARTS = 1028;

		// Token: 0x04000457 RID: 1111
		public const int SB_SIMPLE = 1033;

		// Token: 0x04000458 RID: 1112
		public const int SB_GETRECT = 1034;

		// Token: 0x04000459 RID: 1113
		public const int SB_SETICON = 1039;

		// Token: 0x0400045A RID: 1114
		public const int SB_SETTIPTEXTA = 1040;

		// Token: 0x0400045B RID: 1115
		public const int SB_SETTIPTEXTW = 1041;

		// Token: 0x0400045C RID: 1116
		public const int SB_GETTIPTEXTA = 1042;

		// Token: 0x0400045D RID: 1117
		public const int SB_GETTIPTEXTW = 1043;

		// Token: 0x0400045E RID: 1118
		public const int SBT_OWNERDRAW = 4096;

		// Token: 0x0400045F RID: 1119
		public const int SBT_NOBORDERS = 256;

		// Token: 0x04000460 RID: 1120
		public const int SBT_POPOUT = 512;

		// Token: 0x04000461 RID: 1121
		public const int SBT_RTLREADING = 1024;

		// Token: 0x04000462 RID: 1122
		public const int SRCCOPY = 13369376;

		// Token: 0x04000463 RID: 1123
		public const int STATFLAG_DEFAULT = 0;

		// Token: 0x04000464 RID: 1124
		public const int STATFLAG_NONAME = 1;

		// Token: 0x04000465 RID: 1125
		public const int STATFLAG_NOOPEN = 2;

		// Token: 0x04000466 RID: 1126
		public const int STGC_DEFAULT = 0;

		// Token: 0x04000467 RID: 1127
		public const int STGC_OVERWRITE = 1;

		// Token: 0x04000468 RID: 1128
		public const int STGC_ONLYIFCURRENT = 2;

		// Token: 0x04000469 RID: 1129
		public const int STGC_DANGEROUSLYCOMMITMERELYTODISKCACHE = 4;

		// Token: 0x0400046A RID: 1130
		public const int STREAM_SEEK_SET = 0;

		// Token: 0x0400046B RID: 1131
		public const int STREAM_SEEK_CUR = 1;

		// Token: 0x0400046C RID: 1132
		public const int STREAM_SEEK_END = 2;

		// Token: 0x0400046D RID: 1133
		public const int S_OK = 0;

		// Token: 0x0400046E RID: 1134
		public const int S_FALSE = 1;

		// Token: 0x0400046F RID: 1135
		public const int TRANSPARENT = 1;

		// Token: 0x04000470 RID: 1136
		public const int TME_HOVER = 1;

		// Token: 0x04000471 RID: 1137
		public const int TME_LEAVE = 2;

		// Token: 0x04000472 RID: 1138
		public const int TPM_LEFTBUTTON = 0;

		// Token: 0x04000473 RID: 1139
		public const int TPM_LEFTALIGN = 0;

		// Token: 0x04000474 RID: 1140
		public const int TPM_VERTICAL = 64;

		// Token: 0x04000475 RID: 1141
		public const int TV_FIRST = 4352;

		// Token: 0x04000476 RID: 1142
		public const int TBSTATE_CHECKED = 1;

		// Token: 0x04000477 RID: 1143
		public const int TBSTATE_ENABLED = 4;

		// Token: 0x04000478 RID: 1144
		public const int TBSTATE_HIDDEN = 8;

		// Token: 0x04000479 RID: 1145
		public const int TBSTATE_INDETERMINATE = 16;

		// Token: 0x0400047A RID: 1146
		public const int TBSTYLE_BUTTON = 0;

		// Token: 0x0400047B RID: 1147
		public const int TBSTYLE_SEP = 1;

		// Token: 0x0400047C RID: 1148
		public const int TBSTYLE_CHECK = 2;

		// Token: 0x0400047D RID: 1149
		public const int TBSTYLE_DROPDOWN = 8;

		// Token: 0x0400047E RID: 1150
		public const int TBSTYLE_TOOLTIPS = 256;

		// Token: 0x0400047F RID: 1151
		public const int TBSTYLE_FLAT = 2048;

		// Token: 0x04000480 RID: 1152
		public const int TBSTYLE_LIST = 4096;

		// Token: 0x04000481 RID: 1153
		public const int TBSTYLE_EX_DRAWDDARROWS = 1;

		// Token: 0x04000482 RID: 1154
		public const int TB_ENABLEBUTTON = 1025;

		// Token: 0x04000483 RID: 1155
		public const int TB_ISBUTTONCHECKED = 1034;

		// Token: 0x04000484 RID: 1156
		public const int TB_ISBUTTONINDETERMINATE = 1037;

		// Token: 0x04000485 RID: 1157
		public const int TB_ADDBUTTONSA = 1044;

		// Token: 0x04000486 RID: 1158
		public const int TB_ADDBUTTONSW = 1092;

		// Token: 0x04000487 RID: 1159
		public const int TB_INSERTBUTTONA = 1045;

		// Token: 0x04000488 RID: 1160
		public const int TB_INSERTBUTTONW = 1091;

		// Token: 0x04000489 RID: 1161
		public const int TB_DELETEBUTTON = 1046;

		// Token: 0x0400048A RID: 1162
		public const int TB_GETBUTTON = 1047;

		// Token: 0x0400048B RID: 1163
		public const int TB_SAVERESTOREA = 1050;

		// Token: 0x0400048C RID: 1164
		public const int TB_SAVERESTOREW = 1100;

		// Token: 0x0400048D RID: 1165
		public const int TB_ADDSTRINGA = 1052;

		// Token: 0x0400048E RID: 1166
		public const int TB_ADDSTRINGW = 1101;

		// Token: 0x0400048F RID: 1167
		public const int TB_BUTTONSTRUCTSIZE = 1054;

		// Token: 0x04000490 RID: 1168
		public const int TB_SETBUTTONSIZE = 1055;

		// Token: 0x04000491 RID: 1169
		public const int TB_AUTOSIZE = 1057;

		// Token: 0x04000492 RID: 1170
		public const int TB_GETROWS = 1064;

		// Token: 0x04000493 RID: 1171
		public const int TB_GETBUTTONTEXTA = 1069;

		// Token: 0x04000494 RID: 1172
		public const int TB_GETBUTTONTEXTW = 1099;

		// Token: 0x04000495 RID: 1173
		public const int TB_SETIMAGELIST = 1072;

		// Token: 0x04000496 RID: 1174
		public const int TB_GETRECT = 1075;

		// Token: 0x04000497 RID: 1175
		public const int TB_GETBUTTONSIZE = 1082;

		// Token: 0x04000498 RID: 1176
		public const int TB_GETBUTTONINFOW = 1087;

		// Token: 0x04000499 RID: 1177
		public const int TB_SETBUTTONINFOW = 1088;

		// Token: 0x0400049A RID: 1178
		public const int TB_GETBUTTONINFOA = 1089;

		// Token: 0x0400049B RID: 1179
		public const int TB_SETBUTTONINFOA = 1090;

		// Token: 0x0400049C RID: 1180
		public const int TB_MAPACCELERATORA = 1102;

		// Token: 0x0400049D RID: 1181
		public const int TB_SETEXTENDEDSTYLE = 1108;

		// Token: 0x0400049E RID: 1182
		public const int TB_MAPACCELERATORW = 1114;

		// Token: 0x0400049F RID: 1183
		public const int TBIF_IMAGE = 1;

		// Token: 0x040004A0 RID: 1184
		public const int TBIF_TEXT = 2;

		// Token: 0x040004A1 RID: 1185
		public const int TBIF_STATE = 4;

		// Token: 0x040004A2 RID: 1186
		public const int TBIF_STYLE = 8;

		// Token: 0x040004A3 RID: 1187
		public const int TBIF_COMMAND = 32;

		// Token: 0x040004A4 RID: 1188
		public const int TBIF_SIZE = 64;

		// Token: 0x040004A5 RID: 1189
		public const int TBN_GETBUTTONINFOA = -700;

		// Token: 0x040004A6 RID: 1190
		public const int TBN_GETBUTTONINFOW = -720;

		// Token: 0x040004A7 RID: 1191
		public const int TBN_QUERYINSERT = -706;

		// Token: 0x040004A8 RID: 1192
		public const int TBN_DROPDOWN = -710;

		// Token: 0x040004A9 RID: 1193
		public const int TBN_GETDISPINFOA = -716;

		// Token: 0x040004AA RID: 1194
		public const int TBN_GETDISPINFOW = -717;

		// Token: 0x040004AB RID: 1195
		public const int TBN_GETINFOTIPA = -718;

		// Token: 0x040004AC RID: 1196
		public const int TBN_GETINFOTIPW = -719;

		// Token: 0x040004AD RID: 1197
		public const int TTS_ALWAYSTIP = 1;

		// Token: 0x040004AE RID: 1198
		public const int TTS_BALLOON = 64;

		// Token: 0x040004AF RID: 1199
		public const int TTI_WARNING = 2;

		// Token: 0x040004B0 RID: 1200
		public const int TTF_IDISHWND = 1;

		// Token: 0x040004B1 RID: 1201
		public const int TTF_RTLREADING = 4;

		// Token: 0x040004B2 RID: 1202
		public const int TTF_TRACK = 32;

		// Token: 0x040004B3 RID: 1203
		public const int TTF_SUBCLASS = 16;

		// Token: 0x040004B4 RID: 1204
		public const int TTF_TRANSPARENT = 256;

		// Token: 0x040004B5 RID: 1205
		public const int TTDT_AUTOMATIC = 0;

		// Token: 0x040004B6 RID: 1206
		public const int TTDT_RESHOW = 1;

		// Token: 0x040004B7 RID: 1207
		public const int TTDT_AUTOPOP = 2;

		// Token: 0x040004B8 RID: 1208
		public const int TTDT_INITIAL = 3;

		// Token: 0x040004B9 RID: 1209
		public const int TTM_TRACKACTIVATE = 1041;

		// Token: 0x040004BA RID: 1210
		public const int TTM_TRACKPOSITION = 1042;

		// Token: 0x040004BB RID: 1211
		public const int TTM_ACTIVATE = 1025;

		// Token: 0x040004BC RID: 1212
		public const int TTM_ADJUSTRECT = 1055;

		// Token: 0x040004BD RID: 1213
		public const int TTM_SETDELAYTIME = 1027;

		// Token: 0x040004BE RID: 1214
		public const int TTM_SETTITLEA = 1056;

		// Token: 0x040004BF RID: 1215
		public const int TTM_SETTITLEW = 1057;

		// Token: 0x040004C0 RID: 1216
		public const int TTM_ADDTOOLA = 1028;

		// Token: 0x040004C1 RID: 1217
		public const int TTM_ADDTOOLW = 1074;

		// Token: 0x040004C2 RID: 1218
		public const int TTM_DELTOOLA = 1029;

		// Token: 0x040004C3 RID: 1219
		public const int TTM_DELTOOLW = 1075;

		// Token: 0x040004C4 RID: 1220
		public const int TTM_NEWTOOLRECTA = 1030;

		// Token: 0x040004C5 RID: 1221
		public const int TTM_NEWTOOLRECTW = 1076;

		// Token: 0x040004C6 RID: 1222
		public const int TTM_RELAYEVENT = 1031;

		// Token: 0x040004C7 RID: 1223
		public const int TTM_GETTOOLINFOA = 1032;

		// Token: 0x040004C8 RID: 1224
		public const int TTM_GETTOOLINFOW = 1077;

		// Token: 0x040004C9 RID: 1225
		public const int TTM_SETTOOLINFOA = 1033;

		// Token: 0x040004CA RID: 1226
		public const int TTM_SETTOOLINFOW = 1078;

		// Token: 0x040004CB RID: 1227
		public const int TTM_HITTESTA = 1034;

		// Token: 0x040004CC RID: 1228
		public const int TTM_HITTESTW = 1079;

		// Token: 0x040004CD RID: 1229
		public const int TTM_GETTEXTA = 1035;

		// Token: 0x040004CE RID: 1230
		public const int TTM_GETTEXTW = 1080;

		// Token: 0x040004CF RID: 1231
		public const int TTM_UPDATE = 1053;

		// Token: 0x040004D0 RID: 1232
		public const int TTM_UPDATETIPTEXTA = 1036;

		// Token: 0x040004D1 RID: 1233
		public const int TTM_UPDATETIPTEXTW = 1081;

		// Token: 0x040004D2 RID: 1234
		public const int TTM_ENUMTOOLSA = 1038;

		// Token: 0x040004D3 RID: 1235
		public const int TTM_ENUMTOOLSW = 1082;

		// Token: 0x040004D4 RID: 1236
		public const int TTM_GETCURRENTTOOLA = 1039;

		// Token: 0x040004D5 RID: 1237
		public const int TTM_GETCURRENTTOOLW = 1083;

		// Token: 0x040004D6 RID: 1238
		public const int TTM_WINDOWFROMPOINT = 1040;

		// Token: 0x040004D7 RID: 1239
		public const int TTM_GETDELAYTIME = 1045;

		// Token: 0x040004D8 RID: 1240
		public const int TTM_SETMAXTIPWIDTH = 1048;

		// Token: 0x040004D9 RID: 1241
		public const int TTN_GETDISPINFOA = -520;

		// Token: 0x040004DA RID: 1242
		public const int TTN_GETDISPINFOW = -530;

		// Token: 0x040004DB RID: 1243
		public const int TTN_SHOW = -521;

		// Token: 0x040004DC RID: 1244
		public const int TTN_POP = -522;

		// Token: 0x040004DD RID: 1245
		public const int TTN_NEEDTEXTA = -520;

		// Token: 0x040004DE RID: 1246
		public const int TTN_NEEDTEXTW = -530;

		// Token: 0x040004DF RID: 1247
		public const int TBS_AUTOTICKS = 1;

		// Token: 0x040004E0 RID: 1248
		public const int TBS_VERT = 2;

		// Token: 0x040004E1 RID: 1249
		public const int TBS_TOP = 4;

		// Token: 0x040004E2 RID: 1250
		public const int TBS_BOTTOM = 0;

		// Token: 0x040004E3 RID: 1251
		public const int TBS_BOTH = 8;

		// Token: 0x040004E4 RID: 1252
		public const int TBS_NOTICKS = 16;

		// Token: 0x040004E5 RID: 1253
		public const int TBM_GETPOS = 1024;

		// Token: 0x040004E6 RID: 1254
		public const int TBM_SETTIC = 1028;

		// Token: 0x040004E7 RID: 1255
		public const int TBM_SETPOS = 1029;

		// Token: 0x040004E8 RID: 1256
		public const int TBM_SETRANGE = 1030;

		// Token: 0x040004E9 RID: 1257
		public const int TBM_SETRANGEMIN = 1031;

		// Token: 0x040004EA RID: 1258
		public const int TBM_SETRANGEMAX = 1032;

		// Token: 0x040004EB RID: 1259
		public const int TBM_SETTICFREQ = 1044;

		// Token: 0x040004EC RID: 1260
		public const int TBM_SETPAGESIZE = 1045;

		// Token: 0x040004ED RID: 1261
		public const int TBM_SETLINESIZE = 1047;

		// Token: 0x040004EE RID: 1262
		public const int TB_LINEUP = 0;

		// Token: 0x040004EF RID: 1263
		public const int TB_LINEDOWN = 1;

		// Token: 0x040004F0 RID: 1264
		public const int TB_PAGEUP = 2;

		// Token: 0x040004F1 RID: 1265
		public const int TB_PAGEDOWN = 3;

		// Token: 0x040004F2 RID: 1266
		public const int TB_THUMBPOSITION = 4;

		// Token: 0x040004F3 RID: 1267
		public const int TB_THUMBTRACK = 5;

		// Token: 0x040004F4 RID: 1268
		public const int TB_TOP = 6;

		// Token: 0x040004F5 RID: 1269
		public const int TB_BOTTOM = 7;

		// Token: 0x040004F6 RID: 1270
		public const int TB_ENDTRACK = 8;

		// Token: 0x040004F7 RID: 1271
		public const int TVS_HASBUTTONS = 1;

		// Token: 0x040004F8 RID: 1272
		public const int TVS_HASLINES = 2;

		// Token: 0x040004F9 RID: 1273
		public const int TVS_LINESATROOT = 4;

		// Token: 0x040004FA RID: 1274
		public const int TVS_EDITLABELS = 8;

		// Token: 0x040004FB RID: 1275
		public const int TVS_SHOWSELALWAYS = 32;

		// Token: 0x040004FC RID: 1276
		public const int TVS_RTLREADING = 64;

		// Token: 0x040004FD RID: 1277
		public const int TVS_CHECKBOXES = 256;

		// Token: 0x040004FE RID: 1278
		public const int TVS_TRACKSELECT = 512;

		// Token: 0x040004FF RID: 1279
		public const int TVS_FULLROWSELECT = 4096;

		// Token: 0x04000500 RID: 1280
		public const int TVIF_TEXT = 1;

		// Token: 0x04000501 RID: 1281
		public const int TVIF_IMAGE = 2;

		// Token: 0x04000502 RID: 1282
		public const int TVIF_STATE = 8;

		// Token: 0x04000503 RID: 1283
		public const int TVIF_HANDLE = 16;

		// Token: 0x04000504 RID: 1284
		public const int TVIF_SELECTEDIMAGE = 32;

		// Token: 0x04000505 RID: 1285
		public const int TVIS_SELECTED = 2;

		// Token: 0x04000506 RID: 1286
		public const int TVIS_EXPANDED = 32;

		// Token: 0x04000507 RID: 1287
		public const int TVIS_EXPANDEDONCE = 64;

		// Token: 0x04000508 RID: 1288
		public const int TVIS_STATEIMAGEMASK = 61440;

		// Token: 0x04000509 RID: 1289
		public const int TVI_ROOT = -65536;

		// Token: 0x0400050A RID: 1290
		public const int TVI_FIRST = -65535;

		// Token: 0x0400050B RID: 1291
		public const int TVM_INSERTITEMA = 4352;

		// Token: 0x0400050C RID: 1292
		public const int TVM_INSERTITEMW = 4402;

		// Token: 0x0400050D RID: 1293
		public const int TVM_DELETEITEM = 4353;

		// Token: 0x0400050E RID: 1294
		public const int TVM_EXPAND = 4354;

		// Token: 0x0400050F RID: 1295
		public const int TVE_COLLAPSE = 1;

		// Token: 0x04000510 RID: 1296
		public const int TVE_EXPAND = 2;

		// Token: 0x04000511 RID: 1297
		public const int TVM_GETITEMRECT = 4356;

		// Token: 0x04000512 RID: 1298
		public const int TVM_GETINDENT = 4358;

		// Token: 0x04000513 RID: 1299
		public const int TVM_SETINDENT = 4359;

		// Token: 0x04000514 RID: 1300
		public const int TVM_SETIMAGELIST = 4361;

		// Token: 0x04000515 RID: 1301
		public const int TVM_GETNEXTITEM = 4362;

		// Token: 0x04000516 RID: 1302
		public const int TVGN_NEXT = 1;

		// Token: 0x04000517 RID: 1303
		public const int TVGN_PREVIOUS = 2;

		// Token: 0x04000518 RID: 1304
		public const int TVGN_FIRSTVISIBLE = 5;

		// Token: 0x04000519 RID: 1305
		public const int TVGN_NEXTVISIBLE = 6;

		// Token: 0x0400051A RID: 1306
		public const int TVGN_PREVIOUSVISIBLE = 7;

		// Token: 0x0400051B RID: 1307
		public const int TVGN_CARET = 9;

		// Token: 0x0400051C RID: 1308
		public const int TVM_SELECTITEM = 4363;

		// Token: 0x0400051D RID: 1309
		public const int TVM_GETITEMA = 4364;

		// Token: 0x0400051E RID: 1310
		public const int TVM_GETITEMW = 4414;

		// Token: 0x0400051F RID: 1311
		public const int TVM_SETITEMA = 4365;

		// Token: 0x04000520 RID: 1312
		public const int TVM_SETITEMW = 4415;

		// Token: 0x04000521 RID: 1313
		public const int TVM_EDITLABELA = 4366;

		// Token: 0x04000522 RID: 1314
		public const int TVM_EDITLABELW = 4417;

		// Token: 0x04000523 RID: 1315
		public const int TVM_GETEDITCONTROL = 4367;

		// Token: 0x04000524 RID: 1316
		public const int TVM_GETVISIBLECOUNT = 4368;

		// Token: 0x04000525 RID: 1317
		public const int TVM_HITTEST = 4369;

		// Token: 0x04000526 RID: 1318
		public const int TVHT_ONITEMSTATEICON = 64;

		// Token: 0x04000527 RID: 1319
		public const int TVM_ENSUREVISIBLE = 4372;

		// Token: 0x04000528 RID: 1320
		public const int TVM_ENDEDITLABELNOW = 4374;

		// Token: 0x04000529 RID: 1321
		public const int TVM_GETISEARCHSTRINGA = 4375;

		// Token: 0x0400052A RID: 1322
		public const int TVM_GETISEARCHSTRINGW = 4416;

		// Token: 0x0400052B RID: 1323
		public const int TVM_SETITEMHEIGHT = 4379;

		// Token: 0x0400052C RID: 1324
		public const int TVM_GETITEMHEIGHT = 4380;

		// Token: 0x0400052D RID: 1325
		public const int TVN_SELCHANGINGA = -401;

		// Token: 0x0400052E RID: 1326
		public const int TVN_SELCHANGINGW = -450;

		// Token: 0x0400052F RID: 1327
		public const int TVN_SELCHANGEDA = -402;

		// Token: 0x04000530 RID: 1328
		public const int TVN_SELCHANGEDW = -451;

		// Token: 0x04000531 RID: 1329
		public const int TVC_UNKNOWN = 0;

		// Token: 0x04000532 RID: 1330
		public const int TVC_BYMOUSE = 1;

		// Token: 0x04000533 RID: 1331
		public const int TVC_BYKEYBOARD = 2;

		// Token: 0x04000534 RID: 1332
		public const int TVN_GETDISPINFOA = -403;

		// Token: 0x04000535 RID: 1333
		public const int TVN_GETDISPINFOW = -452;

		// Token: 0x04000536 RID: 1334
		public const int TVN_SETDISPINFOA = -404;

		// Token: 0x04000537 RID: 1335
		public const int TVN_SETDISPINFOW = -453;

		// Token: 0x04000538 RID: 1336
		public const int TVN_ITEMEXPANDINGA = -405;

		// Token: 0x04000539 RID: 1337
		public const int TVN_ITEMEXPANDINGW = -454;

		// Token: 0x0400053A RID: 1338
		public const int TVN_ITEMEXPANDEDA = -406;

		// Token: 0x0400053B RID: 1339
		public const int TVN_ITEMEXPANDEDW = -455;

		// Token: 0x0400053C RID: 1340
		public const int TVN_BEGINDRAGA = -407;

		// Token: 0x0400053D RID: 1341
		public const int TVN_BEGINDRAGW = -456;

		// Token: 0x0400053E RID: 1342
		public const int TVN_BEGINRDRAGA = -408;

		// Token: 0x0400053F RID: 1343
		public const int TVN_BEGINRDRAGW = -457;

		// Token: 0x04000540 RID: 1344
		public const int TVN_BEGINLABELEDITA = -410;

		// Token: 0x04000541 RID: 1345
		public const int TVN_BEGINLABELEDITW = -459;

		// Token: 0x04000542 RID: 1346
		public const int TVN_ENDLABELEDITA = -411;

		// Token: 0x04000543 RID: 1347
		public const int TVN_ENDLABELEDITW = -460;

		// Token: 0x04000544 RID: 1348
		public const int TCS_BOTTOM = 2;

		// Token: 0x04000545 RID: 1349
		public const int TCS_RIGHT = 2;

		// Token: 0x04000546 RID: 1350
		public const int TCS_FLATBUTTONS = 8;

		// Token: 0x04000547 RID: 1351
		public const int TCS_HOTTRACK = 64;

		// Token: 0x04000548 RID: 1352
		public const int TCS_VERTICAL = 128;

		// Token: 0x04000549 RID: 1353
		public const int TCS_TABS = 0;

		// Token: 0x0400054A RID: 1354
		public const int TCS_BUTTONS = 256;

		// Token: 0x0400054B RID: 1355
		public const int TCS_MULTILINE = 512;

		// Token: 0x0400054C RID: 1356
		public const int TCS_RIGHTJUSTIFY = 0;

		// Token: 0x0400054D RID: 1357
		public const int TCS_FIXEDWIDTH = 1024;

		// Token: 0x0400054E RID: 1358
		public const int TCS_RAGGEDRIGHT = 2048;

		// Token: 0x0400054F RID: 1359
		public const int TCS_OWNERDRAWFIXED = 8192;

		// Token: 0x04000550 RID: 1360
		public const int TCS_TOOLTIPS = 16384;

		// Token: 0x04000551 RID: 1361
		public const int TCM_SETIMAGELIST = 4867;

		// Token: 0x04000552 RID: 1362
		public const int TCIF_TEXT = 1;

		// Token: 0x04000553 RID: 1363
		public const int TCIF_IMAGE = 2;

		// Token: 0x04000554 RID: 1364
		public const int TCM_GETITEMA = 4869;

		// Token: 0x04000555 RID: 1365
		public const int TCM_GETITEMW = 4924;

		// Token: 0x04000556 RID: 1366
		public const int TCM_SETITEMA = 4870;

		// Token: 0x04000557 RID: 1367
		public const int TCM_SETITEMW = 4925;

		// Token: 0x04000558 RID: 1368
		public const int TCM_INSERTITEMA = 4871;

		// Token: 0x04000559 RID: 1369
		public const int TCM_INSERTITEMW = 4926;

		// Token: 0x0400055A RID: 1370
		public const int TCM_DELETEITEM = 4872;

		// Token: 0x0400055B RID: 1371
		public const int TCM_DELETEALLITEMS = 4873;

		// Token: 0x0400055C RID: 1372
		public const int TCM_GETITEMRECT = 4874;

		// Token: 0x0400055D RID: 1373
		public const int TCM_GETCURSEL = 4875;

		// Token: 0x0400055E RID: 1374
		public const int TCM_SETCURSEL = 4876;

		// Token: 0x0400055F RID: 1375
		public const int TCM_ADJUSTRECT = 4904;

		// Token: 0x04000560 RID: 1376
		public const int TCM_SETITEMSIZE = 4905;

		// Token: 0x04000561 RID: 1377
		public const int TCM_SETPADDING = 4907;

		// Token: 0x04000562 RID: 1378
		public const int TCM_GETROWCOUNT = 4908;

		// Token: 0x04000563 RID: 1379
		public const int TCM_GETTOOLTIPS = 4909;

		// Token: 0x04000564 RID: 1380
		public const int TCN_SELCHANGE = -551;

		// Token: 0x04000565 RID: 1381
		public const int TCN_SELCHANGING = -552;

		// Token: 0x04000566 RID: 1382
		public const int TVHT_ONITEM = 70;

		// Token: 0x04000567 RID: 1383
		public const int TBSTYLE_WRAPPABLE = 512;

		// Token: 0x04000568 RID: 1384
		public const int TVM_SETBKCOLOR = 4381;

		// Token: 0x04000569 RID: 1385
		public const int TVM_SETTEXTCOLOR = 4382;

		// Token: 0x0400056A RID: 1386
		public const int UIS_SET = 1;

		// Token: 0x0400056B RID: 1387
		public const int UIS_CLEAR = 2;

		// Token: 0x0400056C RID: 1388
		public const int UIS_INITIALIZE = 3;

		// Token: 0x0400056D RID: 1389
		public const int UISF_HIDEFOCUS = 1;

		// Token: 0x0400056E RID: 1390
		public const int UISF_HIDEACCEL = 2;

		// Token: 0x0400056F RID: 1391
		public const int USERCLASSTYPE_FULL = 1;

		// Token: 0x04000570 RID: 1392
		public const int UOI_FLAGS = 1;

		// Token: 0x04000571 RID: 1393
		public const int VIEW_E_DRAW = -2147221184;

		// Token: 0x04000572 RID: 1394
		public const int VK_TAB = 9;

		// Token: 0x04000573 RID: 1395
		public const int VK_SHIFT = 16;

		// Token: 0x04000574 RID: 1396
		public const int VK_CONTROL = 17;

		// Token: 0x04000575 RID: 1397
		public const int VK_MENU = 18;

		// Token: 0x04000576 RID: 1398
		public const int WH_JOURNALPLAYBACK = 1;

		// Token: 0x04000577 RID: 1399
		public const int WH_GETMESSAGE = 3;

		// Token: 0x04000578 RID: 1400
		public const int WH_MOUSE = 7;

		// Token: 0x04000579 RID: 1401
		public const int WSF_VISIBLE = 1;

		// Token: 0x0400057A RID: 1402
		public const int WM_NULL = 0;

		// Token: 0x0400057B RID: 1403
		public const int WM_CREATE = 1;

		// Token: 0x0400057C RID: 1404
		public const int WM_DELETEITEM = 45;

		// Token: 0x0400057D RID: 1405
		public const int WM_DESTROY = 2;

		// Token: 0x0400057E RID: 1406
		public const int WM_MOVE = 3;

		// Token: 0x0400057F RID: 1407
		public const int WM_SIZE = 5;

		// Token: 0x04000580 RID: 1408
		public const int WM_ACTIVATE = 6;

		// Token: 0x04000581 RID: 1409
		public const int WA_INACTIVE = 0;

		// Token: 0x04000582 RID: 1410
		public const int WA_ACTIVE = 1;

		// Token: 0x04000583 RID: 1411
		public const int WA_CLICKACTIVE = 2;

		// Token: 0x04000584 RID: 1412
		public const int WM_SETFOCUS = 7;

		// Token: 0x04000585 RID: 1413
		public const int WM_KILLFOCUS = 8;

		// Token: 0x04000586 RID: 1414
		public const int WM_ENABLE = 10;

		// Token: 0x04000587 RID: 1415
		public const int WM_SETREDRAW = 11;

		// Token: 0x04000588 RID: 1416
		public const int WM_SETTEXT = 12;

		// Token: 0x04000589 RID: 1417
		public const int WM_GETTEXT = 13;

		// Token: 0x0400058A RID: 1418
		public const int WM_GETTEXTLENGTH = 14;

		// Token: 0x0400058B RID: 1419
		public const int WM_PAINT = 15;

		// Token: 0x0400058C RID: 1420
		public const int WM_CLOSE = 16;

		// Token: 0x0400058D RID: 1421
		public const int WM_QUERYENDSESSION = 17;

		// Token: 0x0400058E RID: 1422
		public const int WM_QUIT = 18;

		// Token: 0x0400058F RID: 1423
		public const int WM_QUERYOPEN = 19;

		// Token: 0x04000590 RID: 1424
		public const int WM_ERASEBKGND = 20;

		// Token: 0x04000591 RID: 1425
		public const int WM_SYSCOLORCHANGE = 21;

		// Token: 0x04000592 RID: 1426
		public const int WM_ENDSESSION = 22;

		// Token: 0x04000593 RID: 1427
		public const int WM_SHOWWINDOW = 24;

		// Token: 0x04000594 RID: 1428
		public const int WM_WININICHANGE = 26;

		// Token: 0x04000595 RID: 1429
		public const int WM_SETTINGCHANGE = 26;

		// Token: 0x04000596 RID: 1430
		public const int WM_DEVMODECHANGE = 27;

		// Token: 0x04000597 RID: 1431
		public const int WM_ACTIVATEAPP = 28;

		// Token: 0x04000598 RID: 1432
		public const int WM_FONTCHANGE = 29;

		// Token: 0x04000599 RID: 1433
		public const int WM_TIMECHANGE = 30;

		// Token: 0x0400059A RID: 1434
		public const int WM_CANCELMODE = 31;

		// Token: 0x0400059B RID: 1435
		public const int WM_SETCURSOR = 32;

		// Token: 0x0400059C RID: 1436
		public const int WM_MOUSEACTIVATE = 33;

		// Token: 0x0400059D RID: 1437
		public const int WM_CHILDACTIVATE = 34;

		// Token: 0x0400059E RID: 1438
		public const int WM_QUEUESYNC = 35;

		// Token: 0x0400059F RID: 1439
		public const int WM_GETMINMAXINFO = 36;

		// Token: 0x040005A0 RID: 1440
		public const int WM_PAINTICON = 38;

		// Token: 0x040005A1 RID: 1441
		public const int WM_ICONERASEBKGND = 39;

		// Token: 0x040005A2 RID: 1442
		public const int WM_NEXTDLGCTL = 40;

		// Token: 0x040005A3 RID: 1443
		public const int WM_SPOOLERSTATUS = 42;

		// Token: 0x040005A4 RID: 1444
		public const int WM_DRAWITEM = 43;

		// Token: 0x040005A5 RID: 1445
		public const int WM_MEASUREITEM = 44;

		// Token: 0x040005A6 RID: 1446
		public const int WM_VKEYTOITEM = 46;

		// Token: 0x040005A7 RID: 1447
		public const int WM_CHARTOITEM = 47;

		// Token: 0x040005A8 RID: 1448
		public const int WM_SETFONT = 48;

		// Token: 0x040005A9 RID: 1449
		public const int WM_GETFONT = 49;

		// Token: 0x040005AA RID: 1450
		public const int WM_SETHOTKEY = 50;

		// Token: 0x040005AB RID: 1451
		public const int WM_GETHOTKEY = 51;

		// Token: 0x040005AC RID: 1452
		public const int WM_QUERYDRAGICON = 55;

		// Token: 0x040005AD RID: 1453
		public const int WM_COMPAREITEM = 57;

		// Token: 0x040005AE RID: 1454
		public const int WM_GETOBJECT = 61;

		// Token: 0x040005AF RID: 1455
		public const int WM_COMPACTING = 65;

		// Token: 0x040005B0 RID: 1456
		public const int WM_COMMNOTIFY = 68;

		// Token: 0x040005B1 RID: 1457
		public const int WM_WINDOWPOSCHANGING = 70;

		// Token: 0x040005B2 RID: 1458
		public const int WM_WINDOWPOSCHANGED = 71;

		// Token: 0x040005B3 RID: 1459
		public const int WM_POWER = 72;

		// Token: 0x040005B4 RID: 1460
		public const int WM_COPYDATA = 74;

		// Token: 0x040005B5 RID: 1461
		public const int WM_CANCELJOURNAL = 75;

		// Token: 0x040005B6 RID: 1462
		public const int WM_NOTIFY = 78;

		// Token: 0x040005B7 RID: 1463
		public const int WM_INPUTLANGCHANGEREQUEST = 80;

		// Token: 0x040005B8 RID: 1464
		public const int WM_INPUTLANGCHANGE = 81;

		// Token: 0x040005B9 RID: 1465
		public const int WM_TCARD = 82;

		// Token: 0x040005BA RID: 1466
		public const int WM_HELP = 83;

		// Token: 0x040005BB RID: 1467
		public const int WM_USERCHANGED = 84;

		// Token: 0x040005BC RID: 1468
		public const int WM_NOTIFYFORMAT = 85;

		// Token: 0x040005BD RID: 1469
		public const int WM_CONTEXTMENU = 123;

		// Token: 0x040005BE RID: 1470
		public const int WM_STYLECHANGING = 124;

		// Token: 0x040005BF RID: 1471
		public const int WM_STYLECHANGED = 125;

		// Token: 0x040005C0 RID: 1472
		public const int WM_DISPLAYCHANGE = 126;

		// Token: 0x040005C1 RID: 1473
		public const int WM_GETICON = 127;

		// Token: 0x040005C2 RID: 1474
		public const int WM_SETICON = 128;

		// Token: 0x040005C3 RID: 1475
		public const int WM_NCCREATE = 129;

		// Token: 0x040005C4 RID: 1476
		public const int WM_NCDESTROY = 130;

		// Token: 0x040005C5 RID: 1477
		public const int WM_NCCALCSIZE = 131;

		// Token: 0x040005C6 RID: 1478
		public const int WM_NCHITTEST = 132;

		// Token: 0x040005C7 RID: 1479
		public const int WM_NCPAINT = 133;

		// Token: 0x040005C8 RID: 1480
		public const int WM_NCACTIVATE = 134;

		// Token: 0x040005C9 RID: 1481
		public const int WM_GETDLGCODE = 135;

		// Token: 0x040005CA RID: 1482
		public const int WM_NCMOUSEMOVE = 160;

		// Token: 0x040005CB RID: 1483
		public const int WM_NCLBUTTONDOWN = 161;

		// Token: 0x040005CC RID: 1484
		public const int WM_NCLBUTTONUP = 162;

		// Token: 0x040005CD RID: 1485
		public const int WM_NCLBUTTONDBLCLK = 163;

		// Token: 0x040005CE RID: 1486
		public const int WM_NCRBUTTONDOWN = 164;

		// Token: 0x040005CF RID: 1487
		public const int WM_NCRBUTTONUP = 165;

		// Token: 0x040005D0 RID: 1488
		public const int WM_NCRBUTTONDBLCLK = 166;

		// Token: 0x040005D1 RID: 1489
		public const int WM_NCMBUTTONDOWN = 167;

		// Token: 0x040005D2 RID: 1490
		public const int WM_NCMBUTTONUP = 168;

		// Token: 0x040005D3 RID: 1491
		public const int WM_NCMBUTTONDBLCLK = 169;

		// Token: 0x040005D4 RID: 1492
		public const int WM_NCXBUTTONDOWN = 171;

		// Token: 0x040005D5 RID: 1493
		public const int WM_NCXBUTTONUP = 172;

		// Token: 0x040005D6 RID: 1494
		public const int WM_NCXBUTTONDBLCLK = 173;

		// Token: 0x040005D7 RID: 1495
		public const int WM_KEYFIRST = 256;

		// Token: 0x040005D8 RID: 1496
		public const int WM_KEYDOWN = 256;

		// Token: 0x040005D9 RID: 1497
		public const int WM_KEYUP = 257;

		// Token: 0x040005DA RID: 1498
		public const int WM_CHAR = 258;

		// Token: 0x040005DB RID: 1499
		public const int WM_DEADCHAR = 259;

		// Token: 0x040005DC RID: 1500
		public const int WM_CTLCOLOR = 25;

		// Token: 0x040005DD RID: 1501
		public const int WM_SYSKEYDOWN = 260;

		// Token: 0x040005DE RID: 1502
		public const int WM_SYSKEYUP = 261;

		// Token: 0x040005DF RID: 1503
		public const int WM_SYSCHAR = 262;

		// Token: 0x040005E0 RID: 1504
		public const int WM_SYSDEADCHAR = 263;

		// Token: 0x040005E1 RID: 1505
		public const int WM_KEYLAST = 264;

		// Token: 0x040005E2 RID: 1506
		public const int WM_IME_STARTCOMPOSITION = 269;

		// Token: 0x040005E3 RID: 1507
		public const int WM_IME_ENDCOMPOSITION = 270;

		// Token: 0x040005E4 RID: 1508
		public const int WM_IME_COMPOSITION = 271;

		// Token: 0x040005E5 RID: 1509
		public const int WM_IME_KEYLAST = 271;

		// Token: 0x040005E6 RID: 1510
		public const int WM_INITDIALOG = 272;

		// Token: 0x040005E7 RID: 1511
		public const int WM_COMMAND = 273;

		// Token: 0x040005E8 RID: 1512
		public const int WM_SYSCOMMAND = 274;

		// Token: 0x040005E9 RID: 1513
		public const int WM_TIMER = 275;

		// Token: 0x040005EA RID: 1514
		public const int WM_HSCROLL = 276;

		// Token: 0x040005EB RID: 1515
		public const int WM_VSCROLL = 277;

		// Token: 0x040005EC RID: 1516
		public const int WM_INITMENU = 278;

		// Token: 0x040005ED RID: 1517
		public const int WM_INITMENUPOPUP = 279;

		// Token: 0x040005EE RID: 1518
		public const int WM_MENUSELECT = 287;

		// Token: 0x040005EF RID: 1519
		public const int WM_MENUCHAR = 288;

		// Token: 0x040005F0 RID: 1520
		public const int WM_ENTERIDLE = 289;

		// Token: 0x040005F1 RID: 1521
		public const int WM_CHANGEUISTATE = 295;

		// Token: 0x040005F2 RID: 1522
		public const int WM_UPDATEUISTATE = 296;

		// Token: 0x040005F3 RID: 1523
		public const int WM_QUERYUISTATE = 297;

		// Token: 0x040005F4 RID: 1524
		public const int WM_CTLCOLORMSGBOX = 306;

		// Token: 0x040005F5 RID: 1525
		public const int WM_CTLCOLOREDIT = 307;

		// Token: 0x040005F6 RID: 1526
		public const int WM_CTLCOLORLISTBOX = 308;

		// Token: 0x040005F7 RID: 1527
		public const int WM_CTLCOLORBTN = 309;

		// Token: 0x040005F8 RID: 1528
		public const int WM_CTLCOLORDLG = 310;

		// Token: 0x040005F9 RID: 1529
		public const int WM_CTLCOLORSCROLLBAR = 311;

		// Token: 0x040005FA RID: 1530
		public const int WM_CTLCOLORSTATIC = 312;

		// Token: 0x040005FB RID: 1531
		public const int WM_MOUSEFIRST = 512;

		// Token: 0x040005FC RID: 1532
		public const int WM_MOUSEMOVE = 512;

		// Token: 0x040005FD RID: 1533
		public const int WM_LBUTTONDOWN = 513;

		// Token: 0x040005FE RID: 1534
		public const int WM_LBUTTONUP = 514;

		// Token: 0x040005FF RID: 1535
		public const int WM_LBUTTONDBLCLK = 515;

		// Token: 0x04000600 RID: 1536
		public const int WM_RBUTTONDOWN = 516;

		// Token: 0x04000601 RID: 1537
		public const int WM_RBUTTONUP = 517;

		// Token: 0x04000602 RID: 1538
		public const int WM_RBUTTONDBLCLK = 518;

		// Token: 0x04000603 RID: 1539
		public const int WM_MBUTTONDOWN = 519;

		// Token: 0x04000604 RID: 1540
		public const int WM_MBUTTONUP = 520;

		// Token: 0x04000605 RID: 1541
		public const int WM_MBUTTONDBLCLK = 521;

		// Token: 0x04000606 RID: 1542
		public const int WM_XBUTTONDOWN = 523;

		// Token: 0x04000607 RID: 1543
		public const int WM_XBUTTONUP = 524;

		// Token: 0x04000608 RID: 1544
		public const int WM_XBUTTONDBLCLK = 525;

		// Token: 0x04000609 RID: 1545
		public const int WM_MOUSEWHEEL = 522;

		// Token: 0x0400060A RID: 1546
		public const int WM_MOUSELAST = 522;

		// Token: 0x0400060B RID: 1547
		public const int WHEEL_DELTA = 120;

		// Token: 0x0400060C RID: 1548
		public const int WM_PARENTNOTIFY = 528;

		// Token: 0x0400060D RID: 1549
		public const int WM_ENTERMENULOOP = 529;

		// Token: 0x0400060E RID: 1550
		public const int WM_EXITMENULOOP = 530;

		// Token: 0x0400060F RID: 1551
		public const int WM_NEXTMENU = 531;

		// Token: 0x04000610 RID: 1552
		public const int WM_SIZING = 532;

		// Token: 0x04000611 RID: 1553
		public const int WM_CAPTURECHANGED = 533;

		// Token: 0x04000612 RID: 1554
		public const int WM_MOVING = 534;

		// Token: 0x04000613 RID: 1555
		public const int WM_POWERBROADCAST = 536;

		// Token: 0x04000614 RID: 1556
		public const int WM_DEVICECHANGE = 537;

		// Token: 0x04000615 RID: 1557
		public const int WM_IME_SETCONTEXT = 641;

		// Token: 0x04000616 RID: 1558
		public const int WM_IME_NOTIFY = 642;

		// Token: 0x04000617 RID: 1559
		public const int WM_IME_CONTROL = 643;

		// Token: 0x04000618 RID: 1560
		public const int WM_IME_COMPOSITIONFULL = 644;

		// Token: 0x04000619 RID: 1561
		public const int WM_IME_SELECT = 645;

		// Token: 0x0400061A RID: 1562
		public const int WM_IME_CHAR = 646;

		// Token: 0x0400061B RID: 1563
		public const int WM_IME_KEYDOWN = 656;

		// Token: 0x0400061C RID: 1564
		public const int WM_IME_KEYUP = 657;

		// Token: 0x0400061D RID: 1565
		public const int WM_MDICREATE = 544;

		// Token: 0x0400061E RID: 1566
		public const int WM_MDIDESTROY = 545;

		// Token: 0x0400061F RID: 1567
		public const int WM_MDIACTIVATE = 546;

		// Token: 0x04000620 RID: 1568
		public const int WM_MDIRESTORE = 547;

		// Token: 0x04000621 RID: 1569
		public const int WM_MDINEXT = 548;

		// Token: 0x04000622 RID: 1570
		public const int WM_MDIMAXIMIZE = 549;

		// Token: 0x04000623 RID: 1571
		public const int WM_MDITILE = 550;

		// Token: 0x04000624 RID: 1572
		public const int WM_MDICASCADE = 551;

		// Token: 0x04000625 RID: 1573
		public const int WM_MDIICONARRANGE = 552;

		// Token: 0x04000626 RID: 1574
		public const int WM_MDIGETACTIVE = 553;

		// Token: 0x04000627 RID: 1575
		public const int WM_MDISETMENU = 560;

		// Token: 0x04000628 RID: 1576
		public const int WM_ENTERSIZEMOVE = 561;

		// Token: 0x04000629 RID: 1577
		public const int WM_EXITSIZEMOVE = 562;

		// Token: 0x0400062A RID: 1578
		public const int WM_DROPFILES = 563;

		// Token: 0x0400062B RID: 1579
		public const int WM_MDIREFRESHMENU = 564;

		// Token: 0x0400062C RID: 1580
		public const int WM_MOUSEHOVER = 673;

		// Token: 0x0400062D RID: 1581
		public const int WM_MOUSELEAVE = 675;

		// Token: 0x0400062E RID: 1582
		public const int WM_CUT = 768;

		// Token: 0x0400062F RID: 1583
		public const int WM_COPY = 769;

		// Token: 0x04000630 RID: 1584
		public const int WM_PASTE = 770;

		// Token: 0x04000631 RID: 1585
		public const int WM_CLEAR = 771;

		// Token: 0x04000632 RID: 1586
		public const int WM_UNDO = 772;

		// Token: 0x04000633 RID: 1587
		public const int WM_RENDERFORMAT = 773;

		// Token: 0x04000634 RID: 1588
		public const int WM_RENDERALLFORMATS = 774;

		// Token: 0x04000635 RID: 1589
		public const int WM_DESTROYCLIPBOARD = 775;

		// Token: 0x04000636 RID: 1590
		public const int WM_DRAWCLIPBOARD = 776;

		// Token: 0x04000637 RID: 1591
		public const int WM_PAINTCLIPBOARD = 777;

		// Token: 0x04000638 RID: 1592
		public const int WM_VSCROLLCLIPBOARD = 778;

		// Token: 0x04000639 RID: 1593
		public const int WM_SIZECLIPBOARD = 779;

		// Token: 0x0400063A RID: 1594
		public const int WM_ASKCBFORMATNAME = 780;

		// Token: 0x0400063B RID: 1595
		public const int WM_CHANGECBCHAIN = 781;

		// Token: 0x0400063C RID: 1596
		public const int WM_HSCROLLCLIPBOARD = 782;

		// Token: 0x0400063D RID: 1597
		public const int WM_QUERYNEWPALETTE = 783;

		// Token: 0x0400063E RID: 1598
		public const int WM_PALETTEISCHANGING = 784;

		// Token: 0x0400063F RID: 1599
		public const int WM_PALETTECHANGED = 785;

		// Token: 0x04000640 RID: 1600
		public const int WM_HOTKEY = 786;

		// Token: 0x04000641 RID: 1601
		public const int WM_PRINT = 791;

		// Token: 0x04000642 RID: 1602
		public const int WM_PRINTCLIENT = 792;

		// Token: 0x04000643 RID: 1603
		public const int WM_HANDHELDFIRST = 856;

		// Token: 0x04000644 RID: 1604
		public const int WM_HANDHELDLAST = 863;

		// Token: 0x04000645 RID: 1605
		public const int WM_AFXFIRST = 864;

		// Token: 0x04000646 RID: 1606
		public const int WM_AFXLAST = 895;

		// Token: 0x04000647 RID: 1607
		public const int WM_PENWINFIRST = 896;

		// Token: 0x04000648 RID: 1608
		public const int WM_PENWINLAST = 911;

		// Token: 0x04000649 RID: 1609
		public const int WM_APP = 32768;

		// Token: 0x0400064A RID: 1610
		public const int WM_USER = 1024;

		// Token: 0x0400064B RID: 1611
		public const int WM_REFLECT = 8192;

		// Token: 0x0400064C RID: 1612
		public const int WS_OVERLAPPED = 0;

		// Token: 0x0400064D RID: 1613
		public const int WS_POPUP = -2147483648;

		// Token: 0x0400064E RID: 1614
		public const int WS_CHILD = 1073741824;

		// Token: 0x0400064F RID: 1615
		public const int WS_MINIMIZE = 536870912;

		// Token: 0x04000650 RID: 1616
		public const int WS_VISIBLE = 268435456;

		// Token: 0x04000651 RID: 1617
		public const int WS_DISABLED = 134217728;

		// Token: 0x04000652 RID: 1618
		public const int WS_CLIPSIBLINGS = 67108864;

		// Token: 0x04000653 RID: 1619
		public const int WS_CLIPCHILDREN = 33554432;

		// Token: 0x04000654 RID: 1620
		public const int WS_MAXIMIZE = 16777216;

		// Token: 0x04000655 RID: 1621
		public const int WS_CAPTION = 12582912;

		// Token: 0x04000656 RID: 1622
		public const int WS_BORDER = 8388608;

		// Token: 0x04000657 RID: 1623
		public const int WS_DLGFRAME = 4194304;

		// Token: 0x04000658 RID: 1624
		public const int WS_VSCROLL = 2097152;

		// Token: 0x04000659 RID: 1625
		public const int WS_HSCROLL = 1048576;

		// Token: 0x0400065A RID: 1626
		public const int WS_SYSMENU = 524288;

		// Token: 0x0400065B RID: 1627
		public const int WS_THICKFRAME = 262144;

		// Token: 0x0400065C RID: 1628
		public const int WS_TABSTOP = 65536;

		// Token: 0x0400065D RID: 1629
		public const int WS_MINIMIZEBOX = 131072;

		// Token: 0x0400065E RID: 1630
		public const int WS_MAXIMIZEBOX = 65536;

		// Token: 0x0400065F RID: 1631
		public const int WS_EX_DLGMODALFRAME = 1;

		// Token: 0x04000660 RID: 1632
		public const int WS_EX_MDICHILD = 64;

		// Token: 0x04000661 RID: 1633
		public const int WS_EX_TOOLWINDOW = 128;

		// Token: 0x04000662 RID: 1634
		public const int WS_EX_CLIENTEDGE = 512;

		// Token: 0x04000663 RID: 1635
		public const int WS_EX_CONTEXTHELP = 1024;

		// Token: 0x04000664 RID: 1636
		public const int WS_EX_RIGHT = 4096;

		// Token: 0x04000665 RID: 1637
		public const int WS_EX_LEFT = 0;

		// Token: 0x04000666 RID: 1638
		public const int WS_EX_RTLREADING = 8192;

		// Token: 0x04000667 RID: 1639
		public const int WS_EX_LEFTSCROLLBAR = 16384;

		// Token: 0x04000668 RID: 1640
		public const int WS_EX_CONTROLPARENT = 65536;

		// Token: 0x04000669 RID: 1641
		public const int WS_EX_STATICEDGE = 131072;

		// Token: 0x0400066A RID: 1642
		public const int WS_EX_APPWINDOW = 262144;

		// Token: 0x0400066B RID: 1643
		public const int WS_EX_LAYERED = 524288;

		// Token: 0x0400066C RID: 1644
		public const int WS_EX_TOPMOST = 8;

		// Token: 0x0400066D RID: 1645
		public const int WPF_SETMINPOSITION = 1;

		// Token: 0x0400066E RID: 1646
		public const int WM_CHOOSEFONT_GETLOGFONT = 1025;

		// Token: 0x0400066F RID: 1647
		public const int XBUTTON1 = 1;

		// Token: 0x04000670 RID: 1648
		public const int XBUTTON2 = 2;

		// Token: 0x04000671 RID: 1649
		public const string TOOLTIPS_CLASS = "tooltips_class32";

		// Token: 0x04000672 RID: 1650
		public const string WC_DATETIMEPICK = "SysDateTimePick32";

		// Token: 0x04000673 RID: 1651
		public const string WC_LISTVIEW = "SysListView32";

		// Token: 0x04000674 RID: 1652
		public const string WC_MONTHCAL = "SysMonthCal32";

		// Token: 0x04000675 RID: 1653
		public const string WC_PROGRESS = "msctls_progress32";

		// Token: 0x04000676 RID: 1654
		public const string WC_STATUSBAR = "msctls_statusbar32";

		// Token: 0x04000677 RID: 1655
		public const string WC_TOOLBAR = "ToolbarWindow32";

		// Token: 0x04000678 RID: 1656
		public const string WC_TRACKBAR = "msctls_trackbar32";

		// Token: 0x04000679 RID: 1657
		public const string WC_TREEVIEW = "SysTreeView32";

		// Token: 0x0400067A RID: 1658
		public const string WC_TABCONTROL = "SysTabControl32";

		// Token: 0x0400067B RID: 1659
		public const string MSH_MOUSEWHEEL = "MSWHEEL_ROLLMSG";

		// Token: 0x0400067C RID: 1660
		public const string MSH_SCROLL_LINES = "MSH_SCROLL_LINES_MSG";

		// Token: 0x0400067D RID: 1661
		public const string MOUSEZ_CLASSNAME = "MouseZ";

		// Token: 0x0400067E RID: 1662
		public const string MOUSEZ_TITLE = "Magellan MSWHEEL";

		// Token: 0x0400067F RID: 1663
		public const int CHILDID_SELF = 0;

		// Token: 0x04000680 RID: 1664
		public const int OBJID_CLIENT = -4;

		// Token: 0x04000681 RID: 1665
		public const string uuid_IAccessible = "{618736E0-3C3D-11CF-810C-00AA00389B71}";

		// Token: 0x04000682 RID: 1666
		public const string uuid_IEnumVariant = "{00020404-0000-0000-C000-000000000046}";

		// Token: 0x04000683 RID: 1667
		public static IntPtr InvalidIntPtr = (IntPtr)(-1);

		// Token: 0x04000684 RID: 1668
		public static readonly int LOCALE_USER_DEFAULT = NativeMethodsWindows.MAKELCID(NativeMethodsWindows.LANG_USER_DEFAULT);

		// Token: 0x04000685 RID: 1669
		public static readonly int LANG_USER_DEFAULT = NativeMethodsWindows.MAKELANGID(0, 1);

		// Token: 0x04000686 RID: 1670
		private static int wmMouseEnterMessage = -1;

		// Token: 0x04000687 RID: 1671
		public static readonly int CBEM_GETITEM;

		// Token: 0x04000688 RID: 1672
		public static readonly int CBEM_SETITEM;

		// Token: 0x04000689 RID: 1673
		public static readonly int CBEN_ENDEDIT;

		// Token: 0x0400068A RID: 1674
		public static readonly int CBEM_INSERTITEM;

		// Token: 0x0400068B RID: 1675
		public static readonly int LVM_GETITEMTEXT;

		// Token: 0x0400068C RID: 1676
		public static readonly int LVM_SETITEMTEXT;

		// Token: 0x0400068D RID: 1677
		public static readonly int ACM_OPEN;

		// Token: 0x0400068E RID: 1678
		public static readonly int DTM_SETFORMAT;

		// Token: 0x0400068F RID: 1679
		public static readonly int DTN_USERSTRING;

		// Token: 0x04000690 RID: 1680
		public static readonly int DTN_WMKEYDOWN;

		// Token: 0x04000691 RID: 1681
		public static readonly int DTN_FORMAT;

		// Token: 0x04000692 RID: 1682
		public static readonly int DTN_FORMATQUERY;

		// Token: 0x04000693 RID: 1683
		public static readonly int EMR_POLYTEXTOUT;

		// Token: 0x04000694 RID: 1684
		public static readonly int HDM_INSERTITEM;

		// Token: 0x04000695 RID: 1685
		public static readonly int HDM_GETITEM;

		// Token: 0x04000696 RID: 1686
		public static readonly int HDM_SETITEM;

		// Token: 0x04000697 RID: 1687
		public static readonly int HDN_ITEMCHANGING;

		// Token: 0x04000698 RID: 1688
		public static readonly int HDN_ITEMCHANGED;

		// Token: 0x04000699 RID: 1689
		public static readonly int HDN_ITEMCLICK;

		// Token: 0x0400069A RID: 1690
		public static readonly int HDN_ITEMDBLCLICK;

		// Token: 0x0400069B RID: 1691
		public static readonly int HDN_DIVIDERDBLCLICK;

		// Token: 0x0400069C RID: 1692
		public static readonly int HDN_BEGINTRACK;

		// Token: 0x0400069D RID: 1693
		public static readonly int HDN_ENDTRACK;

		// Token: 0x0400069E RID: 1694
		public static readonly int HDN_TRACK;

		// Token: 0x0400069F RID: 1695
		public static readonly int HDN_GETDISPINFO;

		// Token: 0x040006A0 RID: 1696
		public static readonly int LVM_GETITEM;

		// Token: 0x040006A1 RID: 1697
		public static readonly int LVM_SETITEM;

		// Token: 0x040006A2 RID: 1698
		public static readonly int LVM_INSERTITEM;

		// Token: 0x040006A3 RID: 1699
		public static readonly int LVM_FINDITEM;

		// Token: 0x040006A4 RID: 1700
		public static readonly int LVM_GETSTRINGWIDTH;

		// Token: 0x040006A5 RID: 1701
		public static readonly int LVM_EDITLABEL;

		// Token: 0x040006A6 RID: 1702
		public static readonly int LVM_GETCOLUMN;

		// Token: 0x040006A7 RID: 1703
		public static readonly int LVM_SETCOLUMN;

		// Token: 0x040006A8 RID: 1704
		public static readonly int LVM_GETISEARCHSTRING;

		// Token: 0x040006A9 RID: 1705
		public static readonly int LVM_INSERTCOLUMN;

		// Token: 0x040006AA RID: 1706
		public static readonly int LVN_BEGINLABELEDIT;

		// Token: 0x040006AB RID: 1707
		public static readonly int LVN_ENDLABELEDIT;

		// Token: 0x040006AC RID: 1708
		public static readonly int LVN_ODFINDITEM;

		// Token: 0x040006AD RID: 1709
		public static readonly int LVN_GETDISPINFO;

		// Token: 0x040006AE RID: 1710
		public static readonly int LVN_SETDISPINFO;

		// Token: 0x040006AF RID: 1711
		public static readonly int PSM_SETTITLE;

		// Token: 0x040006B0 RID: 1712
		public static readonly int PSM_SETFINISHTEXT;

		// Token: 0x040006B1 RID: 1713
		public static readonly int RB_INSERTBAND;

		// Token: 0x040006B2 RID: 1714
		public static readonly int SB_SETTEXT;

		// Token: 0x040006B3 RID: 1715
		public static readonly int SB_GETTEXT;

		// Token: 0x040006B4 RID: 1716
		public static readonly int SB_GETTEXTLENGTH;

		// Token: 0x040006B5 RID: 1717
		public static readonly int SB_SETTIPTEXT;

		// Token: 0x040006B6 RID: 1718
		public static readonly int SB_GETTIPTEXT;

		// Token: 0x040006B7 RID: 1719
		public static readonly int TB_SAVERESTORE;

		// Token: 0x040006B8 RID: 1720
		public static readonly int TB_ADDSTRING;

		// Token: 0x040006B9 RID: 1721
		public static readonly int TB_GETBUTTONTEXT;

		// Token: 0x040006BA RID: 1722
		public static readonly int TB_MAPACCELERATOR;

		// Token: 0x040006BB RID: 1723
		public static readonly int TB_GETBUTTONINFO;

		// Token: 0x040006BC RID: 1724
		public static readonly int TB_SETBUTTONINFO;

		// Token: 0x040006BD RID: 1725
		public static readonly int TB_INSERTBUTTON;

		// Token: 0x040006BE RID: 1726
		public static readonly int TB_ADDBUTTONS;

		// Token: 0x040006BF RID: 1727
		public static readonly int TBN_GETBUTTONINFO;

		// Token: 0x040006C0 RID: 1728
		public static readonly int TBN_GETINFOTIP;

		// Token: 0x040006C1 RID: 1729
		public static readonly int TBN_GETDISPINFO;

		// Token: 0x040006C2 RID: 1730
		public static readonly int TTM_ADDTOOL;

		// Token: 0x040006C3 RID: 1731
		public static readonly int TTM_SETTITLE;

		// Token: 0x040006C4 RID: 1732
		public static readonly int TTM_DELTOOL;

		// Token: 0x040006C5 RID: 1733
		public static readonly int TTM_NEWTOOLRECT;

		// Token: 0x040006C6 RID: 1734
		public static readonly int TTM_GETTOOLINFO;

		// Token: 0x040006C7 RID: 1735
		public static readonly int TTM_SETTOOLINFO;

		// Token: 0x040006C8 RID: 1736
		public static readonly int TTM_HITTEST;

		// Token: 0x040006C9 RID: 1737
		public static readonly int TTM_GETTEXT;

		// Token: 0x040006CA RID: 1738
		public static readonly int TTM_UPDATETIPTEXT;

		// Token: 0x040006CB RID: 1739
		public static readonly int TTM_ENUMTOOLS;

		// Token: 0x040006CC RID: 1740
		public static readonly int TTM_GETCURRENTTOOL;

		// Token: 0x040006CD RID: 1741
		public static readonly int TTN_GETDISPINFO;

		// Token: 0x040006CE RID: 1742
		public static readonly int TTN_NEEDTEXT;

		// Token: 0x040006CF RID: 1743
		public static readonly int TVM_INSERTITEM;

		// Token: 0x040006D0 RID: 1744
		public static readonly int TVM_GETITEM;

		// Token: 0x040006D1 RID: 1745
		public static readonly int TVM_SETITEM;

		// Token: 0x040006D2 RID: 1746
		public static readonly int TVM_EDITLABEL;

		// Token: 0x040006D3 RID: 1747
		public static readonly int TVM_GETISEARCHSTRING;

		// Token: 0x040006D4 RID: 1748
		public static readonly int TVN_SELCHANGING;

		// Token: 0x040006D5 RID: 1749
		public static readonly int TVN_SELCHANGED;

		// Token: 0x040006D6 RID: 1750
		public static readonly int TVN_GETDISPINFO;

		// Token: 0x040006D7 RID: 1751
		public static readonly int TVN_SETDISPINFO;

		// Token: 0x040006D8 RID: 1752
		public static readonly int TVN_ITEMEXPANDING;

		// Token: 0x040006D9 RID: 1753
		public static readonly int TVN_ITEMEXPANDED;

		// Token: 0x040006DA RID: 1754
		public static readonly int TVN_BEGINDRAG;

		// Token: 0x040006DB RID: 1755
		public static readonly int TVN_BEGINRDRAG;

		// Token: 0x040006DC RID: 1756
		public static readonly int TVN_BEGINLABELEDIT;

		// Token: 0x040006DD RID: 1757
		public static readonly int TVN_ENDLABELEDIT;

		// Token: 0x040006DE RID: 1758
		public static readonly int TCM_GETITEM;

		// Token: 0x040006DF RID: 1759
		public static readonly int TCM_SETITEM;

		// Token: 0x040006E0 RID: 1760
		public static readonly int TCM_INSERTITEM;

		// Token: 0x040006E1 RID: 1761
		public static readonly int HH_FTS_DEFAULT_PROXIMITY = -1;

		// Token: 0x0200001A RID: 26
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class FONTDESC
		{
			// Token: 0x040006E2 RID: 1762
			public int cbSizeOfStruct = Marshal.SizeOf(typeof(NativeMethodsWindows.FONTDESC));

			// Token: 0x040006E3 RID: 1763
			public string lpstrName;

			// Token: 0x040006E4 RID: 1764
			public long cySize;

			// Token: 0x040006E5 RID: 1765
			public short sWeight;

			// Token: 0x040006E6 RID: 1766
			public short sCharset;

			// Token: 0x040006E7 RID: 1767
			public bool fItalic;

			// Token: 0x040006E8 RID: 1768
			public bool fUnderline;

			// Token: 0x040006E9 RID: 1769
			public bool fStrikethrough;
		}

		// Token: 0x0200001B RID: 27
		[StructLayout(LayoutKind.Sequential)]
		public class PICTDESCbmp
		{
			// Token: 0x06000102 RID: 258 RVA: 0x00006FD0 File Offset: 0x00005FD0
			public PICTDESCbmp(Bitmap bitmap)
			{
				this.hbitmap = bitmap.GetHbitmap();
			}

			// Token: 0x040006EA RID: 1770
			internal int cbSizeOfStruct = Marshal.SizeOf(typeof(NativeMethodsWindows.PICTDESCbmp));

			// Token: 0x040006EB RID: 1771
			internal int picType = 1;

			// Token: 0x040006EC RID: 1772
			internal IntPtr hbitmap = IntPtr.Zero;

			// Token: 0x040006ED RID: 1773
			internal IntPtr hpalette = IntPtr.Zero;

			// Token: 0x040006EE RID: 1774
			internal int unused = 0;
		}

		// Token: 0x0200001C RID: 28
		[StructLayout(LayoutKind.Sequential)]
		public class PICTDESCicon
		{
			// Token: 0x06000103 RID: 259 RVA: 0x0000702C File Offset: 0x0000602C
			public PICTDESCicon(Icon icon)
			{
				this.hicon = SafeNativeMethods.CopyImage(icon.Handle, 1, icon.Size.Width, icon.Size.Height, 0);
			}

			// Token: 0x040006EF RID: 1775
			internal int cbSizeOfStruct = Marshal.SizeOf(typeof(NativeMethodsWindows.PICTDESCicon));

			// Token: 0x040006F0 RID: 1776
			internal int picType = 3;

			// Token: 0x040006F1 RID: 1777
			internal IntPtr hicon = IntPtr.Zero;

			// Token: 0x040006F2 RID: 1778
			internal int unused1 = 0;

			// Token: 0x040006F3 RID: 1779
			internal int unused2 = 0;
		}

		// Token: 0x0200001D RID: 29
		[StructLayout(LayoutKind.Sequential)]
		public class PICTDESCemf
		{
			// Token: 0x06000104 RID: 260 RVA: 0x000070A8 File Offset: 0x000060A8
			public PICTDESCemf(Metafile metafile)
			{
				if (metafile == null)
				{
				}
			}

			// Token: 0x040006F4 RID: 1780
			internal int cbSizeOfStruct = Marshal.SizeOf(typeof(NativeMethodsWindows.PICTDESCemf));

			// Token: 0x040006F5 RID: 1781
			internal int picType = 4;

			// Token: 0x040006F6 RID: 1782
			internal IntPtr hemf = IntPtr.Zero;

			// Token: 0x040006F7 RID: 1783
			internal int unused1 = 0;

			// Token: 0x040006F8 RID: 1784
			internal int unused2 = 0;
		}

		// Token: 0x0200001E RID: 30
		[StructLayout(LayoutKind.Sequential)]
		public class USEROBJECTFLAGS
		{
			// Token: 0x040006F9 RID: 1785
			public int fInherit = 0;

			// Token: 0x040006FA RID: 1786
			public int fReserved = 0;

			// Token: 0x040006FB RID: 1787
			public int dwFlags = 0;
		}

		// Token: 0x0200001F RID: 31
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		internal class SYSTEMTIMEARRAY
		{
			// Token: 0x040006FC RID: 1788
			public short wYear1;

			// Token: 0x040006FD RID: 1789
			public short wMonth1;

			// Token: 0x040006FE RID: 1790
			public short wDayOfWeek1;

			// Token: 0x040006FF RID: 1791
			public short wDay1;

			// Token: 0x04000700 RID: 1792
			public short wHour1;

			// Token: 0x04000701 RID: 1793
			public short wMinute1;

			// Token: 0x04000702 RID: 1794
			public short wSecond1;

			// Token: 0x04000703 RID: 1795
			public short wMilliseconds1;

			// Token: 0x04000704 RID: 1796
			public short wYear2;

			// Token: 0x04000705 RID: 1797
			public short wMonth2;

			// Token: 0x04000706 RID: 1798
			public short wDayOfWeek2;

			// Token: 0x04000707 RID: 1799
			public short wDay2;

			// Token: 0x04000708 RID: 1800
			public short wHour2;

			// Token: 0x04000709 RID: 1801
			public short wMinute2;

			// Token: 0x0400070A RID: 1802
			public short wSecond2;

			// Token: 0x0400070B RID: 1803
			public short wMilliseconds2;
		}

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x06000108 RID: 264
		public delegate bool EnumChildrenCallback(IntPtr hwnd, IntPtr lParam);

		// Token: 0x02000021 RID: 33
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class HH_AKLINK
		{
			// Token: 0x0400070C RID: 1804
			internal int cbStruct = Marshal.SizeOf(typeof(NativeMethodsWindows.HH_AKLINK));

			// Token: 0x0400070D RID: 1805
			internal bool fReserved;

			// Token: 0x0400070E RID: 1806
			internal string pszKeywords;

			// Token: 0x0400070F RID: 1807
			internal string pszUrl;

			// Token: 0x04000710 RID: 1808
			internal string pszMsgText;

			// Token: 0x04000711 RID: 1809
			internal string pszMsgTitle;

			// Token: 0x04000712 RID: 1810
			internal string pszWindow;

			// Token: 0x04000713 RID: 1811
			internal bool fIndexOnFail;
		}

		// Token: 0x02000022 RID: 34
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class HH_POPUP
		{
			// Token: 0x04000714 RID: 1812
			internal int cbStruct = Marshal.SizeOf(typeof(NativeMethodsWindows.HH_POPUP));

			// Token: 0x04000715 RID: 1813
			internal IntPtr hinst = IntPtr.Zero;

			// Token: 0x04000716 RID: 1814
			internal int idString = 0;

			// Token: 0x04000717 RID: 1815
			internal string pszText;

			// Token: 0x04000718 RID: 1816
			internal NativeMethodsWindows.POINT pt;

			// Token: 0x04000719 RID: 1817
			internal int clrForeground = -1;

			// Token: 0x0400071A RID: 1818
			internal int clrBackground = -1;

			// Token: 0x0400071B RID: 1819
			internal NativeMethodsWindows.RECT rcMargins = NativeMethodsWindows.RECT.FromXYWH(-1, -1, -1, -1);

			// Token: 0x0400071C RID: 1820
			internal string pszFont = null;
		}

		// Token: 0x02000023 RID: 35
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class HH_FTS_QUERY
		{
			// Token: 0x0400071D RID: 1821
			internal int cbStruct = Marshal.SizeOf(typeof(NativeMethodsWindows.HH_FTS_QUERY));

			// Token: 0x0400071E RID: 1822
			internal bool fUniCodeStrings;

			// Token: 0x0400071F RID: 1823
			internal string pszSearchQuery;

			// Token: 0x04000720 RID: 1824
			internal int iProximity = NativeMethodsWindows.HH_FTS_DEFAULT_PROXIMITY;

			// Token: 0x04000721 RID: 1825
			internal bool fStemmedSearch;

			// Token: 0x04000722 RID: 1826
			internal bool fTitleOnly;

			// Token: 0x04000723 RID: 1827
			internal bool fExecute = true;

			// Token: 0x04000724 RID: 1828
			internal string pszWindow;
		}

		// Token: 0x02000024 RID: 36
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class MONITORINFOEX
		{
			// Token: 0x04000725 RID: 1829
			internal int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.MONITORINFOEX));

			// Token: 0x04000726 RID: 1830
			internal NativeMethodsWindows.RECT rcMonitor = default(NativeMethodsWindows.RECT);

			// Token: 0x04000727 RID: 1831
			internal NativeMethodsWindows.RECT rcWork = default(NativeMethodsWindows.RECT);

			// Token: 0x04000728 RID: 1832
			internal int dwFlags = 0;

			// Token: 0x04000729 RID: 1833
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			internal char[] szDevice = new char[32];
		}

		// Token: 0x02000025 RID: 37
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class MONITORINFO
		{
			// Token: 0x0400072A RID: 1834
			internal int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.MONITORINFO));

			// Token: 0x0400072B RID: 1835
			internal NativeMethodsWindows.RECT rcMonitor = default(NativeMethodsWindows.RECT);

			// Token: 0x0400072C RID: 1836
			internal NativeMethodsWindows.RECT rcWork = default(NativeMethodsWindows.RECT);

			// Token: 0x0400072D RID: 1837
			internal int dwFlags = 0;
		}

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x06000111 RID: 273
		public delegate bool EnumChildrenProc(IntPtr hwnd, IntPtr lParam);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x06000115 RID: 277
		public delegate int EditStreamCallback(IntPtr dwCookie, IntPtr buf, int cb, out int transferred);

		// Token: 0x02000028 RID: 40
		[StructLayout(LayoutKind.Sequential)]
		public class EDITSTREAM
		{
			// Token: 0x0400072E RID: 1838
			public int dwCookie = 0;

			// Token: 0x0400072F RID: 1839
			public int dwError = 0;

			// Token: 0x04000730 RID: 1840
			public NativeMethodsWindows.EditStreamCallback pfnCallback = null;
		}

		// Token: 0x02000029 RID: 41
		[Guid("0FF510A3-5FA5-49F1-8CCC-190D71083F3E")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IVsPerPropertyBrowsing
		{
			// Token: 0x06000119 RID: 281
			[PreserveSig]
			int HideProperty(int dispid, ref bool pfHide);

			// Token: 0x0600011A RID: 282
			[PreserveSig]
			int DisplayChildProperties(int dispid, ref bool pfDisplay);

			// Token: 0x0600011B RID: 283
			[PreserveSig]
			int GetLocalizedPropertyInfo(int dispid, int localeID, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] pbstrLocalizedName, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] pbstrLocalizeDescription);

			// Token: 0x0600011C RID: 284
			[PreserveSig]
			int HasDefaultValue(int dispid, ref bool fDefault);

			// Token: 0x0600011D RID: 285
			[PreserveSig]
			int IsPropertyReadOnly(int dispid, ref bool fReadOnly);

			// Token: 0x0600011E RID: 286
			[PreserveSig]
			int GetClassName([In] [Out] ref string pbstrClassName);

			// Token: 0x0600011F RID: 287
			[PreserveSig]
			int CanResetPropertyValue(int dispid, [In] [Out] ref bool pfCanReset);

			// Token: 0x06000120 RID: 288
			[PreserveSig]
			int ResetPropertyValue(int dispid);
		}

		// Token: 0x0200002A RID: 42
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("7494683C-37A0-11d2-A273-00C04F8EF4FF")]
		[ComImport]
		public interface IManagedPerPropertyBrowsing
		{
			// Token: 0x06000121 RID: 289
			[PreserveSig]
			int GetPropertyAttributes(int dispid, ref int pcAttributes, ref IntPtr pbstrAttrNames, ref IntPtr pvariantInitValues);
		}

		// Token: 0x0200002B RID: 43
		[Guid("33C0C1D8-33CF-11d3-BFF2-00C04F990235")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IProvidePropertyBuilder
		{
			// Token: 0x06000122 RID: 290
			[PreserveSig]
			int MapPropertyToBuilder(int dispid, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] int[] pdwCtlBldType, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] string[] pbstrGuidBldr, [MarshalAs(UnmanagedType.Bool)] [In] [Out] ref bool builderAvailable);

			// Token: 0x06000123 RID: 291
			[PreserveSig]
			int ExecuteBuilder(int dispid, [MarshalAs(UnmanagedType.BStr)] [In] string bstrGuidBldr, [MarshalAs(UnmanagedType.Interface)] [In] object pdispApp, IntPtr hwndBldrOwner, [MarshalAs(UnmanagedType.Struct)] [In] [Out] ref object pvarValue, [MarshalAs(UnmanagedType.Bool)] [In] [Out] ref bool actionCommitted);
		}

		// Token: 0x0200002C RID: 44
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public class INITCOMMONCONTROLSEX
		{
			// Token: 0x04000731 RID: 1841
			public int dwSize = 8;

			// Token: 0x04000732 RID: 1842
			public int dwICC;
		}

		// Token: 0x0200002D RID: 45
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public class IMAGELISTDRAWPARAMS
		{
			// Token: 0x04000733 RID: 1843
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.IMAGELISTDRAWPARAMS));

			// Token: 0x04000734 RID: 1844
			public IntPtr himl;

			// Token: 0x04000735 RID: 1845
			public int i;

			// Token: 0x04000736 RID: 1846
			public IntPtr hdcDst;

			// Token: 0x04000737 RID: 1847
			public int x;

			// Token: 0x04000738 RID: 1848
			public int y;

			// Token: 0x04000739 RID: 1849
			public int cx;

			// Token: 0x0400073A RID: 1850
			public int cy;

			// Token: 0x0400073B RID: 1851
			public int xBitmap;

			// Token: 0x0400073C RID: 1852
			public int yBitmap;

			// Token: 0x0400073D RID: 1853
			public int rgbBk;

			// Token: 0x0400073E RID: 1854
			public int rgbFg;

			// Token: 0x0400073F RID: 1855
			public int fStyle;

			// Token: 0x04000740 RID: 1856
			public int dwRop;
		}

		// Token: 0x0200002E RID: 46
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public class IMAGEINFO
		{
			// Token: 0x04000741 RID: 1857
			public IntPtr hbmImage;

			// Token: 0x04000742 RID: 1858
			public IntPtr hbmMask;

			// Token: 0x04000743 RID: 1859
			public int Unused1;

			// Token: 0x04000744 RID: 1860
			public int Unused2;

			// Token: 0x04000745 RID: 1861
			public int rcImage_left;

			// Token: 0x04000746 RID: 1862
			public int rcImage_top;

			// Token: 0x04000747 RID: 1863
			public int rcImage_right;

			// Token: 0x04000748 RID: 1864
			public int rcImage_bottom;
		}

		// Token: 0x0200002F RID: 47
		[StructLayout(LayoutKind.Sequential)]
		public class TRACKMOUSEEVENT
		{
			// Token: 0x04000749 RID: 1865
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.TRACKMOUSEEVENT));

			// Token: 0x0400074A RID: 1866
			public int dwFlags;

			// Token: 0x0400074B RID: 1867
			public IntPtr hwndTrack;

			// Token: 0x0400074C RID: 1868
			public int dwHoverTime;
		}

		// Token: 0x02000030 RID: 48
		[StructLayout(LayoutKind.Sequential)]
		public class POINT
		{
			// Token: 0x06000128 RID: 296 RVA: 0x000072D8 File Offset: 0x000062D8
			public POINT()
			{
			}

			// Token: 0x06000129 RID: 297 RVA: 0x000072E3 File Offset: 0x000062E3
			public POINT(int x, int y)
			{
				this.x = x;
				this.y = y;
			}

			// Token: 0x0400074D RID: 1869
			public int x;

			// Token: 0x0400074E RID: 1870
			public int y;
		}

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600012B RID: 299
		public delegate IntPtr WndProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x02000032 RID: 50
		public struct RECT
		{
			// Token: 0x0600012E RID: 302 RVA: 0x000072FC File Offset: 0x000062FC
			public RECT(int left, int top, int right, int bottom)
			{
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}

			// Token: 0x0600012F RID: 303 RVA: 0x0000731C File Offset: 0x0000631C
			public static NativeMethodsWindows.RECT FromXYWH(int x, int y, int width, int height)
			{
				return new NativeMethodsWindows.RECT(x, y, x + width, y + height);
			}

			// Token: 0x0400074F RID: 1871
			public int left;

			// Token: 0x04000750 RID: 1872
			public int top;

			// Token: 0x04000751 RID: 1873
			public int right;

			// Token: 0x04000752 RID: 1874
			public int bottom;
		}

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000131 RID: 305
		public delegate int ListViewCompareCallback(IntPtr lParam1, IntPtr lParam2, IntPtr lParamSort);

		// Token: 0x02000034 RID: 52
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class WNDCLASS
		{
			// Token: 0x04000753 RID: 1875
			public int style;

			// Token: 0x04000754 RID: 1876
			public IntPtr lpfnWndProc;

			// Token: 0x04000755 RID: 1877
			public int cbClsExtra;

			// Token: 0x04000756 RID: 1878
			public int cbWndExtra;

			// Token: 0x04000757 RID: 1879
			public IntPtr hInstance;

			// Token: 0x04000758 RID: 1880
			public IntPtr hIcon;

			// Token: 0x04000759 RID: 1881
			public IntPtr hCursor;

			// Token: 0x0400075A RID: 1882
			public IntPtr hbrBackground;

			// Token: 0x0400075B RID: 1883
			public string lpszMenuName;

			// Token: 0x0400075C RID: 1884
			public string lpszClassName;
		}

		// Token: 0x02000035 RID: 53
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class WNDCLASS_I
		{
			// Token: 0x0400075D RID: 1885
			public int style;

			// Token: 0x0400075E RID: 1886
			public IntPtr lpfnWndProc;

			// Token: 0x0400075F RID: 1887
			public int cbClsExtra;

			// Token: 0x04000760 RID: 1888
			public int cbWndExtra;

			// Token: 0x04000761 RID: 1889
			public IntPtr hInstance;

			// Token: 0x04000762 RID: 1890
			public IntPtr hIcon;

			// Token: 0x04000763 RID: 1891
			public IntPtr hCursor;

			// Token: 0x04000764 RID: 1892
			public IntPtr hbrBackground;

			// Token: 0x04000765 RID: 1893
			public IntPtr lpszMenuName;

			// Token: 0x04000766 RID: 1894
			public IntPtr lpszClassName;
		}

		// Token: 0x02000036 RID: 54
		[StructLayout(LayoutKind.Sequential)]
		public class NONCLIENTMETRICS
		{
			// Token: 0x04000767 RID: 1895
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.NONCLIENTMETRICS));

			// Token: 0x04000768 RID: 1896
			public int iBorderWidth;

			// Token: 0x04000769 RID: 1897
			public int iScrollWidth;

			// Token: 0x0400076A RID: 1898
			public int iScrollHeight;

			// Token: 0x0400076B RID: 1899
			public int iCaptionWidth;

			// Token: 0x0400076C RID: 1900
			public int iCaptionHeight;

			// Token: 0x0400076D RID: 1901
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethodsWindows.LOGFONT lfCaptionFont;

			// Token: 0x0400076E RID: 1902
			public int iSmCaptionWidth;

			// Token: 0x0400076F RID: 1903
			public int iSmCaptionHeight;

			// Token: 0x04000770 RID: 1904
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethodsWindows.LOGFONT lfSmCaptionFont;

			// Token: 0x04000771 RID: 1905
			public int iMenuWidth;

			// Token: 0x04000772 RID: 1906
			public int iMenuHeight;

			// Token: 0x04000773 RID: 1907
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethodsWindows.LOGFONT lfMenuFont;

			// Token: 0x04000774 RID: 1908
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethodsWindows.LOGFONT lfStatusFont;

			// Token: 0x04000775 RID: 1909
			[MarshalAs(UnmanagedType.Struct)]
			public NativeMethodsWindows.LOGFONT lfMessageFont;
		}

		// Token: 0x02000037 RID: 55
		public struct MSG
		{
			// Token: 0x04000776 RID: 1910
			public IntPtr hwnd;

			// Token: 0x04000777 RID: 1911
			public int message;

			// Token: 0x04000778 RID: 1912
			public IntPtr wParam;

			// Token: 0x04000779 RID: 1913
			public IntPtr lParam;

			// Token: 0x0400077A RID: 1914
			public int time;

			// Token: 0x0400077B RID: 1915
			public int pt_x;

			// Token: 0x0400077C RID: 1916
			public int pt_y;
		}

		// Token: 0x02000038 RID: 56
		public struct PAINTSTRUCT
		{
			// Token: 0x0400077D RID: 1917
			public IntPtr hdc;

			// Token: 0x0400077E RID: 1918
			public bool fErase;

			// Token: 0x0400077F RID: 1919
			public int rcPaint_left;

			// Token: 0x04000780 RID: 1920
			public int rcPaint_top;

			// Token: 0x04000781 RID: 1921
			public int rcPaint_right;

			// Token: 0x04000782 RID: 1922
			public int rcPaint_bottom;

			// Token: 0x04000783 RID: 1923
			public bool fRestore;

			// Token: 0x04000784 RID: 1924
			public bool fIncUpdate;

			// Token: 0x04000785 RID: 1925
			public int reserved1;

			// Token: 0x04000786 RID: 1926
			public int reserved2;

			// Token: 0x04000787 RID: 1927
			public int reserved3;

			// Token: 0x04000788 RID: 1928
			public int reserved4;

			// Token: 0x04000789 RID: 1929
			public int reserved5;

			// Token: 0x0400078A RID: 1930
			public int reserved6;

			// Token: 0x0400078B RID: 1931
			public int reserved7;

			// Token: 0x0400078C RID: 1932
			public int reserved8;
		}

		// Token: 0x02000039 RID: 57
		[StructLayout(LayoutKind.Sequential)]
		public class SCROLLINFO
		{
			// Token: 0x06000137 RID: 311 RVA: 0x00007369 File Offset: 0x00006369
			public SCROLLINFO()
			{
			}

			// Token: 0x06000138 RID: 312 RVA: 0x0000738C File Offset: 0x0000638C
			public SCROLLINFO(int mask, int min, int max, int page, int pos)
			{
				this.fMask = mask;
				this.nMin = min;
				this.nMax = max;
				this.nPage = page;
				this.nPos = pos;
			}

			// Token: 0x0400078D RID: 1933
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.SCROLLINFO));

			// Token: 0x0400078E RID: 1934
			public int fMask;

			// Token: 0x0400078F RID: 1935
			public int nMin;

			// Token: 0x04000790 RID: 1936
			public int nMax;

			// Token: 0x04000791 RID: 1937
			public int nPage;

			// Token: 0x04000792 RID: 1938
			public int nPos;

			// Token: 0x04000793 RID: 1939
			public int nTrackPos;
		}

		// Token: 0x0200003A RID: 58
		[StructLayout(LayoutKind.Sequential)]
		public class TPMPARAMS
		{
			// Token: 0x04000794 RID: 1940
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.TPMPARAMS));

			// Token: 0x04000795 RID: 1941
			public int rcExclude_left;

			// Token: 0x04000796 RID: 1942
			public int rcExclude_top;

			// Token: 0x04000797 RID: 1943
			public int rcExclude_right;

			// Token: 0x04000798 RID: 1944
			public int rcExclude_bottom;
		}

		// Token: 0x0200003B RID: 59
		[StructLayout(LayoutKind.Sequential)]
		public class SIZE
		{
			// Token: 0x0600013A RID: 314 RVA: 0x000073FA File Offset: 0x000063FA
			public SIZE()
			{
			}

			// Token: 0x0600013B RID: 315 RVA: 0x00007405 File Offset: 0x00006405
			public SIZE(int cx, int cy)
			{
				this.cx = cx;
				this.cy = cy;
			}

			// Token: 0x04000799 RID: 1945
			public int cx;

			// Token: 0x0400079A RID: 1946
			public int cy;
		}

		// Token: 0x0200003C RID: 60
		public struct WINDOWPLACEMENT
		{
			// Token: 0x0400079B RID: 1947
			public int length;

			// Token: 0x0400079C RID: 1948
			public int flags;

			// Token: 0x0400079D RID: 1949
			public int showCmd;

			// Token: 0x0400079E RID: 1950
			public int ptMinPosition_x;

			// Token: 0x0400079F RID: 1951
			public int ptMinPosition_y;

			// Token: 0x040007A0 RID: 1952
			public int ptMaxPosition_x;

			// Token: 0x040007A1 RID: 1953
			public int ptMaxPosition_y;

			// Token: 0x040007A2 RID: 1954
			public int rcNormalPosition_left;

			// Token: 0x040007A3 RID: 1955
			public int rcNormalPosition_top;

			// Token: 0x040007A4 RID: 1956
			public int rcNormalPosition_right;

			// Token: 0x040007A5 RID: 1957
			public int rcNormalPosition_bottom;
		}

		// Token: 0x0200003D RID: 61
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class STARTUPINFO
		{
			// Token: 0x040007A6 RID: 1958
			public int cb;

			// Token: 0x040007A7 RID: 1959
			public string lpReserved;

			// Token: 0x040007A8 RID: 1960
			public string lpDesktop;

			// Token: 0x040007A9 RID: 1961
			public string lpTitle;

			// Token: 0x040007AA RID: 1962
			public int dwX;

			// Token: 0x040007AB RID: 1963
			public int dwY;

			// Token: 0x040007AC RID: 1964
			public int dwXSize;

			// Token: 0x040007AD RID: 1965
			public int dwYSize;

			// Token: 0x040007AE RID: 1966
			public int dwXCountChars;

			// Token: 0x040007AF RID: 1967
			public int dwYCountChars;

			// Token: 0x040007B0 RID: 1968
			public int dwFillAttribute;

			// Token: 0x040007B1 RID: 1969
			public int dwFlags;

			// Token: 0x040007B2 RID: 1970
			public short wShowWindow;

			// Token: 0x040007B3 RID: 1971
			public short cbReserved2;

			// Token: 0x040007B4 RID: 1972
			public IntPtr lpReserved2;

			// Token: 0x040007B5 RID: 1973
			public IntPtr hStdInput;

			// Token: 0x040007B6 RID: 1974
			public IntPtr hStdOutput;

			// Token: 0x040007B7 RID: 1975
			public IntPtr hStdError;
		}

		// Token: 0x0200003E RID: 62
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class STARTUPINFO_I
		{
			// Token: 0x040007B8 RID: 1976
			public int cb;

			// Token: 0x040007B9 RID: 1977
			public IntPtr lpReserved;

			// Token: 0x040007BA RID: 1978
			public IntPtr lpDesktop;

			// Token: 0x040007BB RID: 1979
			public IntPtr lpTitle;

			// Token: 0x040007BC RID: 1980
			public int dwX;

			// Token: 0x040007BD RID: 1981
			public int dwY;

			// Token: 0x040007BE RID: 1982
			public int dwXSize;

			// Token: 0x040007BF RID: 1983
			public int dwYSize;

			// Token: 0x040007C0 RID: 1984
			public int dwXCountChars;

			// Token: 0x040007C1 RID: 1985
			public int dwYCountChars;

			// Token: 0x040007C2 RID: 1986
			public int dwFillAttribute;

			// Token: 0x040007C3 RID: 1987
			public int dwFlags;

			// Token: 0x040007C4 RID: 1988
			public short wShowWindow;

			// Token: 0x040007C5 RID: 1989
			public short cbReserved2;

			// Token: 0x040007C6 RID: 1990
			public IntPtr lpReserved2;

			// Token: 0x040007C7 RID: 1991
			public IntPtr hStdInput;

			// Token: 0x040007C8 RID: 1992
			public IntPtr hStdOutput;

			// Token: 0x040007C9 RID: 1993
			public IntPtr hStdError;
		}

		// Token: 0x0200003F RID: 63
		[StructLayout(LayoutKind.Sequential)]
		public class PAGESETUPDLG
		{
			// Token: 0x040007CA RID: 1994
			public int lStructSize;

			// Token: 0x040007CB RID: 1995
			public IntPtr hwndOwner;

			// Token: 0x040007CC RID: 1996
			public IntPtr hDevMode;

			// Token: 0x040007CD RID: 1997
			public IntPtr hDevNames;

			// Token: 0x040007CE RID: 1998
			public int Flags;

			// Token: 0x040007CF RID: 1999
			public int paperSizeX;

			// Token: 0x040007D0 RID: 2000
			public int paperSizeY;

			// Token: 0x040007D1 RID: 2001
			public int minMarginLeft;

			// Token: 0x040007D2 RID: 2002
			public int minMarginTop;

			// Token: 0x040007D3 RID: 2003
			public int minMarginRight;

			// Token: 0x040007D4 RID: 2004
			public int minMarginBottom;

			// Token: 0x040007D5 RID: 2005
			public int marginLeft;

			// Token: 0x040007D6 RID: 2006
			public int marginTop;

			// Token: 0x040007D7 RID: 2007
			public int marginRight;

			// Token: 0x040007D8 RID: 2008
			public int marginBottom;

			// Token: 0x040007D9 RID: 2009
			public IntPtr hInstance;

			// Token: 0x040007DA RID: 2010
			public IntPtr lCustData;

			// Token: 0x040007DB RID: 2011
			public NativeMethodsWindows.WndProc lpfnPageSetupHook;

			// Token: 0x040007DC RID: 2012
			public NativeMethodsWindows.WndProc lpfnPagePaintHook;

			// Token: 0x040007DD RID: 2013
			public string lpPageSetupTemplateName;

			// Token: 0x040007DE RID: 2014
			public IntPtr hPageSetupTemplate;
		}

		// Token: 0x02000040 RID: 64
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class PRINTDLG
		{
			// Token: 0x040007DF RID: 2015
			public int lStructSize;

			// Token: 0x040007E0 RID: 2016
			public IntPtr hwndOwner;

			// Token: 0x040007E1 RID: 2017
			public IntPtr hDevMode;

			// Token: 0x040007E2 RID: 2018
			public IntPtr hDevNames;

			// Token: 0x040007E3 RID: 2019
			public IntPtr hDC;

			// Token: 0x040007E4 RID: 2020
			public int Flags;

			// Token: 0x040007E5 RID: 2021
			public short nFromPage;

			// Token: 0x040007E6 RID: 2022
			public short nToPage;

			// Token: 0x040007E7 RID: 2023
			public short nMinPage;

			// Token: 0x040007E8 RID: 2024
			public short nMaxPage;

			// Token: 0x040007E9 RID: 2025
			public short nCopies;

			// Token: 0x040007EA RID: 2026
			public IntPtr hInstance;

			// Token: 0x040007EB RID: 2027
			public IntPtr lCustData;

			// Token: 0x040007EC RID: 2028
			public NativeMethodsWindows.WndProc lpfnPrintHook;

			// Token: 0x040007ED RID: 2029
			public NativeMethodsWindows.WndProc lpfnSetupHook;

			// Token: 0x040007EE RID: 2030
			public string lpPrintTemplateName;

			// Token: 0x040007EF RID: 2031
			public string lpSetupTemplateName;

			// Token: 0x040007F0 RID: 2032
			public IntPtr hPrintTemplate;

			// Token: 0x040007F1 RID: 2033
			public IntPtr hSetupTemplate;
		}

		// Token: 0x02000041 RID: 65
		[StructLayout(LayoutKind.Sequential)]
		public class PICTDESC
		{
			// Token: 0x06000140 RID: 320 RVA: 0x00007440 File Offset: 0x00006440
			public static NativeMethodsWindows.PICTDESC CreateBitmapPICTDESC(IntPtr hbitmap, IntPtr hpal)
			{
				return new NativeMethodsWindows.PICTDESC
				{
					cbSizeOfStruct = 16,
					picType = 1,
					union1 = hbitmap,
					union2 = (int)((long)hpal & (long)((ulong)-1)),
					union3 = (int)((long)hpal >> 32)
				};
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00007490 File Offset: 0x00006490
			public static NativeMethodsWindows.PICTDESC CreateIconPICTDESC(IntPtr hicon)
			{
				return new NativeMethodsWindows.PICTDESC
				{
					cbSizeOfStruct = 12,
					picType = 3,
					union1 = hicon
				};
			}

			// Token: 0x06000142 RID: 322 RVA: 0x000074C0 File Offset: 0x000064C0
			public static NativeMethodsWindows.PICTDESC CreateEnhMetafilePICTDESC(IntPtr hEMF)
			{
				return new NativeMethodsWindows.PICTDESC
				{
					cbSizeOfStruct = 12,
					picType = 4,
					union1 = hEMF
				};
			}

			// Token: 0x06000143 RID: 323 RVA: 0x000074F0 File Offset: 0x000064F0
			public static NativeMethodsWindows.PICTDESC CreateWinMetafilePICTDESC(IntPtr hmetafile, int x, int y)
			{
				return new NativeMethodsWindows.PICTDESC
				{
					cbSizeOfStruct = 20,
					picType = 2,
					union1 = hmetafile,
					union2 = x,
					union3 = y
				};
			}

			// Token: 0x06000144 RID: 324 RVA: 0x00007530 File Offset: 0x00006530
			public virtual IntPtr GetHandle()
			{
				return this.union1;
			}

			// Token: 0x06000145 RID: 325 RVA: 0x00007548 File Offset: 0x00006548
			public virtual IntPtr GetHPal()
			{
				IntPtr result;
				if (this.picType == 1)
				{
					result = (IntPtr)((long)this.union2 | (long)this.union3 << 32);
				}
				else
				{
					result = IntPtr.Zero;
				}
				return result;
			}

			// Token: 0x040007F2 RID: 2034
			internal int cbSizeOfStruct;

			// Token: 0x040007F3 RID: 2035
			public int picType;

			// Token: 0x040007F4 RID: 2036
			internal IntPtr union1;

			// Token: 0x040007F5 RID: 2037
			internal int union2;

			// Token: 0x040007F6 RID: 2038
			internal int union3;
		}

		// Token: 0x02000042 RID: 66
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagFONTDESC
		{
			// Token: 0x040007F7 RID: 2039
			public int cbSizeofstruct = Marshal.SizeOf(typeof(NativeMethodsWindows.tagFONTDESC));

			// Token: 0x040007F8 RID: 2040
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lpstrName;

			// Token: 0x040007F9 RID: 2041
			[MarshalAs(UnmanagedType.U8)]
			public long cySize;

			// Token: 0x040007FA RID: 2042
			[MarshalAs(UnmanagedType.U2)]
			public short sWeight;

			// Token: 0x040007FB RID: 2043
			[MarshalAs(UnmanagedType.U2)]
			public short sCharset;

			// Token: 0x040007FC RID: 2044
			[MarshalAs(UnmanagedType.Bool)]
			public bool fItalic;

			// Token: 0x040007FD RID: 2045
			[MarshalAs(UnmanagedType.Bool)]
			public bool fUnderline;

			// Token: 0x040007FE RID: 2046
			[MarshalAs(UnmanagedType.Bool)]
			public bool fStrikethrough;
		}

		// Token: 0x02000043 RID: 67
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class CHOOSECOLOR
		{
			// Token: 0x040007FF RID: 2047
			public int lStructSize = 36;

			// Token: 0x04000800 RID: 2048
			public IntPtr hwndOwner;

			// Token: 0x04000801 RID: 2049
			public IntPtr hInstance;

			// Token: 0x04000802 RID: 2050
			public int rgbResult;

			// Token: 0x04000803 RID: 2051
			public IntPtr lpCustColors;

			// Token: 0x04000804 RID: 2052
			public int Flags;

			// Token: 0x04000805 RID: 2053
			public IntPtr lCustData;

			// Token: 0x04000806 RID: 2054
			public NativeMethodsWindows.WndProc lpfnHook;

			// Token: 0x04000807 RID: 2055
			public string lpTemplateName;
		}

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x0600014A RID: 330
		public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);

		// Token: 0x02000045 RID: 69
		[StructLayout(LayoutKind.Sequential)]
		public class BITMAP
		{
			// Token: 0x04000808 RID: 2056
			public int bmType;

			// Token: 0x04000809 RID: 2057
			public int bmWidth;

			// Token: 0x0400080A RID: 2058
			public int bmHeight;

			// Token: 0x0400080B RID: 2059
			public int bmWidthBytes;

			// Token: 0x0400080C RID: 2060
			public short bmPlanes;

			// Token: 0x0400080D RID: 2061
			public short bmBitsPixel;

			// Token: 0x0400080E RID: 2062
			public int bmBits;
		}

		// Token: 0x02000046 RID: 70
		[StructLayout(LayoutKind.Sequential)]
		public class DIBSECTION
		{
			// Token: 0x0400080F RID: 2063
			public NativeMethodsWindows.BITMAP dsBm;

			// Token: 0x04000810 RID: 2064
			public NativeMethodsWindows.BITMAPINFOHEADER dsBmih;

			// Token: 0x04000811 RID: 2065
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 3)]
			public int[] dsBitfields;

			// Token: 0x04000812 RID: 2066
			public IntPtr dshSection;

			// Token: 0x04000813 RID: 2067
			public int dsOffset;
		}

		// Token: 0x02000047 RID: 71
		[StructLayout(LayoutKind.Sequential)]
		public class LOGPEN
		{
			// Token: 0x04000814 RID: 2068
			public int lopnStyle;

			// Token: 0x04000815 RID: 2069
			public int lopnWidth_x;

			// Token: 0x04000816 RID: 2070
			public int lopnWidth_y;

			// Token: 0x04000817 RID: 2071
			public int lopnColor;
		}

		// Token: 0x02000048 RID: 72
		[StructLayout(LayoutKind.Sequential)]
		public class LOGBRUSH
		{
			// Token: 0x04000818 RID: 2072
			public int lbStyle;

			// Token: 0x04000819 RID: 2073
			public int lbColor;

			// Token: 0x0400081A RID: 2074
			public IntPtr lbHatch;
		}

		// Token: 0x02000049 RID: 73
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class LOGFONT
		{
			// Token: 0x0400081B RID: 2075
			public int lfHeight;

			// Token: 0x0400081C RID: 2076
			public int lfWidth;

			// Token: 0x0400081D RID: 2077
			public int lfEscapement;

			// Token: 0x0400081E RID: 2078
			public int lfOrientation;

			// Token: 0x0400081F RID: 2079
			public int lfWeight;

			// Token: 0x04000820 RID: 2080
			public byte lfItalic;

			// Token: 0x04000821 RID: 2081
			public byte lfUnderline;

			// Token: 0x04000822 RID: 2082
			public byte lfStrikeOut;

			// Token: 0x04000823 RID: 2083
			public byte lfCharSet;

			// Token: 0x04000824 RID: 2084
			public byte lfOutPrecision;

			// Token: 0x04000825 RID: 2085
			public byte lfClipPrecision;

			// Token: 0x04000826 RID: 2086
			public byte lfQuality;

			// Token: 0x04000827 RID: 2087
			public byte lfPitchAndFamily;

			// Token: 0x04000828 RID: 2088
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string lfFaceName;
		}

		// Token: 0x0200004A RID: 74
		[StructLayout(LayoutKind.Sequential)]
		public class LOGPALETTE
		{
			// Token: 0x04000829 RID: 2089
			public short palVersion;

			// Token: 0x0400082A RID: 2090
			public short palNumEntries;

			// Token: 0x0400082B RID: 2091
			public int palPalEntry;
		}

		// Token: 0x0200004B RID: 75
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class TEXTMETRIC
		{
			// Token: 0x0400082C RID: 2092
			public int tmHeight;

			// Token: 0x0400082D RID: 2093
			public int tmAscent;

			// Token: 0x0400082E RID: 2094
			public int tmDescent;

			// Token: 0x0400082F RID: 2095
			public int tmInternalLeading;

			// Token: 0x04000830 RID: 2096
			public int tmExternalLeading;

			// Token: 0x04000831 RID: 2097
			public int tmAveCharWidth;

			// Token: 0x04000832 RID: 2098
			public int tmMaxCharWidth;

			// Token: 0x04000833 RID: 2099
			public int tmWeight;

			// Token: 0x04000834 RID: 2100
			public int tmOverhang;

			// Token: 0x04000835 RID: 2101
			public int tmDigitizedAspectX;

			// Token: 0x04000836 RID: 2102
			public int tmDigitizedAspectY;

			// Token: 0x04000837 RID: 2103
			public char tmFirstChar;

			// Token: 0x04000838 RID: 2104
			public char tmLastChar;

			// Token: 0x04000839 RID: 2105
			public char tmDefaultChar;

			// Token: 0x0400083A RID: 2106
			public char tmBreakChar;

			// Token: 0x0400083B RID: 2107
			public byte tmItalic;

			// Token: 0x0400083C RID: 2108
			public byte tmUnderlined;

			// Token: 0x0400083D RID: 2109
			public byte tmStruckOut;

			// Token: 0x0400083E RID: 2110
			public byte tmPitchAndFamily;

			// Token: 0x0400083F RID: 2111
			public byte tmCharSet;
		}

		// Token: 0x0200004C RID: 76
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class NOTIFYICONDATA
		{
			// Token: 0x04000840 RID: 2112
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.NOTIFYICONDATA));

			// Token: 0x04000841 RID: 2113
			public IntPtr hWnd;

			// Token: 0x04000842 RID: 2114
			public int uID;

			// Token: 0x04000843 RID: 2115
			public int uFlags;

			// Token: 0x04000844 RID: 2116
			public int uCallbackMessage;

			// Token: 0x04000845 RID: 2117
			public IntPtr hIcon;

			// Token: 0x04000846 RID: 2118
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			public string szTip;
		}

		// Token: 0x0200004D RID: 77
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class MENUITEMINFO_T
		{
			// Token: 0x04000847 RID: 2119
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.MENUITEMINFO_T));

			// Token: 0x04000848 RID: 2120
			public int fMask;

			// Token: 0x04000849 RID: 2121
			public int fType;

			// Token: 0x0400084A RID: 2122
			public int fState;

			// Token: 0x0400084B RID: 2123
			public int wID;

			// Token: 0x0400084C RID: 2124
			public IntPtr hSubMenu;

			// Token: 0x0400084D RID: 2125
			public IntPtr hbmpChecked;

			// Token: 0x0400084E RID: 2126
			public IntPtr hbmpUnchecked;

			// Token: 0x0400084F RID: 2127
			public int dwItemData;

			// Token: 0x04000850 RID: 2128
			public string dwTypeData;

			// Token: 0x04000851 RID: 2129
			public int cch;
		}

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000157 RID: 343
		public delegate bool EnumThreadWindowsCallback(IntPtr hWnd, IntPtr lParam);

		// Token: 0x0200004F RID: 79
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class OPENFILENAME_I
		{
			// Token: 0x04000852 RID: 2130
			public int lStructSize = 88;

			// Token: 0x04000853 RID: 2131
			public IntPtr hwndOwner;

			// Token: 0x04000854 RID: 2132
			public IntPtr hInstance;

			// Token: 0x04000855 RID: 2133
			public string lpstrFilter;

			// Token: 0x04000856 RID: 2134
			public IntPtr lpstrCustomFilter;

			// Token: 0x04000857 RID: 2135
			public int nMaxCustFilter;

			// Token: 0x04000858 RID: 2136
			public int nFilterIndex;

			// Token: 0x04000859 RID: 2137
			public IntPtr lpstrFile;

			// Token: 0x0400085A RID: 2138
			public int nMaxFile = 260;

			// Token: 0x0400085B RID: 2139
			public IntPtr lpstrFileTitle;

			// Token: 0x0400085C RID: 2140
			public int nMaxFileTitle = 260;

			// Token: 0x0400085D RID: 2141
			public string lpstrInitialDir;

			// Token: 0x0400085E RID: 2142
			public string lpstrTitle;

			// Token: 0x0400085F RID: 2143
			public int Flags;

			// Token: 0x04000860 RID: 2144
			public short nFileOffset;

			// Token: 0x04000861 RID: 2145
			public short nFileExtension;

			// Token: 0x04000862 RID: 2146
			public string lpstrDefExt;

			// Token: 0x04000863 RID: 2147
			public IntPtr lCustData;

			// Token: 0x04000864 RID: 2148
			public NativeMethodsWindows.WndProc lpfnHook;

			// Token: 0x04000865 RID: 2149
			public string lpTemplateName;

			// Token: 0x04000866 RID: 2150
			public IntPtr pvReserved;

			// Token: 0x04000867 RID: 2151
			public int dwReserved;

			// Token: 0x04000868 RID: 2152
			public int FlagsEx;
		}

		// Token: 0x02000050 RID: 80
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class CHOOSEFONT
		{
			// Token: 0x04000869 RID: 2153
			public int lStructSize = 60;

			// Token: 0x0400086A RID: 2154
			public IntPtr hwndOwner;

			// Token: 0x0400086B RID: 2155
			public IntPtr hDC;

			// Token: 0x0400086C RID: 2156
			public IntPtr lpLogFont;

			// Token: 0x0400086D RID: 2157
			public int iPointSize;

			// Token: 0x0400086E RID: 2158
			public int Flags;

			// Token: 0x0400086F RID: 2159
			public int rgbColors;

			// Token: 0x04000870 RID: 2160
			public IntPtr lCustData;

			// Token: 0x04000871 RID: 2161
			public NativeMethodsWindows.WndProc lpfnHook;

			// Token: 0x04000872 RID: 2162
			public string lpTemplateName;

			// Token: 0x04000873 RID: 2163
			public IntPtr hInstance;

			// Token: 0x04000874 RID: 2164
			public string lpszStyle;

			// Token: 0x04000875 RID: 2165
			public short nFontType;

			// Token: 0x04000876 RID: 2166
			public short ___MISSING_ALIGNMENT__;

			// Token: 0x04000877 RID: 2167
			public int nSizeMin;

			// Token: 0x04000878 RID: 2168
			public int nSizeMax;
		}

		// Token: 0x02000051 RID: 81
		[StructLayout(LayoutKind.Sequential)]
		public class BITMAPINFO
		{
			// Token: 0x04000879 RID: 2169
			public int bmiHeader_biSize = 40;

			// Token: 0x0400087A RID: 2170
			public int bmiHeader_biWidth;

			// Token: 0x0400087B RID: 2171
			public int bmiHeader_biHeight;

			// Token: 0x0400087C RID: 2172
			public short bmiHeader_biPlanes;

			// Token: 0x0400087D RID: 2173
			public short bmiHeader_biBitCount;

			// Token: 0x0400087E RID: 2174
			public int bmiHeader_biCompression;

			// Token: 0x0400087F RID: 2175
			public int bmiHeader_biSizeImage;

			// Token: 0x04000880 RID: 2176
			public int bmiHeader_biXPelsPerMeter;

			// Token: 0x04000881 RID: 2177
			public int bmiHeader_biYPelsPerMeter;

			// Token: 0x04000882 RID: 2178
			public int bmiHeader_biClrUsed;

			// Token: 0x04000883 RID: 2179
			public int bmiHeader_biClrImportant;

			// Token: 0x04000884 RID: 2180
			public byte bmiColors_rgbBlue;

			// Token: 0x04000885 RID: 2181
			public byte bmiColors_rgbGreen;

			// Token: 0x04000886 RID: 2182
			public byte bmiColors_rgbRed;

			// Token: 0x04000887 RID: 2183
			public byte bmiColors_rgbReserved;
		}

		// Token: 0x02000052 RID: 82
		[StructLayout(LayoutKind.Sequential)]
		public class BITMAPINFOHEADER
		{
			// Token: 0x04000888 RID: 2184
			public int biSize = 40;

			// Token: 0x04000889 RID: 2185
			public int biWidth;

			// Token: 0x0400088A RID: 2186
			public int biHeight;

			// Token: 0x0400088B RID: 2187
			public short biPlanes;

			// Token: 0x0400088C RID: 2188
			public short biBitCount;

			// Token: 0x0400088D RID: 2189
			public int biCompression;

			// Token: 0x0400088E RID: 2190
			public int biSizeImage;

			// Token: 0x0400088F RID: 2191
			public int biXPelsPerMeter;

			// Token: 0x04000890 RID: 2192
			public int biYPelsPerMeter;

			// Token: 0x04000891 RID: 2193
			public int biClrUsed;

			// Token: 0x04000892 RID: 2194
			public int biClrImportant;
		}

		// Token: 0x02000053 RID: 83
		public class Ole
		{
			// Token: 0x04000893 RID: 2195
			public const int PICTYPE_UNINITIALIZED = -1;

			// Token: 0x04000894 RID: 2196
			public const int PICTYPE_NONE = 0;

			// Token: 0x04000895 RID: 2197
			public const int PICTYPE_BITMAP = 1;

			// Token: 0x04000896 RID: 2198
			public const int PICTYPE_METAFILE = 2;

			// Token: 0x04000897 RID: 2199
			public const int PICTYPE_ICON = 3;

			// Token: 0x04000898 RID: 2200
			public const int PICTYPE_ENHMETAFILE = 4;

			// Token: 0x04000899 RID: 2201
			public const int STATFLAG_DEFAULT = 0;

			// Token: 0x0400089A RID: 2202
			public const int STATFLAG_NONAME = 1;
		}

		// Token: 0x02000054 RID: 84
		[StructLayout(LayoutKind.Sequential)]
		public sealed class FORMATETC
		{
			// Token: 0x0400089B RID: 2203
			public short cfFormat;

			// Token: 0x0400089C RID: 2204
			public short dummy;

			// Token: 0x0400089D RID: 2205
			public IntPtr ptd;

			// Token: 0x0400089E RID: 2206
			public int dwAspect;

			// Token: 0x0400089F RID: 2207
			public int lindex;

			// Token: 0x040008A0 RID: 2208
			public int tymed;
		}

		// Token: 0x02000055 RID: 85
		[StructLayout(LayoutKind.Sequential)]
		public class STATSTG
		{
			// Token: 0x040008A1 RID: 2209
			[MarshalAs(UnmanagedType.LPWStr)]
			public string pwcsName;

			// Token: 0x040008A2 RID: 2210
			public int type;

			// Token: 0x040008A3 RID: 2211
			[MarshalAs(UnmanagedType.I8)]
			public long cbSize;

			// Token: 0x040008A4 RID: 2212
			[MarshalAs(UnmanagedType.I8)]
			public long mtime;

			// Token: 0x040008A5 RID: 2213
			[MarshalAs(UnmanagedType.I8)]
			public long ctime;

			// Token: 0x040008A6 RID: 2214
			[MarshalAs(UnmanagedType.I8)]
			public long atime;

			// Token: 0x040008A7 RID: 2215
			[MarshalAs(UnmanagedType.I4)]
			public int grfMode;

			// Token: 0x040008A8 RID: 2216
			[MarshalAs(UnmanagedType.I4)]
			public int grfLocksSupported;

			// Token: 0x040008A9 RID: 2217
			public int clsid_data1;

			// Token: 0x040008AA RID: 2218
			[MarshalAs(UnmanagedType.I2)]
			public short clsid_data2;

			// Token: 0x040008AB RID: 2219
			[MarshalAs(UnmanagedType.I2)]
			public short clsid_data3;

			// Token: 0x040008AC RID: 2220
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b0;

			// Token: 0x040008AD RID: 2221
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b1;

			// Token: 0x040008AE RID: 2222
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b2;

			// Token: 0x040008AF RID: 2223
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b3;

			// Token: 0x040008B0 RID: 2224
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b4;

			// Token: 0x040008B1 RID: 2225
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b5;

			// Token: 0x040008B2 RID: 2226
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b6;

			// Token: 0x040008B3 RID: 2227
			[MarshalAs(UnmanagedType.U1)]
			public byte clsid_b7;

			// Token: 0x040008B4 RID: 2228
			[MarshalAs(UnmanagedType.I4)]
			public int grfStateBits;

			// Token: 0x040008B5 RID: 2229
			[MarshalAs(UnmanagedType.I4)]
			public int reserved;
		}

		// Token: 0x02000056 RID: 86
		[StructLayout(LayoutKind.Sequential)]
		public class FILETIME
		{
			// Token: 0x040008B6 RID: 2230
			public int dwLowDateTime;

			// Token: 0x040008B7 RID: 2231
			public int dwHighDateTime;
		}

		// Token: 0x02000057 RID: 87
		[StructLayout(LayoutKind.Sequential)]
		public class OVERLAPPED
		{
			// Token: 0x040008B8 RID: 2232
			public int Internal;

			// Token: 0x040008B9 RID: 2233
			public int InternalHigh;

			// Token: 0x040008BA RID: 2234
			public int Offset;

			// Token: 0x040008BB RID: 2235
			public int OffsetHigh;

			// Token: 0x040008BC RID: 2236
			public IntPtr hEvent;
		}

		// Token: 0x02000058 RID: 88
		[StructLayout(LayoutKind.Sequential)]
		public class SYSTEMTIME
		{
			// Token: 0x06000163 RID: 355 RVA: 0x000076B8 File Offset: 0x000066B8
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					"[SYSTEMTIME: ",
					this.wDay.ToString(),
					"/",
					this.wMonth.ToString(),
					"/",
					this.wYear.ToString(),
					" ",
					this.wHour.ToString(),
					":",
					this.wMinute.ToString(),
					":",
					this.wSecond.ToString(),
					"]"
				});
			}

			// Token: 0x040008BD RID: 2237
			public short wYear;

			// Token: 0x040008BE RID: 2238
			public short wMonth;

			// Token: 0x040008BF RID: 2239
			public short wDayOfWeek;

			// Token: 0x040008C0 RID: 2240
			public short wDay;

			// Token: 0x040008C1 RID: 2241
			public short wHour;

			// Token: 0x040008C2 RID: 2242
			public short wMinute;

			// Token: 0x040008C3 RID: 2243
			public short wSecond;

			// Token: 0x040008C4 RID: 2244
			public short wMilliseconds;
		}

		// Token: 0x02000059 RID: 89
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class STGMEDIUM
		{
			// Token: 0x040008C5 RID: 2245
			public int tymed;

			// Token: 0x040008C6 RID: 2246
			public IntPtr unionmember;

			// Token: 0x040008C7 RID: 2247
			public IntPtr pUnkForRelease;
		}

		// Token: 0x0200005A RID: 90
		[StructLayout(LayoutKind.Sequential)]
		public sealed class _POINTL
		{
			// Token: 0x040008C8 RID: 2248
			public int x;

			// Token: 0x040008C9 RID: 2249
			public int y;
		}

		// Token: 0x0200005B RID: 91
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagSIZE
		{
			// Token: 0x040008CA RID: 2250
			public int cx;

			// Token: 0x040008CB RID: 2251
			public int cy;
		}

		// Token: 0x0200005C RID: 92
		[StructLayout(LayoutKind.Sequential)]
		public class COMRECT
		{
			// Token: 0x06000168 RID: 360 RVA: 0x00007788 File Offset: 0x00006788
			public COMRECT()
			{
			}

			// Token: 0x06000169 RID: 361 RVA: 0x00007793 File Offset: 0x00006793
			public COMRECT(int left, int top, int right, int bottom)
			{
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}

			// Token: 0x0600016A RID: 362 RVA: 0x000077BC File Offset: 0x000067BC
			public static NativeMethodsWindows.COMRECT FromXYWH(int x, int y, int width, int height)
			{
				return new NativeMethodsWindows.COMRECT(x, y, x + width, y + height);
			}

			// Token: 0x0600016B RID: 363 RVA: 0x000077DC File Offset: 0x000067DC
			public override string ToString()
			{
				return string.Concat(new object[]
				{
					"Left = ",
					this.left,
					" Top ",
					this.top,
					" Right = ",
					this.right,
					" Bottom = ",
					this.bottom
				});
			}

			// Token: 0x040008CC RID: 2252
			public int left;

			// Token: 0x040008CD RID: 2253
			public int top;

			// Token: 0x040008CE RID: 2254
			public int right;

			// Token: 0x040008CF RID: 2255
			public int bottom;
		}

		// Token: 0x0200005D RID: 93
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagOleMenuGroupWidths
		{
			// Token: 0x040008D0 RID: 2256
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
			public int[] widths = new int[6];
		}

		// Token: 0x0200005E RID: 94
		[StructLayout(LayoutKind.Sequential)]
		public class MSOCRINFOSTRUCT
		{
			// Token: 0x040008D1 RID: 2257
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.MSOCRINFOSTRUCT));

			// Token: 0x040008D2 RID: 2258
			public int uIdleTimeInterval;

			// Token: 0x040008D3 RID: 2259
			public int grfcrf;

			// Token: 0x040008D4 RID: 2260
			public int grfcadvf;
		}

		// Token: 0x0200005F RID: 95
		public struct NMLISTVIEW
		{
			// Token: 0x040008D5 RID: 2261
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x040008D6 RID: 2262
			public int iItem;

			// Token: 0x040008D7 RID: 2263
			public int iSubItem;

			// Token: 0x040008D8 RID: 2264
			public int uNewState;

			// Token: 0x040008D9 RID: 2265
			public int uOldState;

			// Token: 0x040008DA RID: 2266
			public int uChanged;

			// Token: 0x040008DB RID: 2267
			public IntPtr lParam;
		}

		// Token: 0x02000060 RID: 96
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagPOINTF
		{
			// Token: 0x040008DC RID: 2268
			[MarshalAs(UnmanagedType.R4)]
			public float x;

			// Token: 0x040008DD RID: 2269
			[MarshalAs(UnmanagedType.R4)]
			public float y;
		}

		// Token: 0x02000061 RID: 97
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagOIFI
		{
			// Token: 0x040008DE RID: 2270
			[MarshalAs(UnmanagedType.U4)]
			public int cb;

			// Token: 0x040008DF RID: 2271
			public int fMDIApp;

			// Token: 0x040008E0 RID: 2272
			public IntPtr hwndFrame;

			// Token: 0x040008E1 RID: 2273
			public IntPtr hAccel;

			// Token: 0x040008E2 RID: 2274
			[MarshalAs(UnmanagedType.U4)]
			public int cAccelEntries;
		}

		// Token: 0x02000062 RID: 98
		public struct NMHDR
		{
			// Token: 0x040008E3 RID: 2275
			public IntPtr hwndFrom;

			// Token: 0x040008E4 RID: 2276
			public int idFrom;

			// Token: 0x040008E5 RID: 2277
			public int code;
		}

		// Token: 0x02000063 RID: 99
		[Guid("4D07FC10-F931-11CE-B001-00AA006884E5")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface ICategorizeProperties
		{
			// Token: 0x06000170 RID: 368
			[PreserveSig]
			int MapPropertyToCategory(int dispID, ref int categoryID);

			// Token: 0x06000171 RID: 369
			[PreserveSig]
			int GetCategoryName(int propcat, [MarshalAs(UnmanagedType.U4)] [In] int lcid, out string categoryName);
		}

		// Token: 0x02000064 RID: 100
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagSIZEL
		{
			// Token: 0x040008E6 RID: 2278
			public int cx;

			// Token: 0x040008E7 RID: 2279
			public int cy;
		}

		// Token: 0x02000065 RID: 101
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagOLEVERB
		{
			// Token: 0x040008E8 RID: 2280
			public int lVerb;

			// Token: 0x040008E9 RID: 2281
			[MarshalAs(UnmanagedType.LPWStr)]
			public string lpszVerbName;

			// Token: 0x040008EA RID: 2282
			[MarshalAs(UnmanagedType.U4)]
			public int fuFlags;

			// Token: 0x040008EB RID: 2283
			[MarshalAs(UnmanagedType.U4)]
			public int grfAttribs;
		}

		// Token: 0x02000066 RID: 102
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagLOGPALETTE
		{
			// Token: 0x040008EC RID: 2284
			[MarshalAs(UnmanagedType.U2)]
			public short palVersion;

			// Token: 0x040008ED RID: 2285
			[MarshalAs(UnmanagedType.U2)]
			public short palNumEntries;
		}

		// Token: 0x02000067 RID: 103
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagCONTROLINFO
		{
			// Token: 0x040008EE RID: 2286
			[MarshalAs(UnmanagedType.U4)]
			public int cb = Marshal.SizeOf(typeof(NativeMethodsWindows.tagCONTROLINFO));

			// Token: 0x040008EF RID: 2287
			public IntPtr hAccel;

			// Token: 0x040008F0 RID: 2288
			[MarshalAs(UnmanagedType.U2)]
			public short cAccel;

			// Token: 0x040008F1 RID: 2289
			[MarshalAs(UnmanagedType.U4)]
			public int dwFlags;
		}

		// Token: 0x02000068 RID: 104
		[StructLayout(LayoutKind.Sequential)]
		public sealed class CA_STRUCT
		{
			// Token: 0x040008F2 RID: 2290
			public int cElems;

			// Token: 0x040008F3 RID: 2291
			public IntPtr pElems;
		}

		// Token: 0x02000069 RID: 105
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagLICINFO
		{
			// Token: 0x040008F4 RID: 2292
			[MarshalAs(UnmanagedType.U4)]
			public int cbLicInfo = Marshal.SizeOf(typeof(NativeMethodsWindows.tagLICINFO));

			// Token: 0x040008F5 RID: 2293
			public int fRuntimeAvailable;

			// Token: 0x040008F6 RID: 2294
			public int fLicVerified;
		}

		// Token: 0x0200006A RID: 106
		public enum tagVT
		{
			// Token: 0x040008F8 RID: 2296
			VT_EMPTY,
			// Token: 0x040008F9 RID: 2297
			VT_NULL,
			// Token: 0x040008FA RID: 2298
			VT_I2,
			// Token: 0x040008FB RID: 2299
			VT_I4,
			// Token: 0x040008FC RID: 2300
			VT_R4,
			// Token: 0x040008FD RID: 2301
			VT_R8,
			// Token: 0x040008FE RID: 2302
			VT_CY,
			// Token: 0x040008FF RID: 2303
			VT_DATE,
			// Token: 0x04000900 RID: 2304
			VT_BSTR,
			// Token: 0x04000901 RID: 2305
			VT_DISPATCH,
			// Token: 0x04000902 RID: 2306
			VT_ERROR,
			// Token: 0x04000903 RID: 2307
			VT_BOOL,
			// Token: 0x04000904 RID: 2308
			VT_VARIANT,
			// Token: 0x04000905 RID: 2309
			VT_UNKNOWN,
			// Token: 0x04000906 RID: 2310
			VT_DECIMAL,
			// Token: 0x04000907 RID: 2311
			VT_I1 = 16,
			// Token: 0x04000908 RID: 2312
			VT_UI1,
			// Token: 0x04000909 RID: 2313
			VT_UI2,
			// Token: 0x0400090A RID: 2314
			VT_UI4,
			// Token: 0x0400090B RID: 2315
			VT_I8,
			// Token: 0x0400090C RID: 2316
			VT_UI8,
			// Token: 0x0400090D RID: 2317
			VT_INT,
			// Token: 0x0400090E RID: 2318
			VT_UINT,
			// Token: 0x0400090F RID: 2319
			VT_VOID,
			// Token: 0x04000910 RID: 2320
			VT_HRESULT,
			// Token: 0x04000911 RID: 2321
			VT_PTR,
			// Token: 0x04000912 RID: 2322
			VT_SAFEARRAY,
			// Token: 0x04000913 RID: 2323
			VT_CARRAY,
			// Token: 0x04000914 RID: 2324
			VT_USERDEFINED,
			// Token: 0x04000915 RID: 2325
			VT_LPSTR,
			// Token: 0x04000916 RID: 2326
			VT_LPWSTR,
			// Token: 0x04000917 RID: 2327
			VT_RECORD = 36,
			// Token: 0x04000918 RID: 2328
			VT_FILETIME = 64,
			// Token: 0x04000919 RID: 2329
			VT_BLOB,
			// Token: 0x0400091A RID: 2330
			VT_STREAM,
			// Token: 0x0400091B RID: 2331
			VT_STORAGE,
			// Token: 0x0400091C RID: 2332
			VT_STREAMED_OBJECT,
			// Token: 0x0400091D RID: 2333
			VT_STORED_OBJECT,
			// Token: 0x0400091E RID: 2334
			VT_BLOB_OBJECT,
			// Token: 0x0400091F RID: 2335
			VT_CF,
			// Token: 0x04000920 RID: 2336
			VT_CLSID,
			// Token: 0x04000921 RID: 2337
			VT_BSTR_BLOB = 4095,
			// Token: 0x04000922 RID: 2338
			VT_VECTOR,
			// Token: 0x04000923 RID: 2339
			VT_ARRAY = 8192,
			// Token: 0x04000924 RID: 2340
			VT_BYREF = 16384,
			// Token: 0x04000925 RID: 2341
			VT_RESERVED = 32768,
			// Token: 0x04000926 RID: 2342
			VT_ILLEGAL = 65535,
			// Token: 0x04000927 RID: 2343
			VT_ILLEGALMASKED = 4095,
			// Token: 0x04000928 RID: 2344
			VT_TYPEMASK = 4095
		}

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x06000179 RID: 377
		public delegate void TimerProc(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x0200006C RID: 108
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class WNDCLASS_D
		{
			// Token: 0x04000929 RID: 2345
			public int style;

			// Token: 0x0400092A RID: 2346
			public NativeMethodsWindows.WndProc lpfnWndProc;

			// Token: 0x0400092B RID: 2347
			public int cbClsExtra = 0;

			// Token: 0x0400092C RID: 2348
			public int cbWndExtra = 0;

			// Token: 0x0400092D RID: 2349
			public IntPtr hInstance = IntPtr.Zero;

			// Token: 0x0400092E RID: 2350
			public IntPtr hIcon = IntPtr.Zero;

			// Token: 0x0400092F RID: 2351
			public IntPtr hCursor = IntPtr.Zero;

			// Token: 0x04000930 RID: 2352
			public IntPtr hbrBackground = IntPtr.Zero;

			// Token: 0x04000931 RID: 2353
			public string lpszMenuName = null;

			// Token: 0x04000932 RID: 2354
			public string lpszClassName = null;
		}

		// Token: 0x0200006D RID: 109
		public class MSOCM
		{
			// Token: 0x04000933 RID: 2355
			public const int msocrfNeedIdleTime = 1;

			// Token: 0x04000934 RID: 2356
			public const int msocrfNeedPeriodicIdleTime = 2;

			// Token: 0x04000935 RID: 2357
			public const int msocrfPreTranslateKeys = 4;

			// Token: 0x04000936 RID: 2358
			public const int msocrfPreTranslateAll = 8;

			// Token: 0x04000937 RID: 2359
			public const int msocrfNeedSpecActiveNotifs = 16;

			// Token: 0x04000938 RID: 2360
			public const int msocrfNeedAllActiveNotifs = 32;

			// Token: 0x04000939 RID: 2361
			public const int msocrfExclusiveBorderSpace = 64;

			// Token: 0x0400093A RID: 2362
			public const int msocrfExclusiveActivation = 128;

			// Token: 0x0400093B RID: 2363
			public const int msocrfNeedAllMacEvents = 256;

			// Token: 0x0400093C RID: 2364
			public const int msocrfMaster = 512;

			// Token: 0x0400093D RID: 2365
			public const int msocadvfModal = 1;

			// Token: 0x0400093E RID: 2366
			public const int msocadvfRedrawOff = 2;

			// Token: 0x0400093F RID: 2367
			public const int msocadvfWarningsOff = 4;

			// Token: 0x04000940 RID: 2368
			public const int msocadvfRecording = 8;

			// Token: 0x04000941 RID: 2369
			public const int msochostfExclusiveBorderSpace = 1;

			// Token: 0x04000942 RID: 2370
			public const int msoidlefPeriodic = 1;

			// Token: 0x04000943 RID: 2371
			public const int msoidlefNonPeriodic = 2;

			// Token: 0x04000944 RID: 2372
			public const int msoidlefPriority = 4;

			// Token: 0x04000945 RID: 2373
			public const int msoidlefAll = -1;

			// Token: 0x04000946 RID: 2374
			public const int msoloopMain = -1;

			// Token: 0x04000947 RID: 2375
			public const int msoloopFocusWait = 1;

			// Token: 0x04000948 RID: 2376
			public const int msoloopDoEvents = 2;

			// Token: 0x04000949 RID: 2377
			public const int msoloopDebug = 3;

			// Token: 0x0400094A RID: 2378
			public const int msoloopModalForm = 4;

			// Token: 0x0400094B RID: 2379
			public const int msoloopModalAlert = 5;

			// Token: 0x0400094C RID: 2380
			public const int msocstateModal = 1;

			// Token: 0x0400094D RID: 2381
			public const int msocstateRedrawOff = 2;

			// Token: 0x0400094E RID: 2382
			public const int msocstateWarningsOff = 3;

			// Token: 0x0400094F RID: 2383
			public const int msocstateRecording = 4;

			// Token: 0x04000950 RID: 2384
			public const int msoccontextAll = 0;

			// Token: 0x04000951 RID: 2385
			public const int msoccontextMine = 1;

			// Token: 0x04000952 RID: 2386
			public const int msoccontextOthers = 2;

			// Token: 0x04000953 RID: 2387
			public const int msogacActive = 0;

			// Token: 0x04000954 RID: 2388
			public const int msogacTracking = 1;

			// Token: 0x04000955 RID: 2389
			public const int msogacTrackingOrActive = 2;

			// Token: 0x04000956 RID: 2390
			public const int msocWindowFrameToplevel = 0;

			// Token: 0x04000957 RID: 2391
			public const int msocWindowFrameOwner = 1;

			// Token: 0x04000958 RID: 2392
			public const int msocWindowComponent = 2;

			// Token: 0x04000959 RID: 2393
			public const int msocWindowDlgOwner = 3;
		}

		// Token: 0x0200006E RID: 110
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class TOOLINFO_T
		{
			// Token: 0x0400095A RID: 2394
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.TOOLINFO_T));

			// Token: 0x0400095B RID: 2395
			public int uFlags;

			// Token: 0x0400095C RID: 2396
			public IntPtr hwnd;

			// Token: 0x0400095D RID: 2397
			public IntPtr uId;

			// Token: 0x0400095E RID: 2398
			public NativeMethodsWindows.RECT rect;

			// Token: 0x0400095F RID: 2399
			public IntPtr hinst;

			// Token: 0x04000960 RID: 2400
			public string lpszText;

			// Token: 0x04000961 RID: 2401
			public IntPtr lParam;
		}

		// Token: 0x0200006F RID: 111
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagDVTARGETDEVICE
		{
			// Token: 0x04000962 RID: 2402
			[MarshalAs(UnmanagedType.U4)]
			public int tdSize;

			// Token: 0x04000963 RID: 2403
			[MarshalAs(UnmanagedType.U2)]
			public short tdDriverNameOffset;

			// Token: 0x04000964 RID: 2404
			[MarshalAs(UnmanagedType.U2)]
			public short tdDeviceNameOffset;

			// Token: 0x04000965 RID: 2405
			[MarshalAs(UnmanagedType.U2)]
			public short tdPortNameOffset;

			// Token: 0x04000966 RID: 2406
			[MarshalAs(UnmanagedType.U2)]
			public short tdExtDevmodeOffset;
		}

		// Token: 0x02000070 RID: 112
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public struct TV_ITEM
		{
			// Token: 0x04000967 RID: 2407
			public int mask;

			// Token: 0x04000968 RID: 2408
			public IntPtr hItem;

			// Token: 0x04000969 RID: 2409
			public int state;

			// Token: 0x0400096A RID: 2410
			public int stateMask;

			// Token: 0x0400096B RID: 2411
			public IntPtr pszText;

			// Token: 0x0400096C RID: 2412
			public int cchTextMax;

			// Token: 0x0400096D RID: 2413
			public int iImage;

			// Token: 0x0400096E RID: 2414
			public int iSelectedImage;

			// Token: 0x0400096F RID: 2415
			public int cChildren;

			// Token: 0x04000970 RID: 2416
			public IntPtr lParam;
		}

		// Token: 0x02000071 RID: 113
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public struct TV_INSERTSTRUCT
		{
			// Token: 0x04000971 RID: 2417
			public IntPtr hParent;

			// Token: 0x04000972 RID: 2418
			public IntPtr hInsertAfter;

			// Token: 0x04000973 RID: 2419
			public int item_mask;

			// Token: 0x04000974 RID: 2420
			public int item_hItem;

			// Token: 0x04000975 RID: 2421
			public int item_state;

			// Token: 0x04000976 RID: 2422
			public int item_stateMask;

			// Token: 0x04000977 RID: 2423
			public IntPtr item_pszText;

			// Token: 0x04000978 RID: 2424
			public int item_cchTextMax;

			// Token: 0x04000979 RID: 2425
			public int item_iImage;

			// Token: 0x0400097A RID: 2426
			public int item_iSelectedImage;

			// Token: 0x0400097B RID: 2427
			public int item_cChildren;

			// Token: 0x0400097C RID: 2428
			public IntPtr item_lParam;
		}

		// Token: 0x02000072 RID: 114
		public struct NMTREEVIEW
		{
			// Token: 0x0400097D RID: 2429
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x0400097E RID: 2430
			public int action;

			// Token: 0x0400097F RID: 2431
			public NativeMethodsWindows.TV_ITEM itemOld;

			// Token: 0x04000980 RID: 2432
			public NativeMethodsWindows.TV_ITEM itemNew;

			// Token: 0x04000981 RID: 2433
			public int ptDrag_X;

			// Token: 0x04000982 RID: 2434
			public int ptDrag_Y;
		}

		// Token: 0x02000073 RID: 115
		[StructLayout(LayoutKind.Sequential)]
		public class NMTVDISPINFO
		{
			// Token: 0x04000983 RID: 2435
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x04000984 RID: 2436
			public NativeMethodsWindows.TV_ITEM item;
		}

		// Token: 0x02000074 RID: 116
		[StructLayout(LayoutKind.Sequential)]
		public sealed class POINTL
		{
			// Token: 0x04000985 RID: 2437
			public int x;

			// Token: 0x04000986 RID: 2438
			public int y;
		}

		// Token: 0x02000075 RID: 117
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct HIGHCONTRAST
		{
			// Token: 0x04000987 RID: 2439
			public int cbSize;

			// Token: 0x04000988 RID: 2440
			public int dwFlags;

			// Token: 0x04000989 RID: 2441
			public string lpszDefaultScheme;
		}

		// Token: 0x02000076 RID: 118
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct HIGHCONTRAST_I
		{
			// Token: 0x0400098A RID: 2442
			public int cbSize;

			// Token: 0x0400098B RID: 2443
			public int dwFlags;

			// Token: 0x0400098C RID: 2444
			public IntPtr lpszDefaultScheme;
		}

		// Token: 0x02000077 RID: 119
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class TCITEM_T
		{
			// Token: 0x0400098D RID: 2445
			public int mask;

			// Token: 0x0400098E RID: 2446
			public int dwState;

			// Token: 0x0400098F RID: 2447
			public int dwStateMask;

			// Token: 0x04000990 RID: 2448
			public string pszText;

			// Token: 0x04000991 RID: 2449
			public int cchTextMax;

			// Token: 0x04000992 RID: 2450
			public int iImage;

			// Token: 0x04000993 RID: 2451
			public IntPtr lParam;
		}

		// Token: 0x02000078 RID: 120
		[StructLayout(LayoutKind.Sequential)]
		public sealed class STATDATA
		{
			// Token: 0x04000994 RID: 2452
			[MarshalAs(UnmanagedType.U4)]
			public int advf;

			// Token: 0x04000995 RID: 2453
			[MarshalAs(UnmanagedType.U4)]
			public int dwConnection;
		}

		// Token: 0x02000079 RID: 121
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagDISPPARAMS
		{
			// Token: 0x04000996 RID: 2454
			public IntPtr rgvarg;

			// Token: 0x04000997 RID: 2455
			public IntPtr rgdispidNamedArgs;

			// Token: 0x04000998 RID: 2456
			[MarshalAs(UnmanagedType.U4)]
			public int cArgs;

			// Token: 0x04000999 RID: 2457
			[MarshalAs(UnmanagedType.U4)]
			public int cNamedArgs;
		}

		// Token: 0x0200007A RID: 122
		public enum tagINVOKEKIND
		{
			// Token: 0x0400099B RID: 2459
			INVOKE_FUNC = 1,
			// Token: 0x0400099C RID: 2460
			INVOKE_PROPERTYGET,
			// Token: 0x0400099D RID: 2461
			INVOKE_PROPERTYPUT = 4,
			// Token: 0x0400099E RID: 2462
			INVOKE_PROPERTYPUTREF = 8
		}

		// Token: 0x0200007B RID: 123
		[StructLayout(LayoutKind.Sequential)]
		public class tagEXCEPINFO
		{
			// Token: 0x0400099F RID: 2463
			[MarshalAs(UnmanagedType.U2)]
			public short wCode;

			// Token: 0x040009A0 RID: 2464
			[MarshalAs(UnmanagedType.U2)]
			public short wReserved;

			// Token: 0x040009A1 RID: 2465
			[MarshalAs(UnmanagedType.BStr)]
			public string bstrSource;

			// Token: 0x040009A2 RID: 2466
			[MarshalAs(UnmanagedType.BStr)]
			public string bstrDescription;

			// Token: 0x040009A3 RID: 2467
			[MarshalAs(UnmanagedType.BStr)]
			public string bstrHelpFile;

			// Token: 0x040009A4 RID: 2468
			[MarshalAs(UnmanagedType.U4)]
			public int dwHelpContext;

			// Token: 0x040009A5 RID: 2469
			public IntPtr pvReserved;

			// Token: 0x040009A6 RID: 2470
			public IntPtr pfnDeferredFillIn;

			// Token: 0x040009A7 RID: 2471
			[MarshalAs(UnmanagedType.U4)]
			public int scode;
		}

		// Token: 0x0200007C RID: 124
		public enum tagDESCKIND
		{
			// Token: 0x040009A9 RID: 2473
			DESCKIND_NONE,
			// Token: 0x040009AA RID: 2474
			DESCKIND_FUNCDESC,
			// Token: 0x040009AB RID: 2475
			DESCKIND_VARDESC,
			// Token: 0x040009AC RID: 2476
			DESCKIND_TYPECOMP,
			// Token: 0x040009AD RID: 2477
			DESCKIND_IMPLICITAPPOBJ,
			// Token: 0x040009AE RID: 2478
			DESCKIND_MAX
		}

		// Token: 0x0200007D RID: 125
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagFUNCDESC
		{
			// Token: 0x040009AF RID: 2479
			public int memid;

			// Token: 0x040009B0 RID: 2480
			[MarshalAs(UnmanagedType.U2)]
			public short lprgscode;

			// Token: 0x040009B1 RID: 2481
			public IntPtr lprgelemdescParam;

			// Token: 0x040009B2 RID: 2482
			public int funckind;

			// Token: 0x040009B3 RID: 2483
			public int invkind;

			// Token: 0x040009B4 RID: 2484
			public int callconv;

			// Token: 0x040009B5 RID: 2485
			[MarshalAs(UnmanagedType.I2)]
			public short cParams;

			// Token: 0x040009B6 RID: 2486
			[MarshalAs(UnmanagedType.I2)]
			public short cParamsOpt;

			// Token: 0x040009B7 RID: 2487
			[MarshalAs(UnmanagedType.I2)]
			public short oVft;

			// Token: 0x040009B8 RID: 2488
			[MarshalAs(UnmanagedType.I2)]
			public short cScodes;

			// Token: 0x040009B9 RID: 2489
			public NativeMethodsWindows.value_tagELEMDESC elemdescFunc;

			// Token: 0x040009BA RID: 2490
			[MarshalAs(UnmanagedType.U2)]
			public short wFuncFlags;
		}

		// Token: 0x0200007E RID: 126
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagVARDESC
		{
			// Token: 0x040009BB RID: 2491
			public int memid;

			// Token: 0x040009BC RID: 2492
			public IntPtr lpstrSchema;

			// Token: 0x040009BD RID: 2493
			public IntPtr unionMember;

			// Token: 0x040009BE RID: 2494
			public NativeMethodsWindows.value_tagELEMDESC elemdescVar;

			// Token: 0x040009BF RID: 2495
			[MarshalAs(UnmanagedType.U2)]
			public short wVarFlags;

			// Token: 0x040009C0 RID: 2496
			public int varkind;
		}

		// Token: 0x0200007F RID: 127
		public struct value_tagELEMDESC
		{
			// Token: 0x040009C1 RID: 2497
			public NativeMethodsWindows.tagTYPEDESC tdesc;

			// Token: 0x040009C2 RID: 2498
			public NativeMethodsWindows.tagPARAMDESC paramdesc;
		}

		// Token: 0x02000080 RID: 128
		public struct WINDOWPOS
		{
			// Token: 0x040009C3 RID: 2499
			public IntPtr hwnd;

			// Token: 0x040009C4 RID: 2500
			public IntPtr hwndInsertAfter;

			// Token: 0x040009C5 RID: 2501
			public int x;

			// Token: 0x040009C6 RID: 2502
			public int y;

			// Token: 0x040009C7 RID: 2503
			public int cx;

			// Token: 0x040009C8 RID: 2504
			public int cy;

			// Token: 0x040009C9 RID: 2505
			public int flags;
		}

		// Token: 0x02000081 RID: 129
		[StructLayout(LayoutKind.Sequential)]
		public class DRAWITEMSTRUCT
		{
			// Token: 0x040009CA RID: 2506
			public int CtlType;

			// Token: 0x040009CB RID: 2507
			public int CtlID;

			// Token: 0x040009CC RID: 2508
			public int itemID;

			// Token: 0x040009CD RID: 2509
			public int itemAction;

			// Token: 0x040009CE RID: 2510
			public int itemState;

			// Token: 0x040009CF RID: 2511
			public IntPtr hwndItem;

			// Token: 0x040009D0 RID: 2512
			public IntPtr hDC;

			// Token: 0x040009D1 RID: 2513
			public NativeMethodsWindows.RECT rcItem;

			// Token: 0x040009D2 RID: 2514
			public IntPtr itemData;
		}

		// Token: 0x02000082 RID: 130
		[StructLayout(LayoutKind.Sequential)]
		public class MEASUREITEMSTRUCT
		{
			// Token: 0x040009D3 RID: 2515
			public int CtlType;

			// Token: 0x040009D4 RID: 2516
			public int CtlID;

			// Token: 0x040009D5 RID: 2517
			public int itemID;

			// Token: 0x040009D6 RID: 2518
			public int itemWidth;

			// Token: 0x040009D7 RID: 2519
			public int itemHeight;

			// Token: 0x040009D8 RID: 2520
			public IntPtr itemData;
		}

		// Token: 0x02000083 RID: 131
		[StructLayout(LayoutKind.Sequential)]
		public class HELPINFO
		{
			// Token: 0x040009D9 RID: 2521
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.HELPINFO));

			// Token: 0x040009DA RID: 2522
			public int iContextType;

			// Token: 0x040009DB RID: 2523
			public int iCtrlId;

			// Token: 0x040009DC RID: 2524
			public IntPtr hItemHandle;

			// Token: 0x040009DD RID: 2525
			public int dwContextId;

			// Token: 0x040009DE RID: 2526
			public NativeMethodsWindows.POINT MousePos;
		}

		// Token: 0x02000084 RID: 132
		[StructLayout(LayoutKind.Sequential)]
		public class ACCEL
		{
			// Token: 0x040009DF RID: 2527
			public byte fVirt;

			// Token: 0x040009E0 RID: 2528
			public short key;

			// Token: 0x040009E1 RID: 2529
			public short cmd;
		}

		// Token: 0x02000085 RID: 133
		[StructLayout(LayoutKind.Sequential)]
		public class MINMAXINFO
		{
			// Token: 0x040009E2 RID: 2530
			public NativeMethodsWindows.POINT ptReserved;

			// Token: 0x040009E3 RID: 2531
			public NativeMethodsWindows.POINT ptMaxSize;

			// Token: 0x040009E4 RID: 2532
			public NativeMethodsWindows.POINT ptMaxPosition;

			// Token: 0x040009E5 RID: 2533
			public NativeMethodsWindows.POINT ptMinTrackSize;

			// Token: 0x040009E6 RID: 2534
			public NativeMethodsWindows.POINT ptMaxTrackSize;
		}

		// Token: 0x02000086 RID: 134
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class CREATESTRUCT
		{
			// Token: 0x040009E7 RID: 2535
			public IntPtr lpCreateParams;

			// Token: 0x040009E8 RID: 2536
			public IntPtr hInstance;

			// Token: 0x040009E9 RID: 2537
			public IntPtr hMenu;

			// Token: 0x040009EA RID: 2538
			public IntPtr hwndParent;

			// Token: 0x040009EB RID: 2539
			public int cy;

			// Token: 0x040009EC RID: 2540
			public int cx;

			// Token: 0x040009ED RID: 2541
			public int y;

			// Token: 0x040009EE RID: 2542
			public int x;

			// Token: 0x040009EF RID: 2543
			public int style;

			// Token: 0x040009F0 RID: 2544
			public string lpszName;

			// Token: 0x040009F1 RID: 2545
			public string lpszClass;

			// Token: 0x040009F2 RID: 2546
			public int dwExStyle;
		}

		// Token: 0x02000087 RID: 135
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("B196B28B-BAB4-101A-B69C-00AA00341D07")]
		[ComImport]
		public interface ISpecifyPropertyPages
		{
			// Token: 0x0600018E RID: 398
			void GetPages([Out] NativeMethodsWindows.tagCAUUID pPages);
		}

		// Token: 0x02000088 RID: 136
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagCAUUID
		{
			// Token: 0x040009F3 RID: 2547
			[MarshalAs(UnmanagedType.U4)]
			public int cElems;

			// Token: 0x040009F4 RID: 2548
			public IntPtr pElems;
		}

		// Token: 0x02000089 RID: 137
		public struct NMTOOLBAR
		{
			// Token: 0x040009F5 RID: 2549
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x040009F6 RID: 2550
			public int iItem;

			// Token: 0x040009F7 RID: 2551
			public NativeMethodsWindows.TBBUTTON tbButton;

			// Token: 0x040009F8 RID: 2552
			public int cchText;

			// Token: 0x040009F9 RID: 2553
			public IntPtr pszText;
		}

		// Token: 0x0200008A RID: 138
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct TBBUTTON
		{
			// Token: 0x040009FA RID: 2554
			public int iBitmap;

			// Token: 0x040009FB RID: 2555
			public int idCommand;

			// Token: 0x040009FC RID: 2556
			public byte fsState;

			// Token: 0x040009FD RID: 2557
			public byte fsStyle;

			// Token: 0x040009FE RID: 2558
			public byte bReserved0;

			// Token: 0x040009FF RID: 2559
			public byte bReserved1;

			// Token: 0x04000A00 RID: 2560
			public int dwData;

			// Token: 0x04000A01 RID: 2561
			public int iString;
		}

		// Token: 0x0200008B RID: 139
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class TOOLTIPTEXT
		{
			// Token: 0x04000A02 RID: 2562
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x04000A03 RID: 2563
			public IntPtr lpszText;

			// Token: 0x04000A04 RID: 2564
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
			public string szText;

			// Token: 0x04000A05 RID: 2565
			public IntPtr hinst;

			// Token: 0x04000A06 RID: 2566
			public int uFlags;
		}

		// Token: 0x0200008C RID: 140
		[StructLayout(LayoutKind.Sequential)]
		public class TOOLTIPTEXTA
		{
			// Token: 0x04000A07 RID: 2567
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x04000A08 RID: 2568
			public IntPtr lpszText;

			// Token: 0x04000A09 RID: 2569
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
			public string szText;

			// Token: 0x04000A0A RID: 2570
			public IntPtr hinst;

			// Token: 0x04000A0B RID: 2571
			public int uFlags;
		}

		// Token: 0x0200008D RID: 141
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public struct TBBUTTONINFO
		{
			// Token: 0x04000A0C RID: 2572
			public int cbSize;

			// Token: 0x04000A0D RID: 2573
			public int dwMask;

			// Token: 0x04000A0E RID: 2574
			public int idCommand;

			// Token: 0x04000A0F RID: 2575
			public int iImage;

			// Token: 0x04000A10 RID: 2576
			public byte fsState;

			// Token: 0x04000A11 RID: 2577
			public byte fsStyle;

			// Token: 0x04000A12 RID: 2578
			public short cx;

			// Token: 0x04000A13 RID: 2579
			public IntPtr lParam;

			// Token: 0x04000A14 RID: 2580
			public IntPtr pszText;

			// Token: 0x04000A15 RID: 2581
			public int cchTest;
		}

		// Token: 0x0200008E RID: 142
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class TV_HITTESTINFO
		{
			// Token: 0x04000A16 RID: 2582
			public int pt_x;

			// Token: 0x04000A17 RID: 2583
			public int pt_y;

			// Token: 0x04000A18 RID: 2584
			public int flags;

			// Token: 0x04000A19 RID: 2585
			public IntPtr hItem;
		}

		// Token: 0x0200008F RID: 143
		[StructLayout(LayoutKind.Sequential)]
		public class NMTVCUSTOMDRAW
		{
			// Token: 0x04000A1A RID: 2586
			public NativeMethodsWindows.NMCUSTOMDRAW nmcd;

			// Token: 0x04000A1B RID: 2587
			public int clrText;

			// Token: 0x04000A1C RID: 2588
			public int clrTextBk;

			// Token: 0x04000A1D RID: 2589
			public int iLevel;
		}

		// Token: 0x02000090 RID: 144
		public struct NMCUSTOMDRAW
		{
			// Token: 0x04000A1E RID: 2590
			public NativeMethodsWindows.NMHDR nmcd;

			// Token: 0x04000A1F RID: 2591
			public int dwDrawStage;

			// Token: 0x04000A20 RID: 2592
			public IntPtr hdc;

			// Token: 0x04000A21 RID: 2593
			public NativeMethodsWindows.RECT rc;

			// Token: 0x04000A22 RID: 2594
			public int dwItemSpec;

			// Token: 0x04000A23 RID: 2595
			public int uItemState;

			// Token: 0x04000A24 RID: 2596
			public IntPtr lItemlParam;
		}

		// Token: 0x02000091 RID: 145
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class MCHITTESTINFO
		{
			// Token: 0x04000A25 RID: 2597
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.MCHITTESTINFO));

			// Token: 0x04000A26 RID: 2598
			public int pt_x;

			// Token: 0x04000A27 RID: 2599
			public int pt_y;

			// Token: 0x04000A28 RID: 2600
			public int uHit;

			// Token: 0x04000A29 RID: 2601
			public short st_wYear;

			// Token: 0x04000A2A RID: 2602
			public short st_wMonth;

			// Token: 0x04000A2B RID: 2603
			public short st_wDayOfWeek;

			// Token: 0x04000A2C RID: 2604
			public short st_wDay;

			// Token: 0x04000A2D RID: 2605
			public short st_wHour;

			// Token: 0x04000A2E RID: 2606
			public short st_wMinute;

			// Token: 0x04000A2F RID: 2607
			public short st_wSecond;

			// Token: 0x04000A30 RID: 2608
			public short st_wMilliseconds;
		}

		// Token: 0x02000092 RID: 146
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMSELCHANGE
		{
			// Token: 0x04000A31 RID: 2609
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000A32 RID: 2610
			public NativeMethodsWindows.SYSTEMTIME stSelStart;

			// Token: 0x04000A33 RID: 2611
			public NativeMethodsWindows.SYSTEMTIME stSelEnd;
		}

		// Token: 0x02000093 RID: 147
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMDAYSTATE
		{
			// Token: 0x04000A34 RID: 2612
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000A35 RID: 2613
			public NativeMethodsWindows.SYSTEMTIME stStart;

			// Token: 0x04000A36 RID: 2614
			public int cDayState;

			// Token: 0x04000A37 RID: 2615
			public IntPtr prgDayState;
		}

		// Token: 0x02000094 RID: 148
		public struct NMLVCUSTOMDRAW
		{
			// Token: 0x04000A38 RID: 2616
			public NativeMethodsWindows.NMCUSTOMDRAW nmcd;

			// Token: 0x04000A39 RID: 2617
			public int clrText;

			// Token: 0x04000A3A RID: 2618
			public int clrTextBk;

			// Token: 0x04000A3B RID: 2619
			public int iSubItem;
		}

		// Token: 0x02000095 RID: 149
		[StructLayout(LayoutKind.Sequential)]
		public class NMLVKEYDOWN
		{
			// Token: 0x04000A3C RID: 2620
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x04000A3D RID: 2621
			public short wVKey;

			// Token: 0x04000A3E RID: 2622
			public uint flags;
		}

		// Token: 0x02000096 RID: 150
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class LVHITTESTINFO
		{
			// Token: 0x04000A3F RID: 2623
			public int pt_x;

			// Token: 0x04000A40 RID: 2624
			public int pt_y;

			// Token: 0x04000A41 RID: 2625
			public int flags;

			// Token: 0x04000A42 RID: 2626
			public int iItem;

			// Token: 0x04000A43 RID: 2627
			public int iSubItem;
		}

		// Token: 0x02000097 RID: 151
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class LVCOLUMN_T
		{
			// Token: 0x04000A44 RID: 2628
			public int mask;

			// Token: 0x04000A45 RID: 2629
			public int fmt;

			// Token: 0x04000A46 RID: 2630
			public int cx;

			// Token: 0x04000A47 RID: 2631
			public string pszText;

			// Token: 0x04000A48 RID: 2632
			public int cchTextMax;

			// Token: 0x04000A49 RID: 2633
			public int iSubItem;

			// Token: 0x04000A4A RID: 2634
			public int iImage;

			// Token: 0x04000A4B RID: 2635
			public int iOrder;
		}

		// Token: 0x02000098 RID: 152
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public struct LVFINDINFO
		{
			// Token: 0x04000A4C RID: 2636
			public int flags;

			// Token: 0x04000A4D RID: 2637
			public string psz;

			// Token: 0x04000A4E RID: 2638
			public IntPtr lParam;

			// Token: 0x04000A4F RID: 2639
			public int ptX;

			// Token: 0x04000A50 RID: 2640
			public int ptY;

			// Token: 0x04000A51 RID: 2641
			public int vkDirection;
		}

		// Token: 0x02000099 RID: 153
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public struct LVITEM
		{
			// Token: 0x04000A52 RID: 2642
			public int mask;

			// Token: 0x04000A53 RID: 2643
			public int iItem;

			// Token: 0x04000A54 RID: 2644
			public int iSubItem;

			// Token: 0x04000A55 RID: 2645
			public int state;

			// Token: 0x04000A56 RID: 2646
			public int stateMask;

			// Token: 0x04000A57 RID: 2647
			public string pszText;

			// Token: 0x04000A58 RID: 2648
			public int cchTextMax;

			// Token: 0x04000A59 RID: 2649
			public int iImage;

			// Token: 0x04000A5A RID: 2650
			public IntPtr lParam;

			// Token: 0x04000A5B RID: 2651
			public int iIndent;
		}

		// Token: 0x0200009A RID: 154
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public struct LVITEM_NOTEXT
		{
			// Token: 0x04000A5C RID: 2652
			public int mask;

			// Token: 0x04000A5D RID: 2653
			public int iItem;

			// Token: 0x04000A5E RID: 2654
			public int iSubItem;

			// Token: 0x04000A5F RID: 2655
			public int state;

			// Token: 0x04000A60 RID: 2656
			public int stateMask;

			// Token: 0x04000A61 RID: 2657
			public IntPtr pszText;

			// Token: 0x04000A62 RID: 2658
			public int cchTextMax;

			// Token: 0x04000A63 RID: 2659
			public int iImage;

			// Token: 0x04000A64 RID: 2660
			public IntPtr lParam;

			// Token: 0x04000A65 RID: 2661
			public int iIndent;
		}

		// Token: 0x0200009B RID: 155
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		public class LVCOLUMN
		{
			// Token: 0x04000A66 RID: 2662
			public int mask;

			// Token: 0x04000A67 RID: 2663
			public int fmt;

			// Token: 0x04000A68 RID: 2664
			public int cx;

			// Token: 0x04000A69 RID: 2665
			public IntPtr pszText;

			// Token: 0x04000A6A RID: 2666
			public int cchTextMax;

			// Token: 0x04000A6B RID: 2667
			public int iSubItem;

			// Token: 0x04000A6C RID: 2668
			public int iImage;

			// Token: 0x04000A6D RID: 2669
			public int iOrder;
		}

		// Token: 0x0200009C RID: 156
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMLVDISPINFO
		{
			// Token: 0x04000A6E RID: 2670
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x04000A6F RID: 2671
			public NativeMethodsWindows.LVITEM item;
		}

		// Token: 0x0200009D RID: 157
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMLVDISPINFO_NOTEXT
		{
			// Token: 0x04000A70 RID: 2672
			public NativeMethodsWindows.NMHDR hdr;

			// Token: 0x04000A71 RID: 2673
			public NativeMethodsWindows.LVITEM_NOTEXT item;
		}

		// Token: 0x0200009E RID: 158
		[StructLayout(LayoutKind.Sequential)]
		public class CLIENTCREATESTRUCT
		{
			// Token: 0x0600019D RID: 413 RVA: 0x00007A8A File Offset: 0x00006A8A
			public CLIENTCREATESTRUCT(IntPtr hmenu, int idFirst)
			{
				this.hWindowMenu = hmenu;
				this.idFirstChild = idFirst;
			}

			// Token: 0x04000A72 RID: 2674
			public IntPtr hWindowMenu;

			// Token: 0x04000A73 RID: 2675
			public int idFirstChild;
		}

		// Token: 0x0200009F RID: 159
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMDATETIMECHANGE
		{
			// Token: 0x04000A74 RID: 2676
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000A75 RID: 2677
			public int dwFlags;

			// Token: 0x04000A76 RID: 2678
			public NativeMethodsWindows.SYSTEMTIME st;
		}

		// Token: 0x020000A0 RID: 160
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMDATETIMEFORMAT
		{
			// Token: 0x04000A77 RID: 2679
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000A78 RID: 2680
			public string pszFormat;

			// Token: 0x04000A79 RID: 2681
			public NativeMethodsWindows.SYSTEMTIME st;

			// Token: 0x04000A7A RID: 2682
			public string pszDisplay;

			// Token: 0x04000A7B RID: 2683
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string szDisplay;
		}

		// Token: 0x020000A1 RID: 161
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMDATETIMEFORMATQUERY
		{
			// Token: 0x04000A7C RID: 2684
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000A7D RID: 2685
			public string pszFormat;

			// Token: 0x04000A7E RID: 2686
			public NativeMethodsWindows.SIZE szMax;
		}

		// Token: 0x020000A2 RID: 162
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class NMDATETIMEWMKEYDOWN
		{
			// Token: 0x04000A7F RID: 2687
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000A80 RID: 2688
			public int nVirtKey;

			// Token: 0x04000A81 RID: 2689
			public string pszFormat;

			// Token: 0x04000A82 RID: 2690
			public NativeMethodsWindows.SYSTEMTIME st;
		}

		// Token: 0x020000A3 RID: 163
		[StructLayout(LayoutKind.Sequential)]
		public class COPYDATASTRUCT
		{
			// Token: 0x04000A83 RID: 2691
			public int dwData;

			// Token: 0x04000A84 RID: 2692
			public int cbData;

			// Token: 0x04000A85 RID: 2693
			public IntPtr lpData;
		}

		// Token: 0x020000A4 RID: 164
		[StructLayout(LayoutKind.Sequential)]
		public class NMHEADER
		{
			// Token: 0x04000A86 RID: 2694
			public IntPtr hwndFrom;

			// Token: 0x04000A87 RID: 2695
			public int idFrom;

			// Token: 0x04000A88 RID: 2696
			public int code;

			// Token: 0x04000A89 RID: 2697
			public int iItem;

			// Token: 0x04000A8A RID: 2698
			public int iButton;

			// Token: 0x04000A8B RID: 2699
			public IntPtr pItem;
		}

		// Token: 0x020000A5 RID: 165
		[StructLayout(LayoutKind.Sequential)]
		public class MOUSEHOOKSTRUCT
		{
			// Token: 0x04000A8C RID: 2700
			public int pt_x;

			// Token: 0x04000A8D RID: 2701
			public int pt_y;

			// Token: 0x04000A8E RID: 2702
			public IntPtr hWnd;

			// Token: 0x04000A8F RID: 2703
			public int wHitTestCode;

			// Token: 0x04000A90 RID: 2704
			public int dwExtraInfo;
		}

		// Token: 0x020000A6 RID: 166
		[StructLayout(LayoutKind.Sequential)]
		public class CHARRANGE
		{
			// Token: 0x04000A91 RID: 2705
			public int cpMin;

			// Token: 0x04000A92 RID: 2706
			public int cpMax;
		}

		// Token: 0x020000A7 RID: 167
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		public class CHARFORMATA
		{
			// Token: 0x04000A93 RID: 2707
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.CHARFORMATA));

			// Token: 0x04000A94 RID: 2708
			public int dwMask;

			// Token: 0x04000A95 RID: 2709
			public int dwEffects;

			// Token: 0x04000A96 RID: 2710
			public int yHeight;

			// Token: 0x04000A97 RID: 2711
			public int yOffset;

			// Token: 0x04000A98 RID: 2712
			public int crTextColor;

			// Token: 0x04000A99 RID: 2713
			public byte bCharSet;

			// Token: 0x04000A9A RID: 2714
			public byte bPitchAndFamily;

			// Token: 0x04000A9B RID: 2715
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			public char[] szFaceName = new char[32];
		}

		// Token: 0x020000A8 RID: 168
		[StructLayout(LayoutKind.Sequential)]
		public class TEXTRANGE
		{
			// Token: 0x04000A9C RID: 2716
			public NativeMethodsWindows.CHARRANGE chrg;

			// Token: 0x04000A9D RID: 2717
			public IntPtr lpstrText;
		}

		// Token: 0x020000A9 RID: 169
		[StructLayout(LayoutKind.Sequential, Pack = 4)]
		public class SELCHANGE
		{
			// Token: 0x04000A9E RID: 2718
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000A9F RID: 2719
			public NativeMethodsWindows.CHARRANGE chrg;

			// Token: 0x04000AA0 RID: 2720
			public int seltyp;
		}

		// Token: 0x020000AA RID: 170
		[StructLayout(LayoutKind.Sequential)]
		public class PARAFORMAT
		{
			// Token: 0x04000AA1 RID: 2721
			public int cbSize = Marshal.SizeOf(typeof(NativeMethodsWindows.PARAFORMAT));

			// Token: 0x04000AA2 RID: 2722
			public int dwMask;

			// Token: 0x04000AA3 RID: 2723
			public short wNumbering;

			// Token: 0x04000AA4 RID: 2724
			public short wReserved;

			// Token: 0x04000AA5 RID: 2725
			public int dxStartIndent;

			// Token: 0x04000AA6 RID: 2726
			public int dxRightIndent;

			// Token: 0x04000AA7 RID: 2727
			public int dxOffset;

			// Token: 0x04000AA8 RID: 2728
			public short wAlignment;

			// Token: 0x04000AA9 RID: 2729
			public short cTabCount;

			// Token: 0x04000AAA RID: 2730
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
			public int[] rgxTabs;
		}

		// Token: 0x020000AB RID: 171
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class FINDTEXT
		{
			// Token: 0x04000AAB RID: 2731
			public NativeMethodsWindows.CHARRANGE chrg;

			// Token: 0x04000AAC RID: 2732
			public string lpstrText;
		}

		// Token: 0x020000AC RID: 172
		[StructLayout(LayoutKind.Sequential)]
		public class REPASTESPECIAL
		{
			// Token: 0x04000AAD RID: 2733
			public int dwAspect;

			// Token: 0x04000AAE RID: 2734
			public int dwParam;
		}

		// Token: 0x020000AD RID: 173
		[StructLayout(LayoutKind.Sequential)]
		public class ENLINK
		{
			// Token: 0x04000AAF RID: 2735
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000AB0 RID: 2736
			public int msg;

			// Token: 0x04000AB1 RID: 2737
			public IntPtr wParam;

			// Token: 0x04000AB2 RID: 2738
			public IntPtr lParam;

			// Token: 0x04000AB3 RID: 2739
			public NativeMethodsWindows.CHARRANGE charrange;
		}

		// Token: 0x020000AE RID: 174
		public abstract class CharBuffer
		{
			// Token: 0x060001AD RID: 429 RVA: 0x00007B54 File Offset: 0x00006B54
			public static NativeMethodsWindows.CharBuffer CreateBuffer(int size)
			{
				NativeMethodsWindows.CharBuffer result;
				if (Marshal.SystemDefaultCharSize == 1)
				{
					result = new NativeMethodsWindows.AnsiCharBuffer(size);
				}
				else
				{
					result = new NativeMethodsWindows.UnicodeCharBuffer(size);
				}
				return result;
			}

			// Token: 0x060001AE RID: 430
			public abstract IntPtr AllocCoTaskMem();

			// Token: 0x060001AF RID: 431
			public abstract string GetString();

			// Token: 0x060001B0 RID: 432
			public abstract void PutCoTaskMem(IntPtr ptr);

			// Token: 0x060001B1 RID: 433
			public abstract void PutString(string s);
		}

		// Token: 0x020000AF RID: 175
		public class AnsiCharBuffer : NativeMethodsWindows.CharBuffer
		{
			// Token: 0x060001B3 RID: 435 RVA: 0x00007B8D File Offset: 0x00006B8D
			public AnsiCharBuffer(int size)
			{
				this.buffer = new byte[size];
			}

			// Token: 0x060001B4 RID: 436 RVA: 0x00007BA4 File Offset: 0x00006BA4
			public override IntPtr AllocCoTaskMem()
			{
				IntPtr intPtr = Marshal.AllocCoTaskMem(this.buffer.Length);
				Marshal.Copy(this.buffer, 0, intPtr, this.buffer.Length);
				return intPtr;
			}

			// Token: 0x060001B5 RID: 437 RVA: 0x00007BDC File Offset: 0x00006BDC
			public override string GetString()
			{
				int num = this.offset;
				while (num < this.buffer.Length && this.buffer[num] != 0)
				{
					num++;
				}
				string @string = Encoding.Default.GetString(this.buffer, this.offset, num - this.offset);
				if (num < this.buffer.Length)
				{
					num++;
				}
				this.offset = num;
				return @string;
			}

			// Token: 0x060001B6 RID: 438 RVA: 0x00007C58 File Offset: 0x00006C58
			public override void PutCoTaskMem(IntPtr ptr)
			{
				Marshal.Copy(ptr, this.buffer, 0, this.buffer.Length);
				this.offset = 0;
			}

			// Token: 0x060001B7 RID: 439 RVA: 0x00007C78 File Offset: 0x00006C78
			public override void PutString(string s)
			{
				byte[] bytes = Encoding.Default.GetBytes(s);
				int num = Math.Min(bytes.Length, this.buffer.Length - this.offset);
				Array.Copy(bytes, 0, this.buffer, this.offset, num);
				this.offset += num;
				if (this.offset < this.buffer.Length)
				{
					this.buffer[this.offset++] = 0;
				}
			}

			// Token: 0x04000AB4 RID: 2740
			internal byte[] buffer;

			// Token: 0x04000AB5 RID: 2741
			internal int offset;
		}

		// Token: 0x020000B0 RID: 176
		public class UnicodeCharBuffer : NativeMethodsWindows.CharBuffer
		{
			// Token: 0x060001B8 RID: 440 RVA: 0x00007CFD File Offset: 0x00006CFD
			public UnicodeCharBuffer(int size)
			{
				this.buffer = new char[size];
			}

			// Token: 0x060001B9 RID: 441 RVA: 0x00007D14 File Offset: 0x00006D14
			public override IntPtr AllocCoTaskMem()
			{
				IntPtr intPtr = Marshal.AllocCoTaskMem(this.buffer.Length * 2);
				Marshal.Copy(this.buffer, 0, intPtr, this.buffer.Length);
				return intPtr;
			}

			// Token: 0x060001BA RID: 442 RVA: 0x00007D50 File Offset: 0x00006D50
			public override string GetString()
			{
				int num = this.offset;
				while (num < this.buffer.Length && this.buffer[num] != '\0')
				{
					num++;
				}
				string result = new string(this.buffer, this.offset, num - this.offset);
				if (num < this.buffer.Length)
				{
					num++;
				}
				this.offset = num;
				return result;
			}

			// Token: 0x060001BB RID: 443 RVA: 0x00007DC7 File Offset: 0x00006DC7
			public override void PutCoTaskMem(IntPtr ptr)
			{
				Marshal.Copy(ptr, this.buffer, 0, this.buffer.Length);
				this.offset = 0;
			}

			// Token: 0x060001BC RID: 444 RVA: 0x00007DE8 File Offset: 0x00006DE8
			public override void PutString(string s)
			{
				int num = Math.Min(s.Length, this.buffer.Length - this.offset);
				s.CopyTo(0, this.buffer, this.offset, num);
				this.offset += num;
				if (this.offset < this.buffer.Length)
				{
					this.buffer[this.offset++] = '\0';
				}
			}

			// Token: 0x04000AB6 RID: 2742
			internal char[] buffer;

			// Token: 0x04000AB7 RID: 2743
			internal int offset;
		}

		// Token: 0x020000B1 RID: 177
		[StructLayout(LayoutKind.Sequential)]
		public class ENDROPFILES
		{
			// Token: 0x04000AB8 RID: 2744
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000AB9 RID: 2745
			public IntPtr hDrop;

			// Token: 0x04000ABA RID: 2746
			public int cp;

			// Token: 0x04000ABB RID: 2747
			public bool fProtected;
		}

		// Token: 0x020000B2 RID: 178
		[StructLayout(LayoutKind.Sequential)]
		public class REQRESIZE
		{
			// Token: 0x04000ABC RID: 2748
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000ABD RID: 2749
			public NativeMethodsWindows.RECT rc;
		}

		// Token: 0x020000B3 RID: 179
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		public class ENPROTECTED
		{
			// Token: 0x04000ABE RID: 2750
			public NativeMethodsWindows.NMHDR nmhdr;

			// Token: 0x04000ABF RID: 2751
			public int msg;

			// Token: 0x04000AC0 RID: 2752
			public IntPtr wParam;

			// Token: 0x04000AC1 RID: 2753
			public IntPtr lParam;

			// Token: 0x04000AC2 RID: 2754
			public NativeMethodsWindows.CHARRANGE chrg;
		}

		// Token: 0x020000B4 RID: 180
		public class ActiveX
		{
			// Token: 0x04000AC3 RID: 2755
			public const int OCM__BASE = 8192;

			// Token: 0x04000AC4 RID: 2756
			public const int DISPID_VALUE = 0;

			// Token: 0x04000AC5 RID: 2757
			public const int DISPID_UNKNOWN = -1;

			// Token: 0x04000AC6 RID: 2758
			public const int DISPID_AUTOSIZE = -500;

			// Token: 0x04000AC7 RID: 2759
			public const int DISPID_BACKCOLOR = -501;

			// Token: 0x04000AC8 RID: 2760
			public const int DISPID_BACKSTYLE = -502;

			// Token: 0x04000AC9 RID: 2761
			public const int DISPID_BORDERCOLOR = -503;

			// Token: 0x04000ACA RID: 2762
			public const int DISPID_BORDERSTYLE = -504;

			// Token: 0x04000ACB RID: 2763
			public const int DISPID_BORDERWIDTH = -505;

			// Token: 0x04000ACC RID: 2764
			public const int DISPID_DRAWMODE = -507;

			// Token: 0x04000ACD RID: 2765
			public const int DISPID_DRAWSTYLE = -508;

			// Token: 0x04000ACE RID: 2766
			public const int DISPID_DRAWWIDTH = -509;

			// Token: 0x04000ACF RID: 2767
			public const int DISPID_FILLCOLOR = -510;

			// Token: 0x04000AD0 RID: 2768
			public const int DISPID_FILLSTYLE = -511;

			// Token: 0x04000AD1 RID: 2769
			public const int DISPID_FONT = -512;

			// Token: 0x04000AD2 RID: 2770
			public const int DISPID_FORECOLOR = -513;

			// Token: 0x04000AD3 RID: 2771
			public const int DISPID_ENABLED = -514;

			// Token: 0x04000AD4 RID: 2772
			public const int DISPID_HWND = -515;

			// Token: 0x04000AD5 RID: 2773
			public const int DISPID_TABSTOP = -516;

			// Token: 0x04000AD6 RID: 2774
			public const int DISPID_TEXT = -517;

			// Token: 0x04000AD7 RID: 2775
			public const int DISPID_CAPTION = -518;

			// Token: 0x04000AD8 RID: 2776
			public const int DISPID_BORDERVISIBLE = -519;

			// Token: 0x04000AD9 RID: 2777
			public const int DISPID_APPEARANCE = -520;

			// Token: 0x04000ADA RID: 2778
			public const int DISPID_MOUSEPOINTER = -521;

			// Token: 0x04000ADB RID: 2779
			public const int DISPID_MOUSEICON = -522;

			// Token: 0x04000ADC RID: 2780
			public const int DISPID_PICTURE = -523;

			// Token: 0x04000ADD RID: 2781
			public const int DISPID_VALID = -524;

			// Token: 0x04000ADE RID: 2782
			public const int DISPID_READYSTATE = -525;

			// Token: 0x04000ADF RID: 2783
			public const int DISPID_REFRESH = -550;

			// Token: 0x04000AE0 RID: 2784
			public const int DISPID_DOCLICK = -551;

			// Token: 0x04000AE1 RID: 2785
			public const int DISPID_ABOUTBOX = -552;

			// Token: 0x04000AE2 RID: 2786
			public const int DISPID_CLICK = -600;

			// Token: 0x04000AE3 RID: 2787
			public const int DISPID_DBLCLICK = -601;

			// Token: 0x04000AE4 RID: 2788
			public const int DISPID_KEYDOWN = -602;

			// Token: 0x04000AE5 RID: 2789
			public const int DISPID_KEYPRESS = -603;

			// Token: 0x04000AE6 RID: 2790
			public const int DISPID_KEYUP = -604;

			// Token: 0x04000AE7 RID: 2791
			public const int DISPID_MOUSEDOWN = -605;

			// Token: 0x04000AE8 RID: 2792
			public const int DISPID_MOUSEMOVE = -606;

			// Token: 0x04000AE9 RID: 2793
			public const int DISPID_MOUSEUP = -607;

			// Token: 0x04000AEA RID: 2794
			public const int DISPID_ERROREVENT = -608;

			// Token: 0x04000AEB RID: 2795
			public const int DISPID_RIGHTTOLEFT = -611;

			// Token: 0x04000AEC RID: 2796
			public const int DISPID_READYSTATECHANGE = -609;

			// Token: 0x04000AED RID: 2797
			public const int DISPID_AMBIENT_BACKCOLOR = -701;

			// Token: 0x04000AEE RID: 2798
			public const int DISPID_AMBIENT_DISPLAYNAME = -702;

			// Token: 0x04000AEF RID: 2799
			public const int DISPID_AMBIENT_FONT = -703;

			// Token: 0x04000AF0 RID: 2800
			public const int DISPID_AMBIENT_FORECOLOR = -704;

			// Token: 0x04000AF1 RID: 2801
			public const int DISPID_AMBIENT_LOCALEID = -705;

			// Token: 0x04000AF2 RID: 2802
			public const int DISPID_AMBIENT_MESSAGEREFLECT = -706;

			// Token: 0x04000AF3 RID: 2803
			public const int DISPID_AMBIENT_SCALEUNITS = -707;

			// Token: 0x04000AF4 RID: 2804
			public const int DISPID_AMBIENT_TEXTALIGN = -708;

			// Token: 0x04000AF5 RID: 2805
			public const int DISPID_AMBIENT_USERMODE = -709;

			// Token: 0x04000AF6 RID: 2806
			public const int DISPID_AMBIENT_UIDEAD = -710;

			// Token: 0x04000AF7 RID: 2807
			public const int DISPID_AMBIENT_SHOWGRABHANDLES = -711;

			// Token: 0x04000AF8 RID: 2808
			public const int DISPID_AMBIENT_SHOWHATCHING = -712;

			// Token: 0x04000AF9 RID: 2809
			public const int DISPID_AMBIENT_DISPLAYASDEFAULT = -713;

			// Token: 0x04000AFA RID: 2810
			public const int DISPID_AMBIENT_SUPPORTSMNEMONICS = -714;

			// Token: 0x04000AFB RID: 2811
			public const int DISPID_AMBIENT_AUTOCLIP = -715;

			// Token: 0x04000AFC RID: 2812
			public const int DISPID_AMBIENT_APPEARANCE = -716;

			// Token: 0x04000AFD RID: 2813
			public const int DISPID_AMBIENT_PALETTE = -726;

			// Token: 0x04000AFE RID: 2814
			public const int DISPID_AMBIENT_TRANSFERPRIORITY = -728;

			// Token: 0x04000AFF RID: 2815
			public const int DISPID_AMBIENT_RIGHTTOLEFT = -732;

			// Token: 0x04000B00 RID: 2816
			public const int DISPID_Name = -800;

			// Token: 0x04000B01 RID: 2817
			public const int DISPID_Delete = -801;

			// Token: 0x04000B02 RID: 2818
			public const int DISPID_Object = -802;

			// Token: 0x04000B03 RID: 2819
			public const int DISPID_Parent = -803;

			// Token: 0x04000B04 RID: 2820
			public const int DVASPECT_CONTENT = 1;

			// Token: 0x04000B05 RID: 2821
			public const int DVASPECT_THUMBNAIL = 2;

			// Token: 0x04000B06 RID: 2822
			public const int DVASPECT_ICON = 4;

			// Token: 0x04000B07 RID: 2823
			public const int DVASPECT_DOCPRINT = 8;

			// Token: 0x04000B08 RID: 2824
			public const int OLEMISC_RECOMPOSEONRESIZE = 1;

			// Token: 0x04000B09 RID: 2825
			public const int OLEMISC_ONLYICONIC = 2;

			// Token: 0x04000B0A RID: 2826
			public const int OLEMISC_INSERTNOTREPLACE = 4;

			// Token: 0x04000B0B RID: 2827
			public const int OLEMISC_STATIC = 8;

			// Token: 0x04000B0C RID: 2828
			public const int OLEMISC_CANTLINKINSIDE = 16;

			// Token: 0x04000B0D RID: 2829
			public const int OLEMISC_CANLINKBYOLE1 = 32;

			// Token: 0x04000B0E RID: 2830
			public const int OLEMISC_ISLINKOBJECT = 64;

			// Token: 0x04000B0F RID: 2831
			public const int OLEMISC_INSIDEOUT = 128;

			// Token: 0x04000B10 RID: 2832
			public const int OLEMISC_ACTIVATEWHENVISIBLE = 256;

			// Token: 0x04000B11 RID: 2833
			public const int OLEMISC_RENDERINGISDEVICEINDEPENDENT = 512;

			// Token: 0x04000B12 RID: 2834
			public const int OLEMISC_INVISIBLEATRUNTIME = 1024;

			// Token: 0x04000B13 RID: 2835
			public const int OLEMISC_ALWAYSRUN = 2048;

			// Token: 0x04000B14 RID: 2836
			public const int OLEMISC_ACTSLIKEBUTTON = 4096;

			// Token: 0x04000B15 RID: 2837
			public const int OLEMISC_ACTSLIKELABEL = 8192;

			// Token: 0x04000B16 RID: 2838
			public const int OLEMISC_NOUIACTIVATE = 16384;

			// Token: 0x04000B17 RID: 2839
			public const int OLEMISC_ALIGNABLE = 32768;

			// Token: 0x04000B18 RID: 2840
			public const int OLEMISC_SIMPLEFRAME = 65536;

			// Token: 0x04000B19 RID: 2841
			public const int OLEMISC_SETCLIENTSITEFIRST = 131072;

			// Token: 0x04000B1A RID: 2842
			public const int OLEMISC_IMEMODE = 262144;

			// Token: 0x04000B1B RID: 2843
			public const int OLEMISC_IGNOREACTIVATEWHENVISIBLE = 524288;

			// Token: 0x04000B1C RID: 2844
			public const int OLEMISC_WANTSTOMENUMERGE = 1048576;

			// Token: 0x04000B1D RID: 2845
			public const int OLEMISC_SUPPORTSMULTILEVELUNDO = 2097152;

			// Token: 0x04000B1E RID: 2846
			public const int QACONTAINER_SHOWHATCHING = 1;

			// Token: 0x04000B1F RID: 2847
			public const int QACONTAINER_SHOWGRABHANDLES = 2;

			// Token: 0x04000B20 RID: 2848
			public const int QACONTAINER_USERMODE = 4;

			// Token: 0x04000B21 RID: 2849
			public const int QACONTAINER_DISPLAYASDEFAULT = 8;

			// Token: 0x04000B22 RID: 2850
			public const int QACONTAINER_UIDEAD = 16;

			// Token: 0x04000B23 RID: 2851
			public const int QACONTAINER_AUTOCLIP = 32;

			// Token: 0x04000B24 RID: 2852
			public const int QACONTAINER_MESSAGEREFLECT = 64;

			// Token: 0x04000B25 RID: 2853
			public const int QACONTAINER_SUPPORTSMNEMONICS = 128;

			// Token: 0x04000B26 RID: 2854
			public const int XFORMCOORDS_POSITION = 1;

			// Token: 0x04000B27 RID: 2855
			public const int XFORMCOORDS_SIZE = 2;

			// Token: 0x04000B28 RID: 2856
			public const int XFORMCOORDS_HIMETRICTOCONTAINER = 4;

			// Token: 0x04000B29 RID: 2857
			public const int XFORMCOORDS_CONTAINERTOHIMETRIC = 8;

			// Token: 0x04000B2A RID: 2858
			public const int PROPCAT_Nil = -1;

			// Token: 0x04000B2B RID: 2859
			public const int PROPCAT_Misc = -2;

			// Token: 0x04000B2C RID: 2860
			public const int PROPCAT_Font = -3;

			// Token: 0x04000B2D RID: 2861
			public const int PROPCAT_Position = -4;

			// Token: 0x04000B2E RID: 2862
			public const int PROPCAT_Appearance = -5;

			// Token: 0x04000B2F RID: 2863
			public const int PROPCAT_Behavior = -6;

			// Token: 0x04000B30 RID: 2864
			public const int PROPCAT_Data = -7;

			// Token: 0x04000B31 RID: 2865
			public const int PROPCAT_List = -8;

			// Token: 0x04000B32 RID: 2866
			public const int PROPCAT_Text = -9;

			// Token: 0x04000B33 RID: 2867
			public const int PROPCAT_Scale = -10;

			// Token: 0x04000B34 RID: 2868
			public const int PROPCAT_DDE = -11;

			// Token: 0x04000B35 RID: 2869
			public const int GC_WCH_SIBLING = 1;

			// Token: 0x04000B36 RID: 2870
			public const int GC_WCH_CONTAINER = 2;

			// Token: 0x04000B37 RID: 2871
			public const int GC_WCH_CONTAINED = 3;

			// Token: 0x04000B38 RID: 2872
			public const int GC_WCH_ALL = 4;

			// Token: 0x04000B39 RID: 2873
			public const int GC_WCH_FREVERSEDIR = 134217728;

			// Token: 0x04000B3A RID: 2874
			public const int GC_WCH_FONLYNEXT = 268435456;

			// Token: 0x04000B3B RID: 2875
			public const int GC_WCH_FONLYPREV = 536870912;

			// Token: 0x04000B3C RID: 2876
			public const int GC_WCH_FSELECTED = 1073741824;

			// Token: 0x04000B3D RID: 2877
			public const int OLECONTF_EMBEDDINGS = 1;

			// Token: 0x04000B3E RID: 2878
			public const int OLECONTF_LINKS = 2;

			// Token: 0x04000B3F RID: 2879
			public const int OLECONTF_OTHERS = 4;

			// Token: 0x04000B40 RID: 2880
			public const int OLECONTF_ONLYUSER = 8;

			// Token: 0x04000B41 RID: 2881
			public const int OLECONTF_ONLYIFRUNNING = 16;

			// Token: 0x04000B42 RID: 2882
			public const int ALIGN_MIN = 0;

			// Token: 0x04000B43 RID: 2883
			public const int ALIGN_NO_CHANGE = 0;

			// Token: 0x04000B44 RID: 2884
			public const int ALIGN_TOP = 1;

			// Token: 0x04000B45 RID: 2885
			public const int ALIGN_BOTTOM = 2;

			// Token: 0x04000B46 RID: 2886
			public const int ALIGN_LEFT = 3;

			// Token: 0x04000B47 RID: 2887
			public const int ALIGN_RIGHT = 4;

			// Token: 0x04000B48 RID: 2888
			public const int ALIGN_MAX = 4;

			// Token: 0x04000B49 RID: 2889
			public const int OLEVERBATTRIB_NEVERDIRTIES = 1;

			// Token: 0x04000B4A RID: 2890
			public const int OLEVERBATTRIB_ONCONTAINERMENU = 2;

			// Token: 0x04000B4B RID: 2891
			public static Guid IID_IUnknown = new Guid("{00000000-0000-0000-C000-000000000046}");
		}

		// Token: 0x020000B5 RID: 181
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public class Util
		{
			// Token: 0x060001C2 RID: 450 RVA: 0x00007E98 File Offset: 0x00006E98
			public static int MAKELONG(int low, int high)
			{
				return high << 16 | (low & 65535);
			}

			// Token: 0x060001C3 RID: 451 RVA: 0x00007EB8 File Offset: 0x00006EB8
			public static IntPtr MAKELPARAM(int low, int high)
			{
				return (IntPtr)(high << 16 | (low & 65535));
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x00007EDC File Offset: 0x00006EDC
			public static int HIWORD(int n)
			{
				return n >> 16 & 65535;
			}

			// Token: 0x060001C5 RID: 453 RVA: 0x00007EF8 File Offset: 0x00006EF8
			public static int HIWORD(IntPtr n)
			{
				return NativeMethodsWindows.Util.HIWORD((int)n);
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x00007F18 File Offset: 0x00006F18
			public static int LOWORD(int n)
			{
				return n & 65535;
			}

			// Token: 0x060001C7 RID: 455 RVA: 0x00007F34 File Offset: 0x00006F34
			public static int LOWORD(IntPtr n)
			{
				return NativeMethodsWindows.Util.LOWORD((int)n);
			}

			// Token: 0x060001C8 RID: 456 RVA: 0x00007F54 File Offset: 0x00006F54
			public static int SignedHIWORD(IntPtr n)
			{
				return NativeMethodsWindows.Util.SignedHIWORD((int)n);
			}

			// Token: 0x060001C9 RID: 457 RVA: 0x00007F74 File Offset: 0x00006F74
			public static int SignedLOWORD(IntPtr n)
			{
				return NativeMethodsWindows.Util.SignedLOWORD((int)n);
			}

			// Token: 0x060001CA RID: 458 RVA: 0x00007F94 File Offset: 0x00006F94
			public static int SignedHIWORD(int n)
			{
				return (int)((short)(n >> 16 & 65535));
			}

			// Token: 0x060001CB RID: 459 RVA: 0x00007FB4 File Offset: 0x00006FB4
			public static int SignedLOWORD(int n)
			{
				return (int)((short)(n & 65535));
			}

			// Token: 0x060001CC RID: 460 RVA: 0x00007FD0 File Offset: 0x00006FD0
			public static int GetPInvokeStringLength(string s)
			{
				int result;
				if (s == null)
				{
					result = 0;
				}
				else if (Marshal.SystemDefaultCharSize == 2)
				{
					result = s.Length;
				}
				else if (s.Length == 0)
				{
					result = 0;
				}
				else if (s.IndexOf('\0') > -1)
				{
					result = NativeMethodsWindows.Util.GetEmbededNullStringLengthAnsi(s);
				}
				else
				{
					result = NativeMethodsWindows.Util.lstrlen(s);
				}
				return result;
			}

			// Token: 0x060001CD RID: 461 RVA: 0x00008044 File Offset: 0x00007044
			private static int GetEmbededNullStringLengthAnsi(string s)
			{
				int num = s.IndexOf('\0');
				int result;
				if (num > -1)
				{
					string s2 = s.Substring(0, num);
					string s3 = s.Substring(num + 1);
					result = NativeMethodsWindows.Util.GetPInvokeStringLength(s2) + NativeMethodsWindows.Util.GetEmbededNullStringLengthAnsi(s3) + 1;
				}
				else
				{
					result = NativeMethodsWindows.Util.GetPInvokeStringLength(s);
				}
				return result;
			}

			// Token: 0x060001CE RID: 462
			[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
			private static extern int lstrlen(string s);

			// Token: 0x060001CF RID: 463
			[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
			internal static extern int RegisterWindowMessage(string msg);
		}

		// Token: 0x020000B6 RID: 182
		public enum tagTYPEKIND
		{
			// Token: 0x04000B4D RID: 2893
			TKIND_ENUM,
			// Token: 0x04000B4E RID: 2894
			TKIND_RECORD,
			// Token: 0x04000B4F RID: 2895
			TKIND_MODULE,
			// Token: 0x04000B50 RID: 2896
			TKIND_INTERFACE,
			// Token: 0x04000B51 RID: 2897
			TKIND_DISPATCH,
			// Token: 0x04000B52 RID: 2898
			TKIND_COCLASS,
			// Token: 0x04000B53 RID: 2899
			TKIND_ALIAS,
			// Token: 0x04000B54 RID: 2900
			TKIND_UNION,
			// Token: 0x04000B55 RID: 2901
			TKIND_MAX
		}

		// Token: 0x020000B7 RID: 183
		[StructLayout(LayoutKind.Sequential)]
		public class tagTLIBATTR
		{
			// Token: 0x04000B56 RID: 2902
			public Guid guid;

			// Token: 0x04000B57 RID: 2903
			[MarshalAs(UnmanagedType.U4)]
			public int lcid;

			// Token: 0x04000B58 RID: 2904
			public NativeMethodsWindows.tagSYSKIND syskind;

			// Token: 0x04000B59 RID: 2905
			[MarshalAs(UnmanagedType.U2)]
			public short wMajorVerNum;

			// Token: 0x04000B5A RID: 2906
			[MarshalAs(UnmanagedType.U2)]
			public short wMinorVerNum;

			// Token: 0x04000B5B RID: 2907
			[MarshalAs(UnmanagedType.U2)]
			public short wLibFlags;
		}

		// Token: 0x020000B8 RID: 184
		[StructLayout(LayoutKind.Sequential)]
		public class tagTYPEDESC
		{
			// Token: 0x04000B5C RID: 2908
			public IntPtr unionMember;

			// Token: 0x04000B5D RID: 2909
			public short vt;
		}

		// Token: 0x020000B9 RID: 185
		public struct tagPARAMDESC
		{
			// Token: 0x04000B5E RID: 2910
			public IntPtr pparamdescex;

			// Token: 0x04000B5F RID: 2911
			[MarshalAs(UnmanagedType.U2)]
			public short wParamFlags;
		}

		// Token: 0x020000BA RID: 186
		public sealed class CommonHandles
		{
			// Token: 0x04000B60 RID: 2912
			public static readonly int Accelerator = NativeMethodsWindows.HandleCollector.RegisterType("Accelerator", 80, 50);

			// Token: 0x04000B61 RID: 2913
			public static readonly int Cursor = NativeMethodsWindows.HandleCollector.RegisterType("Cursor", 20, 500);

			// Token: 0x04000B62 RID: 2914
			public static readonly int EMF = NativeMethodsWindows.HandleCollector.RegisterType("EnhancedMetaFile", 20, 500);

			// Token: 0x04000B63 RID: 2915
			public static readonly int Find = NativeMethodsWindows.HandleCollector.RegisterType("Find", 0, 1000);

			// Token: 0x04000B64 RID: 2916
			public static readonly int GDI = NativeMethodsWindows.HandleCollector.RegisterType("GDI", 90, 50);

			// Token: 0x04000B65 RID: 2917
			public static readonly int HDC = NativeMethodsWindows.HandleCollector.RegisterType("HDC", 100, 2);

			// Token: 0x04000B66 RID: 2918
			public static readonly int Icon = NativeMethodsWindows.HandleCollector.RegisterType("Icon", 20, 500);

			// Token: 0x04000B67 RID: 2919
			public static readonly int Kernel = NativeMethodsWindows.HandleCollector.RegisterType("Kernel", 0, 1000);

			// Token: 0x04000B68 RID: 2920
			public static readonly int Menu = NativeMethodsWindows.HandleCollector.RegisterType("Menu", 30, 1000);

			// Token: 0x04000B69 RID: 2921
			public static readonly int Window = NativeMethodsWindows.HandleCollector.RegisterType("Window", 5, 1000);
		}

		// Token: 0x020000BB RID: 187
		public sealed class HandleCollector
		{
			// Token: 0x14000002 RID: 2
			// (add) Token: 0x060001D5 RID: 469 RVA: 0x00008194 File Offset: 0x00007194
			// (remove) Token: 0x060001D6 RID: 470 RVA: 0x000081AB File Offset: 0x000071AB
			public static event NativeMethodsWindows.HandleChangeEventHandler HandleAdded;

			// Token: 0x14000003 RID: 3
			// (add) Token: 0x060001D7 RID: 471 RVA: 0x000081C2 File Offset: 0x000071C2
			// (remove) Token: 0x060001D8 RID: 472 RVA: 0x000081D9 File Offset: 0x000071D9
			public static event NativeMethodsWindows.HandleChangeEventHandler HandleRemoved;

			// Token: 0x060001D9 RID: 473 RVA: 0x000081F0 File Offset: 0x000071F0
			public static IntPtr Add(IntPtr handle, int type)
			{
				NativeMethodsWindows.HandleCollector.handleTypes[type - 1].Add(handle);
				return handle;
			}

			// Token: 0x060001DA RID: 474 RVA: 0x00008214 File Offset: 0x00007214
			public static int RegisterType(string typeName, int expense, int initialThreshold)
			{
				int result;
				lock (NativeMethodsWindows.HandleCollector.staticLock)
				{
					if (NativeMethodsWindows.HandleCollector.handleTypeCount == 0 || NativeMethodsWindows.HandleCollector.handleTypeCount == NativeMethodsWindows.HandleCollector.handleTypes.Length)
					{
						NativeMethodsWindows.HandleCollector.HandleType[] destinationArray = new NativeMethodsWindows.HandleCollector.HandleType[NativeMethodsWindows.HandleCollector.handleTypeCount + 10];
						if (NativeMethodsWindows.HandleCollector.handleTypes != null)
						{
							Array.Copy(NativeMethodsWindows.HandleCollector.handleTypes, 0, destinationArray, 0, NativeMethodsWindows.HandleCollector.handleTypeCount);
						}
						NativeMethodsWindows.HandleCollector.handleTypes = destinationArray;
					}
					NativeMethodsWindows.HandleCollector.handleTypes[NativeMethodsWindows.HandleCollector.handleTypeCount++] = new NativeMethodsWindows.HandleCollector.HandleType(typeName, expense, initialThreshold);
					result = NativeMethodsWindows.HandleCollector.handleTypeCount;
				}
				return result;
			}

			// Token: 0x060001DB RID: 475 RVA: 0x000082C4 File Offset: 0x000072C4
			public static IntPtr Remove(IntPtr handle, int type)
			{
				return NativeMethodsWindows.HandleCollector.handleTypes[type - 1].Remove(handle);
			}

			// Token: 0x04000B6A RID: 2922
			private static NativeMethodsWindows.HandleCollector.HandleType[] handleTypes = null;

			// Token: 0x04000B6B RID: 2923
			private static int handleTypeCount = 0;

			// Token: 0x04000B6C RID: 2924
			internal static object staticLock = new object();

			// Token: 0x020000BC RID: 188
			private class HandleType
			{
				// Token: 0x060001DE RID: 478 RVA: 0x00008305 File Offset: 0x00007305
				public HandleType(string name, int expense, int initialThreshold)
				{
					this.name = name;
					this.threshHold = initialThreshold;
					this.handleCount = 0;
					this.deltaPercent = 100 - expense;
				}

				// Token: 0x060001DF RID: 479 RVA: 0x00008338 File Offset: 0x00007338
				public void Add(IntPtr handle)
				{
					bool flag = false;
					lock (this)
					{
						this.handleCount++;
						flag = this.NeedCollection();
						lock (NativeMethodsWindows.HandleCollector.staticLock)
						{
							if (NativeMethodsWindows.HandleCollector.HandleAdded != null)
							{
								NativeMethodsWindows.HandleCollector.HandleAdded(this.name, handle, this.GetHandleCount());
							}
						}
						if (!flag || this.collecting)
						{
							return;
						}
					}
					if (flag)
					{
						try
						{
							this.collecting = true;
							GC.Collect();
							GC.WaitForPendingFinalizers();
							this.Collected();
						}
						finally
						{
							this.collecting = false;
						}
					}
				}

				// Token: 0x060001E0 RID: 480 RVA: 0x00008428 File Offset: 0x00007428
				public void Collected()
				{
					lock (this)
					{
						this.threshHold = this.handleCount + this.handleCount * this.deltaPercent / 100;
					}
				}

				// Token: 0x060001E1 RID: 481 RVA: 0x0000847C File Offset: 0x0000747C
				public int GetHandleCount()
				{
					int result;
					lock (this)
					{
						result = this.handleCount;
					}
					return result;
				}

				// Token: 0x060001E2 RID: 482 RVA: 0x000084B8 File Offset: 0x000074B8
				public bool NeedCollection()
				{
					bool result;
					lock (this)
					{
						result = (this.handleCount > this.threshHold);
					}
					return result;
				}

				// Token: 0x060001E3 RID: 483 RVA: 0x000084FC File Offset: 0x000074FC
				public IntPtr Remove(IntPtr handle)
				{
					lock (this)
					{
						this.handleCount--;
						lock (NativeMethodsWindows.HandleCollector.staticLock)
						{
							if (NativeMethodsWindows.HandleCollector.HandleRemoved != null)
							{
								NativeMethodsWindows.HandleCollector.HandleRemoved(this.name, handle, this.GetHandleCount());
							}
						}
					}
					return handle;
				}

				// Token: 0x04000B6F RID: 2927
				public readonly string name;

				// Token: 0x04000B70 RID: 2928
				private int threshHold;

				// Token: 0x04000B71 RID: 2929
				private int handleCount;

				// Token: 0x04000B72 RID: 2930
				private readonly int deltaPercent;

				// Token: 0x04000B73 RID: 2931
				private bool collecting = false;
			}
		}

		// Token: 0x020000BD RID: 189
		// (Invoke) Token: 0x060001E5 RID: 485
		public delegate void HandleChangeEventHandler(string handleType, IntPtr handleValue, int currentHandleCount);

		// Token: 0x020000BE RID: 190
		public enum tagSYSKIND
		{
			// Token: 0x04000B75 RID: 2933
			SYS_WIN16,
			// Token: 0x04000B76 RID: 2934
			SYS_MAC = 2
		}

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x060001E9 RID: 489
		public delegate bool MonitorEnumProc(IntPtr monitor, IntPtr hdc, IntPtr lprcMonitor, IntPtr lParam);

		// Token: 0x020000C0 RID: 192
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("A7ABA9C1-8983-11cf-8F20-00805F2CD064")]
		[ComImport]
		public interface IProvideMultipleClassInfo
		{
			// Token: 0x060001EC RID: 492
			[PreserveSig]
			UnsafeNativeMethods.ITypeInfo GetClassInfo();

			// Token: 0x060001ED RID: 493
			[PreserveSig]
			int GetGUID(int dwGuidKind, [In] [Out] ref Guid pGuid);

			// Token: 0x060001EE RID: 494
			[PreserveSig]
			int GetMultiTypeInfoCount([In] [Out] ref int pcti);

			// Token: 0x060001EF RID: 495
			[PreserveSig]
			int GetInfoOfIndex(int iti, int dwFlags, [In] [Out] ref UnsafeNativeMethods.ITypeInfo pTypeInfo, int pTIFlags, int pcdispidReserved, IntPtr piidPrimary, IntPtr piidSource);
		}

		// Token: 0x020000C1 RID: 193
		[StructLayout(LayoutKind.Sequential)]
		public class EVENTMSG
		{
			// Token: 0x04000B77 RID: 2935
			public int message;

			// Token: 0x04000B78 RID: 2936
			public IntPtr paramL;

			// Token: 0x04000B79 RID: 2937
			public IntPtr paramH;

			// Token: 0x04000B7A RID: 2938
			public int time;

			// Token: 0x04000B7B RID: 2939
			public IntPtr hwnd;
		}

		// Token: 0x020000C2 RID: 194
		[Guid("B196B283-BAB4-101A-B69C-00AA00341D07")]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[ComImport]
		public interface IProvideClassInfo
		{
			// Token: 0x060001F1 RID: 497
			[return: MarshalAs(UnmanagedType.Interface)]
			UnsafeNativeMethods.ITypeInfo GetClassInfo();
		}

		// Token: 0x020000C3 RID: 195
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagTYPEATTR
		{
			// Token: 0x060001F2 RID: 498 RVA: 0x00008594 File Offset: 0x00007594
			public NativeMethodsWindows.tagTYPEDESC Get_tdescAlias()
			{
				return new NativeMethodsWindows.tagTYPEDESC
				{
					unionMember = (IntPtr)this.tdescAlias_unionMember,
					vt = this.tdescAlias_vt
				};
			}

			// Token: 0x060001F3 RID: 499 RVA: 0x000085CC File Offset: 0x000075CC
			public NativeMethodsWindows.tagIDLDESC Get_idldescType()
			{
				return new NativeMethodsWindows.tagIDLDESC
				{
					dwReserved = this.idldescType_dwReserved,
					wIDLFlags = this.idldescType_wIDLFlags
				};
			}

			// Token: 0x04000B7C RID: 2940
			public Guid guid;

			// Token: 0x04000B7D RID: 2941
			[MarshalAs(UnmanagedType.U4)]
			public int lcid;

			// Token: 0x04000B7E RID: 2942
			[MarshalAs(UnmanagedType.U4)]
			public int dwReserved;

			// Token: 0x04000B7F RID: 2943
			public int memidConstructor;

			// Token: 0x04000B80 RID: 2944
			public int memidDestructor;

			// Token: 0x04000B81 RID: 2945
			public IntPtr lpstrSchema;

			// Token: 0x04000B82 RID: 2946
			[MarshalAs(UnmanagedType.U4)]
			public int cbSizeInstance;

			// Token: 0x04000B83 RID: 2947
			public int typekind;

			// Token: 0x04000B84 RID: 2948
			[MarshalAs(UnmanagedType.U2)]
			public short cFuncs;

			// Token: 0x04000B85 RID: 2949
			[MarshalAs(UnmanagedType.U2)]
			public short cVars;

			// Token: 0x04000B86 RID: 2950
			[MarshalAs(UnmanagedType.U2)]
			public short cImplTypes;

			// Token: 0x04000B87 RID: 2951
			[MarshalAs(UnmanagedType.U2)]
			public short cbSizeVft;

			// Token: 0x04000B88 RID: 2952
			[MarshalAs(UnmanagedType.U2)]
			public short cbAlignment;

			// Token: 0x04000B89 RID: 2953
			[MarshalAs(UnmanagedType.U2)]
			public short wTypeFlags;

			// Token: 0x04000B8A RID: 2954
			[MarshalAs(UnmanagedType.U2)]
			public short wMajorVerNum;

			// Token: 0x04000B8B RID: 2955
			[MarshalAs(UnmanagedType.U2)]
			public short wMinorVerNum;

			// Token: 0x04000B8C RID: 2956
			[MarshalAs(UnmanagedType.U4)]
			public int tdescAlias_unionMember;

			// Token: 0x04000B8D RID: 2957
			[MarshalAs(UnmanagedType.U2)]
			public short tdescAlias_vt;

			// Token: 0x04000B8E RID: 2958
			[MarshalAs(UnmanagedType.U4)]
			public int idldescType_dwReserved;

			// Token: 0x04000B8F RID: 2959
			[MarshalAs(UnmanagedType.U2)]
			public short idldescType_wIDLFlags;
		}

		// Token: 0x020000C4 RID: 196
		public enum tagVARFLAGS
		{
			// Token: 0x04000B91 RID: 2961
			VARFLAG_FREADONLY = 1,
			// Token: 0x04000B92 RID: 2962
			VARFLAG_FSOURCE,
			// Token: 0x04000B93 RID: 2963
			VARFLAG_FBINDABLE = 4,
			// Token: 0x04000B94 RID: 2964
			VARFLAG_FREQUESTEDIT = 8,
			// Token: 0x04000B95 RID: 2965
			VARFLAG_FDISPLAYBIND = 16,
			// Token: 0x04000B96 RID: 2966
			VARFLAG_FDEFAULTBIND = 32,
			// Token: 0x04000B97 RID: 2967
			VARFLAG_FHIDDEN = 64,
			// Token: 0x04000B98 RID: 2968
			VARFLAG_FDEFAULTCOLLELEM = 256,
			// Token: 0x04000B99 RID: 2969
			VARFLAG_FUIDEFAULT = 512,
			// Token: 0x04000B9A RID: 2970
			VARFLAG_FNONBROWSABLE = 1024,
			// Token: 0x04000B9B RID: 2971
			VARFLAG_FREPLACEABLE = 2048,
			// Token: 0x04000B9C RID: 2972
			VARFLAG_FIMMEDIATEBIND = 4096
		}

		// Token: 0x020000C5 RID: 197
		[StructLayout(LayoutKind.Sequential)]
		public sealed class tagELEMDESC
		{
			// Token: 0x04000B9D RID: 2973
			public NativeMethodsWindows.tagTYPEDESC tdesc;

			// Token: 0x04000B9E RID: 2974
			public NativeMethodsWindows.tagPARAMDESC paramdesc;
		}

		// Token: 0x020000C6 RID: 198
		public enum tagVARKIND
		{
			// Token: 0x04000BA0 RID: 2976
			VAR_PERINSTANCE,
			// Token: 0x04000BA1 RID: 2977
			VAR_STATIC,
			// Token: 0x04000BA2 RID: 2978
			VAR_CONST,
			// Token: 0x04000BA3 RID: 2979
			VAR_DISPATCH
		}

		// Token: 0x020000C7 RID: 199
		public struct tagIDLDESC
		{
			// Token: 0x04000BA4 RID: 2980
			[MarshalAs(UnmanagedType.U4)]
			public int dwReserved;

			// Token: 0x04000BA5 RID: 2981
			[MarshalAs(UnmanagedType.U2)]
			public short wIDLFlags;
		}

		// Token: 0x020000C8 RID: 200
		public struct RGBQUAD
		{
			// Token: 0x04000BA6 RID: 2982
			public byte rgbBlue;

			// Token: 0x04000BA7 RID: 2983
			public byte rgbGreen;

			// Token: 0x04000BA8 RID: 2984
			public byte rgbRed;

			// Token: 0x04000BA9 RID: 2985
			public byte rgbReserved;
		}

		// Token: 0x020000C9 RID: 201
		[StructLayout(LayoutKind.Sequential)]
		public class BITMAPINFO_ARRAY
		{
			// Token: 0x04000BAA RID: 2986
			public NativeMethodsWindows.BITMAPINFOHEADER bmiHeader = new NativeMethodsWindows.BITMAPINFOHEADER();

			// Token: 0x04000BAB RID: 2987
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
			public byte[] bmiColors;
		}

		// Token: 0x020000CA RID: 202
		public struct PALETTEENTRY
		{
			// Token: 0x04000BAC RID: 2988
			public byte peRed;

			// Token: 0x04000BAD RID: 2989
			public byte peGreen;

			// Token: 0x04000BAE RID: 2990
			public byte peBlue;

			// Token: 0x04000BAF RID: 2991
			public byte peFlags;
		}

		// Token: 0x020000CB RID: 203
		public struct BITMAPINFO_FLAT
		{
			// Token: 0x04000BB0 RID: 2992
			public int bmiHeader_biSize;

			// Token: 0x04000BB1 RID: 2993
			public int bmiHeader_biWidth;

			// Token: 0x04000BB2 RID: 2994
			public int bmiHeader_biHeight;

			// Token: 0x04000BB3 RID: 2995
			public short bmiHeader_biPlanes;

			// Token: 0x04000BB4 RID: 2996
			public short bmiHeader_biBitCount;

			// Token: 0x04000BB5 RID: 2997
			public int bmiHeader_biCompression;

			// Token: 0x04000BB6 RID: 2998
			public int bmiHeader_biSizeImage;

			// Token: 0x04000BB7 RID: 2999
			public int bmiHeader_biXPelsPerMeter;

			// Token: 0x04000BB8 RID: 3000
			public int bmiHeader_biYPelsPerMeter;

			// Token: 0x04000BB9 RID: 3001
			public int bmiHeader_biClrUsed;

			// Token: 0x04000BBA RID: 3002
			public int bmiHeader_biClrImportant;

			// Token: 0x04000BBB RID: 3003
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 1024)]
			public byte[] bmiColors;
		}
	}
}
