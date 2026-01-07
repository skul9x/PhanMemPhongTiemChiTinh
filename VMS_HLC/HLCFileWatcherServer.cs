using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Transactions;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.FSW
{
	// Token: 0x02000006 RID: 6
	internal class HLCFileWatcherServer : FileWatcherServer
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002354 File Offset: 0x00000554
		public override void OnChanged(object source, FileSystemEventArgs e)
		{
			try
			{
				if (e.ChangeType != WatcherChangeTypes.Deleted)
				{
					this.StartAnalysisFile(e.FullPath);
				}
			}
			catch (Exception ex)
			{
				this.MyLog.Error(string.Format(ex.Message, new object[0]));
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000023F4 File Offset: 0x000005F4
		private void StartAnalysisFile(string fullpath)
		{
			this.MyLog.Trace(string.Format("------------------Begin Analysing file {0}------------------", fullpath));
			List<string> lstLines = new List<string>();
			try
			{
				if (Utility.Laygiatrithamsohethong("ASTM_SECURITY", "0", false) == "1")
				{
					NetworkCredential theNetworkCredential = new NetworkCredential(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false));
					CredentialCache theNetcache = new CredentialCache();
					theNetcache.Add(new Uri(Path.GetDirectoryName(fullpath)), "Basic", theNetworkCredential);
				}
				using (new NetworkConnection(Path.GetDirectoryName(fullpath), Utility.CreateCredentials(Utility.Laygiatrithamsohethong("ASTM_UID", "UserName", false), Utility.Laygiatrithamsohethong("ASTM_PWD", "PassWord", false))))
				{
					using (StreamReader _reader = new StreamReader(fullpath))
					{
						while (_reader.Peek() > -1)
						{
							lstLines.Add(_reader.ReadLine());
						}
						_reader.BaseStream.Flush();
						_reader.Close();
					}
					this.MyLog.Trace(string.Format("Read All lines", new object[0]));
					IEnumerable<string> patientinfor = from p in lstLines.AsEnumerable<string>()
					where p.StartsWith("P")
					select p;
					IEnumerable<string> Orderinfor = from p in lstLines.AsEnumerable<string>()
					where p.StartsWith("O")
					select p;
					List<string> lstmachidinh = new List<string>();
					foreach (string line in lstLines)
					{
						if (line.StartsWith("O") && !lstmachidinh.Contains(line.Split(new char[]
						{
							'|'
						})[2]))
						{
							lstmachidinh.Add(line.Split(new char[]
							{
								'|'
							})[2]);
						}
					}
					bool isOK = false;
					if (patientinfor.Any<string>() && Orderinfor.Any<string>())
					{
						this.MyLog.Trace(string.Format("File format is valid", new object[0]));
						this.MyLog.Trace(string.Format("Number of AssignCode {0}", lstmachidinh.Count));
						KcbKetquaClCollection lstKq = new KcbKetquaClCollection();
						this.MyLog.Trace(string.Format("GetData base on PID {0} and AssignCode List {1} ", patientinfor.FirstOrDefault<string>().Split(new char[]
						{
							'|'
						})[2], string.Join(",", lstmachidinh.ToArray())));
						DataTable dtData = SPs.HisLisLaydulieuCapnhatketquatuLis(patientinfor.FirstOrDefault<string>().Split(new char[]
						{
							'|'
						})[2], string.Join(",", lstmachidinh.ToArray())).GetDataSet().Tables[0];
						if (dtData != null && dtData.Rows.Count > 0)
						{
							using (TransactionScope scope = new TransactionScope())
							{
								using (new SharedDbConnectionScope())
								{
									this.MyLog.Trace(string.Format("Number of DataRow:={0}", dtData.Rows.Count));
									string ma_chidinh = "";
									int idx = 0;
									foreach (string line in lstLines)
									{
										if (line.StartsWith("O"))
										{
											ma_chidinh = line.Split(new char[]
											{
												'|'
											})[2];
										}
										if (line.StartsWith("R"))
										{
											idx++;
											this.MyLog.Trace(string.Format("Begin Analysing Line {0}...", idx));
											string[] arrValues = line.Split(new char[]
											{
												'|'
											});
											string ma_xetnghiem = arrValues[2].Replace("^", "");
											string ketqua = arrValues[3];
											string dvt = arrValues[4];
											string ngaytraketqua = arrValues[12];
											this.MyLog.Trace(string.Format("Line Data-->ma_chidinh={0} ma_xetnghiem={1}, ketqua={2}, DVT={3},ngaytraketqua={4} ", new object[]
											{
												ma_chidinh,
												ma_xetnghiem,
												ketqua,
												dvt,
												ngaytraketqua
											}));
											DataRow[] arrCt = dtData.Select(string.Concat(new string[]
											{
												"ma_xetnghiem='",
												ma_xetnghiem,
												"' AND ma_chidinh='",
												ma_chidinh,
												"'"
											}));
											if (arrCt.Length > 0)
											{
												this.MyLog.Trace(string.Format("Row Data-->ma_chidinh={0} ma_xetnghiem={1}, id_chidinh={2}, id_chitietchidinh={3},id_chitietdichvu={4} ", new object[]
												{
													arrCt[0]["ma_chidinh"],
													arrCt[0]["ma_xetnghiem"],
													arrCt[0]["id_chidinh"],
													arrCt[0]["id_chitietchidinh"],
													arrCt[0]["id_chitietdichvu"]
												}));
												KcbChidinhclsChitiet objChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(Utility.Int64Dbnull(arrCt[0]["id_chitietchidinh"]));
												if (objChitiet != null)
												{
													if (!Utility.Byte2Bool(Utility.ByteDbnull(arrCt[0]["co_chitiet"], 0)))
													{
														objChitiet.KetQua = ketqua;
													}
													objChitiet.IsNew = false;
													objChitiet.TrangThai = new byte?(4);
													objChitiet.MarkOld();
													objChitiet.Save();
												}
												KcbKetquaCl kq = new KcbKetquaCl();
												kq = new Select().From(KcbKetquaCl.Schema).Where(KcbKetquaCl.Columns.IdChidinh).IsEqualTo(Utility.Int64Dbnull(arrCt[0]["id_chidinh"])).And(KcbKetquaCl.Columns.IdChitietchidinh).IsEqualTo(Utility.Int64Dbnull(arrCt[0]["id_chitietchidinh"])).And(KcbKetquaCl.Columns.IdDichvuchitiet).IsEqualTo(Utility.Int64Dbnull(arrCt[0]["id_chitietdichvu"])).ExecuteSingle<KcbKetquaCl>();
												if (kq == null)
												{
													this.MyLog.Trace(string.Format("ma_xetnghiem={0}-->insert into KcbKetquaCl", ma_xetnghiem));
													kq = new KcbKetquaCl();
													kq.IsNew = true;
												}
												else
												{
													this.MyLog.Trace(string.Format("ma_xetnghiem={0}-->updated from KcbKetquaCl", ma_xetnghiem));
													kq.IsNew = false;
													kq.MarkOld();
												}
												DmucDichvuclsChitiet objDvuchitiet = ReadOnlyRecord<DmucDichvuclsChitiet>.FetchByID(Utility.Int64Dbnull(arrCt[0]["id_chitietdichvu"]));
												if (objDvuchitiet != null)
												{
													kq.TenThongso = objDvuchitiet.TenChitietdichvu;
												}
												kq.IdChidinh = Utility.Int64Dbnull(arrCt[0]["id_chidinh"]);
												kq.IdChitietchidinh = Utility.Int64Dbnull(arrCt[0]["id_chitietchidinh"]);
												kq.IdDichvu = Utility.Int32Dbnull(arrCt[0]["id_dichvu"]);
												kq.IdDichvuchitiet = Utility.Int32Dbnull(arrCt[0]["id_chitietdichvu"]);
												kq.IdBenhnhan = Utility.Int64Dbnull(arrCt[0]["id_benhnhan"]);
												kq.MaLuotkham = Utility.sDbnull(arrCt[0]["ma_luotkham"]);
												kq.MaChidinh = Utility.sDbnull(arrCt[0]["ma_chidinh"]);
												kq.MaBenhpham = Utility.sDbnull(arrCt[0]["ma_chidinh"]);
												kq.IdLab = new long?(-1L);
												kq.IdChitietLab = new long?(-1L);
												kq.Barcode = "";
												kq.SttIn = new int?(0);
												kq.KetQua = ketqua;
												kq.BtNam = "";
												kq.BtNu = "";
												kq.TenDonvitinh = "";
												kq.TenThongso = "";
												kq.TenKq = "";
												kq.LoaiKq = new int?(0);
												kq.ChophepHienthi = new int?(1);
												kq.ChophepIn = new int?(1);
												kq.MotaThem = "";
												kq.NguoiTao = "WIN_SERVICE";
												kq.NgayTao = new DateTime?(DateTime.Now);
												kq.NguoiSua = "WIN_SERVICE";
												kq.NgaySua = new DateTime?(DateTime.Now);
												kq.TrangThai = new byte?(4);
												kq.NgayXacnhan = new DateTime?(DateTime.Now);
												kq.NguoiXacnhan = "WIN_SERVICE";
												kq.NguoiXacnhan = "WIN_SERVICE";
												kq.Save();
											}
											else
											{
												isOK = false;
												this.MyLog.Error(string.Format("No data found with ma_xetnghiem={0}.Please check again", ma_xetnghiem));
											}
										}
									}
									isOK = true;
								}
								scope.Complete();
							}
						}
						else
						{
							isOK = false;
							this.MyLog.Error(string.Format("Could not get Data from HIS with PID {0} and AssignCode {1}", patientinfor.FirstOrDefault<string>().Split(new char[]
							{
								'|'
							})[3], string.Join(",", lstmachidinh.ToArray())));
						}
					}
					else
					{
						isOK = false;
						this.MyLog.Error(string.Format("FileFormat is not valid(No Patient or Order tags found in this file). Pls check result file again!", new object[0]));
					}
					if (isOK)
					{
						string newDestinationFolder = Utility.FixedFolder(Utility.Laygiatrithamsohethong("ASTM_BACKUP_FOLDER", "\\\\192.168.1.254\\Backup", false));
						newDestinationFolder += Path.GetFileName(fullpath);
						string errMsg = Utility.MoveFile(fullpath, newDestinationFolder);
						if (Utility.DoTrim(errMsg) == "")
						{
							this.MyLog.Trace(string.Format("Move file from {0} to {1} succedded", fullpath, newDestinationFolder));
						}
						else
						{
							this.MyLog.Error(string.Format("Move file from {0} to {1} error-->{2}", fullpath, newDestinationFolder, errMsg));
						}
					}
					this.MyLog.Trace(string.Format("------------------Finish Analysing file {0}------------------", fullpath));
				}
			}
			catch (Exception ex)
			{
				this.MyLog.Error(string.Format("StartAnalysisFile.Exception-->{0}", ex.Message));
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002F84 File Offset: 0x00001184
		public override void OnRenamed(object source, RenamedEventArgs e)
		{
		}

		// Token: 0x04000008 RID: 8
		public new Logger MyLog = LogManager.GetLogger("HLCFileWatcherServer");
	}
}
