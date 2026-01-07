using System;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000006 RID: 6
	public class Schemas
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000028E0 File Offset: 0x00000AE0
		public static TableSchema.Table Chiphi
		{
			get
			{
				return DataService.GetSchema("chiphi", "ORM");
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002904 File Offset: 0x00000B04
		public static TableSchema.Table DmucBenh
		{
			get
			{
				return DataService.GetSchema("dmuc_benh", "ORM");
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002928 File Offset: 0x00000B28
		public static TableSchema.Table DmucBenhOld
		{
			get
			{
				return DataService.GetSchema("dmuc_benh_old", "ORM");
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000294C File Offset: 0x00000B4C
		public static TableSchema.Table DmucBenhan
		{
			get
			{
				return DataService.GetSchema("dmuc_benhan", "ORM");
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002970 File Offset: 0x00000B70
		public static TableSchema.Table DmucBenhvien
		{
			get
			{
				return DataService.GetSchema("dmuc_benhvien", "ORM");
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002994 File Offset: 0x00000B94
		public static TableSchema.Table DmucBhytChitraDacbiet
		{
			get
			{
				return DataService.GetSchema("dmuc_bhyt_chitra_dacbiet", "ORM");
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000029B8 File Offset: 0x00000BB8
		public static TableSchema.Table DmucCanhbao
		{
			get
			{
				return DataService.GetSchema("dmuc_canhbao", "ORM");
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000029DC File Offset: 0x00000BDC
		public static TableSchema.Table DmucChidanKedonthuoc
		{
			get
			{
				return DataService.GetSchema("dmuc_chidan_kedonthuoc", "ORM");
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002A00 File Offset: 0x00000C00
		public static TableSchema.Table DmucChung
		{
			get
			{
				return DataService.GetSchema("dmuc_chung", "ORM");
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002A24 File Offset: 0x00000C24
		public static TableSchema.Table DmucDiachinh
		{
			get
			{
				return DataService.GetSchema("dmuc_diachinh", "ORM");
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002A48 File Offset: 0x00000C48
		public static TableSchema.Table DmucDichvucl
		{
			get
			{
				return DataService.GetSchema("dmuc_dichvucls", "ORM");
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00002A6C File Offset: 0x00000C6C
		public static TableSchema.Table DmucDichvuclsChitiet
		{
			get
			{
				return DataService.GetSchema("dmuc_dichvucls_chitiet", "ORM");
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002A90 File Offset: 0x00000C90
		public static TableSchema.Table DmucDichvukcb
		{
			get
			{
				return DataService.GetSchema("dmuc_dichvukcb", "ORM");
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002AB4 File Offset: 0x00000CB4
		public static TableSchema.Table DmucDoituongbhyt
		{
			get
			{
				return DataService.GetSchema("dmuc_doituongbhyt", "ORM");
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002AD8 File Offset: 0x00000CD8
		public static TableSchema.Table DmucDoituongkcb
		{
			get
			{
				return DataService.GetSchema("dmuc_doituongkcb", "ORM");
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002AFC File Offset: 0x00000CFC
		public static TableSchema.Table DmucDonthuocmau
		{
			get
			{
				return DataService.GetSchema("dmuc_donthuocmau", "ORM");
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002B20 File Offset: 0x00000D20
		public static TableSchema.Table DmucDonthuocmauChitiet
		{
			get
			{
				return DataService.GetSchema("dmuc_donthuocmau_chitiet", "ORM");
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002B44 File Offset: 0x00000D44
		public static TableSchema.Table DmucGoikham
		{
			get
			{
				return DataService.GetSchema("dmuc_goikham", "ORM");
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002B68 File Offset: 0x00000D68
		public static TableSchema.Table DmucGoikhamChitiet
		{
			get
			{
				return DataService.GetSchema("dmuc_goikham_chitiet", "ORM");
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002B8C File Offset: 0x00000D8C
		public static TableSchema.Table DmucHoatchat
		{
			get
			{
				return DataService.GetSchema("dmuc_hoatchat", "ORM");
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002BB0 File Offset: 0x00000DB0
		public static TableSchema.Table DmucKhoaphong
		{
			get
			{
				return DataService.GetSchema("dmuc_khoaphong", "ORM");
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002BD4 File Offset: 0x00000DD4
		public static TableSchema.Table DmucKieudmuc
		{
			get
			{
				return DataService.GetSchema("dmuc_kieudmuc", "ORM");
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002BF8 File Offset: 0x00000DF8
		public static TableSchema.Table DmucKieukham
		{
			get
			{
				return DataService.GetSchema("dmuc_kieukham", "ORM");
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002C1C File Offset: 0x00000E1C
		public static TableSchema.Table DmucLoaibenh
		{
			get
			{
				return DataService.GetSchema("dmuc_loaibenh", "ORM");
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002C40 File Offset: 0x00000E40
		public static TableSchema.Table DmucLoaithuoc
		{
			get
			{
				return DataService.GetSchema("dmuc_loaithuoc", "ORM");
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002C64 File Offset: 0x00000E64
		public static TableSchema.Table DmucMahoamauKiemnghiem
		{
			get
			{
				return DataService.GetSchema("dmuc_mahoamau_kiemnghiem", "ORM");
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002C88 File Offset: 0x00000E88
		public static TableSchema.Table DmucNhanvien
		{
			get
			{
				return DataService.GetSchema("dmuc_nhanvien", "ORM");
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002CAC File Offset: 0x00000EAC
		public static TableSchema.Table DmucNhomcanlamsang
		{
			get
			{
				return DataService.GetSchema("dmuc_nhomcanlamsang", "ORM");
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002CD0 File Offset: 0x00000ED0
		public static TableSchema.Table DmucNhomcanlamsangChitiet
		{
			get
			{
				return DataService.GetSchema("dmuc_nhomcanlamsang_chitiet", "ORM");
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002CF4 File Offset: 0x00000EF4
		public static TableSchema.Table DmucNoiKCBBD
		{
			get
			{
				return DataService.GetSchema("dmuc_noiKCBBD", "ORM");
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002D18 File Offset: 0x00000F18
		public static TableSchema.Table DmucPhikemtheo
		{
			get
			{
				return DataService.GetSchema("dmuc_phikemtheo", "ORM");
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002D3C File Offset: 0x00000F3C
		public static TableSchema.Table DmucThuoc
		{
			get
			{
				return DataService.GetSchema("dmuc_thuoc", "ORM");
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000027 RID: 39 RVA: 0x00002D60 File Offset: 0x00000F60
		public static TableSchema.Table DynamicField
		{
			get
			{
				return DataService.GetSchema("DynamicFields", "ORM");
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002D84 File Offset: 0x00000F84
		public static TableSchema.Table DynamicFieldUserCustomSize
		{
			get
			{
				return DataService.GetSchema("DynamicFieldUserCustomSize", "ORM");
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002DA8 File Offset: 0x00000FA8
		public static TableSchema.Table DynamicValue
		{
			get
			{
				return DataService.GetSchema("DynamicValues", "ORM");
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002DCC File Offset: 0x00000FCC
		public static TableSchema.Table HoadonCapphat
		{
			get
			{
				return DataService.GetSchema("hoadon_capphat", "ORM");
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002DF0 File Offset: 0x00000FF0
		public static TableSchema.Table HoadonLog
		{
			get
			{
				return DataService.GetSchema("hoadon_logs", "ORM");
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002E14 File Offset: 0x00001014
		public static TableSchema.Table HoadonMau
		{
			get
			{
				return DataService.GetSchema("hoadon_mau", "ORM");
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002E38 File Offset: 0x00001038
		public static TableSchema.Table HoadonTrangthai
		{
			get
			{
				return DataService.GetSchema("hoadon_trangthai", "ORM");
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002E5C File Offset: 0x0000105C
		public static TableSchema.Table KcbBaCaytranhthai
		{
			get
			{
				return DataService.GetSchema("kcb_ba_caytranhthai", "ORM");
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002E80 File Offset: 0x00001080
		public static TableSchema.Table KcbBaDatdungcu
		{
			get
			{
				return DataService.GetSchema("kcb_ba_datdungcu", "ORM");
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002EA4 File Offset: 0x000010A4
		public static TableSchema.Table KcbBaThaoquecay
		{
			get
			{
				return DataService.GetSchema("kcb_ba_thaoquecay", "ORM");
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002EC8 File Offset: 0x000010C8
		public static TableSchema.Table KcbBaThaovong
		{
			get
			{
				return DataService.GetSchema("kcb_ba_thaovong", "ORM");
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002EEC File Offset: 0x000010EC
		public static TableSchema.Table KcbBenhAn
		{
			get
			{
				return DataService.GetSchema("kcb_benh_an", "ORM");
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002F10 File Offset: 0x00001110
		public static TableSchema.Table KcbBienbanTuchoi
		{
			get
			{
				return DataService.GetSchema("kcb_bienban_tuchoi", "ORM");
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002F34 File Offset: 0x00001134
		public static TableSchema.Table KcbChandoanKetluan
		{
			get
			{
				return DataService.GetSchema("kcb_chandoan_ketluan", "ORM");
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002F58 File Offset: 0x00001158
		public static TableSchema.Table KcbChidinhcl
		{
			get
			{
				return DataService.GetSchema("kcb_chidinhcls", "ORM");
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002F7C File Offset: 0x0000117C
		public static TableSchema.Table KcbChidinhclsChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_chidinhcls_chitiet", "ORM");
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00002FA0 File Offset: 0x000011A0
		public static TableSchema.Table KcbDangkyKcb
		{
			get
			{
				return DataService.GetSchema("kcb_dangky_kcb", "ORM");
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002FC4 File Offset: 0x000011C4
		public static TableSchema.Table KcbDangkySokham
		{
			get
			{
				return DataService.GetSchema("kcb_dangky_sokham", "ORM");
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002FE8 File Offset: 0x000011E8
		public static TableSchema.Table KcbDanhsachBenhnhan
		{
			get
			{
				return DataService.GetSchema("kcb_danhsach_benhnhan", "ORM");
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000300C File Offset: 0x0000120C
		public static TableSchema.Table KcbDmucLuotkham
		{
			get
			{
				return DataService.GetSchema("kcb_dmuc_luotkham", "ORM");
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00003030 File Offset: 0x00001230
		public static TableSchema.Table KcbDonthuoc
		{
			get
			{
				return DataService.GetSchema("kcb_donthuoc", "ORM");
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00003054 File Offset: 0x00001254
		public static TableSchema.Table KcbDonthuocChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_donthuoc_chitiet", "ORM");
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003078 File Offset: 0x00001278
		public static TableSchema.Table KcbKetquaCl
		{
			get
			{
				return DataService.GetSchema("kcb_ketqua_cls", "ORM");
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000309C File Offset: 0x0000129C
		public static TableSchema.Table KcbKetquaHa
		{
			get
			{
				return DataService.GetSchema("kcb_ketqua_ha", "ORM");
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000030C0 File Offset: 0x000012C0
		public static TableSchema.Table KcbLichhenTraketqua
		{
			get
			{
				return DataService.GetSchema("kcb_lichhen_traketqua", "ORM");
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000040 RID: 64 RVA: 0x000030E4 File Offset: 0x000012E4
		public static TableSchema.Table KcbLichsuDoituongKcb
		{
			get
			{
				return DataService.GetSchema("kcb_lichsu_doituong_kcb", "ORM");
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00003108 File Offset: 0x00001308
		public static TableSchema.Table KcbLichsuInphoiBhyt
		{
			get
			{
				return DataService.GetSchema("kcb_lichsu_inphoi_bhyt", "ORM");
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000042 RID: 66 RVA: 0x0000312C File Offset: 0x0000132C
		public static TableSchema.Table KcbLoghuy
		{
			get
			{
				return DataService.GetSchema("kcb_loghuy", "ORM");
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003150 File Offset: 0x00001350
		public static TableSchema.Table KcbLuotkham
		{
			get
			{
				return DataService.GetSchema("kcb_luotkham", "ORM");
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003174 File Offset: 0x00001374
		public static TableSchema.Table KcbPhieuDct
		{
			get
			{
				return DataService.GetSchema("kcb_phieu_dct", "ORM");
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00003198 File Offset: 0x00001398
		public static TableSchema.Table KcbPhieuPttt
		{
			get
			{
				return DataService.GetSchema("kcb_phieu_pttt", "ORM");
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000031BC File Offset: 0x000013BC
		public static TableSchema.Table KcbPhieuchuyenvien
		{
			get
			{
				return DataService.GetSchema("kcb_phieuchuyenvien", "ORM");
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000031E0 File Offset: 0x000013E0
		public static TableSchema.Table KcbPhieuhenTiemchung
		{
			get
			{
				return DataService.GetSchema("kcb_phieuhen_tiemchung", "ORM");
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00003204 File Offset: 0x00001404
		public static TableSchema.Table KcbPhieuhenTiemchungChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_phieuhen_tiemchung_chitiet", "ORM");
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00003228 File Offset: 0x00001428
		public static TableSchema.Table KcbPhieuthu
		{
			get
			{
				return DataService.GetSchema("kcb_phieuthu", "ORM");
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600004A RID: 74 RVA: 0x0000324C File Offset: 0x0000144C
		public static TableSchema.Table KcbQm
		{
			get
			{
				return DataService.GetSchema("kcb_qms", "ORM");
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003270 File Offset: 0x00001470
		public static TableSchema.Table KcbThanhtoan
		{
			get
			{
				return DataService.GetSchema("kcb_thanhtoan", "ORM");
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003294 File Offset: 0x00001494
		public static TableSchema.Table KcbThanhtoanChitiet
		{
			get
			{
				return DataService.GetSchema("kcb_thanhtoan_chitiet", "ORM");
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000032B8 File Offset: 0x000014B8
		public static TableSchema.Table KcbThanhtoanPhanbotheoPTTT
		{
			get
			{
				return DataService.GetSchema("kcb_thanhtoan_phanbotheoPTTT", "ORM");
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000032DC File Offset: 0x000014DC
		public static TableSchema.Table KnChidinhChitiet
		{
			get
			{
				return DataService.GetSchema("kn_chidinh_chitiet", "ORM");
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003300 File Offset: 0x00001500
		public static TableSchema.Table KnChidinhXn
		{
			get
			{
				return DataService.GetSchema("kn_chidinh_xn", "ORM");
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00003324 File Offset: 0x00001524
		public static TableSchema.Table KnDangkyXn
		{
			get
			{
				return DataService.GetSchema("kn_dangky_xn", "ORM");
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003348 File Offset: 0x00001548
		public static TableSchema.Table KnDanhsachKhachhang
		{
			get
			{
				return DataService.GetSchema("kn_danhsach_khachhang", "ORM");
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000052 RID: 82 RVA: 0x0000336C File Offset: 0x0000156C
		public static TableSchema.Table KnDmucMadangky
		{
			get
			{
				return DataService.GetSchema("kn_dmuc_madangky", "ORM");
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003390 File Offset: 0x00001590
		public static TableSchema.Table KskChidinhChitiet
		{
			get
			{
				return DataService.GetSchema("ksk_chidinh_chitiet", "ORM");
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000033B4 File Offset: 0x000015B4
		public static TableSchema.Table KskChidinhCl
		{
			get
			{
				return DataService.GetSchema("ksk_chidinh_cls", "ORM");
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000033D8 File Offset: 0x000015D8
		public static TableSchema.Table KskDanhsachNhanvien
		{
			get
			{
				return DataService.GetSchema("ksk_danhsach_nhanvien", "ORM");
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000033FC File Offset: 0x000015FC
		public static TableSchema.Table KskDmucKhachhang
		{
			get
			{
				return DataService.GetSchema("ksk_dmuc_khachhang", "ORM");
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00003420 File Offset: 0x00001620
		public static TableSchema.Table KskKhachhangDangky
		{
			get
			{
				return DataService.GetSchema("ksk_khachhang_dangky", "ORM");
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00003444 File Offset: 0x00001644
		public static TableSchema.Table KskLuotkham
		{
			get
			{
				return DataService.GetSchema("ksk_luotkham", "ORM");
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003468 File Offset: 0x00001668
		public static TableSchema.Table LDulieuDk
		{
			get
			{
				return DataService.GetSchema("L_DULIEU_DK", "ORM");
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000348C File Offset: 0x0000168C
		public static TableSchema.Table MethaDanhsachBenhnhan
		{
			get
			{
				return DataService.GetSchema("metha_danhsach_benhnhan", "ORM");
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600005B RID: 91 RVA: 0x000034B0 File Offset: 0x000016B0
		public static TableSchema.Table MethaDonthuoc
		{
			get
			{
				return DataService.GetSchema("metha_donthuoc", "ORM");
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000034D4 File Offset: 0x000016D4
		public static TableSchema.Table MethaDonthuocChitiet
		{
			get
			{
				return DataService.GetSchema("metha_donthuoc_chitiet", "ORM");
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600005D RID: 93 RVA: 0x000034F8 File Offset: 0x000016F8
		public static TableSchema.Table MethaKhamDtri
		{
			get
			{
				return DataService.GetSchema("metha_kham_dtri", "ORM");
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600005E RID: 94 RVA: 0x0000351C File Offset: 0x0000171C
		public static TableSchema.Table MethaLuotdieutri
		{
			get
			{
				return DataService.GetSchema("metha_luotdieutri", "ORM");
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003540 File Offset: 0x00001740
		public static TableSchema.Table NghiomCapphat
		{
			get
			{
				return DataService.GetSchema("nghiom_capphat", "ORM");
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00003564 File Offset: 0x00001764
		public static TableSchema.Table NghiomLog
		{
			get
			{
				return DataService.GetSchema("nghiom_logs", "ORM");
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003588 File Offset: 0x00001788
		public static TableSchema.Table NghiomMau
		{
			get
			{
				return DataService.GetSchema("nghiom_mau", "ORM");
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000035AC File Offset: 0x000017AC
		public static TableSchema.Table NoitruBienbanHoichan
		{
			get
			{
				return DataService.GetSchema("noitru_bienban_hoichan", "ORM");
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000035D0 File Offset: 0x000017D0
		public static TableSchema.Table NoitruChiphithem
		{
			get
			{
				return DataService.GetSchema("noitru_chiphithem", "ORM");
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000035F4 File Offset: 0x000017F4
		public static TableSchema.Table NoitruDmucBuong
		{
			get
			{
				return DataService.GetSchema("noitru_dmuc_buong", "ORM");
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003618 File Offset: 0x00001818
		public static TableSchema.Table NoitruDmucDinhduong
		{
			get
			{
				return DataService.GetSchema("noitru_dmuc_dinhduong", "ORM");
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0000363C File Offset: 0x0000183C
		public static TableSchema.Table NoitruDmucGiuongbenh
		{
			get
			{
				return DataService.GetSchema("noitru_dmuc_giuongbenh", "ORM");
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003660 File Offset: 0x00001860
		public static TableSchema.Table NoitruGiabuonggiuong
		{
			get
			{
				return DataService.GetSchema("noitru_giabuonggiuong", "ORM");
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00003684 File Offset: 0x00001884
		public static TableSchema.Table NoitruGoinhapvien
		{
			get
			{
				return DataService.GetSchema("noitru_goinhapvien", "ORM");
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000069 RID: 105 RVA: 0x000036A8 File Offset: 0x000018A8
		public static TableSchema.Table NoitruPhanbuonggiuong
		{
			get
			{
				return DataService.GetSchema("noitru_phanbuonggiuong", "ORM");
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600006A RID: 106 RVA: 0x000036CC File Offset: 0x000018CC
		public static TableSchema.Table NoitruPhieudieutri
		{
			get
			{
				return DataService.GetSchema("noitru_phieudieutri", "ORM");
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000036F0 File Offset: 0x000018F0
		public static TableSchema.Table NoitruPhieudinhduong
		{
			get
			{
				return DataService.GetSchema("noitru_phieudinhduong", "ORM");
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003714 File Offset: 0x00001914
		public static TableSchema.Table NoitruPhieuravien
		{
			get
			{
				return DataService.GetSchema("noitru_phieuravien", "ORM");
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003738 File Offset: 0x00001938
		public static TableSchema.Table NoitruQheDoituongBuonggiuong
		{
			get
			{
				return DataService.GetSchema("noitru_qhe_doituong_buonggiuong", "ORM");
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600006E RID: 110 RVA: 0x0000375C File Offset: 0x0000195C
		public static TableSchema.Table NoitruTamung
		{
			get
			{
				return DataService.GetSchema("noitru_tamung", "ORM");
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003780 File Offset: 0x00001980
		public static TableSchema.Table QheBacsiKhoaphong
		{
			get
			{
				return DataService.GetSchema("qhe_bacsi_khoaphong", "ORM");
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000037A4 File Offset: 0x000019A4
		public static TableSchema.Table QheCamchidinhChungphieu
		{
			get
			{
				return DataService.GetSchema("qhe_camchidinh_chungphieu", "ORM");
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000037C8 File Offset: 0x000019C8
		public static TableSchema.Table QheDautheQloiBhyt
		{
			get
			{
				return DataService.GetSchema("qhe_dauthe_qloi_bhyt", "ORM");
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000037EC File Offset: 0x000019EC
		public static TableSchema.Table QheDichvuMauketqua
		{
			get
			{
				return DataService.GetSchema("qhe_dichvu_mauketqua", "ORM");
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003810 File Offset: 0x00001A10
		public static TableSchema.Table QheDoituongDichvucl
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_dichvucls", "ORM");
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003834 File Offset: 0x00001A34
		public static TableSchema.Table QheDoituongGoidichvu
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_goidichvu", "ORM");
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003858 File Offset: 0x00001A58
		public static TableSchema.Table QheDoituongKho
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_kho", "ORM");
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000387C File Offset: 0x00001A7C
		public static TableSchema.Table QheDoituongThuoc
		{
			get
			{
				return DataService.GetSchema("qhe_doituong_thuoc", "ORM");
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000038A0 File Offset: 0x00001AA0
		public static TableSchema.Table QheNhanvienDanhmuc
		{
			get
			{
				return DataService.GetSchema("qhe_nhanvien_danhmuc", "ORM");
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000078 RID: 120 RVA: 0x000038C4 File Offset: 0x00001AC4
		public static TableSchema.Table QheNhanvienKho
		{
			get
			{
				return DataService.GetSchema("qhe_nhanvien_kho", "ORM");
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000038E8 File Offset: 0x00001AE8
		public static TableSchema.Table QheNhanvienQuyensudung
		{
			get
			{
				return DataService.GetSchema("qhe_nhanvien_quyensudung", "ORM");
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600007A RID: 122 RVA: 0x0000390C File Offset: 0x00001B0C
		public static TableSchema.Table QheNhomnhanvienQuyensudung
		{
			get
			{
				return DataService.GetSchema("qhe_nhomnhanvien_quyensudung", "ORM");
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00003930 File Offset: 0x00001B30
		public static TableSchema.Table QheTempGiadvcl
		{
			get
			{
				return DataService.GetSchema("qhe_temp_giadvcls", "ORM");
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003954 File Offset: 0x00001B54
		public static TableSchema.Table QheThuoctuongduong
		{
			get
			{
				return DataService.GetSchema("qhe_thuoctuongduong", "ORM");
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00003978 File Offset: 0x00001B78
		public static TableSchema.Table SysAdministrator
		{
			get
			{
				return DataService.GetSchema("Sys_Administrator", "ORM");
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000399C File Offset: 0x00001B9C
		public static TableSchema.Table SysDelegateUser
		{
			get
			{
				return DataService.GetSchema("Sys_DelegateUser", "ORM");
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000039C0 File Offset: 0x00001BC0
		public static TableSchema.Table SysFunction
		{
			get
			{
				return DataService.GetSchema("Sys_Functions", "ORM");
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000080 RID: 128 RVA: 0x000039E4 File Offset: 0x00001BE4
		public static TableSchema.Table SysGridViewOption
		{
			get
			{
				return DataService.GetSchema("Sys_GridViewOptions", "ORM");
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003A08 File Offset: 0x00001C08
		public static TableSchema.Table SysGroupRole
		{
			get
			{
				return DataService.GetSchema("Sys_GroupRoles", "ORM");
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003A2C File Offset: 0x00001C2C
		public static TableSchema.Table SysGroup
		{
			get
			{
				return DataService.GetSchema("Sys_Groups", "ORM");
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003A50 File Offset: 0x00001C50
		public static TableSchema.Table SysGroupUser
		{
			get
			{
				return DataService.GetSchema("Sys_GroupUser", "ORM");
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003A74 File Offset: 0x00001C74
		public static TableSchema.Table SysHoadonMau
		{
			get
			{
				return DataService.GetSchema("sys_hoadon_mau", "ORM");
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003A98 File Offset: 0x00001C98
		public static TableSchema.Table SysImgAndIcon
		{
			get
			{
				return DataService.GetSchema("Sys_ImgAndIcon", "ORM");
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003ABC File Offset: 0x00001CBC
		public static TableSchema.Table SysLockObject
		{
			get
			{
				return DataService.GetSchema("Sys_LockObject", "ORM");
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003AE0 File Offset: 0x00001CE0
		public static TableSchema.Table SysManagementUnit
		{
			get
			{
				return DataService.GetSchema("Sys_ManagementUnit", "ORM");
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003B04 File Offset: 0x00001D04
		public static TableSchema.Table SysMessage
		{
			get
			{
				return DataService.GetSchema("Sys_Messages", "ORM");
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00003B28 File Offset: 0x00001D28
		public static TableSchema.Table SysMultiLanguage
		{
			get
			{
				return DataService.GetSchema("Sys_MultiLanguage", "ORM");
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00003B4C File Offset: 0x00001D4C
		public static TableSchema.Table SysNghiomMau
		{
			get
			{
				return DataService.GetSchema("sys_nghiom_mau", "ORM");
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003B70 File Offset: 0x00001D70
		public static TableSchema.Table SysReport
		{
			get
			{
				return DataService.GetSchema("Sys_Reports", "ORM");
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00003B94 File Offset: 0x00001D94
		public static TableSchema.Table SysRole
		{
			get
			{
				return DataService.GetSchema("Sys_Roles", "ORM");
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00003BB8 File Offset: 0x00001DB8
		public static TableSchema.Table SysRolesForUser
		{
			get
			{
				return DataService.GetSchema("Sys_RolesForUsers", "ORM");
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00003BDC File Offset: 0x00001DDC
		public static TableSchema.Table SysScreen
		{
			get
			{
				return DataService.GetSchema("Sys_Screen", "ORM");
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00003C00 File Offset: 0x00001E00
		public static TableSchema.Table SysSecurity
		{
			get
			{
				return DataService.GetSchema("Sys_Security", "ORM");
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003C24 File Offset: 0x00001E24
		public static TableSchema.Table SysSequence
		{
			get
			{
				return DataService.GetSchema("sys_Sequence", "ORM");
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00003C48 File Offset: 0x00001E48
		public static TableSchema.Table SysSystemParameter
		{
			get
			{
				return DataService.GetSchema("Sys_SystemParameters", "ORM");
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003C6C File Offset: 0x00001E6C
		public static TableSchema.Table SysTieude
		{
			get
			{
				return DataService.GetSchema("sys_Tieude", "ORM");
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00003C90 File Offset: 0x00001E90
		public static TableSchema.Table SysToolbarButton
		{
			get
			{
				return DataService.GetSchema("Sys_ToolbarButton", "ORM");
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00003CB4 File Offset: 0x00001EB4
		public static TableSchema.Table SysTrace
		{
			get
			{
				return DataService.GetSchema("Sys_Trace", "ORM");
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00003CD8 File Offset: 0x00001ED8
		public static TableSchema.Table SysTrinhky
		{
			get
			{
				return DataService.GetSchema("Sys_Trinhky", "ORM");
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00003CFC File Offset: 0x00001EFC
		public static TableSchema.Table SysUser
		{
			get
			{
				return DataService.GetSchema("Sys_Users", "ORM");
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00003D20 File Offset: 0x00001F20
		public static TableSchema.Table SysVersion
		{
			get
			{
				return DataService.GetSchema("Sys_Version", "ORM");
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003D44 File Offset: 0x00001F44
		public static TableSchema.Table SysWebServicePath
		{
			get
			{
				return DataService.GetSchema("Sys_WebServicePath", "ORM");
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00003D68 File Offset: 0x00001F68
		public static TableSchema.Table SysConfigRadio
		{
			get
			{
				return DataService.GetSchema("SysConfigRadio", "ORM");
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00003D8C File Offset: 0x00001F8C
		public static TableSchema.Table SysUserPrinter
		{
			get
			{
				return DataService.GetSchema("SysUserPrinter", "ORM");
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003DB0 File Offset: 0x00001FB0
		public static TableSchema.Table TBiendongThuoc
		{
			get
			{
				return DataService.GetSchema("t_biendong_thuoc", "ORM");
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00003DD4 File Offset: 0x00001FD4
		public static TableSchema.Table TDmucKho
		{
			get
			{
				return DataService.GetSchema("t_dmuc_kho", "ORM");
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003DF8 File Offset: 0x00001FF8
		public static TableSchema.Table TDutruThuoc
		{
			get
			{
				return DataService.GetSchema("t_dutru_thuoc", "ORM");
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00003E1C File Offset: 0x0000201C
		public static TableSchema.Table TLichsuChotthuoc
		{
			get
			{
				return DataService.GetSchema("t_lichsu_chotthuoc", "ORM");
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003E40 File Offset: 0x00002040
		public static TableSchema.Table TLichsuHieuchinhDonthuoc
		{
			get
			{
				return DataService.GetSchema("t_lichsu_hieuchinh_donthuoc", "ORM");
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00003E64 File Offset: 0x00002064
		public static TableSchema.Table TLichsuHieuchinhDonthuocChitiet
		{
			get
			{
				return DataService.GetSchema("t_lichsu_hieuchinh_donthuoc_chitiet", "ORM");
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00003E88 File Offset: 0x00002088
		public static TableSchema.Table TLog
		{
			get
			{
				return DataService.GetSchema("T_Log", "ORM");
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x00003EAC File Offset: 0x000020AC
		public static TableSchema.Table TNhapxuatTempt
		{
			get
			{
				return DataService.GetSchema("t_nhapxuat_tempt", "ORM");
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00003ED0 File Offset: 0x000020D0
		public static TableSchema.Table TNhapxuattonTemp
		{
			get
			{
				return DataService.GetSchema("t_nhapxuatton_temp", "ORM");
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00003EF4 File Offset: 0x000020F4
		public static TableSchema.Table TNhapxuattonThethuocTemp
		{
			get
			{
				return DataService.GetSchema("t_nhapxuatton_thethuoc_temp", "ORM");
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00003F18 File Offset: 0x00002118
		public static TableSchema.Table TPhieuCapphatChitiet
		{
			get
			{
				return DataService.GetSchema("t_phieu_capphat_chitiet", "ORM");
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x00003F3C File Offset: 0x0000213C
		public static TableSchema.Table TPhieuCapphatNoitru
		{
			get
			{
				return DataService.GetSchema("t_phieu_capphat_noitru", "ORM");
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00003F60 File Offset: 0x00002160
		public static TableSchema.Table TPhieuNhapxuatthuoc
		{
			get
			{
				return DataService.GetSchema("t_phieu_nhapxuatthuoc", "ORM");
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00003F84 File Offset: 0x00002184
		public static TableSchema.Table TPhieuNhapxuatthuocChitiet
		{
			get
			{
				return DataService.GetSchema("t_phieu_nhapxuatthuoc_chitiet", "ORM");
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003FA8 File Offset: 0x000021A8
		public static TableSchema.Table TPhieuXuatthuocBenhnhan
		{
			get
			{
				return DataService.GetSchema("t_phieu_xuatthuoc_benhnhan", "ORM");
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00003FCC File Offset: 0x000021CC
		public static TableSchema.Table TPhieuXuatthuocBenhnhanChitiet
		{
			get
			{
				return DataService.GetSchema("t_phieu_xuatthuoc_benhnhan_chitiet", "ORM");
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003FF0 File Offset: 0x000021F0
		public static TableSchema.Table TPhieutrathuocthua
		{
			get
			{
				return DataService.GetSchema("t_phieutrathuocthua", "ORM");
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00004014 File Offset: 0x00002214
		public static TableSchema.Table TThanhphanKiemke
		{
			get
			{
				return DataService.GetSchema("t_thanhphan_kiemke", "ORM");
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00004038 File Offset: 0x00002238
		public static TableSchema.Table TThethuoc
		{
			get
			{
				return DataService.GetSchema("t_thethuoc", "ORM");
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0000405C File Offset: 0x0000225C
		public static TableSchema.Table TThuocCapphatChitiet
		{
			get
			{
				return DataService.GetSchema("t_thuoc_capphat_chitiet", "ORM");
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004080 File Offset: 0x00002280
		public static TableSchema.Table TThuocThua
		{
			get
			{
				return DataService.GetSchema("t_thuoc_thua", "ORM");
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000040A4 File Offset: 0x000022A4
		public static TableSchema.Table TThuockho
		{
			get
			{
				return DataService.GetSchema("t_thuockho", "ORM");
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000040C8 File Offset: 0x000022C8
		public static TableSchema.Table TTondauGium
		{
			get
			{
				return DataService.GetSchema("t_tondau_gia", "ORM");
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x000040EC File Offset: 0x000022EC
		public static TableSchema.Table TTondauTemp
		{
			get
			{
				return DataService.GetSchema("t_tondau_temp", "ORM");
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00004110 File Offset: 0x00002310
		public static TableSchema.Table TTondauVacxinTemp
		{
			get
			{
				return DataService.GetSchema("t_tondau_vacxin_temp", "ORM");
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00004134 File Offset: 0x00002334
		public static TableSchema.Table TTongChiphi
		{
			get
			{
				return DataService.GetSchema("T_TONG_CHIPHI", "ORM");
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004158 File Offset: 0x00002358
		public static TableSchema.Table TXuatthuocTheodon
		{
			get
			{
				return DataService.GetSchema("t_xuatthuoc_theodon", "ORM");
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x0000417C File Offset: 0x0000237C
		public static TableSchema.Table TblKedonthuocTempt
		{
			get
			{
				return DataService.GetSchema("tbl_kedonthuoc_tempt", "ORM");
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000041A0 File Offset: 0x000023A0
		public static TableSchema.Table TblTest
		{
			get
			{
				return DataService.GetSchema("tbl_test", "ORM");
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000041C4 File Offset: 0x000023C4
		public static TableSchema.Table TemBenhvien
		{
			get
			{
				return DataService.GetSchema("tem_benhvien", "ORM");
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000041E8 File Offset: 0x000023E8
		public static TableSchema.Table TempBiendongThuoc
		{
			get
			{
				return DataService.GetSchema("temp_biendong_thuoc", "ORM");
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060000BA RID: 186 RVA: 0x0000420C File Offset: 0x0000240C
		public static TableSchema.Table TempData2LI
		{
			get
			{
				return DataService.GetSchema("temp_data2LIS", "ORM");
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004230 File Offset: 0x00002430
		public static TableSchema.Table TempData4Result
		{
			get
			{
				return DataService.GetSchema("temp_data4Result", "ORM");
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004254 File Offset: 0x00002454
		public static TableSchema.Table TempDichvuclsChitiet
		{
			get
			{
				return DataService.GetSchema("TEMP_dichvucls_chitiet", "ORM");
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00004278 File Offset: 0x00002478
		public static TableSchema.Table TempDmucDichvuclsChitiet
		{
			get
			{
				return DataService.GetSchema("temp_dmuc_dichvucls_chitiet", "ORM");
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060000BE RID: 190 RVA: 0x0000429C File Offset: 0x0000249C
		public static TableSchema.Table TempDmucThuoc
		{
			get
			{
				return DataService.GetSchema("temp_dmuc_thuoc", "ORM");
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060000BF RID: 191 RVA: 0x000042C0 File Offset: 0x000024C0
		public static TableSchema.Table TempDmucThuocTemp
		{
			get
			{
				return DataService.GetSchema("temp_dmuc_thuoc_temp", "ORM");
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x000042E4 File Offset: 0x000024E4
		public static TableSchema.Table TempDonvi
		{
			get
			{
				return DataService.GetSchema("temp_donvi", "ORM");
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00004308 File Offset: 0x00002508
		public static TableSchema.Table TempLoaithuoc
		{
			get
			{
				return DataService.GetSchema("temp_loaithuoc", "ORM");
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x0000432C File Offset: 0x0000252C
		public static TableSchema.Table TempQheGium
		{
			get
			{
				return DataService.GetSchema("temp_qhe_gia", "ORM");
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004350 File Offset: 0x00002550
		public static TableSchema.Table TempThuoc
		{
			get
			{
				return DataService.GetSchema("temp_thuoc", "ORM");
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00004374 File Offset: 0x00002574
		public static TableSchema.Table Tempthuoc
		{
			get
			{
				return DataService.GetSchema("tempthuoc", "ORM");
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004398 File Offset: 0x00002598
		public static TableSchema.Table TmpMadichvu2018
		{
			get
			{
				return DataService.GetSchema("tmp_madichvu_2018", "ORM");
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x000043BC File Offset: 0x000025BC
		public static TableSchema.Table TmpMadichvu2019
		{
			get
			{
				return DataService.GetSchema("tmp_madichvu_2019", "ORM");
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000043E0 File Offset: 0x000025E0
		public static TableSchema.Table TmpMathuoc2018
		{
			get
			{
				return DataService.GetSchema("tmp_mathuoc_2018", "ORM");
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00004404 File Offset: 0x00002604
		public static TableSchema.Table TmpMathuoc2019
		{
			get
			{
				return DataService.GetSchema("tmp_mathuoc_2019", "ORM");
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00004428 File Offset: 0x00002628
		public static TableSchema.Table Xml1917
		{
			get
			{
				return DataService.GetSchema("XML_1_917", "ORM");
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060000CA RID: 202 RVA: 0x0000444C File Offset: 0x0000264C
		public static TableSchema.Table Xml2917
		{
			get
			{
				return DataService.GetSchema("XML_2_917", "ORM");
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00004470 File Offset: 0x00002670
		public static TableSchema.Table Xml3917
		{
			get
			{
				return DataService.GetSchema("XML_3_917", "ORM");
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004494 File Offset: 0x00002694
		public static TableSchema.Table Xml4917
		{
			get
			{
				return DataService.GetSchema("XML_4_917", "ORM");
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000044B8 File Offset: 0x000026B8
		public static TableSchema.Table Xml5917
		{
			get
			{
				return DataService.GetSchema("XML_5_917", "ORM");
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000044DC File Offset: 0x000026DC
		public static TableSchema.Table XmlDmDvkt
		{
			get
			{
				return DataService.GetSchema("XML_DM_DVKT", "ORM");
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00004500 File Offset: 0x00002700
		public static TableSchema.Table XmlDmThuoc
		{
			get
			{
				return DataService.GetSchema("XML_DM_THUOC", "ORM");
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00004524 File Offset: 0x00002724
		public static TableSchema.Table XmlDmVtyt
		{
			get
			{
				return DataService.GetSchema("XML_DM_VTYT", "ORM");
			}
		}
	}
}
