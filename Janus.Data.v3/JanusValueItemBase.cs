using System;
using System.Drawing;

namespace Janus.Data
{
	// Token: 0x0200005F RID: 95
	public class JanusValueItemBase : IJanusValueItem
	{
		// Token: 0x06000757 RID: 1879 RVA: 0x000153E5 File Offset: 0x000143E5
		public JanusValueItemBase()
		{
			this.a = global::a.a("");
			this.a = -1;
			this.b = global::a.a("");
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00015414 File Offset: 0x00014414
		public JanusValueItemBase(object value, string text, int imageIndex)
		{
			this.a = value;
			this.a = text;
			this.a = imageIndex;
			this.b = global::a.a("");
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00015441 File Offset: 0x00014441
		public JanusValueItemBase(object value, string text, string imageKey)
		{
			this.a = value;
			this.a = text;
			this.a = -1;
			this.b = imageKey;
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00015465 File Offset: 0x00014465
		public JanusValueItemBase(object value, string text, Image image)
		{
			this.a = value;
			this.a = text;
			this.a = image;
			this.a = -1;
			this.b = global::a.a("");
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00015499 File Offset: 0x00014499
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x000154A4 File Offset: 0x000144A4
		protected object BaseValue
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null && value == null)
					{
						throw new ArgumentNullException();
					}
					if (this.a != null)
					{
						this.a.a(this.a, this);
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.b(this.a, this);
					}
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0001550C File Offset: 0x0001450C
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x00015514 File Offset: 0x00014514
		protected string BaseText
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x0001553A File Offset: 0x0001453A
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x00015542 File Offset: 0x00014542
		protected int BaseImageIndex
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a != -1)
					{
						this.b = global::a.a("");
					}
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00015573 File Offset: 0x00014573
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x0001557C File Offset: 0x0001457C
		protected string BaseImageKey
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
					if (this.b.Length > 0)
					{
						this.a = -1;
					}
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x000155C8 File Offset: 0x000145C8
		// (set) Token: 0x06000764 RID: 1892 RVA: 0x000155D0 File Offset: 0x000145D0
		protected Image BaseImage
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.OnPropertyChanged();
				}
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x000155E8 File Offset: 0x000145E8
		protected virtual void OnPropertyChanged()
		{
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x000155EA File Offset: 0x000145EA
		internal JanusValueItemCollectionBase a()
		{
			return this.a;
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000155F2 File Offset: 0x000145F2
		internal void a(JanusValueItemCollectionBase A_1)
		{
			this.a = A_1;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x000155FB File Offset: 0x000145FB
		protected JanusValueItemCollectionBase BaseOwner
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00015603 File Offset: 0x00014603
		// (set) Token: 0x0600076A RID: 1898 RVA: 0x0001560B File Offset: 0x0001460B
		Image IJanusValueItem.Image
		{
			get
			{
				return this.BaseImage;
			}
			set
			{
				this.BaseImage = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00015614 File Offset: 0x00014614
		// (set) Token: 0x0600076C RID: 1900 RVA: 0x0001561C File Offset: 0x0001461C
		object IJanusValueItem.Value
		{
			get
			{
				return this.BaseValue;
			}
			set
			{
				this.BaseValue = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00015625 File Offset: 0x00014625
		// (set) Token: 0x0600076E RID: 1902 RVA: 0x0001562D File Offset: 0x0001462D
		string IJanusValueItem.Text
		{
			get
			{
				return this.BaseText;
			}
			set
			{
				this.BaseText = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00015636 File Offset: 0x00014636
		object IJanusValueItem.DataRow
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00015639 File Offset: 0x00014639
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x00015641 File Offset: 0x00014641
		int IJanusValueItem.ImageIndex
		{
			get
			{
				return this.BaseImageIndex;
			}
			set
			{
				this.BaseImageIndex = value;
			}
		}

		// Token: 0x040001B5 RID: 437
		private object a;

		// Token: 0x040001B6 RID: 438
		private string a;

		// Token: 0x040001B7 RID: 439
		private Image a;

		// Token: 0x040001B8 RID: 440
		private int a;

		// Token: 0x040001B9 RID: 441
		private string b;

		// Token: 0x040001BA RID: 442
		private JanusValueItemCollectionBase a;
	}
}
