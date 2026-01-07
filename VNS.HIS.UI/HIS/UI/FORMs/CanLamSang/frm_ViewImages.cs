using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;
using WPF.UCs;

namespace VNS.HIS.UI.Forms.CanLamSang
{
	// Token: 0x0200006A RID: 106
	public partial class frm_ViewImages : Form
	{
		// Token: 0x0600070E RID: 1806 RVA: 0x000FB564 File Offset: 0x000F9764
		public frm_ViewImages(KcbChidinhclsChitiet objChitiet)
		{
			this.InitializeComponent();
			Utility.SetVisualStyle(this);
			this.objChitiet = objChitiet;
			base.Load += this.frm_ViewImages_Load;
			base.KeyDown += this.frm_ViewImages_KeyDown;
			this.imgBox1.ViewContextMenu(false);
			this.imgBox2.ViewContextMenu(false);
			this.imgBox3.ViewContextMenu(false);
			this.imgBox4.ViewContextMenu(false);
			this.imgBox1._OnViewImage += this.imgBox__OnViewImage;
			this.imgBox2._OnViewImage += this.imgBox__OnViewImage;
			this.imgBox3._OnViewImage += this.imgBox__OnViewImage;
			this.imgBox4._OnViewImage += this.imgBox__OnViewImage;
			this.CauHinh();
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x000FB6BC File Offset: 0x000F98BC
		private void imgBox__OnViewImage(ImgBox imgBox)
		{
			if (File.Exists(Utility.sDbnull(imgBox.Tag, "")))
			{
				Utility.OpenProcess(Utility.sDbnull(imgBox.Tag, ""));
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x000FB6FC File Offset: 0x000F98FC
		private void frm_ViewImages_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				base.Close();
			}
			else if (e.KeyCode == Keys.F5)
			{
				this.objChitiet = ReadOnlyRecord<KcbChidinhclsChitiet>.FetchByID(this.objChitiet.IdChitietchidinh);
				this.LoadImages();
			}
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x000FB758 File Offset: 0x000F9958
		private void CauHinh()
		{
			try
			{
				this.LoadDataSysConfigRadio();
				this.FtpClient = new FTPclient(PropertyLib._FTPProperties.IPAddress, PropertyLib._FTPProperties.UID, PropertyLib._FTPProperties.PWD);
				this._FtpClientCurrentDirectory = this.FtpClient.CurrentDirectory;
				this._baseDirectory = Utility.DoTrim(PropertyLib._FTPProperties.ImageFolder);
				if (this._baseDirectory.EndsWith("\\"))
				{
					this._baseDirectory = this._baseDirectory.Substring(0, this._baseDirectory.Length - 1);
				}
				if (!Directory.Exists(this._baseDirectory))
				{
					Directory.CreateDirectory(this._baseDirectory);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x000FB82C File Offset: 0x000F9A2C
		private void frm_ViewImages_Load(object sender, EventArgs e)
		{
			this.LoadImages();
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000FB838 File Offset: 0x000F9A38
		private void LoadImages()
		{
			try
			{
				Utility.WaitNow(this);
				this.ResetImages();
				this.CheckImages();
				this.LoadImage(this.imgBox1, this.Local1, this.objChitiet.ImgPath1);
				this.LoadImage(this.imgBox2, this.Local2, this.objChitiet.ImgPath2);
				this.LoadImage(this.imgBox3, this.Local3, this.objChitiet.ImgPath3);
				this.LoadImage(this.imgBox4, this.Local4, this.objChitiet.ImgPath4);
				this.pic1.Tag = this.imgBox1.Tag;
				this.pic2.Tag = this.imgBox2.Tag;
				this.pic3.Tag = this.imgBox3.Tag;
				this.pic4.Tag = this.imgBox4.Tag;
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
			finally
			{
				Utility.DefaultNow(this);
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000FB96C File Offset: 0x000F9B6C
		private void LoadDataSysConfigRadio()
		{
			SysConfigRadio sysConfigRadio = ReadOnlyRecord<SysConfigRadio>.FetchByID(1);
			if (sysConfigRadio != null)
			{
				PropertyLib._FTPProperties.UNCPath = Utility.sDbnull(sysConfigRadio.PathUNC, "");
				PropertyLib._FTPProperties.PWD = Utility.sDbnull(sysConfigRadio.PassWord, "");
				PropertyLib._FTPProperties.IPAddress = Utility.sDbnull(sysConfigRadio.Domain, "");
				PropertyLib._FTPProperties.UID = Utility.sDbnull(sysConfigRadio.UserName, "");
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000FB9F8 File Offset: 0x000F9BF8
		private void LoadImage(ImgBox pImage, string mylocalImage, string imgPath)
		{
			try
			{
				if (File.Exists(mylocalImage) && !this.m_blnForced2GetImagesFromFTP)
				{
					pImage.fullName = mylocalImage;
					pImage.LoadIMg();
					pImage.Tag = mylocalImage;
				}
				else if (!string.IsNullOrEmpty(imgPath))
				{
					if (!PropertyLib._FTPProperties.IamLocal || this.m_blnForced2GetImagesFromFTP)
					{
						this.FtpClient.CurrentDirectory = string.Format("{0}{1}", this._FtpClientCurrentDirectory, this.objChitiet.IdChitietchidinh.ToString());
						if (this.FtpClient.FtpFileExists(this.FtpClient.CurrentDirectory + imgPath))
						{
							string text = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.objChitiet.IdChitietchidinh.ToString(), imgPath);
							Utility.CreateFolder(text);
							this.FtpClient.Download(imgPath, text, true);
							pImage.fullName = text;
							pImage.LoadIMg();
							pImage.Tag = text;
						}
						else
						{
							pImage.fullName = this.path + "\\Path\\noimage.jpg";
							pImage.LoadIMg();
							pImage.Tag = "";
						}
					}
					else
					{
						pImage.fullName = imgPath;
						pImage.LoadIMg();
						pImage.Tag = imgPath;
					}
				}
			}
			catch
			{
			}
			finally
			{
				if (pImage._img.Source == null)
				{
					pImage.fullName = this.path + "\\Path\\noimage.jpg";
					pImage.LoadIMg();
					pImage.Tag = "";
				}
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000FBBDC File Offset: 0x000F9DDC
		private void CheckImages()
		{
			try
			{
				if (Utility.Byte2Bool(this.objChitiet.FTPImage))
				{
					List<string> list = new List<string>();
					string text = THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_SHAREDFOLDER", "", true);
					string text2 = THU_VIEN_CHUNG.Laygiatrithamsohethong("PACS_IMAGEREPLACEPATH", "", true);
					this.FtpClient.CurrentDirectory = string.Format("{0}{1}", this._FtpClientCurrentDirectory, this.objChitiet.IdChitietchidinh.ToString());
					string text3 = Utility.sDbnull(this.objChitiet.ImgPath1, "");
					string text4 = Utility.DoTrim(text3).ToUpper().Replace(text2.ToUpper(), text.ToUpper());
					string text5 = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.objChitiet.IdChitietchidinh.ToString(), Utility.sDbnull(this.objChitiet.ImgPath1, ""));
					if (text3 != "")
					{
						this.Local1 = text5;
					}
					text3 = Utility.sDbnull(this.objChitiet.ImgPath2, "");
					text4 = Utility.DoTrim(text3).ToUpper().Replace(text2.ToUpper(), text.ToUpper());
					text5 = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.objChitiet.IdChitietchidinh.ToString(), Utility.sDbnull(this.objChitiet.ImgPath2, ""));
					if (text3 != "")
					{
						this.Local2 = text5;
					}
					text3 = Utility.sDbnull(this.objChitiet.ImgPath3, "");
					text4 = Utility.DoTrim(text3).ToUpper().Replace(text2.ToUpper(), text.ToUpper());
					text5 = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.objChitiet.IdChitietchidinh.ToString(), Utility.sDbnull(this.objChitiet.ImgPath3, ""));
					if (text3 != "")
					{
						this.Local3 = text5;
					}
					text3 = Utility.sDbnull(this.objChitiet.ImgPath4, "");
					text4 = Utility.DoTrim(text3).ToUpper().Replace(text2.ToUpper(), text.ToUpper());
					text5 = string.Format("{0}\\{1}\\{2}", this._baseDirectory, this.objChitiet.IdChitietchidinh.ToString(), Utility.sDbnull(this.objChitiet.ImgPath4, ""));
					if (text3 != "")
					{
						this.Local4 = text5;
					}
				}
				else
				{
					this.Local1 = this.objChitiet.ImgPath1;
					this.Local2 = this.objChitiet.ImgPath2;
					this.Local3 = this.objChitiet.ImgPath3;
					this.Local4 = this.objChitiet.ImgPath4;
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x000FBF0C File Offset: 0x000FA10C
		private void ResetImages()
		{
			this.imgBox1._img.Source = null;
			this.imgBox1.Tag = "";
			this.imgBox2._img.Source = null;
			this.imgBox2.Tag = "";
			this.imgBox3._img.Source = null;
			this.imgBox3.Tag = "";
			this.imgBox4._img.Source = null;
			this.imgBox4.Tag = "";
		}

		// Token: 0x04000DAF RID: 3503
		private KcbChidinhclsChitiet objChitiet = null;

		// Token: 0x04000DB0 RID: 3504
		private string Local1 = "";

		// Token: 0x04000DB1 RID: 3505
		private string Local2 = "";

		// Token: 0x04000DB2 RID: 3506
		private string Local3 = "";

		// Token: 0x04000DB3 RID: 3507
		private string Local4 = "";

		// Token: 0x04000DB4 RID: 3508
		public FTPclient FtpClient;

		// Token: 0x04000DB5 RID: 3509
		public string _FtpClientCurrentDirectory;

		// Token: 0x04000DB6 RID: 3510
		private string _baseDirectory = string.Format("{0}{1}", AppDomain.CurrentDomain.BaseDirectory, "Radio\\");

		// Token: 0x04000DB7 RID: 3511
		private bool m_blnForced2GetImagesFromFTP = false;

		// Token: 0x04000DB8 RID: 3512
		private readonly string path = Application.StartupPath;
	}
}
