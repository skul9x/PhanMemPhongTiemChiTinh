using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using System.Xml;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.HIS.BHYT.Class
{
	// Token: 0x02000006 RID: 6
	public class KCB_BHYT
	{
		// Token: 0x0600003F RID: 63 RVA: 0x0000E96C File Offset: 0x0000CB6C
		public bool ProcessCreateTemp(string maluotkham, long idBenhnhan)
		{
			bool result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (SharedDbConnectionScope sharedDbConnectionScope = new SharedDbConnectionScope())
					{
						SPs.SpXmlThongTuBHYT917(maluotkham, new long?(idBenhnhan)).Execute();
						sharedDbConnectionScope.Dispose();
					}
					transactionScope.Complete();
					result = true;
				}
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000EA24 File Offset: 0x0000CC24
		private bool ProcessCreateXml4210(string maluotKham, string _path)
		{
			this._sLocalPath = _path;
			if (!Directory.Exists(this._sLocalPath))
			{
				Directory.CreateDirectory(this._sLocalPath);
			}
			this._xmlWriterSettings = new XmlWriterSettings
			{
				Encoding = new UnicodeEncoding(false, false),
				Indent = true,
				IndentChars = "\t",
				OmitXmlDeclaration = true
			};
			this._dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(maluotKham)).GetDataSet();
			bool result;
			if (this._dtXml.Tables[0].Rows.Count <= 0)
			{
				Utility.ShowMsg("Không có dữ liệu để chuyển!");
				result = false;
			}
			else if (this._dtXml.Tables[0].Rows.Count <= 0)
			{
				result = true;
			}
			else
			{
				this._sFileName = string.Concat(new string[]
				{
					Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]),
					"_",
					Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]),
					"_",
					Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]),
					"_CheckOut.xml"
				});
				string sLocalPath = this._sLocalPath;
				if (!Directory.Exists(sLocalPath))
				{
					Directory.CreateDirectory(sLocalPath);
				}
				this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, this._xmlWriterSettings))
				{
					xmlWriter.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
					xmlWriter.WriteStartElement("TONG_HOP");
					xmlWriter.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"]));
					xmlWriter.WriteElementString("STT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["STT"]));
					xmlWriter.WriteElementString("MA_BN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BN"]));
					xmlWriter.WriteStartElement("HO_TEN");
					xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["HO_TEN"]));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("NGAY_SINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
					xmlWriter.WriteElementString("GIOI_TINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
					xmlWriter.WriteStartElement("DIA_CHI");
					xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["DIA_CHI"]));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("MA_THE", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]));
					xmlWriter.WriteElementString("MA_DKBD", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_DKBD"]));
					xmlWriter.WriteElementString("GT_THE_TU", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
					xmlWriter.WriteElementString("GT_THE_DEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
					xmlWriter.WriteElementString("MIEN_CUNG_CT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MIEN_CUNG_CT"]));
					xmlWriter.WriteElementString("MA_BENH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENH"]));
					xmlWriter.WriteElementString("MA_BENHKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
					xmlWriter.WriteStartElement("TEN_BENH");
					xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TEN_BENH"]));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("MA_LYDO_VVIEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
					xmlWriter.WriteElementString("MA_NOI_CHUYEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
					xmlWriter.WriteElementString("MA_TAI_NAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
					xmlWriter.WriteElementString("NGAY_VAO", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
					xmlWriter.WriteElementString("NGAY_RA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_RA"]));
					xmlWriter.WriteElementString("SO_NGAY_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
					xmlWriter.WriteElementString("KET_QUA_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
					xmlWriter.WriteElementString("TINH_TRANG_RV", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
					xmlWriter.WriteElementString("NGAY_TTOAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
					xmlWriter.WriteElementString("T_THUOC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_THUOC"]));
					xmlWriter.WriteElementString("T_VTYT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_VTYT"]));
					xmlWriter.WriteElementString("T_TONGCHI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
					xmlWriter.WriteElementString("T_BNCCT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BNCCT"]));
					xmlWriter.WriteElementString("T_BNTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BNTT"]));
					xmlWriter.WriteElementString("T_BHTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BHTT"]));
					xmlWriter.WriteElementString("T_NGUONKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
					xmlWriter.WriteElementString("T_NGOAIDS", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
					xmlWriter.WriteElementString("NAM_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NAM_QT"]));
					xmlWriter.WriteElementString("THANG_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["THANG_QT"]));
					xmlWriter.WriteElementString("MA_LOAI_KCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
					xmlWriter.WriteElementString("MA_KHOA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHOA"]));
					xmlWriter.WriteElementString("MA_CSKCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
					xmlWriter.WriteElementString("MA_KHUVUC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHUVUC"], ""));
					xmlWriter.WriteElementString("MA_PTTT_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], ""));
					xmlWriter.WriteElementString("CAN_NANG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["CAN_NANG"]));
					xmlWriter.WriteEndElement();
					xmlWriter.Flush();
				}
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				string text = Convert.ToBase64String(unicodeEncoding.GetBytes(stringBuilder.ToString()));
				UnicodeEncoding unicodeEncoding2 = new UnicodeEncoding();
				string text2 = "";
				if (this._dtXml.Tables[1].Rows.Count > 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					using (XmlWriter xmlWriter2 = XmlWriter.Create(stringBuilder2, this._xmlWriterSettings))
					{
						xmlWriter2.WriteStartElement("DSACH_CHI_TIET_THUOC");
						foreach (object obj in this._dtXml.Tables[1].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							xmlWriter2.WriteStartElement("CHI_TIET_THUOC");
							xmlWriter2.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							xmlWriter2.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							xmlWriter2.WriteElementString("MA_THUOC", Utility.sDbnull(dataRow["MA_THUOC"]));
							xmlWriter2.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
							xmlWriter2.WriteStartElement("TEN_THUOC");
							xmlWriter2.WriteCData(Utility.sDbnull(dataRow["TEN_THUOC"]));
							xmlWriter2.WriteEndElement();
							xmlWriter2.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
							xmlWriter2.WriteStartElement("HAM_LUONG");
							xmlWriter2.WriteCData(Utility.sDbnull(dataRow["HAM_LUONG"]));
							xmlWriter2.WriteEndElement();
							xmlWriter2.WriteElementString("DUONG_DUNG", Utility.sDbnull(dataRow["DUONG_DUNG"]));
							xmlWriter2.WriteStartElement("LIEU_DUNG");
							xmlWriter2.WriteCData(Utility.sDbnull(dataRow["LIEU_DUNG"]));
							xmlWriter2.WriteEndElement();
							xmlWriter2.WriteElementString("SO_DANG_KY", Utility.sDbnull(dataRow["SO_DANG_KY"]));
							xmlWriter2.WriteElementString("TT_THAU", Utility.sDbnull(dataRow["TT_THAU"]));
							xmlWriter2.WriteElementString("PHAM_VI", Utility.sDbnull(dataRow["PHAM_VI"]));
							xmlWriter2.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
							xmlWriter2.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
							xmlWriter2.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
							xmlWriter2.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
							xmlWriter2.WriteElementString("MUC_HUONG", Utility.sDbnull(dataRow["MUC_HUONG"]));
							xmlWriter2.WriteElementString("T_NGUONKHAC", Utility.sDbnull(dataRow["T_NGUONKHAC"]));
							xmlWriter2.WriteElementString("T_BNTT", Utility.sDbnull(dataRow["T_BNTT"]));
							xmlWriter2.WriteElementString("T_BHTT", Utility.sDbnull(dataRow["T_BHTT"]));
							xmlWriter2.WriteElementString("T_BNCCT", Utility.sDbnull(dataRow["T_BNCCT"]));
							xmlWriter2.WriteElementString("T_NGOAIDS", Utility.sDbnull(dataRow["T_NGOAIDS"]));
							xmlWriter2.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
							xmlWriter2.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
							xmlWriter2.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
							xmlWriter2.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
							xmlWriter2.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
							xmlWriter2.WriteEndElement();
						}
						xmlWriter2.WriteEndElement();
						xmlWriter2.Flush();
					}
					text2 = Convert.ToBase64String(unicodeEncoding2.GetBytes(stringBuilder2.ToString()));
				}
				UnicodeEncoding unicodeEncoding3 = new UnicodeEncoding();
				string text3 = "";
				if (this._dtXml.Tables[2].Rows.Count > 0)
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					using (XmlWriter xmlWriter3 = XmlWriter.Create(stringBuilder3, this._xmlWriterSettings))
					{
						xmlWriter3.WriteStartElement("DSACH_CHI_TIET_DVKT");
						foreach (object obj2 in this._dtXml.Tables[2].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							xmlWriter3.WriteStartElement("CHI_TIET_DVKT");
							xmlWriter3.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							xmlWriter3.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							xmlWriter3.WriteElementString("MA_DICH_VU", Utility.sDbnull(dataRow["MA_DICH_VU"]));
							xmlWriter3.WriteElementString("MA_VAT_TU", Utility.sDbnull(dataRow["MA_VAT_TU"]));
							xmlWriter3.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
							xmlWriter3.WriteElementString("GOI_VTYT", Utility.sDbnull(dataRow["GOI_VTYT"]));
							xmlWriter3.WriteStartElement("TEN_VAT_TU");
							xmlWriter3.WriteCData(Utility.sDbnull(dataRow["TEN_VAT_TU"]));
							xmlWriter3.WriteEndElement();
							xmlWriter3.WriteStartElement("TEN_DICH_VU");
							xmlWriter3.WriteCData(Utility.sDbnull(dataRow["TEN_DICH_VU"]));
							xmlWriter3.WriteEndElement();
							xmlWriter3.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
							xmlWriter3.WriteElementString("PHAM_VI", Utility.sDbnull(dataRow["PHAM_VI"]));
							xmlWriter3.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
							xmlWriter3.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
							xmlWriter3.WriteElementString("TT_THAU", Utility.sDbnull(dataRow["TT_THAU"]));
							xmlWriter3.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
							xmlWriter3.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
							xmlWriter3.WriteElementString("T_TRANTT", Utility.sDbnull(dataRow["T_TRANTT"]));
							xmlWriter3.WriteElementString("MUC_HUONG", Utility.sDbnull(dataRow["MUC_HUONG"]));
							xmlWriter3.WriteElementString("T_NGUONKHAC", Utility.sDbnull(dataRow["T_NGUONKHAC"]));
							xmlWriter3.WriteElementString("T_BNTT", Utility.sDbnull(dataRow["T_BNTT"]));
							xmlWriter3.WriteElementString("T_BHTT", Utility.sDbnull(dataRow["T_BHTT"]));
							xmlWriter3.WriteElementString("T_BNCCT", Utility.sDbnull(dataRow["T_BNCCT"]));
							xmlWriter3.WriteElementString("T_NGOAIDS", Utility.sDbnull(dataRow["T_NGOAIDS"]));
							xmlWriter3.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
							xmlWriter3.WriteElementString("MA_GIUONG", Utility.sDbnull(dataRow["MA_GIUONG"]));
							xmlWriter3.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
							xmlWriter3.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
							xmlWriter3.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
							xmlWriter3.WriteElementString("NGAY_KQ", Utility.sDbnull(dataRow["NGAY_KQ"]));
							xmlWriter3.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
							xmlWriter3.WriteEndElement();
						}
						xmlWriter3.WriteEndElement();
						xmlWriter3.Flush();
					}
					text3 = Convert.ToBase64String(unicodeEncoding3.GetBytes(stringBuilder3.ToString()));
				}
				using (XmlWriter xmlWriter4 = XmlWriter.Create(this._sLocalFilePath, this._xmlWriterSettings))
				{
					this._macskcb = globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD;
					xmlWriter4.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
					xmlWriter4.WriteStartElement("GIAMDINHHS");
					xmlWriter4.WriteStartElement("THONGTINDONVI");
					xmlWriter4.WriteElementString("MACSKCB", Utility.sDbnull(this._macskcb));
					xmlWriter4.WriteEndElement();
					xmlWriter4.WriteStartElement("THONGTINHOSO");
					xmlWriter4.WriteElementString("NGAYLAP", Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
					xmlWriter4.WriteElementString("SOLUONGHOSO", Utility.sDbnull(1));
					xmlWriter4.WriteStartElement("DANHSACHHOSO");
					xmlWriter4.WriteStartElement("HOSO");
					if (text != "")
					{
						xmlWriter4.WriteStartElement("FILEHOSO");
						xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));
						xmlWriter4.WriteElementString("NOIDUNGFILE", text);
						xmlWriter4.WriteEndElement();
					}
					if (text2 != "")
					{
						xmlWriter4.WriteStartElement("FILEHOSO");
						xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
						xmlWriter4.WriteElementString("NOIDUNGFILE", text2);
						xmlWriter4.WriteEndElement();
					}
					if (text3 != "")
					{
						xmlWriter4.WriteStartElement("FILEHOSO");
						xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));
						xmlWriter4.WriteElementString("NOIDUNGFILE", text3);
						xmlWriter4.WriteEndElement();
					}
					xmlWriter4.WriteEndElement();
					xmlWriter4.WriteEndElement();
					xmlWriter4.WriteEndElement();
					xmlWriter4.Flush();
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000100FC File Offset: 0x0000E2FC
		private bool ProcessCreateXml917(string maluotKham, string _path)
		{
			this._sLocalPath = _path;
			if (!Directory.Exists(this._sLocalPath))
			{
				Directory.CreateDirectory(this._sLocalPath);
			}
			this._xmlWriterSettings = new XmlWriterSettings
			{
				Encoding = new UnicodeEncoding(false, false),
				Indent = true,
				IndentChars = "\t",
				OmitXmlDeclaration = true
			};
			this._dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(maluotKham)).GetDataSet();
			bool result;
			if (this._dtXml.Tables[0].Rows.Count <= 0)
			{
				Utility.ShowMsg("Không có dữ liệu để chuyển!");
				result = false;
			}
			else if (this._dtXml.Tables[0].Rows.Count <= 0)
			{
				result = true;
			}
			else
			{
				this._sFileName = string.Concat(new string[]
				{
					Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]),
					"_",
					Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]),
					"_",
					Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]),
					"_CheckOut.xml"
				});
				string sLocalPath = this._sLocalPath;
				if (!Directory.Exists(sLocalPath))
				{
					Directory.CreateDirectory(sLocalPath);
				}
				this._sLocalFilePath = this._sLocalPath + "\\" + this._sFileName;
				StringBuilder stringBuilder = new StringBuilder();
				using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, this._xmlWriterSettings))
				{
					xmlWriter.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
					xmlWriter.WriteStartElement("TONG_HOP");
					xmlWriter.WriteElementString("MA_LK", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LK"]));
					xmlWriter.WriteElementString("STT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["STT"]));
					xmlWriter.WriteElementString("MA_BN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BN"]));
					xmlWriter.WriteStartElement("HO_TEN");
					xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["HO_TEN"]));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("NGAY_SINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
					xmlWriter.WriteElementString("GIOI_TINH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
					xmlWriter.WriteStartElement("DIA_CHI");
					xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["DIA_CHI"]));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("MA_THE", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_THE"]));
					xmlWriter.WriteElementString("MA_DKBD", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_DKBD"]));
					xmlWriter.WriteElementString("GT_THE_TU", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
					xmlWriter.WriteElementString("GT_THE_DEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
					xmlWriter.WriteElementString("MA_BENH", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENH"]));
					xmlWriter.WriteElementString("MA_BENHKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
					xmlWriter.WriteStartElement("TEN_BENH");
					xmlWriter.WriteCData(Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TEN_BENH"]));
					xmlWriter.WriteEndElement();
					xmlWriter.WriteElementString("MA_LYDO_VVIEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
					xmlWriter.WriteElementString("MA_NOI_CHUYEN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
					xmlWriter.WriteElementString("MA_TAI_NAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
					xmlWriter.WriteElementString("NGAY_VAO", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
					xmlWriter.WriteElementString("NGAY_RA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_RA"]));
					xmlWriter.WriteElementString("SO_NGAY_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
					xmlWriter.WriteElementString("KET_QUA_DTRI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
					xmlWriter.WriteElementString("TINH_TRANG_RV", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
					xmlWriter.WriteElementString("NGAY_TTOAN", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
					xmlWriter.WriteElementString("MUC_HUONG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MUC_HUONG"]));
					xmlWriter.WriteElementString("T_THUOC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_THUOC"]));
					xmlWriter.WriteElementString("T_VTYT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_VTYT"]));
					xmlWriter.WriteElementString("T_TONGCHI", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
					xmlWriter.WriteElementString("T_BNTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BNTT"]));
					xmlWriter.WriteElementString("T_BHTT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_BHTT"]));
					xmlWriter.WriteElementString("T_NGUONKHAC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
					xmlWriter.WriteElementString("T_NGOAIDS", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
					xmlWriter.WriteElementString("NAM_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["NAM_QT"]));
					xmlWriter.WriteElementString("THANG_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["THANG_QT"]));
					xmlWriter.WriteElementString("MA_LOAI_KCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
					xmlWriter.WriteElementString("MA_KHOA", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHOA"]));
					xmlWriter.WriteElementString("MA_CSKCB", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
					xmlWriter.WriteElementString("MA_KHUVUC", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_KHUVUC"], "_"));
					xmlWriter.WriteElementString("MA_PTTT_QT", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], "_"));
					xmlWriter.WriteElementString("CAN_NANG", Utility.sDbnull(this._dtXml.Tables[0].Rows[0]["CAN_NANG"]));
					xmlWriter.WriteEndElement();
					xmlWriter.Flush();
				}
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				string text = Convert.ToBase64String(unicodeEncoding.GetBytes(stringBuilder.ToString()));
				UnicodeEncoding unicodeEncoding2 = new UnicodeEncoding();
				string text2 = "";
				if (this._dtXml.Tables[1].Rows.Count > 0)
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					using (XmlWriter xmlWriter2 = XmlWriter.Create(stringBuilder2, this._xmlWriterSettings))
					{
						xmlWriter2.WriteStartElement("DSACH_CHI_TIET_THUOC");
						foreach (object obj in this._dtXml.Tables[1].Rows)
						{
							DataRow dataRow = (DataRow)obj;
							xmlWriter2.WriteStartElement("CHI_TIET_THUOC");
							xmlWriter2.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							xmlWriter2.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							xmlWriter2.WriteElementString("MA_THUOC", Utility.sDbnull(dataRow["MA_THUOC"]));
							xmlWriter2.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
							xmlWriter2.WriteStartElement("TEN_THUOC");
							xmlWriter2.WriteCData(Utility.sDbnull(dataRow["TEN_THUOC"]));
							xmlWriter2.WriteEndElement();
							xmlWriter2.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
							xmlWriter2.WriteStartElement("HAM_LUONG");
							xmlWriter2.WriteCData(Utility.sDbnull(dataRow["HAM_LUONG"]));
							xmlWriter2.WriteEndElement();
							xmlWriter2.WriteElementString("DUONG_DUNG", Utility.sDbnull(dataRow["DUONG_DUNG"]));
							xmlWriter2.WriteStartElement("LIEU_DUNG");
							xmlWriter2.WriteCData(Utility.sDbnull(dataRow["LIEU_DUNG"]));
							xmlWriter2.WriteEndElement();
							xmlWriter2.WriteElementString("SO_DANG_KY", Utility.sDbnull(dataRow["SO_DANG_KY"]));
							xmlWriter2.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
							xmlWriter2.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
							xmlWriter2.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
							xmlWriter2.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
							xmlWriter2.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
							xmlWriter2.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
							xmlWriter2.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
							xmlWriter2.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
							xmlWriter2.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
							xmlWriter2.WriteEndElement();
						}
						xmlWriter2.WriteEndElement();
						xmlWriter2.Flush();
					}
					text2 = Convert.ToBase64String(unicodeEncoding2.GetBytes(stringBuilder2.ToString()));
				}
				UnicodeEncoding unicodeEncoding3 = new UnicodeEncoding();
				string text3 = "";
				if (this._dtXml.Tables[2].Rows.Count > 0)
				{
					StringBuilder stringBuilder3 = new StringBuilder();
					using (XmlWriter xmlWriter3 = XmlWriter.Create(stringBuilder3, this._xmlWriterSettings))
					{
						xmlWriter3.WriteStartElement("DSACH_CHI_TIET_DVKT");
						foreach (object obj2 in this._dtXml.Tables[2].Rows)
						{
							DataRow dataRow = (DataRow)obj2;
							xmlWriter3.WriteStartElement("CHI_TIET_DVKT");
							xmlWriter3.WriteElementString("MA_LK", Utility.sDbnull(dataRow["MA_LK"]));
							xmlWriter3.WriteElementString("STT", Utility.sDbnull(dataRow["STT"]));
							xmlWriter3.WriteElementString("MA_DICH_VU", Utility.sDbnull(dataRow["MA_DICH_VU"]));
							xmlWriter3.WriteElementString("MA_VAT_TU", Utility.sDbnull(dataRow["MA_VAT_TU"]));
							xmlWriter3.WriteElementString("MA_NHOM", Utility.sDbnull(dataRow["MA_NHOM"]));
							xmlWriter3.WriteStartElement("TEN_DICH_VU");
							xmlWriter3.WriteCData(Utility.sDbnull(dataRow["TEN_DICH_VU"]));
							xmlWriter3.WriteEndElement();
							xmlWriter3.WriteElementString("DON_VI_TINH", Utility.sDbnull(dataRow["DON_VI_TINH"]));
							xmlWriter3.WriteElementString("SO_LUONG", Utility.sDbnull(dataRow["SO_LUONG"]));
							xmlWriter3.WriteElementString("DON_GIA", Utility.sDbnull(dataRow["DON_GIA"]));
							xmlWriter3.WriteElementString("TYLE_TT", Utility.sDbnull(dataRow["TYLE_TT"]));
							xmlWriter3.WriteElementString("THANH_TIEN", Utility.sDbnull(dataRow["THANH_TIEN"]));
							xmlWriter3.WriteElementString("MA_KHOA", Utility.sDbnull(dataRow["MA_KHOA"]));
							xmlWriter3.WriteElementString("MA_BAC_SI", Utility.sDbnull(dataRow["MA_BAC_SI"]));
							xmlWriter3.WriteElementString("MA_BENH", Utility.sDbnull(dataRow["MA_BENH"]));
							xmlWriter3.WriteElementString("NGAY_YL", Utility.sDbnull(dataRow["NGAY_YL"]));
							xmlWriter3.WriteElementString("NGAY_KQ", Utility.sDbnull(dataRow["NGAY_KQ"]));
							xmlWriter3.WriteElementString("MA_PTTT", Utility.sDbnull(dataRow["MA_PTTT"]));
							xmlWriter3.WriteEndElement();
						}
						xmlWriter3.WriteEndElement();
						xmlWriter3.Flush();
					}
					text3 = Convert.ToBase64String(unicodeEncoding3.GetBytes(stringBuilder3.ToString()));
				}
				using (XmlWriter xmlWriter4 = XmlWriter.Create(this._sLocalFilePath, this._xmlWriterSettings))
				{
					this._macskcb = globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD;
					xmlWriter4.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", '"'));
					xmlWriter4.WriteStartElement("GIAMDINHHS");
					xmlWriter4.WriteStartElement("THONGTINDONVI");
					xmlWriter4.WriteElementString("MACSKCB", Utility.sDbnull(this._macskcb));
					xmlWriter4.WriteEndElement();
					xmlWriter4.WriteStartElement("THONGTINHOSO");
					xmlWriter4.WriteElementString("NGAYLAP", Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
					xmlWriter4.WriteElementString("SOLUONGHOSO", Utility.sDbnull(1));
					xmlWriter4.WriteStartElement("DANHSACHHOSO");
					xmlWriter4.WriteStartElement("HOSO");
					if (text != "")
					{
						xmlWriter4.WriteStartElement("FILEHOSO");
						xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));
						xmlWriter4.WriteElementString("NOIDUNGFILE", text);
						xmlWriter4.WriteEndElement();
					}
					if (text2 != "")
					{
						xmlWriter4.WriteStartElement("FILEHOSO");
						xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
						xmlWriter4.WriteElementString("NOIDUNGFILE", text2);
						xmlWriter4.WriteEndElement();
					}
					if (text3 != "")
					{
						xmlWriter4.WriteStartElement("FILEHOSO");
						xmlWriter4.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));
						xmlWriter4.WriteElementString("NOIDUNGFILE", text3);
						xmlWriter4.WriteEndElement();
					}
					xmlWriter4.WriteEndElement();
					xmlWriter4.WriteEndElement();
					xmlWriter4.WriteEndElement();
					xmlWriter4.Flush();
				}
				result = true;
			}
			return result;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00011534 File Offset: 0x0000F734
		public bool ProcessCreateXml(string maluotKham, string path, int congvan)
		{
			bool result;
			try
			{
				bool flag = false;
				if (congvan == 1)
				{
					flag = this.ProcessCreateXml917(maluotKham, path);
				}
				else if (congvan == 2)
				{
					this.ProcessCreateXml917(maluotKham, path);
				}
				else
				{
					flag = this.ProcessCreateXml4210(maluotKham, path);
				}
				result = flag;
			}
			catch (Exception ex)
			{
				this.log.Trace("Lỗi:" + ex.Message);
				result = false;
			}
			return result;
		}

		// Token: 0x04000069 RID: 105
		private const string _sNewline = "\r\n";

		// Token: 0x0400006A RID: 106
		private bool _bHasloaded;

		// Token: 0x0400006B RID: 107
		private DataSet _dtXml = new DataSet();

		// Token: 0x0400006C RID: 108
		private DataTable _mDtTimKiem = new DataTable();

		// Token: 0x0400006D RID: 109
		private string _macskcb = "27025";

		// Token: 0x0400006E RID: 110
		private string _sFileName;

		// Token: 0x0400006F RID: 111
		private string _sLocalFilePath;

		// Token: 0x04000070 RID: 112
		private string _sLocalPath = Application.StartupPath + "XML";

		// Token: 0x04000071 RID: 113
		private XmlWriter _xmlWriter917;

		// Token: 0x04000072 RID: 114
		private XmlWriterSettings _xmlWriterSettings;

		// Token: 0x04000073 RID: 115
		private Logger log;

		// Token: 0x02000007 RID: 7
		// (Invoke) Token: 0x06000045 RID: 69
		public delegate void AddLog(string logText, Color sActionColor);
	}
}
