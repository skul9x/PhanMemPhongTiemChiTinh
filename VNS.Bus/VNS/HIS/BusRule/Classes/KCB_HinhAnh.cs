using System;
using System.IO;
using System.Transactions;
using System.Windows.Forms;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000021 RID: 33
	public class KCB_HinhAnh
	{
		// Token: 0x0600027B RID: 635 RVA: 0x0002EEA4 File Offset: 0x0002D0A4
		public KCB_HinhAnh()
		{
			this._log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0002EEC8 File Offset: 0x0002D0C8
		public ActionResult PerformActionUpdate(KcbChidinhclsChitiet objChidinhclsChitiet)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(objChidinhclsChitiet.TrangThai).Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo(objChidinhclsChitiet.KetQua).Set(KcbChidinhclsChitiet.Columns.ImgPath1).EqualTo(objChidinhclsChitiet.ImgPath1).Set(KcbChidinhclsChitiet.Columns.ImgPath2).EqualTo(objChidinhclsChitiet.ImgPath2).Set(KcbChidinhclsChitiet.Columns.ImgPath3).EqualTo(objChidinhclsChitiet.ImgPath3).Set(KcbChidinhclsChitiet.Columns.ImgPath4).EqualTo(objChidinhclsChitiet.ImgPath4).Set(KcbChidinhclsChitiet.Columns.FTPImage).EqualTo(objChidinhclsChitiet.FTPImage).Set(KcbChidinhclsChitiet.Columns.IdKhoaThuchien).EqualTo(objChidinhclsChitiet.IdKhoaThuchien).Set(KcbChidinhclsChitiet.Columns.IdPhongThuchien).EqualTo(objChidinhclsChitiet.IdPhongThuchien).Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(objChidinhclsChitiet.NgayThuchien).Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(objChidinhclsChitiet.NguoiThuchien).Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(objChidinhclsChitiet.NgayThuchien).Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(objChidinhclsChitiet.NguoiThuchien).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(objChidinhclsChitiet.IdChitietchidinh).Execute();
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0002F0C8 File Offset: 0x0002D2C8
		public ActionResult UpdateXacNhanDaThucHien(int idChitietchidinh, int trangThai)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						if (trangThai == 2)
						{
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(trangThai).Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(globalVariables.UserName).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(idChitietchidinh).And(KcbChidinhclsChitiet.Columns.TrangThai).IsEqualTo(2).Execute();
						}
						else
						{
							new Update(KcbChidinhclsChitiet.Schema).Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(trangThai).Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(globalVariables.SysDate).Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(globalVariables.UserName).Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(idChitietchidinh).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0002F260 File Offset: 0x0002D460
		public string GetPathImageRadio(string vPatientCode, string vPatientId)
		{
			string imageServerPath = this.GetImageServerPath();
			string text = imageServerPath;
			return string.Concat(new string[]
			{
				text,
				"\\",
				vPatientId,
				"\\",
				vPatientCode
			});
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0002F2A8 File Offset: 0x0002D4A8
		public string GetPathOpenFile(int fileOrder)
		{
			string text = this.path + "\\Path\\ImgPath.txt";
			string result = "C:";
			if (File.Exists(text))
			{
				result = File.ReadAllLines(text)[fileOrder];
			}
			return result;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0002F2EC File Offset: 0x0002D4EC
		public void SavePathOpenFile1(string sPathFile)
		{
			string text = this.path + "\\Path\\ImgPath.txt";
			string text2 = "C:";
			if (File.Exists(text))
			{
				text2 = File.ReadAllLines(text)[1];
			}
			string[] contents = new string[]
			{
				sPathFile,
				text2
			};
			if (File.Exists(text))
			{
				File.WriteAllLines(text, contents);
			}
			else
			{
				File.WriteAllLines(text, contents);
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0002F364 File Offset: 0x0002D564
		public void SavePathOpenFile2(string sPathFile)
		{
			string text = this.path + "\\Path\\ImgPath.txt";
			string text2 = "C:";
			if (File.Exists(text))
			{
				text2 = File.ReadAllLines(text)[0];
			}
			string[] contents = new string[]
			{
				text2,
				sPathFile
			};
			if (File.Exists(text))
			{
				File.WriteAllLines(text, contents);
			}
			else
			{
				File.WriteAllLines(text, contents);
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0002F3DC File Offset: 0x0002D5DC
		public string GetImageServerPath()
		{
			SysConfigRadio sysConfigRadio = ReadOnlyRecord<SysConfigRadio>.FetchByID(1);
			string result;
			if (sysConfigRadio != null)
			{
				result = sysConfigRadio.PathUNC;
			}
			else
			{
				Utility.ShowMsg("Bạn phải chưa khởi tạo Config, Bạn phải cấu hình hệ thống", "Thông báo");
				result = "";
			}
			return result;
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0002F428 File Offset: 0x0002D628
		public ActionResult UpdateSysConfigRadio(SysConfigRadio objConfigRadio)
		{
			ActionResult result;
			try
			{
				using (TransactionScope transactionScope = new TransactionScope())
				{
					using (new SharedDbConnectionScope())
					{
						SqlQuery sqlQuery = new SqlQuery().From(SysConfigRadio.Schema).Where(SysConfigRadio.Columns.SysId).IsEqualTo(1);
						if (sqlQuery.GetRecordCount() <= 0)
						{
							objConfigRadio.IsNew = true;
							objConfigRadio.Save();
						}
						else
						{
							new Update(SysConfigRadio.Schema).Set(SysConfigRadio.PassWordColumn).EqualTo(objConfigRadio.PassWord).Set(SysConfigRadio.UserNameColumn).EqualTo(objConfigRadio.UserName).Set(SysConfigRadio.DomainColumn).EqualTo(objConfigRadio.Domain).Set(SysConfigRadio.PathUNCColumn).EqualTo(objConfigRadio.PathUNC).Where(SysConfigRadio.SysIdColumn).IsEqualTo(1).Execute();
						}
					}
					transactionScope.Complete();
					result = ActionResult.Success;
				}
			}
			catch (Exception ex)
			{
				result = ActionResult.Error;
			}
			return result;
		}

		// Token: 0x04000066 RID: 102
		private Logger _log;

		// Token: 0x04000067 RID: 103
		private string path = Application.StartupPath;
	}
}
