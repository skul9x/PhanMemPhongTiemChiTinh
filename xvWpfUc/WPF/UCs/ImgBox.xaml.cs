using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace WPF.UCs
{
	// Token: 0x02000002 RID: 2
	public partial class ImgBox : System.Windows.Controls.UserControl
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (remove) Token: 0x06000002 RID: 2 RVA: 0x0000208C File Offset: 0x0000028C
		public event ImgBox.OnBrowseImage _OnBrowseImage;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000003 RID: 3 RVA: 0x000020C8 File Offset: 0x000002C8
		// (remove) Token: 0x06000004 RID: 4 RVA: 0x00002104 File Offset: 0x00000304
		public event ImgBox.OnViewImage _OnViewImage;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000005 RID: 5 RVA: 0x00002140 File Offset: 0x00000340
		// (remove) Token: 0x06000006 RID: 6 RVA: 0x0000217C File Offset: 0x0000037C
		public event ImgBox.OnDeleteImage _OnDeleteImage;

		// Token: 0x06000007 RID: 7 RVA: 0x000021B8 File Offset: 0x000003B8
		public ImgBox()
		{
			this.InitializeComponent();
			this.InitContextMenu();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000228C File Offset: 0x0000048C
		public void InitContextMenu()
		{
			this.mnuBrowse.Header = "Tìm ảnh";
			this.mnuBrowse.Click += this.mnuBrowse_Click;
			this.mnuDel.Header = "Xóa ảnh";
			this.mnuDel.Click += this.mnuDel_Click;
			this.mnuViewImage.Header = "Xem ảnh";
			this.mnuViewImage.Click += this.mnuViewImage_Click;
			this.m_ctxMenu.Items.Add(this.mnuBrowse);
			this.m_ctxMenu.Items.Add(this.mnuDel);
			this.m_ctxMenu.Items.Add(this.mnuViewImage);
			base.ContextMenu = this.m_ctxMenu;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002368 File Offset: 0x00000568
		public void ViewContextMenu(bool ViewAll)
		{
			this.mnuBrowse.Visibility = (this.mnuDel.Visibility = (ViewAll ? Visibility.Visible : Visibility.Hidden));
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002399 File Offset: 0x00000599
		private void mnuViewImage_Click(object sender, RoutedEventArgs e)
		{
			this._OnViewImage(this);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000023AC File Offset: 0x000005AC
		private void mnuDel_Click(object sender, RoutedEventArgs e)
		{
			if (this.img.Source != null)
			{
				this.fullName = "";
				this.img.Source = null;
				base.Tag = "";
				this._OnDeleteImage(this);
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002400 File Offset: 0x00000600
		private void mnuBrowse_Click(object sender, RoutedEventArgs e)
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
			openFileDialog.DefaultExt = ".png";
			openFileDialog.Filter = "All|*.*|JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|JPG Files (*.jpg)|*.jpg|GIF Files (*.gif)|*.gif";
			if (openFileDialog.ShowDialog() == true)
			{
				this.fullName = openFileDialog.FileName;
				base.Tag = this.fullName;
				this.LoadIMg();
				this._OnBrowseImage(this);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002480 File Offset: 0x00000680
		public ImgBox(int W, int H)
		{
			this.InitializeComponent();
			this.InitContextMenu();
			this.W = W;
			this.H = H;
			base.Width = (double)W;
			base.Height = (double)H;
			if (this.BIGESTW <= W)
			{
				this.BIGESTW = W;
				this.BIGESTH = H;
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002590 File Offset: 0x00000790
		public ImgBox(int _Idx, string fullName, string ImgFormat, int W, int H, string ToolTipText, MouseButtonEventHandler ImgBox_MouseDoubleClick)
		{
			try
			{
				this.InitializeComponent();
				this.W = W;
				this.H = H;
				base.Width = (double)W;
				base.Height = (double)H;
				if (this.BIGESTW <= W)
				{
					this.BIGESTW = W;
					this.BIGESTH = H;
				}
				this.ImgFormat = ImgFormat;
				this._Index = _Idx;
				this.fullName = fullName;
				base.MouseDoubleClick += ImgBox_MouseDoubleClick;
				this.fileName = Path.GetFileNameWithoutExtension(fullName);
				base.ToolTip = ToolTipText;
				this.InitContextMenu();
			}
			catch
			{
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000026F4 File Offset: 0x000008F4
		private void CreateContextMenu()
		{
			System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Header = "Xóa ảnh đang chọn";
			menuItem.Click += this.DelImg;
			this.m_ctxMenu.Items.Add(menuItem);
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Header = "-";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Tag = "DBLOAD";
			menuItem.Header = "Thử nạp ảnh từ Cơ sở dữ liệu";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Tag = "0:1";
			menuItem.Header = "Chọn làm ảnh Album";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Tag = "1:1";
			menuItem.Header = "Chọn làm anh phóng cỡ nhỏ treo trên bàn làm việc";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
			new System.Windows.Controls.MenuItem
			{
				Tag = "2:1",
				Header = "Chọn làm anh phóng to treo trong phòng"
			}.Click += this.mnuItem_Click;
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Header = "-";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Tag = "0:0";
			menuItem.Header = "Hủy chọn làm Album";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Tag = "1:0";
			menuItem.Header = " Hủy chọn làm anh phóng cỡ nhỏ treo trên bàn làm việc";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
			menuItem = new System.Windows.Controls.MenuItem();
			menuItem.Tag = "2:0";
			menuItem.Header = "Hủy chọn làm anh phóng to treo trong phòng";
			menuItem.Click += this.mnuItem_Click;
			this.m_ctxMenu.Items.Add(menuItem);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000296C File Offset: 0x00000B6C
		private void mnuItem_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				object tag = ((System.Windows.Controls.MenuItem)sender).Tag;
				if (tag != null)
				{
					if (tag.ToString() == "DBLOAD")
					{
						base.Dispatcher.BeginInvoke(new ImgBox._LoadIMG(this.LoadIMGDataFromDB), DispatcherPriority.Background, null);
					}
					else
					{
						this.SetAs(tag.ToString().Split(new char[]
						{
							':'
						})[1].ToString() == "1", Convert.ToInt32(tag.ToString().Split(new char[]
						{
							':'
						})[0]));
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002A38 File Offset: 0x00000C38
		private void LoadIMGDataFromDB()
		{
			if (this.ImgData != null)
			{
				this.LoadIMg();
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002A5F File Offset: 0x00000C5F
		private void DelImg(object sender, RoutedEventArgs e)
		{
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002A62 File Offset: 0x00000C62
		public void SetAs(bool Value, int Type)
		{
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002A65 File Offset: 0x00000C65
		public void CheckMe(bool IsChecked)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002A68 File Offset: 0x00000C68
		public void ReverseCheckkMe()
		{
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002A6B File Offset: 0x00000C6B
		public void SetIndx(int Idx)
		{
			this._Index = Idx;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002A78 File Offset: 0x00000C78
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002A90 File Offset: 0x00000C90
		public System.Windows.Controls.Image _img
		{
			get
			{
				return this.img;
			}
			set
			{
				this.img = value;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002A9C File Offset: 0x00000C9C
		public void Setsize(int W, int H)
		{
			bool flag = W > this.BIGESTW;
			this.W = W;
			this.H = H;
			base.Width = (double)W;
			base.Height = (double)H;
			if (this.BIGESTW <= W)
			{
				this.BIGESTW = W;
				this.BIGESTH = H;
			}
			if (flag)
			{
				this.RefreshAfterSizeChanged();
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002B00 File Offset: 0x00000D00
		private System.Drawing.Image GetThumbnail(System.Drawing.Image imgToResize, System.Drawing.Size size)
		{
			int width = imgToResize.Width;
			int height = imgToResize.Height;
			float num = (float)size.Width / (float)width;
			float num2 = (float)size.Height / (float)height;
			float num3;
			if (num2 < num)
			{
				num3 = num2;
			}
			else
			{
				num3 = num;
			}
			int width2 = (int)((float)width * num3);
			int height2 = (int)((float)height * num3);
			Bitmap bitmap = new Bitmap(width2, height2);
			Graphics graphics = Graphics.FromImage(bitmap);
			graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.CompositingQuality = CompositingQuality.HighQuality;
			graphics.DrawImage(imgToResize, 0, 0, width2, height2);
			graphics.Dispose();
			return bitmap;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002BBC File Offset: 0x00000DBC
		private ImageFormat getImgFormat()
		{
			string text = this.ImgFormat.ToUpper();
			switch (text)
			{
			case "PNG":
				return ImageFormat.Png;
			case "BMP":
				return ImageFormat.Bmp;
			case "GIF":
				return ImageFormat.Gif;
			case "JPG":
				return ImageFormat.Jpeg;
			case "TIFF":
				return ImageFormat.Tiff;
			case "WMF":
				return ImageFormat.Wmf;
			case "ICON":
				return ImageFormat.Icon;
			case "MEMO":
				return ImageFormat.MemoryBmp;
			case "EMF":
				return ImageFormat.Emf;
			}
			return ImageFormat.Png;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002CF0 File Offset: 0x00000EF0
		public void LoadIMg()
		{
			try
			{
				if (File.Exists(this.fullName))
				{
					System.Drawing.Image image = System.Drawing.Image.FromFile(this.fullName);
					MemoryStream memoryStream = new MemoryStream();
					image.Save(memoryStream, this.getImgFormat());
					memoryStream.Seek(0L, SeekOrigin.Begin);
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.StreamSource = memoryStream;
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.EndInit();
					this.img.Source = bitmapImage;
					this.hasLoadImg = true;
					image.Dispose();
					GC.Collect();
					base.BringIntoView();
				}
				else
				{
					this.img.Source = null;
				}
			}
			catch
			{
			}
			finally
			{
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002DC4 File Offset: 0x00000FC4
		public void LoadAsync()
		{
			if (!this.hasLoadImg)
			{
				base.Dispatcher.BeginInvoke(new ImgBox._LoadIMG(this.LoadIMg), DispatcherPriority.Background, null);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002DF6 File Offset: 0x00000FF6
		public void LoadImg()
		{
			base.Dispatcher.BeginInvoke(new ImgBox._LoadIMG(this.LoadIMg), DispatcherPriority.Background, null);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002E13 File Offset: 0x00001013
		public void SetStretchMode(Stretch StretchMode)
		{
			this.img.Stretch = StretchMode;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002E24 File Offset: 0x00001024
		public object SetIdx
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002E3C File Offset: 0x0000103C
		public void Select(System.Windows.Media.Brush CurrBGC)
		{
			this.IsSelected = true;
			this.CurrBGC = CurrBGC;
			this.pnlBorder.BorderBrush = CurrBGC;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002E5A File Offset: 0x0000105A
		public void UnSelect()
		{
			this.IsSelected = false;
			this.CurrBGC = System.Windows.Media.Brushes.Azure;
			this.pnlBorder.BorderBrush = this.CurrBGC;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002E81 File Offset: 0x00001081
		public void ResetColor()
		{
			this.CurrBGC = System.Windows.Media.Brushes.Azure;
			this.pnlBorder.BorderBrush = this.CurrBGC;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002EA4 File Offset: 0x000010A4
		private void SetUsedForPic()
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002ECC File Offset: 0x000010CC
		private void SelectMe()
		{
			try
			{
				if (!this.pnlBorder.BorderBrush.Equals(System.Windows.Media.Brushes.LightSteelBlue))
				{
					this.pnlBorder.BorderBrush = System.Windows.Media.Brushes.LightSteelBlue;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002F20 File Offset: 0x00001120
		private void UnSelectMe()
		{
			try
			{
				if (this.MarkedAsFound)
				{
					this.pnlBorder.BorderBrush = this.CurrBGC;
				}
				else if (this.pnlBorder.BorderBrush.Equals(System.Windows.Media.Brushes.LightSteelBlue))
				{
					this.pnlBorder.BorderBrush = System.Windows.Media.Brushes.Azure;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002F98 File Offset: 0x00001198
		private void img_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
		{
			this.SelectMe();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002FA2 File Offset: 0x000011A2
		private void img_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
		{
			this.UnSelectMe();
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002FAC File Offset: 0x000011AC
		private void img_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (e.LeftButton == MouseButtonState.Pressed)
			{
				this.Select(System.Windows.Media.Brushes.Coral);
				this.MarkedAsFound = !this.MarkedAsFound;
			}
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002FE7 File Offset: 0x000011E7
		private void imgIsUsedForAlbum_ImageFailed(object sender, ExceptionRoutedEventArgs e)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002FEA File Offset: 0x000011EA
		private void cmdLoad_Click(object sender, RoutedEventArgs e)
		{
			this.LoadIMg();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002FF4 File Offset: 0x000011F4
		public void RefreshAfterSizeChanged()
		{
			this.img.Dispatcher.BeginInvoke(new ImgBox._LoadIMG(this.LoadIMg), DispatcherPriority.Background, null);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00003018 File Offset: 0x00001218
		private void cmdLoad1_Click(object sender, RoutedEventArgs e)
		{
			try
			{
			}
			catch
			{
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00003040 File Offset: 0x00001240
		private void img_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
		{
			this.SelectMe();
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000304A File Offset: 0x0000124A
		private void img_Click(object sender, EventArgs e)
		{
			this.Select(System.Windows.Media.Brushes.Coral);
			this.MarkedAsFound = !this.MarkedAsFound;
		}

		// Token: 0x04000004 RID: 4
		public int W = 300;

		// Token: 0x04000005 RID: 5
		public int H = 300;

		// Token: 0x04000006 RID: 6
		public int BIGESTW = 0;

		// Token: 0x04000007 RID: 7
		public int BIGESTH = 0;

		// Token: 0x04000008 RID: 8
		public bool hasLoadImg = false;

		// Token: 0x04000009 RID: 9
		public string fullName = "";

		// Token: 0x0400000A RID: 10
		public string fileName = "";

		// Token: 0x0400000B RID: 11
		public string ImgFormat = "PNG";

		// Token: 0x0400000C RID: 12
		private int _images;

		// Token: 0x0400000D RID: 13
		public int _Index = 0;

		// Token: 0x0400000E RID: 14
		public System.Windows.Media.Brush CurrBGC = System.Windows.Media.Brushes.Azure;

		// Token: 0x0400000F RID: 15
		public bool MarkedAsFound = false;

		// Token: 0x04000010 RID: 16
		public bool IsSelected = false;

		// Token: 0x04000011 RID: 17
		public bool IsUsedforAlbum = false;

		// Token: 0x04000012 RID: 18
		public bool IsUsedforLargeZoom = false;

		// Token: 0x04000013 RID: 19
		public bool IsUsedforSmallZoom = false;

		// Token: 0x04000014 RID: 20
		private System.Windows.Controls.ContextMenu m_ctxMenu = new System.Windows.Controls.ContextMenu();

		// Token: 0x04000015 RID: 21
		public object ImgData;

		// Token: 0x04000016 RID: 22
		private System.Windows.Controls.MenuItem mnuBrowse = new System.Windows.Controls.MenuItem();

		// Token: 0x04000017 RID: 23
		private System.Windows.Controls.MenuItem mnuDel = new System.Windows.Controls.MenuItem();

		// Token: 0x04000018 RID: 24
		private System.Windows.Controls.MenuItem mnuViewImage = new System.Windows.Controls.MenuItem();

		// Token: 0x02000003 RID: 3
		// (Invoke) Token: 0x06000033 RID: 51
		public delegate void OnBrowseImage(ImgBox imgBox);

		// Token: 0x02000004 RID: 4
		// (Invoke) Token: 0x06000037 RID: 55
		public delegate void OnViewImage(ImgBox imgBox);

		// Token: 0x02000005 RID: 5
		// (Invoke) Token: 0x0600003B RID: 59
		public delegate void OnDeleteImage(ImgBox imgBox);

		// Token: 0x02000006 RID: 6
		// (Invoke) Token: 0x0600003F RID: 63
		private delegate void _LoadIMG();
	}
}
