using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.GridEX;
using Janus.Windows.Ribbon;
using Janus.Windows.UI.Dock;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BHYT
{
	// Token: 0x02000003 RID: 3
	public partial class frmViewDetail : Form
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000026E6 File Offset: 0x000008E6
		public frmViewDetail(string maLk)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.PatientCode = maLk;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002724 File Offset: 0x00000924
		private void frmViewDetail_Load(object sender, EventArgs e)
		{
			this._dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(this.PatientCode)).GetDataSet();
			if (this._dtXml.Tables[0].Rows.Count > 0)
			{
				this.grdList.DataSource = this._dtXml.Tables[0];
			}
			if (this._dtXml.Tables[1].Rows.Count > 0)
			{
				this.gridThuoc.DataSource = this._dtXml.Tables[1];
			}
			if (this._dtXml.Tables[2].Rows.Count > 0)
			{
				this.gridDVKT.DataSource = this._dtXml.Tables[2];
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000281C File Offset: 0x00000A1C
		private void grdList_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (this.grdList.CurrentRow != null)
				{
					if (Utility.sDbnull(this.grdList.GetValue("MA_LK"), "") != "")
					{
						new Update(Xml1917.Schema).Set(Xml1917.Columns.Stt).EqualTo(this.grdList.GetValue(Xml1917.Columns.Stt)).Set(Xml1917.Columns.MaBn).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaBn)).Set(Xml1917.Columns.HoTen).EqualTo(this.grdList.GetValue(Xml1917.Columns.HoTen)).Set(Xml1917.Columns.NgaySinh).EqualTo(this.grdList.GetValue(Xml1917.Columns.NgaySinh)).Set(Xml1917.Columns.DiaChi).EqualTo(this.grdList.GetValue(Xml1917.Columns.DiaChi)).Set(Xml1917.Columns.MaThe).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaThe)).Set(Xml1917.Columns.MaDkbd).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaDkbd)).Set(Xml1917.Columns.GtTheTu).EqualTo(this.grdList.GetValue(Xml1917.Columns.GtTheTu)).Set(Xml1917.Columns.GtTheDen).EqualTo(this.grdList.GetValue(Xml1917.Columns.GtTheDen)).Set(Xml1917.Columns.MienCungCt).EqualTo(this.grdList.GetValue(Xml1917.Columns.MienCungCt)).Set(Xml1917.Columns.TenBenh).EqualTo(this.grdList.GetValue(Xml1917.Columns.TenBenh)).Set(Xml1917.Columns.MaBenh).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaBenh)).Set(Xml1917.Columns.MaBenhkhac).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaBenhkhac)).Set(Xml1917.Columns.MaLydoVvien).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaLydoVvien)).Set(Xml1917.Columns.MaNoiChuyen).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaNoiChuyen)).Set(Xml1917.Columns.MaTaiNan).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaTaiNan)).Set(Xml1917.Columns.NgayRa).EqualTo(this.grdList.GetValue(Xml1917.Columns.NgayRa)).Set(Xml1917.Columns.NgayVao).EqualTo(this.grdList.GetValue(Xml1917.Columns.NgayVao)).Set(Xml1917.Columns.SoNgayDtri).EqualTo(this.grdList.GetValue(Xml1917.Columns.SoNgayDtri)).Set(Xml1917.Columns.KetQuaDtri).EqualTo(this.grdList.GetValue(Xml1917.Columns.KetQuaDtri)).Set(Xml1917.Columns.TinhTrangRv).EqualTo(this.grdList.GetValue(Xml1917.Columns.TinhTrangRv)).Set(Xml1917.Columns.NgayTtoan).EqualTo(this.grdList.GetValue(Xml1917.Columns.NgayTtoan)).Set(Xml1917.Columns.MucHuong).EqualTo(this.grdList.GetValue(Xml1917.Columns.MucHuong)).Set(Xml1917.Columns.TThuoc).EqualTo(this.grdList.GetValue(Xml1917.Columns.TThuoc)).Set(Xml1917.Columns.TVtyt).EqualTo(this.grdList.GetValue(Xml1917.Columns.TVtyt)).Set(Xml1917.Columns.TTongchi).EqualTo(this.grdList.GetValue(Xml1917.Columns.TTongchi)).Set(Xml1917.Columns.TBntt).EqualTo(this.grdList.GetValue(Xml1917.Columns.TBntt)).Set(Xml1917.Columns.TBncct).EqualTo(this.grdList.GetValue(Xml1917.Columns.TBncct)).Set(Xml1917.Columns.TBhtt).EqualTo(this.grdList.GetValue(Xml1917.Columns.TBhtt)).Set(Xml1917.Columns.TNguonkhac).EqualTo(this.grdList.GetValue(Xml1917.Columns.TNguonkhac)).Set(Xml1917.Columns.TNgoaids).EqualTo(this.grdList.GetValue(Xml1917.Columns.TNgoaids)).Set(Xml1917.Columns.NamQt).EqualTo(this.grdList.GetValue(Xml1917.Columns.NamQt)).Set(Xml1917.Columns.ThangQt).EqualTo(this.grdList.GetValue(Xml1917.Columns.ThangQt)).Set(Xml1917.Columns.MaLoaiKcb).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaLoaiKcb)).Set(Xml1917.Columns.MaKhoa).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaKhoa)).Set(Xml1917.Columns.MaCskcb).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaCskcb)).Set(Xml1917.Columns.MaKhuvuc).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaKhuvuc)).Set(Xml1917.Columns.MaPtttQt).EqualTo(this.grdList.GetValue(Xml1917.Columns.MaPtttQt)).Set(Xml1917.Columns.CanNang).EqualTo(this.grdList.GetValue(Xml1917.Columns.CanNang)).Where(Xml1917.Columns.MaLk).IsEqualTo(this.grdList.GetValue(Xml1917.Columns.MaLk)).Execute();
					}
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002D90 File Offset: 0x00000F90
		private void gridThuoc_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (Utility.sDbnull(this.gridThuoc.GetValue("ID_XML2"), "") != "")
				{
					new Update(Xml2917.Schema).Set(Xml2917.Columns.Stt).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.Stt)).Set(Xml2917.Columns.MaThuoc).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.MaThuoc)).Set(Xml2917.Columns.MaNhom).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.MaNhom)).Set(Xml2917.Columns.TenThuoc).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TenThuoc)).Set(Xml2917.Columns.DonViTinh).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.DonViTinh)).Set(Xml2917.Columns.HamLuong).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.HamLuong)).Set(Xml2917.Columns.LieuDung).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.LieuDung)).Set(Xml2917.Columns.SoDangKy).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.SoDangKy)).Set(Xml2917.Columns.SoLuong).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.SoLuong)).Set(Xml2917.Columns.DonGia).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.DonGia)).Set(Xml2917.Columns.TyleTt).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TyleTt)).Set(Xml2917.Columns.ThanhTien).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.ThanhTien)).Set(Xml2917.Columns.MaKhoa).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.MaKhoa)).Set(Xml2917.Columns.MaBacSi).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.MaBacSi)).Set(Xml2917.Columns.MaBenh).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.MaBenh)).Set(Xml2917.Columns.NgayYl).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.NgayYl)).Set(Xml2917.Columns.MaPttt).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.MaPttt)).Set(Xml2917.Columns.TtThau).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TtThau)).Set(Xml2917.Columns.PhamVi).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.PhamVi)).Set(Xml2917.Columns.MucHuong).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.MucHuong)).Set(Xml2917.Columns.TNguonkhac).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TNguonkhac)).Set(Xml2917.Columns.TBntt).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TBntt)).Set(Xml2917.Columns.TBncct).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TBncct)).Set(Xml2917.Columns.TBhtt).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TBhtt)).Set(Xml2917.Columns.TNgoaids).EqualTo(this.gridThuoc.GetValue(Xml2917.Columns.TNgoaids)).Where(Xml2917.Columns.IdXML2).IsEqualTo(this.gridThuoc.GetValue(Xml2917.Columns.IdXML2)).Execute();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00003138 File Offset: 0x00001338
		private void gridDVKT_CellUpdated(object sender, ColumnActionEventArgs e)
		{
			try
			{
				if (Utility.sDbnull(this.gridDVKT.GetValue("ID_XML3"), "") != "")
				{
					new Update(Xml3917.Schema).Set(Xml3917.Columns.Stt).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.Stt)).Set(Xml3917.Columns.MaDichVu).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MaDichVu)).Set(Xml3917.Columns.MaVatTu).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MaVatTu)).Set(Xml3917.Columns.TenDichVu).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TenDichVu)).Set(Xml3917.Columns.TenVatTu).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TenVatTu)).Set(Xml3917.Columns.DonViTinh).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.DonViTinh)).Set(Xml3917.Columns.NgayKq).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.NgayKq)).Set(Xml3917.Columns.SoLuong).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.SoLuong)).Set(Xml3917.Columns.DonGia).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.DonGia)).Set(Xml3917.Columns.TyleTt).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TyleTt)).Set(Xml3917.Columns.ThanhTien).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.ThanhTien)).Set(Xml3917.Columns.MaKhoa).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MaKhoa)).Set(Xml3917.Columns.MaBacSi).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MaBacSi)).Set(Xml3917.Columns.MaBenh).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MaBenh)).Set(Xml3917.Columns.NgayYl).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.NgayYl)).Set(Xml3917.Columns.MaPttt).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MaPttt)).Set(Xml3917.Columns.TtThau).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TtThau)).Set(Xml3917.Columns.PhamVi).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.PhamVi)).Set(Xml3917.Columns.MucHuong).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MucHuong)).Set(Xml3917.Columns.TNguonkhac).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TNguonkhac)).Set(Xml3917.Columns.TBntt).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TBntt)).Set(Xml3917.Columns.TBncct).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TBncct)).Set(Xml3917.Columns.TBhtt).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TBhtt)).Set(Xml3917.Columns.TNgoaids).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TNgoaids)).Set(Xml3917.Columns.GoiVtyt).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.GoiVtyt)).Set(Xml3917.Columns.MaGiuong).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.MaGiuong)).Set(Xml3917.Columns.TTrantt).EqualTo(this.gridDVKT.GetValue(Xml3917.Columns.TTrantt)).Where(Xml3917.Columns.IdXML3).IsEqualTo(this.gridDVKT.GetValue(Xml3917.Columns.IdXML3)).Execute();
				}
			}
			catch (Exception ex)
			{
				Utility.ShowMsg(ex.Message);
			}
		}

		// Token: 0x04000009 RID: 9
		private readonly string PatientCode = "";

		// Token: 0x0400000A RID: 10
		private DataSet _dtXml = new DataSet();
	}
}
