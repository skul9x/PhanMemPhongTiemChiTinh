using System;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000006 RID: 6
	public class Schemas
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000026A4 File Offset: 0x000008A4
		public static TableSchema.Table Chiphi
		{
			get
			{
				return DataService.GetSchema("chiphi", "ORM");
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000026C8 File Offset: 0x000008C8
		public static TableSchema.Table DmucBenh
		{
			get
			{
				return DataService.GetSchema("dmuc_benh", "ORM");
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000026EC File Offset: 0x000008EC
		public static TableSchema.Table DmucBenhvien
		{
			get
			{
				return DataService.GetSchema("dmuc_benhvien", "ORM");
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x00002710 File Offset: 0x00000910
		public static TableSchema.Table DmucBhytChitraDacbiet
		{
			get
			{
				return DataService.GetSchema("dmuc_bhyt_chitra_dacbiet", "ORM");
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002734 File Offset: 0x00000934
		public static TableSchema.Table DmucCanhbao
		{
			get
			{
				return DataService.GetSchema("dmuc_canhbao", "ORM");
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002758 File Offset: 0x00000958
		public static TableSchema.Table DmucChidanKedonthuoc
		{
			get
			{
				return DataService.GetSchema("dmuc_chidan_kedonthuoc", "ORM");
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000277C File Offset: 0x0000097C
		public static TableSchema.Table DmucChung
		{
			get
			{
				return DataService.GetSchema("dmuc_chung", "ORM");
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000027A0 File Offset: 0x000009A0
		public static TableSchema.Table DmucDiachinh
		{
			get
			{
				return DataService.GetSchema("dmuc_diachinh", "ORM");
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000027C4 File Offset: 0x000009C4
		public static TableSchema.Table DmucDichvucl
		{
			get
			{
				return DataService.GetSchema("dmuc_dichvucls", "ORM");
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000027E8 File Offset: 0x000009E8
		public static TableSchema.Table DmucDichvuclsChitiet
		{
			get
			{
				return DataService.GetSchema("dmuc_dichvucls_chitiet", "ORM");
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000011 RID: 17 RVA: 0x0000280C File Offset: 0x00000A0C
		public static TableSchema.Table DmucDichvukcb
		{
			get
			{
				return DataService.GetSchema("dmuc_dichvukcb", "ORM");
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002830 File Offset: 0x00000A30
		public static TableSchema.Table DmucDoituongbhyt
		{
			get
			{
				return DataService.GetSchema("dmuc_doituongbhyt", "ORM");
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002854 File Offset: 0x00000A54
		public static TableSchema.Table DmucDoituongkcb
		{
			get
			{
				return DataService.GetSchema("dmuc_doituongkcb", "ORM");
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002878 File Offset: 0x00000A78
		public static TableSchema.Table DmucGoikham
		{
			get
			{
				return DataService.GetSchema("dmuc_goikham", "ORM");
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000015 RID: 21 RVA: 0x0000289C File Offset: 0x00000A9C
		public static TableSchema.Table DmucGoikhamChitiet
		{
			get
			{
				return DataService.GetSchema("dmuc_goikham_chitiet", "ORM");
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000028C0 File Offset: 0x00000AC0
		public static TableSchema.Table DmucKhoaphong
		{
			get
			{
				return DataService.GetSchema("dmuc_khoaphong", "ORM");
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000028E4 File Offset: 0x00000AE4
		public static TableSchema.Table DmucKieudmuc
		{
			get
			{
				return DataService.GetSchema("dmuc_kieudmuc", "ORM");
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002908 File Offset: 0x00000B08
		public static TableSchema.Table DmucKieukham
		{
			get
			{
				return DataService.GetSchema("dmuc_kieukham", "ORM");
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000292C File Offset: 0x00000B2C
		public static TableSchema.Table DmucLoaithuoc
		{
			get
			{
				return DataService.GetSchema("dmuc_loaithuoc", "ORM");
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002950 File Offset: 0x00000B50
		public static TableSchema.Table DmucNhanvien
		{
			get
			{
				return DataService.GetSchema("dmuc_nhanvien", "ORM");
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002974 File Offset: 0x00000B74
		public static TableSchema.Table DmucNhomcanlamsang
		{
			get
			{
				return DataService.GetSchema("dmuc_nhomcanlamsang", "ORM");
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002998 File Offset: 0x00000B98
		public static TableSchema.Table DmucNhomcanlamsangChitiet
		{
			get
			{
				return DataService.GetSchema("dmuc_nhomcanlamsang_chitiet", "ORM");
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000029BC File Offset: 0x00000BBC
		public static TableSchema.Table DmucNoiKCBBD
		{
			get
			{
				return DataService.GetSchema("dmuc_noiKCBBD", "ORM");
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600001E RID: 30 RVA: 0x000029E0 File Offset: 0x00000BE0
		public static TableSchema.Table DmucPhikemtheo
		{
			get
			{
				return DataService.GetSchema("dmuc_phikemtheo", "ORM");
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002A04 File Offset: 0x00000C04
		public static TableSchema.Table DmucThuoc
		{
			get
			{
				return DataService.GetSchema("dmuc_thuoc", "ORM");
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002A28 File Offset: 0x00000C28
		public static TableSchema.Table DynamicField
		{
			get
			{
				return DataService.GetSchema("DynamicFields", "ORM");
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002A4C File Offset: 0x00000C4C
		public static TableSchema.Table DynamicFieldUserCustomSize
		{
			get
			{
				return DataService.GetSchema("DynamicFieldUserCustomSize", "ORM");
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002A70 File Offset: 0x00000C70
		public static TableSchema.Table DynamicValue
		{
			get
			{
				return DataService.GetSchema("DynamicValues", "ORM");
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002A94 File Offset: 0x00000C94
		public static TableSchema.Table HoadonCapphat
		{
			get
			{
				return DataService.GetSchema("hoadon_capphat", "ORM");
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002AB8 File Offset: 0x00000CB8
		public static TableSchema.Table HoadonLog
		{
			get
			{
				return DataService.GetSchema("hoadon_logs", "ORM");
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002ADC File Offset: 0x00000CDC
		public static TableSchema.Table HoadonMau
		{
			get
			{
				return DataService.GetSchema("hoadon_mau", "ORM");
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002B00 File Offset: 0x00000D00
		public static TableSchema.Table HoadonTrangthai
		{
			get
			{
				return DataService.GetSchema("hoadon_trangthai", "ORM");
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002B24 File Offset: 0x00000D24
		public static TableSchema.Table KcbBenhAn
		{
			get
			{
				return DataService.GetSchema("kcb_benh_an", "ORM");
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002B48 File Offset: 0x00000D48
		public static TableSchema.Table KcbChandoanKetluan
		{
			get
			{
				return DataService.GetSchema("kcb_chandoan_ketluan", "ORM");
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002B6C File Offset: 0x00000D6C
		public static TableSchema.Table KcbChidinhcl
		{
			get
			{
				return DataService.GetSchema("kcb_chidinhcls", "ORM");
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002B90 File Offset: 0x00000D90
		public static TableSchema.Table KcbChidinhclsChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_chidinhcls_chitiet", "ORM");
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002BB4 File Offset: 0x00000DB4
		public static TableSchema.Table KcbDangkyKcb
		{
			get
			{
				return DataService.GetSchema("kcb_dangky_kcb", "ORM");
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002BD8 File Offset: 0x00000DD8
		public static TableSchema.Table KcbDangkySokham
		{
			get
			{
				return DataService.GetSchema("kcb_dangky_sokham", "ORM");
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002BFC File Offset: 0x00000DFC
		public static TableSchema.Table KcbDanhsachBenhnhan
		{
			get
			{
				return DataService.GetSchema("kcb_danhsach_benhnhan", "ORM");
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002C20 File Offset: 0x00000E20
		public static TableSchema.Table KcbDmucLuotkham
		{
			get
			{
				return DataService.GetSchema("kcb_dmuc_luotkham", "ORM");
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002C44 File Offset: 0x00000E44
		public static TableSchema.Table KcbDonthuoc
		{
			get
			{
				return DataService.GetSchema("kcb_donthuoc", "ORM");
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002C68 File Offset: 0x00000E68
		public static TableSchema.Table KcbDonthuocChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_donthuoc_chitiet", "ORM");
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002C8C File Offset: 0x00000E8C
		public static TableSchema.Table KcbKetquaCl
		{
			get
			{
				return DataService.GetSchema("kcb_ketqua_cls", "ORM");
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002CB0 File Offset: 0x00000EB0
		public static TableSchema.Table KcbLichsuDoituongKcb
		{
			get
			{
				return DataService.GetSchema("kcb_lichsu_doituong_kcb", "ORM");
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002CD4 File Offset: 0x00000ED4
		public static TableSchema.Table KcbLichsuInphoiBhyt
		{
			get
			{
				return DataService.GetSchema("kcb_lichsu_inphoi_bhyt", "ORM");
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002CF8 File Offset: 0x00000EF8
		public static TableSchema.Table KcbLoghuy
		{
			get
			{
				return DataService.GetSchema("kcb_loghuy", "ORM");
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002D1C File Offset: 0x00000F1C
		public static TableSchema.Table KcbLuotkham
		{
			get
			{
				return DataService.GetSchema("kcb_luotkham", "ORM");
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002D40 File Offset: 0x00000F40
		public static TableSchema.Table KcbPhieuDct
		{
			get
			{
				return DataService.GetSchema("kcb_phieu_dct", "ORM");
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002D64 File Offset: 0x00000F64
		public static TableSchema.Table KcbPhieuchuyenvien
		{
			get
			{
				return DataService.GetSchema("kcb_phieuchuyenvien", "ORM");
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002D88 File Offset: 0x00000F88
		public static TableSchema.Table KcbPhieuhenTiemchung
		{
			get
			{
				return DataService.GetSchema("kcb_phieuhen_tiemchung", "ORM");
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002DAC File Offset: 0x00000FAC
		public static TableSchema.Table KcbPhieuhenTiemchungChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_phieuhen_tiemchung_chitiet", "ORM");
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002DD0 File Offset: 0x00000FD0
		public static TableSchema.Table KcbPhieuthu
		{
			get
			{
				return DataService.GetSchema("kcb_phieuthu", "ORM");
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002DF4 File Offset: 0x00000FF4
		public static TableSchema.Table KcbQm
		{
			get
			{
				return DataService.GetSchema("kcb_qms", "ORM");
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002E18 File Offset: 0x00001018
		public static TableSchema.Table KcbThanhtoan
		{
			get
			{
				return DataService.GetSchema("kcb_thanhtoan", "ORM");
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002E3C File Offset: 0x0000103C
		public static TableSchema.Table KcbThanhtoanChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_thanhtoan_chitiet", "ORM");
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002E60 File Offset: 0x00001060
		public static TableSchema.Table KcbThanhtoanPhanbotheoPTTT
		{
			get
			{
				return DataService.GetSchema("kcb_thanhtoan_phanbotheoPTTT", "ORM");
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002E84 File Offset: 0x00001084
		public static TableSchema.Table LDulieuDk
		{
			get
			{
				return DataService.GetSchema("L_DULIEU_DK", "ORM");
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002EA8 File Offset: 0x000010A8
		public static TableSchema.Table NoitruChiphithem
		{
			get
			{
				return DataService.GetSchema("noitru_chiphithem", "ORM");
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002ECC File Offset: 0x000010CC
		public static TableSchema.Table NoitruDmucBuong
		{
			get
			{
				return DataService.GetSchema("noitru_dmuc_buong", "ORM");
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002EF0 File Offset: 0x000010F0
		public static TableSchema.Table NoitruDmucDinhduong
		{
			get
			{
				return DataService.GetSchema("noitru_dmuc_dinhduong", "ORM");
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002F14 File Offset: 0x00001114
		public static TableSchema.Table NoitruDmucGiuongbenh
		{
			get
			{
				return DataService.GetSchema("noitru_dmuc_giuongbenh", "ORM");
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002F38 File Offset: 0x00001138
		public static TableSchema.Table NoitruGiabuonggiuong
		{
			get
			{
				return DataService.GetSchema("noitru_giabuonggiuong", "ORM");
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002F5C File Offset: 0x0000115C
		public static TableSchema.Table NoitruGoinhapvien
		{
			get
			{
				return DataService.GetSchema("noitru_goinhapvien", "ORM");
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002F80 File Offset: 0x00001180
		public static TableSchema.Table NoitruPhanbuonggiuong
		{
			get
			{
				return DataService.GetSchema("noitru_phanbuonggiuong", "ORM");
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002FA4 File Offset: 0x000011A4
		public static TableSchema.Table NoitruPhieudieutri
		{
			get
			{
				return DataService.GetSchema("noitru_phieudieutri", "ORM");
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002FC8 File Offset: 0x000011C8
		public static TableSchema.Table NoitruPhieudinhduong
		{
			get
			{
				return DataService.GetSchema("noitru_phieudinhduong", "ORM");
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002FEC File Offset: 0x000011EC
		public static TableSchema.Table NoitruPhieuravien
		{
			get
			{
				return DataService.GetSchema("noitru_phieuravien", "ORM");
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003010 File Offset: 0x00001210
		public static TableSchema.Table NoitruQheDoituongBuonggiuong
		{
			get
			{
				return DataService.GetSchema("noitru_qhe_doituong_buonggiuong", "ORM");
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003034 File Offset: 0x00001234
		public static TableSchema.Table NoitruTamung
		{
			get
			{
				return DataService.GetSchema("noitru_tamung", "ORM");
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003058 File Offset: 0x00001258
		public static TableSchema.Table QheBacsiKhoaphong
		{
			get
			{
				return DataService.GetSchema("qhe_bacsi_khoaphong", "ORM");
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000307C File Offset: 0x0000127C
		public static TableSchema.Table QheCamchidinhChungphieu
		{
			get
			{
				return DataService.GetSchema("qhe_camchidinh_chungphieu", "ORM");
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000030A0 File Offset: 0x000012A0
		public static TableSchema.Table QheDautheQloiBhyt
		{
			get
			{
				return DataService.GetSchema("qhe_dauthe_qloi_bhyt", "ORM");
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600004F RID: 79 RVA: 0x000030C4 File Offset: 0x000012C4
		public static TableSchema.Table QheDichvuMauketqua
		{
			get
			{
				return DataService.GetSchema("qhe_dichvu_mauketqua", "ORM");
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000050 RID: 80 RVA: 0x000030E8 File Offset: 0x000012E8
		public static TableSchema.Table QheDoituongDichvucl
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_dichvucls", "ORM");
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000310C File Offset: 0x0000130C
		public static TableSchema.Table QheDoituongGoidichvu
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_goidichvu", "ORM");
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003130 File Offset: 0x00001330
		public static TableSchema.Table QheDoituongKho
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_kho", "ORM");
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003154 File Offset: 0x00001354
		public static TableSchema.Table QheDoituongThuoc
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_thuoc", "ORM");
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003178 File Offset: 0x00001378
		public static TableSchema.Table QheNhanvienDanhmuc
		{
			get
			{
				return DataService.GetSchema("qhe_nhanvien_danhmuc", "ORM");
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0000319C File Offset: 0x0000139C
		public static TableSchema.Table QheNhanvienKho
		{
			get
			{
				return DataService.GetSchema("qhe_nhanvien_kho", "ORM");
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000031C0 File Offset: 0x000013C0
		public static TableSchema.Table QheNhanvienQuyensudung
		{
			get
			{
				return DataService.GetSchema("qhe_nhanvien_quyensudung", "ORM");
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000031E4 File Offset: 0x000013E4
		public static TableSchema.Table QheNhomnhanvienQuyensudung
		{
			get
			{
				return DataService.GetSchema("qhe_nhomnhanvien_quyensudung", "ORM");
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003208 File Offset: 0x00001408
		public static TableSchema.Table QheThuoctuongduong
		{
			get
			{
				return DataService.GetSchema("qhe_thuoctuongduong", "ORM");
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000059 RID: 89 RVA: 0x0000322C File Offset: 0x0000142C
		public static TableSchema.Table SysAdministrator
		{
			get
			{
				return DataService.GetSchema("Sys_Administrator", "ORM");
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003250 File Offset: 0x00001450
		public static TableSchema.Table SysDelegateUser
		{
			get
			{
				return DataService.GetSchema("Sys_DelegateUser", "ORM");
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003274 File Offset: 0x00001474
		public static TableSchema.Table SysFunction
		{
			get
			{
				return DataService.GetSchema("Sys_Functions", "ORM");
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00003298 File Offset: 0x00001498
		public static TableSchema.Table SysGridViewOption
		{
			get
			{
				return DataService.GetSchema("Sys_GridViewOptions", "ORM");
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000032BC File Offset: 0x000014BC
		public static TableSchema.Table SysGroupRole
		{
			get
			{
				return DataService.GetSchema("Sys_GroupRoles", "ORM");
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000032E0 File Offset: 0x000014E0
		public static TableSchema.Table SysGroup
		{
			get
			{
				return DataService.GetSchema("Sys_Groups", "ORM");
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003304 File Offset: 0x00001504
		public static TableSchema.Table SysGroupUser
		{
			get
			{
				return DataService.GetSchema("Sys_GroupUser", "ORM");
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003328 File Offset: 0x00001528
		public static TableSchema.Table SysImgAndIcon
		{
			get
			{
				return DataService.GetSchema("Sys_ImgAndIcon", "ORM");
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000061 RID: 97 RVA: 0x0000334C File Offset: 0x0000154C
		public static TableSchema.Table SysLockObject
		{
			get
			{
				return DataService.GetSchema("Sys_LockObject", "ORM");
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003370 File Offset: 0x00001570
		public static TableSchema.Table SysManagementUnit
		{
			get
			{
				return DataService.GetSchema("Sys_ManagementUnit", "ORM");
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00003394 File Offset: 0x00001594
		public static TableSchema.Table SysMessage
		{
			get
			{
				return DataService.GetSchema("Sys_Messages", "ORM");
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000033B8 File Offset: 0x000015B8
		public static TableSchema.Table SysMultiLanguage
		{
			get
			{
				return DataService.GetSchema("Sys_MultiLanguage", "ORM");
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000033DC File Offset: 0x000015DC
		public static TableSchema.Table SysReport
		{
			get
			{
				return DataService.GetSchema("Sys_Reports", "ORM");
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003400 File Offset: 0x00001600
		public static TableSchema.Table SysRole
		{
			get
			{
				return DataService.GetSchema("Sys_Roles", "ORM");
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003424 File Offset: 0x00001624
		public static TableSchema.Table SysRolesForUser
		{
			get
			{
				return DataService.GetSchema("Sys_RolesForUsers", "ORM");
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003448 File Offset: 0x00001648
		public static TableSchema.Table SysScreen
		{
			get
			{
				return DataService.GetSchema("Sys_Screen", "ORM");
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000069 RID: 105 RVA: 0x0000346C File Offset: 0x0000166C
		public static TableSchema.Table SysSecurity
		{
			get
			{
				return DataService.GetSchema("Sys_Security", "ORM");
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003490 File Offset: 0x00001690
		public static TableSchema.Table SysSequence
		{
			get
			{
				return DataService.GetSchema("sys_Sequence", "ORM");
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000034B4 File Offset: 0x000016B4
		public static TableSchema.Table SysSystemParameter
		{
			get
			{
				return DataService.GetSchema("Sys_SystemParameters", "ORM");
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000034D8 File Offset: 0x000016D8
		public static TableSchema.Table SysTieude
		{
			get
			{
				return DataService.GetSchema("sys_Tieude", "ORM");
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000034FC File Offset: 0x000016FC
		public static TableSchema.Table SysToolbarButton
		{
			get
			{
				return DataService.GetSchema("Sys_ToolbarButton", "ORM");
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003520 File Offset: 0x00001720
		public static TableSchema.Table SysTrace
		{
			get
			{
				return DataService.GetSchema("Sys_Trace", "ORM");
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003544 File Offset: 0x00001744
		public static TableSchema.Table SysTrinhky
		{
			get
			{
				return DataService.GetSchema("Sys_Trinhky", "ORM");
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003568 File Offset: 0x00001768
		public static TableSchema.Table SysUser
		{
			get
			{
				return DataService.GetSchema("Sys_Users", "ORM");
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000071 RID: 113 RVA: 0x0000358C File Offset: 0x0000178C
		public static TableSchema.Table SysVersion
		{
			get
			{
				return DataService.GetSchema("Sys_Version", "ORM");
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000035B0 File Offset: 0x000017B0
		public static TableSchema.Table SysConfigRadio
		{
			get
			{
				return DataService.GetSchema("SysConfigRadio", "ORM");
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000073 RID: 115 RVA: 0x000035D4 File Offset: 0x000017D4
		public static TableSchema.Table SysUserPrinter
		{
			get
			{
				return DataService.GetSchema("SysUserPrinter", "ORM");
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000035F8 File Offset: 0x000017F8
		public static TableSchema.Table TBiendongThuoc
		{
			get
			{
				return DataService.GetSchema("t_biendong_thuoc", "ORM");
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000361C File Offset: 0x0000181C
		public static TableSchema.Table TDmucKho
		{
			get
			{
				return DataService.GetSchema("t_dmuc_kho", "ORM");
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00003640 File Offset: 0x00001840
		public static TableSchema.Table TDutruThuoc
		{
			get
			{
				return DataService.GetSchema("t_dutru_thuoc", "ORM");
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003664 File Offset: 0x00001864
		public static TableSchema.Table TLichsuChotthuoc
		{
			get
			{
				return DataService.GetSchema("t_lichsu_chotthuoc", "ORM");
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003688 File Offset: 0x00001888
		public static TableSchema.Table TLichsuHieuchinhDonthuoc
		{
			get
			{
				return DataService.GetSchema("t_lichsu_hieuchinh_donthuoc", "ORM");
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000036AC File Offset: 0x000018AC
		public static TableSchema.Table TLichsuHieuchinhDonthuocChitiet
		{
			get
			{
				return DataService.GetSchema("t_lichsu_hieuchinh_donthuoc_chitiet", "ORM");
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600007A RID: 122 RVA: 0x000036D0 File Offset: 0x000018D0
		public static TableSchema.Table TLog
		{
			get
			{
				return DataService.GetSchema("T_Log", "ORM");
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000036F4 File Offset: 0x000018F4
		public static TableSchema.Table TNhapxuatTempt
		{
			get
			{
				return DataService.GetSchema("t_nhapxuat_tempt", "ORM");
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003718 File Offset: 0x00001918
		public static TableSchema.Table TNhapxuattonTemp
		{
			get
			{
				return DataService.GetSchema("t_nhapxuatton_temp", "ORM");
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600007D RID: 125 RVA: 0x0000373C File Offset: 0x0000193C
		public static TableSchema.Table TNhapxuattonThethuocTemp
		{
			get
			{
				return DataService.GetSchema("t_nhapxuatton_thethuoc_temp", "ORM");
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003760 File Offset: 0x00001960
		public static TableSchema.Table TPhieuCapphatChitiet
		{
			get
			{
				return DataService.GetSchema("t_phieu_capphat_chitiet", "ORM");
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003784 File Offset: 0x00001984
		public static TableSchema.Table TPhieuCapphatNoitru
		{
			get
			{
				return DataService.GetSchema("t_phieu_capphat_noitru", "ORM");
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000037A8 File Offset: 0x000019A8
		public static TableSchema.Table TPhieuNhapxuatthuoc
		{
			get
			{
				return DataService.GetSchema("t_phieu_nhapxuatthuoc", "ORM");
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000037CC File Offset: 0x000019CC
		public static TableSchema.Table TPhieuNhapxuatthuocChitiet
		{
			get
			{
				return DataService.GetSchema("t_phieu_nhapxuatthuoc_chitiet", "ORM");
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000037F0 File Offset: 0x000019F0
		public static TableSchema.Table TPhieuXuatthuocBenhnhan
		{
			get
			{
				return DataService.GetSchema("t_phieu_xuatthuoc_benhnhan", "ORM");
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003814 File Offset: 0x00001A14
		public static TableSchema.Table TPhieuXuatthuocBenhnhanChitiet
		{
			get
			{
				return DataService.GetSchema("t_phieu_xuatthuoc_benhnhan_chitiet", "ORM");
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003838 File Offset: 0x00001A38
		public static TableSchema.Table TPhieutrathuocthua
		{
			get
			{
				return DataService.GetSchema("t_phieutrathuocthua", "ORM");
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000085 RID: 133 RVA: 0x0000385C File Offset: 0x00001A5C
		public static TableSchema.Table TThethuoc
		{
			get
			{
				return DataService.GetSchema("t_thethuoc", "ORM");
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003880 File Offset: 0x00001A80
		public static TableSchema.Table TThuocCapphatChitiet
		{
			get
			{
				return DataService.GetSchema("t_thuoc_capphat_chitiet", "ORM");
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000038A4 File Offset: 0x00001AA4
		public static TableSchema.Table TThuocThua
		{
			get
			{
				return DataService.GetSchema("t_thuoc_thua", "ORM");
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000038C8 File Offset: 0x00001AC8
		public static TableSchema.Table TThuockho
		{
			get
			{
				return DataService.GetSchema("t_thuockho", "ORM");
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000038EC File Offset: 0x00001AEC
		public static TableSchema.Table TTondauTemp
		{
			get
			{
				return DataService.GetSchema("t_tondau_temp", "ORM");
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00003910 File Offset: 0x00001B10
		public static TableSchema.Table TTondauVacxinTemp
		{
			get
			{
				return DataService.GetSchema("t_tondau_vacxin_temp", "ORM");
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003934 File Offset: 0x00001B34
		public static TableSchema.Table TTongChiphi
		{
			get
			{
				return DataService.GetSchema("T_TONG_CHIPHI", "ORM");
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00003958 File Offset: 0x00001B58
		public static TableSchema.Table TXuatthuocTheodon
		{
			get
			{
				return DataService.GetSchema("t_xuatthuoc_theodon", "ORM");
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600008D RID: 141 RVA: 0x0000397C File Offset: 0x00001B7C
		public static TableSchema.Table TblKedonthuocTempt
		{
			get
			{
				return DataService.GetSchema("tbl_kedonthuoc_tempt", "ORM");
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000039A0 File Offset: 0x00001BA0
		public static TableSchema.Table TblTest
		{
			get
			{
				return DataService.GetSchema("tbl_test", "ORM");
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600008F RID: 143 RVA: 0x000039C4 File Offset: 0x00001BC4
		public static TableSchema.Table TempData2LI
		{
			get
			{
				return DataService.GetSchema("temp_data2LIS", "ORM");
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000090 RID: 144 RVA: 0x000039E8 File Offset: 0x00001BE8
		public static TableSchema.Table TempData4Result
		{
			get
			{
				return DataService.GetSchema("temp_data4Result", "ORM");
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00003A0C File Offset: 0x00001C0C
		public static TableSchema.Table TempDichvuclsChitiet
		{
			get
			{
				return DataService.GetSchema("TEMP_dichvucls_chitiet", "ORM");
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003A30 File Offset: 0x00001C30
		public static TableSchema.Table TempDmucThuoc
		{
			get
			{
				return DataService.GetSchema("temp_dmuc_thuoc", "ORM");
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003A54 File Offset: 0x00001C54
		public static TableSchema.Table TempDmucThuocTemp
		{
			get
			{
				return DataService.GetSchema("temp_dmuc_thuoc_temp", "ORM");
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00003A78 File Offset: 0x00001C78
		public static TableSchema.Table TempDonvi
		{
			get
			{
				return DataService.GetSchema("temp_donvi", "ORM");
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003A9C File Offset: 0x00001C9C
		public static TableSchema.Table TempLoaithuoc
		{
			get
			{
				return DataService.GetSchema("temp_loaithuoc", "ORM");
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00003AC0 File Offset: 0x00001CC0
		public static TableSchema.Table TempThuoc
		{
			get
			{
				return DataService.GetSchema("temp_thuoc", "ORM");
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003AE4 File Offset: 0x00001CE4
		public static TableSchema.Table Tempthuoc
		{
			get
			{
				return DataService.GetSchema("tempthuoc", "ORM");
			}
		}
	}
}
