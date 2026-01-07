using System;
using SolrNet.Attributes;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000017 RID: 23
	public class Xml19324
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003FC4 File Offset: 0x000021C4
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00003FDB File Offset: 0x000021DB
		[SolrUniqueKey("id")]
		public long Id { get; set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00003FE4 File Offset: 0x000021E4
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00003FFB File Offset: 0x000021FB
		[SolrField("MA_LK")]
		public string MaLk { get; set; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004004 File Offset: 0x00002204
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x0000401B File Offset: 0x0000221B
		[SolrField("STT")]
		public int? Stt { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004024 File Offset: 0x00002224
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x0000403B File Offset: 0x0000223B
		[SolrField("Ma_BN")]
		public string MaBn { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00004044 File Offset: 0x00002244
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x0000405B File Offset: 0x0000225B
		[SolrField("HO_TEN")]
		public string HoTen { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00004064 File Offset: 0x00002264
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000407B File Offset: 0x0000227B
		[SolrField("NGAY_SINH")]
		public DateTime? NgaySinh { get; set; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004084 File Offset: 0x00002284
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000409B File Offset: 0x0000229B
		[SolrField("GIOI_TINH")]
		public int? GioiTinh { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000040A4 File Offset: 0x000022A4
		// (set) Token: 0x060000CE RID: 206 RVA: 0x000040BB File Offset: 0x000022BB
		[SolrField("DIA_CHI")]
		public string DiaChi { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000040C4 File Offset: 0x000022C4
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x000040DB File Offset: 0x000022DB
		[SolrField("MA_THE")]
		public string MaThe { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000040E4 File Offset: 0x000022E4
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000040FB File Offset: 0x000022FB
		[SolrField("MA_DKBD")]
		public string MaDkbd { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00004104 File Offset: 0x00002304
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x0000411B File Offset: 0x0000231B
		[SolrField("GT_THE_TU")]
		public DateTime? GtTheTu { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00004124 File Offset: 0x00002324
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x0000413B File Offset: 0x0000233B
		[SolrField("GT_THE_DEN")]
		public DateTime? GtTheDen { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00004144 File Offset: 0x00002344
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x0000415B File Offset: 0x0000235B
		[SolrField("TEN_BENH")]
		public string TenBenh { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00004164 File Offset: 0x00002364
		// (set) Token: 0x060000DA RID: 218 RVA: 0x0000417B File Offset: 0x0000237B
		[SolrField("MA_BENH")]
		public string MaBenh { get; set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004184 File Offset: 0x00002384
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000419B File Offset: 0x0000239B
		[SolrField("MA_BENHKHAC")]
		public string MaBenhkhac { get; set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000041A4 File Offset: 0x000023A4
		// (set) Token: 0x060000DE RID: 222 RVA: 0x000041BB File Offset: 0x000023BB
		[SolrField("MA_LYDO_VVIEN")]
		public int? MaLydoVvien { get; set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000041C4 File Offset: 0x000023C4
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000041DB File Offset: 0x000023DB
		[SolrField("MA_NOI_CHUYEN")]
		public string MaNoiChuyen { get; set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000041E4 File Offset: 0x000023E4
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x000041FB File Offset: 0x000023FB
		[SolrField("MA_TAI_NAN")]
		public string MaTaiNan { get; set; }

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00004204 File Offset: 0x00002404
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x0000421B File Offset: 0x0000241B
		[SolrField("NGAY_VAO")]
		public DateTime? NgayVao { get; set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00004224 File Offset: 0x00002424
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x0000423B File Offset: 0x0000243B
		[SolrField("NGAY_RA")]
		public DateTime? NgayRa { get; set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00004244 File Offset: 0x00002444
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0000425B File Offset: 0x0000245B
		[SolrField("SO_NGAY_DTRI")]
		public int? SoNgayDtri { get; set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00004264 File Offset: 0x00002464
		// (set) Token: 0x060000EA RID: 234 RVA: 0x0000427B File Offset: 0x0000247B
		[SolrField("KET_QUA_DTRI")]
		public int? KetQuaDtri { get; set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00004284 File Offset: 0x00002484
		// (set) Token: 0x060000EC RID: 236 RVA: 0x0000429B File Offset: 0x0000249B
		[SolrField("TINH_TRANG_RV")]
		public int? TinhTrangRv { get; set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000ED RID: 237 RVA: 0x000042A4 File Offset: 0x000024A4
		// (set) Token: 0x060000EE RID: 238 RVA: 0x000042BB File Offset: 0x000024BB
		[SolrField("NGAY_TTOAN")]
		public string NgayTtoan { get; set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000EF RID: 239 RVA: 0x000042C4 File Offset: 0x000024C4
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000042DB File Offset: 0x000024DB
		[SolrField("MUC_HUONG")]
		public float? MucHuong { get; set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x000042E4 File Offset: 0x000024E4
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x000042FB File Offset: 0x000024FB
		[SolrField("T_THUOC")]
		public long? TThuoc { get; set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00004304 File Offset: 0x00002504
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x0000431B File Offset: 0x0000251B
		[SolrField("T_VTYT")]
		public long? TVtyt { get; set; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00004324 File Offset: 0x00002524
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000433B File Offset: 0x0000253B
		[SolrField("T_TONGCHI")]
		public long? TTongchi { get; set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00004344 File Offset: 0x00002544
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000435B File Offset: 0x0000255B
		[SolrField("T_BNTT")]
		public long? TBntt { get; set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00004364 File Offset: 0x00002564
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000437B File Offset: 0x0000257B
		[SolrField("T_BHTT")]
		public long? TBhtt { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00004384 File Offset: 0x00002584
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000439B File Offset: 0x0000259B
		[SolrField("T_NGUONKHAC")]
		public long? TNguonkhac { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000043A4 File Offset: 0x000025A4
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000043BB File Offset: 0x000025BB
		[SolrField("T_NGOAIDS")]
		public long? TNgoaids { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000043C4 File Offset: 0x000025C4
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000043DB File Offset: 0x000025DB
		[SolrField("NAM_QT")]
		public int? NamQt { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000043E4 File Offset: 0x000025E4
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000043FB File Offset: 0x000025FB
		[SolrField("THANG_QT")]
		public int? ThangQt { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00004404 File Offset: 0x00002604
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000441B File Offset: 0x0000261B
		[SolrField("MA_LOAI_KCB")]
		public int? MaLoaiKcb { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00004424 File Offset: 0x00002624
		// (set) Token: 0x06000106 RID: 262 RVA: 0x0000443B File Offset: 0x0000263B
		[SolrField("MA_KHOA")]
		public string MaKhoa { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00004444 File Offset: 0x00002644
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000445B File Offset: 0x0000265B
		[SolrField("MA_CSKCB")]
		public string MaCskcb { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00004464 File Offset: 0x00002664
		// (set) Token: 0x0600010A RID: 266 RVA: 0x0000447B File Offset: 0x0000267B
		[SolrField("MA_KHUVUC")]
		public string MaKhuvuc { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00004484 File Offset: 0x00002684
		// (set) Token: 0x0600010C RID: 268 RVA: 0x0000449B File Offset: 0x0000269B
		[SolrField("MA_PTTT_QT")]
		public string MaPtttQt { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000044A4 File Offset: 0x000026A4
		// (set) Token: 0x0600010E RID: 270 RVA: 0x000044BB File Offset: 0x000026BB
		[SolrField("CAN_NANG")]
		public float? CanNang { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000044C4 File Offset: 0x000026C4
		// (set) Token: 0x06000110 RID: 272 RVA: 0x000044DB File Offset: 0x000026DB
		[SolrField("COSOKCB_ID")]
		public int CosokcbId { get; set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000111 RID: 273 RVA: 0x000044E4 File Offset: 0x000026E4
		// (set) Token: 0x06000112 RID: 274 RVA: 0x000044FB File Offset: 0x000026FB
		[SolrField("TINHTHANH_ID")]
		public int? TinhthanhId { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00004504 File Offset: 0x00002704
		// (set) Token: 0x06000114 RID: 276 RVA: 0x0000451B File Offset: 0x0000271B
		[SolrField("TRANGTHAI")]
		public int Trangthai { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00004524 File Offset: 0x00002724
		// (set) Token: 0x06000116 RID: 278 RVA: 0x0000453B File Offset: 0x0000273B
		[SolrField("HOSO_ID")]
		public long? HosoId { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00004544 File Offset: 0x00002744
		// (set) Token: 0x06000118 RID: 280 RVA: 0x0000455B File Offset: 0x0000275B
		[SolrField("KYGIAMDINH_ID")]
		public long? KygiamdinhId { get; set; }

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00004564 File Offset: 0x00002764
		// (set) Token: 0x0600011A RID: 282 RVA: 0x0000457B File Offset: 0x0000277B
		[SolrField("MIEUTA")]
		public string Mieuta { get; set; }

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00004584 File Offset: 0x00002784
		// (set) Token: 0x0600011C RID: 284 RVA: 0x0000459B File Offset: 0x0000279B
		[SolrField("STATUS")]
		public int? Status { get; set; }

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600011D RID: 285 RVA: 0x000045A4 File Offset: 0x000027A4
		// (set) Token: 0x0600011E RID: 286 RVA: 0x000045BB File Offset: 0x000027BB
		[SolrField("RESULTCHUNG")]
		public string Resultchung { get; set; }

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600011F RID: 287 RVA: 0x000045C4 File Offset: 0x000027C4
		// (set) Token: 0x06000120 RID: 288 RVA: 0x000045DB File Offset: 0x000027DB
		[SolrField("RESULTTHUOC")]
		public string Resultthuoc { get; set; }

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000121 RID: 289 RVA: 0x000045E4 File Offset: 0x000027E4
		// (set) Token: 0x06000122 RID: 290 RVA: 0x000045FB File Offset: 0x000027FB
		[SolrField("RESULTDICHVU")]
		public string Resultdichvu { get; set; }

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00004604 File Offset: 0x00002804
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000461B File Offset: 0x0000281B
		[SolrField("XUATTOAN")]
		public long? Xuattoan { get; set; }

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00004624 File Offset: 0x00002824
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000463B File Offset: 0x0000283B
		[SolrField("NGUOIGIAMDINH_ID")]
		public int? NguoigiamdinhId { get; set; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00004644 File Offset: 0x00002844
		// (set) Token: 0x06000128 RID: 296 RVA: 0x0000465B File Offset: 0x0000285B
		[SolrField("NGAYTHANHTOAN")]
		public DateTime? Ngaythanhtoan { get; set; }

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00004664 File Offset: 0x00002864
		// (set) Token: 0x0600012A RID: 298 RVA: 0x0000467B File Offset: 0x0000287B
		public long? DotgiamdinhId { get; set; }

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00004684 File Offset: 0x00002884
		// (set) Token: 0x0600012C RID: 300 RVA: 0x0000469B File Offset: 0x0000289B
		public int? Trongmau { get; set; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000046A4 File Offset: 0x000028A4
		// (set) Token: 0x0600012E RID: 302 RVA: 0x000046BB File Offset: 0x000028BB
		[SolrField("LOAI_BN")]
		public int? LoaiBn { get; set; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000046C4 File Offset: 0x000028C4
		// (set) Token: 0x06000130 RID: 304 RVA: 0x000046DB File Offset: 0x000028DB
		[SolrField("K_XETNGHIEM")]
		public long? KXetnghiem { get; set; }

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000131 RID: 305 RVA: 0x000046E4 File Offset: 0x000028E4
		// (set) Token: 0x06000132 RID: 306 RVA: 0x000046FB File Offset: 0x000028FB
		[SolrField("K_CDHATDCN")]
		public long? KCdhatdcn { get; set; }

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000133 RID: 307 RVA: 0x00004704 File Offset: 0x00002904
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000471B File Offset: 0x0000291B
		[SolrField("K_THUOC")]
		public long? KThuoc { get; set; }

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00004724 File Offset: 0x00002924
		// (set) Token: 0x06000136 RID: 310 RVA: 0x0000473B File Offset: 0x0000293B
		[SolrField("K_MAU")]
		public long? KMau { get; set; }

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00004744 File Offset: 0x00002944
		// (set) Token: 0x06000138 RID: 312 RVA: 0x0000475B File Offset: 0x0000295B
		[SolrField("K_THUTHUATPHAUTHUAT")]
		public long? KPttt { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00004764 File Offset: 0x00002964
		// (set) Token: 0x0600013A RID: 314 RVA: 0x0000477B File Offset: 0x0000297B
		[SolrField("K_VTYT")]
		public long? KVtyt { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00004784 File Offset: 0x00002984
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000479B File Offset: 0x0000299B
		[SolrField("H_DVKT")]
		public long? HDvkt { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600013D RID: 317 RVA: 0x000047A4 File Offset: 0x000029A4
		// (set) Token: 0x0600013E RID: 318 RVA: 0x000047BB File Offset: 0x000029BB
		[SolrField("H_THUOC")]
		public long? HThuoc { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600013F RID: 319 RVA: 0x000047C4 File Offset: 0x000029C4
		// (set) Token: 0x06000140 RID: 320 RVA: 0x000047DB File Offset: 0x000029DB
		[SolrField("H_VTYT")]
		public long? HVtyt { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000047E4 File Offset: 0x000029E4
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000047FB File Offset: 0x000029FB
		[SolrField("TIENKHAM")]
		public long? Tienkham { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00004804 File Offset: 0x00002A04
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000481B File Offset: 0x00002A1B
		[SolrField("VANCHUYEN")]
		public long? Vanchuyen { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00004824 File Offset: 0x00002A24
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000483B File Offset: 0x00002A3B
		[SolrField("TIENGIUONG")]
		public long? Tiengiuong { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00004844 File Offset: 0x00002A44
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000485B File Offset: 0x00002A5B
		public DateTime? Ngaynhan { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00004864 File Offset: 0x00002A64
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000487B File Offset: 0x00002A7B
		public string ResultchungTd { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00004884 File Offset: 0x00002A84
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000489B File Offset: 0x00002A9B
		public string ResultthuocTd { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000048A4 File Offset: 0x00002AA4
		// (set) Token: 0x0600014E RID: 334 RVA: 0x000048BB File Offset: 0x00002ABB
		public string ResultdichvuTd { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000048C4 File Offset: 0x00002AC4
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000048DB File Offset: 0x00002ADB
		public int? TrangthaiTd { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000048E4 File Offset: 0x00002AE4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000048FB File Offset: 0x00002AFB
		public string Ghichuhs { get; set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00004904 File Offset: 0x00002B04
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000491B File Offset: 0x00002B1B
		public short? Theodoi { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00004924 File Offset: 0x00002B24
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000493B File Offset: 0x00002B3B
		public short? Giamdinhtiep { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00004944 File Offset: 0x00002B44
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000495B File Offset: 0x00002B5B
		public short? Ketqua { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00004964 File Offset: 0x00002B64
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000497B File Offset: 0x00002B7B
		public int? Sttmau { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00004984 File Offset: 0x00002B84
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0000499B File Offset: 0x00002B9B
		public short? KetquaTd { get; set; }

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x0600015D RID: 349 RVA: 0x000049A4 File Offset: 0x00002BA4
		// (set) Token: 0x0600015E RID: 350 RVA: 0x000049BB File Offset: 0x00002BBB
		public int? MaLydoVvienTd { get; set; }

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000049C4 File Offset: 0x00002BC4
		// (set) Token: 0x06000160 RID: 352 RVA: 0x000049DB File Offset: 0x00002BDB
		public float? MucHuongTd { get; set; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000161 RID: 353 RVA: 0x000049E4 File Offset: 0x00002BE4
		// (set) Token: 0x06000162 RID: 354 RVA: 0x000049FB File Offset: 0x00002BFB
		public long? KXetnghiemQt { get; set; }

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00004A04 File Offset: 0x00002C04
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00004A1B File Offset: 0x00002C1B
		public long? KCdhatdcnQt { get; set; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00004A24 File Offset: 0x00002C24
		// (set) Token: 0x06000166 RID: 358 RVA: 0x00004A3B File Offset: 0x00002C3B
		public long? KThuocQt { get; set; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00004A44 File Offset: 0x00002C44
		// (set) Token: 0x06000168 RID: 360 RVA: 0x00004A5B File Offset: 0x00002C5B
		public long? KMauQt { get; set; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00004A64 File Offset: 0x00002C64
		// (set) Token: 0x0600016A RID: 362 RVA: 0x00004A7B File Offset: 0x00002C7B
		public long? KPtttQt { get; set; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00004A84 File Offset: 0x00002C84
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00004A9B File Offset: 0x00002C9B
		public long? KVtytQt { get; set; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00004AA4 File Offset: 0x00002CA4
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00004ABB File Offset: 0x00002CBB
		public long? HDvktQt { get; set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00004AC4 File Offset: 0x00002CC4
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00004ADB File Offset: 0x00002CDB
		public long? HThuocQt { get; set; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00004AE4 File Offset: 0x00002CE4
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00004AFB File Offset: 0x00002CFB
		public long? HVtytQt { get; set; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00004B04 File Offset: 0x00002D04
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00004B1B File Offset: 0x00002D1B
		public long? VanchuyenQt { get; set; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000175 RID: 373 RVA: 0x00004B24 File Offset: 0x00002D24
		// (set) Token: 0x06000176 RID: 374 RVA: 0x00004B3B File Offset: 0x00002D3B
		public long? TiengiuongQt { get; set; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00004B44 File Offset: 0x00002D44
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00004B5B File Offset: 0x00002D5B
		public long? TienkhamQt { get; set; }
	}
}
