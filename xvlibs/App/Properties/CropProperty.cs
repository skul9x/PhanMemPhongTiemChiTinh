using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;

namespace App.Properties
{
	// Token: 0x02000057 RID: 87
	public class CropProperty
	{
		// Token: 0x06000336 RID: 822 RVA: 0x0000E38C File Offset: 0x0000C58C
		public CropProperty()
		{
			this.REC_BRUSH = true;
			this.BorderThickness = 5;
			this.BorderColor = Color.Yellow;
			this.BorderColor = Color.Yellow;
			this.AutoAddLastCrop = true;
			this.CropAfterMouseRelease = false;
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000E3DC File Offset: 0x0000C5DC
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0000E3F3 File Offset: 0x0000C5F3
		[DisplayName("Cắt ngay sau khi nhả chuột")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cắt ảnh")]
		[Description("true=Cắt ảnh ngay sau khi nhả chuột. False=Chờ nhấn Enter hoặc Nhấn đúp chuột(trái) mới thực hiện cắt ảnh")]
		public bool CropAfterMouseRelease { get; set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000E3FC File Offset: 0x0000C5FC
		// (set) Token: 0x0600033A RID: 826 RVA: 0x0000E413 File Offset: 0x0000C613
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("REC_BRUSH")]
		[Category("Cấu hình cắt ảnh")]
		[Description("true=REC with BRUSH. false=REC inner")]
		public bool REC_BRUSH { get; set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0000E41C File Offset: 0x0000C61C
		// (set) Token: 0x0600033C RID: 828 RVA: 0x0000E433 File Offset: 0x0000C633
		[Browsable(true)]
		[DisplayName("Border Thickness")]
		[ReadOnly(false)]
		[Category("Cấu hình cắt ảnh")]
		[Description("Độ dầy của viền. Chỉ có tác dụng khi REC=true")]
		public int BorderThickness { get; set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000E43C File Offset: 0x0000C63C
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000E453 File Offset: 0x0000C653
		[XmlIgnore]
		[DisplayName("RECBack Color")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình cắt ảnh")]
		[Description("Màu BackColor")]
		public Color RECBackColor { get; set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000E45C File Offset: 0x0000C65C
		// (set) Token: 0x06000340 RID: 832 RVA: 0x0000E47C File Offset: 0x0000C67C
		[XmlElement("_MyBackColor")]
		[Browsable(false)]
		public string _MyBackColor
		{
			get
			{
				return this.RECBackColor.Name;
			}
			set
			{
				this.RECBackColor = Color.FromName(value);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000E48C File Offset: 0x0000C68C
		// (set) Token: 0x06000342 RID: 834 RVA: 0x0000E4A3 File Offset: 0x0000C6A3
		[ReadOnly(false)]
		[XmlIgnore]
		[Browsable(true)]
		[Description("Màu viền. Chỉ có tác dụng khi REC=true")]
		[DisplayName("Border Color")]
		[Category("Cấu hình cắt ảnh")]
		public Color BorderColor { get; set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000343 RID: 835 RVA: 0x0000E4AC File Offset: 0x0000C6AC
		// (set) Token: 0x06000344 RID: 836 RVA: 0x0000E4CC File Offset: 0x0000C6CC
		[XmlElement("Color")]
		[Browsable(false)]
		public string _MyColor
		{
			get
			{
				return this.BorderColor.Name;
			}
			set
			{
				this.BorderColor = Color.FromName(value);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000345 RID: 837 RVA: 0x0000E4DC File Offset: 0x0000C6DC
		// (set) Token: 0x06000346 RID: 838 RVA: 0x0000E4F3 File Offset: 0x0000C6F3
		[Category("Cấu hình cắt ảnh")]
		[DisplayName("Auto add last crop")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Tự động thêm khung cắt cuối cùng khi chọn cắt ảnh")]
		public bool AutoAddLastCrop { get; set; }
	}
}
