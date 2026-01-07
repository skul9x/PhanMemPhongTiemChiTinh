using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using \u009C\u008E\u0004;

namespace C1.C1Excel
{
	// Token: 0x02000044 RID: 68
	public class XLPrintSettings : ICloneable
	{
		// Token: 0x06000332 RID: 818 RVA: 0x00025A84 File Offset: 0x00022284
		object ICloneable.\u0087\u008C\u0002()
		{
			return this.Clone();
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00025A8C File Offset: 0x0002228C
		public XLPrintSettings Clone()
		{
			return (XLPrintSettings)base.MemberwiseClone();
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00025A9C File Offset: 0x0002229C
		public XLPrintSettings()
		{
			this.MarginLeft = (this.MarginRight = -1.0);
			this.MarginTop = (this.MarginBottom = -1.0);
			this.MarginHeader = (this.MarginFooter = -1.0);
			this.\u0015 = 2U;
			this.\u0015\u0010\u0002();
			this.\u001B = 3265;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00025B10 File Offset: 0x00022310
		private void \u0015\u0010\u0002()
		{
			this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0002, true);
			this.\u0011 = 100;
			this.\u0010 = 9;
			this.\u001A = 1;
			this.\u0016 = 600;
			this.\u0017 = 600;
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00025B48 File Offset: 0x00022348
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00025B60 File Offset: 0x00022360
		public string Header
		{
			get
			{
				if (this.\u0001 == null)
				{
					return string.Empty;
				}
				return this.\u0001;
			}
			set
			{
				this.\u0001 = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000338 RID: 824 RVA: 0x00025B6C File Offset: 0x0002236C
		// (set) Token: 0x06000339 RID: 825 RVA: 0x00025B84 File Offset: 0x00022384
		public string Footer
		{
			get
			{
				if (this.\u0002 == null)
				{
					return string.Empty;
				}
				return this.\u0002;
			}
			set
			{
				this.\u0002 = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00025B90 File Offset: 0x00022390
		// (set) Token: 0x0600033B RID: 827 RVA: 0x00025B98 File Offset: 0x00022398
		public bool CenterHorizontal
		{
			get
			{
				return this.\u0003;
			}
			set
			{
				this.\u0003 = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00025BA4 File Offset: 0x000223A4
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00025BAC File Offset: 0x000223AC
		public bool CenterVertical
		{
			get
			{
				return this.\u0004;
			}
			set
			{
				this.\u0004 = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00025BB8 File Offset: 0x000223B8
		// (set) Token: 0x0600033F RID: 831 RVA: 0x00025BC0 File Offset: 0x000223C0
		public double MarginLeft
		{
			get
			{
				return this.\u0005;
			}
			set
			{
				this.\u0005 = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00025BCC File Offset: 0x000223CC
		// (set) Token: 0x06000341 RID: 833 RVA: 0x00025BD4 File Offset: 0x000223D4
		public double MarginRight
		{
			get
			{
				return this.\u0006;
			}
			set
			{
				this.\u0006 = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00025BE0 File Offset: 0x000223E0
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00025BE8 File Offset: 0x000223E8
		public double MarginTop
		{
			get
			{
				return this.\u0007;
			}
			set
			{
				this.\u0007 = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00025BF4 File Offset: 0x000223F4
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00025BFC File Offset: 0x000223FC
		public double MarginBottom
		{
			get
			{
				return this.\u0008;
			}
			set
			{
				this.\u0008 = value;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00025C08 File Offset: 0x00022408
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00025C10 File Offset: 0x00022410
		public double MarginHeader
		{
			get
			{
				return this.\u0018;
			}
			set
			{
				this.\u0018 = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00025C1C File Offset: 0x0002241C
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00025C24 File Offset: 0x00022424
		public double MarginFooter
		{
			get
			{
				return this.\u0019;
			}
			set
			{
				this.\u0019 = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00025C30 File Offset: 0x00022430
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00025C38 File Offset: 0x00022438
		public bool PrintHeaders
		{
			get
			{
				return this.\u000E;
			}
			set
			{
				this.\u000E = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00025C44 File Offset: 0x00022444
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00025C4C File Offset: 0x0002244C
		public bool PrintGridlines
		{
			get
			{
				return this.\u000F;
			}
			set
			{
				this.\u000F = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00025C58 File Offset: 0x00022458
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00025C60 File Offset: 0x00022460
		public PaperKind PaperKind
		{
			get
			{
				return (PaperKind)this.\u0010;
			}
			set
			{
				this.\u0010 = (short)value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00025C6C File Offset: 0x0002246C
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00025C84 File Offset: 0x00022484
		public int ScalingFactor
		{
			get
			{
				if (this.\u0011 >= 10)
				{
					return (int)this.\u0011;
				}
				return 10;
			}
			set
			{
				this.\u0011 = (short)value;
				this.AutoScale = false;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00025C98 File Offset: 0x00022498
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00025CAC File Offset: 0x000224AC
		public bool AutoScale
		{
			get
			{
				return (this.\u001B & 256) != 0;
			}
			set
			{
				this.\u001B = (value ? ((short)((ushort)this.\u001B | 256)) : (this.\u001B & -257));
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00025CD4 File Offset: 0x000224D4
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00025CE8 File Offset: 0x000224E8
		public int StartPage
		{
			get
			{
				if (this.\u0012 <= 0)
				{
					return 1;
				}
				return (int)this.\u0012;
			}
			set
			{
				if (value < 1)
				{
					value = 1;
					this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0008, false);
					return;
				}
				this.\u0012 = (short)value;
				this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0008, true);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00025D14 File Offset: 0x00022514
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00025D28 File Offset: 0x00022528
		public int FitPagesAcross
		{
			get
			{
				if (this.\u0013 < 0)
				{
					return 0;
				}
				return (int)this.\u0013;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.\u0013 = (short)value;
				this.AutoScale = true;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00025D40 File Offset: 0x00022540
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00025D54 File Offset: 0x00022554
		public int FitPagesDown
		{
			get
			{
				if (this.\u0014 < 0)
				{
					return 0;
				}
				return (int)this.\u0014;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.\u0014 = (short)value;
				this.AutoScale = true;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00025D6C File Offset: 0x0002256C
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00025D80 File Offset: 0x00022580
		public int Copies
		{
			get
			{
				if (this.\u001A <= 0)
				{
					return 1;
				}
				return (int)this.\u001A;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				this.\u001A = (short)value;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00025D94 File Offset: 0x00022594
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00025DA0 File Offset: 0x000225A0
		public bool PrintPagesInRows
		{
			get
			{
				return this.\u0013\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0001);
			}
			set
			{
				this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0001, value);
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00025DAC File Offset: 0x000225AC
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00025DC4 File Offset: 0x000225C4
		public bool Landscape
		{
			get
			{
				return !this.\u0013\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0007) && !this.\u0013\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0002);
			}
			set
			{
				this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0002, !value);
				this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0007, false);
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00025DDC File Offset: 0x000225DC
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00025DE8 File Offset: 0x000225E8
		public bool BlackAndWhite
		{
			get
			{
				return this.\u0013\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0004);
			}
			set
			{
				this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0004, value);
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00025DF4 File Offset: 0x000225F4
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00025E00 File Offset: 0x00022600
		public bool DraftQuality
		{
			get
			{
				return this.\u0013\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0005);
			}
			set
			{
				this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0005, value);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00025E0C File Offset: 0x0002260C
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00025E14 File Offset: 0x00022614
		public object HeaderPictureLeft
		{
			get
			{
				return this.\u001C;
			}
			set
			{
				this.\u0010\u009D\u0004(value, ref this.\u001C);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00025E24 File Offset: 0x00022624
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00025E2C File Offset: 0x0002262C
		public object HeaderPictureCenter
		{
			get
			{
				return this.\u001D;
			}
			set
			{
				this.\u0010\u009D\u0004(value, ref this.\u001D);
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00025E3C File Offset: 0x0002263C
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00025E44 File Offset: 0x00022644
		public object HeaderPictureRight
		{
			get
			{
				return this.\u001E;
			}
			set
			{
				this.\u0010\u009D\u0004(value, ref this.\u001E);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00025E54 File Offset: 0x00022654
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00025E5C File Offset: 0x0002265C
		public object FooterPictureLeft
		{
			get
			{
				return this.\u001F;
			}
			set
			{
				this.\u0010\u009D\u0004(value, ref this.\u001F);
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00025E6C File Offset: 0x0002266C
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00025E74 File Offset: 0x00022674
		public object FooterPictureCenter
		{
			get
			{
				return this.\u007F;
			}
			set
			{
				this.\u0010\u009D\u0004(value, ref this.\u007F);
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00025E84 File Offset: 0x00022684
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00025E8C File Offset: 0x0002268C
		public object FooterPictureRight
		{
			get
			{
				return this.\u0080;
			}
			set
			{
				this.\u0010\u009D\u0004(value, ref this.\u0080);
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00025E9C File Offset: 0x0002269C
		private void \u0010\u009D\u0004(object value, ref XLPictureShape pictureField)
		{
			if (value == null)
			{
				pictureField = null;
				this.\u0013\u009D\u0004();
				return;
			}
			XLPictureShape xlpictureShape = value as XLPictureShape;
			if (xlpictureShape != null)
			{
				pictureField = xlpictureShape;
				this.\u0013\u009D\u0004();
				return;
			}
			Image image = value as Image;
			if (image != null)
			{
				pictureField = new XLPictureShape(image);
				this.\u0013\u009D\u0004();
				return;
			}
			throw new ArgumentException("Header/FooterPicture value must be Image or XLPictureShape.");
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00025EF0 File Offset: 0x000226F0
		internal void Read(\u009F\u008E\u0004 br)
		{
			\u0007\u008F\u0004 u0007_u008F_u = br.Code;
			if (u0007_u008F_u > \u0007\u008F\u0004.\u008A)
			{
				switch (u0007_u008F_u)
				{
				case \u0007\u008F\u0004.\u0090:
					this.\u001B = br.\u009F\u0097\u0004();
					return;
				case \u0007\u008F\u0004.\u008B:
					break;
				case \u0007\u008F\u0004.\u008E:
					this.\u0003 = (br.\u009F\u0097\u0004() != 0);
					return;
				case \u0007\u008F\u0004.\u008F:
					this.\u0004 = (br.\u009F\u0097\u0004() != 0);
					return;
				default:
					if (u0007_u008F_u != \u0007\u008F\u0004.\u0095)
					{
						return;
					}
					this.\u0010 = br.\u009F\u0097\u0004();
					this.\u0011 = br.\u009F\u0097\u0004();
					this.\u0012 = br.\u009F\u0097\u0004();
					this.\u0013 = br.\u009F\u0097\u0004();
					this.\u0014 = br.\u009F\u0097\u0004();
					this.\u0015 = (uint)br.\u0002\u0098\u0004();
					this.\u0016 = br.\u009F\u0097\u0004();
					this.\u0017 = br.\u009F\u0097\u0004();
					this.\u0018 = br.\u0083\u001E\u0004();
					this.\u0019 = br.\u0083\u001E\u0004();
					this.\u001A = br.\u009F\u0097\u0004();
					if (this.\u0013\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0003))
					{
						this.\u0015\u0010\u0002();
					}
					break;
				}
				return;
			}
			switch (u0007_u008F_u)
			{
			case \u0007\u008F\u0004.\u008C:
				this.\u0001 = br.\u001D\u0005\u0002();
				return;
			case \u0007\u008F\u0004.\u008D:
				this.\u0002 = br.\u001D\u0005\u0002();
				return;
			default:
				switch (u0007_u008F_u)
				{
				case \u0007\u008F\u0004.\u0091:
					this.\u0005 = br.\u0083\u001E\u0004();
					return;
				case \u0007\u008F\u0004.\u0092:
					this.\u0006 = br.\u0083\u001E\u0004();
					return;
				case \u0007\u008F\u0004.\u0093:
					this.\u0007 = br.\u0083\u001E\u0004();
					return;
				case \u0007\u008F\u0004.\u0094:
					this.\u0008 = br.\u0083\u001E\u0004();
					return;
				case \u0007\u008F\u0004.\u0089:
					this.\u000E = (br.\u009F\u0097\u0004() != 0);
					return;
				case \u0007\u008F\u0004.\u008A:
					this.\u000F = (br.\u009F\u0097\u0004() != 0);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x000260A0 File Offset: 0x000228A0
		internal void Write(\u0001\u008F\u0004 bw)
		{
			this.\u0013\u009D\u0004();
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0090);
			bw.Write(this.\u001B);
			bw.Close();
			if (this.Header != null && this.Header.Length > 0)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u008C);
				bw.Write(this.Header);
				bw.Close();
			}
			if (this.Footer != null && this.Footer.Length > 0)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u008D);
				bw.Write(this.Footer);
				bw.Close();
			}
			if (this.CenterHorizontal)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u008E);
				bw.Write(1);
				bw.Close();
			}
			if (this.CenterVertical)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u008F);
				bw.Write(1);
				bw.Close();
			}
			if (this.MarginLeft >= 0.0)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0091);
				bw.Write(this.MarginLeft);
				bw.Close();
			}
			if (this.MarginRight >= 0.0)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0092);
				bw.Write(this.MarginRight);
				bw.Close();
			}
			if (this.MarginTop >= 0.0)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0093);
				bw.Write(this.MarginTop);
				bw.Close();
			}
			if (this.MarginBottom >= 0.0)
			{
				bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0094);
				bw.Write(this.MarginBottom);
				bw.Close();
			}
			double num = this.MarginHeader;
			if (num < 0.0)
			{
				num = this.MarginTop / 2.0;
			}
			if (num < 0.0)
			{
				num = 0.5;
			}
			double num2 = this.MarginFooter;
			if (num2 < 0.0)
			{
				num2 = this.MarginBottom / 2.0;
			}
			if (num2 < 0.0)
			{
				num2 = 0.5;
			}
			this.\u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004.\u0003, false);
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0095);
			bw.Write((short)this.PaperKind);
			bw.Write((short)this.ScalingFactor);
			bw.Write((short)this.StartPage);
			bw.Write((short)this.FitPagesAcross);
			bw.Write((short)this.FitPagesDown);
			bw.Write((short)this.\u0015);
			bw.Write(this.\u0016);
			bw.Write(this.\u0017);
			bw.Write(num);
			bw.Write(num2);
			bw.Write((short)this.Copies);
			bw.Close();
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0002632C File Offset: 0x00022B2C
		private bool \u0013\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004 flag)
		{
			return (this.\u0015 & (uint)flag) != 0U;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0002633C File Offset: 0x00022B3C
		private void \u0014\u0003\u0004(XLPrintSettings.\u0091\u008F\u0004 flag, bool value)
		{
			if (value)
			{
				this.\u0015 |= (uint)flag;
				return;
			}
			this.\u0015 &= (uint)(~(uint)flag);
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00026360 File Offset: 0x00022B60
		internal int DrawingExCount
		{
			get
			{
				int num = 0;
				if (this.HeaderPictureLeft is XLPictureShape && ((XLPictureShape)this.HeaderPictureLeft).Image != null)
				{
					num++;
				}
				if (this.HeaderPictureCenter is XLPictureShape && ((XLPictureShape)this.HeaderPictureCenter).Image != null)
				{
					num++;
				}
				if (this.HeaderPictureRight is XLPictureShape && ((XLPictureShape)this.HeaderPictureRight).Image != null)
				{
					num++;
				}
				if (this.FooterPictureLeft is XLPictureShape && ((XLPictureShape)this.FooterPictureLeft).Image != null)
				{
					num++;
				}
				if (this.FooterPictureCenter is XLPictureShape && ((XLPictureShape)this.FooterPictureCenter).Image != null)
				{
					num++;
				}
				if (this.FooterPictureRight is XLPictureShape && ((XLPictureShape)this.FooterPictureRight).Image != null)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00026444 File Offset: 0x00022C44
		internal bool \u0012\u009D\u0004(XLPictureShape picture)
		{
			if (picture == null)
			{
				return false;
			}
			bool result = false;
			string name;
			if ((name = picture.Name) != null)
			{
				if (!(name == "LH"))
				{
					if (!(name == "CH"))
					{
						if (!(name == "RH"))
						{
							if (!(name == "LF"))
							{
								if (!(name == "CF"))
								{
									if (name == "RF")
									{
										this.FooterPictureRight = picture;
										result = true;
									}
								}
								else
								{
									this.FooterPictureCenter = picture;
									result = true;
								}
							}
							else
							{
								this.FooterPictureLeft = picture;
								result = true;
							}
						}
						else
						{
							this.HeaderPictureRight = picture;
							result = true;
						}
					}
					else
					{
						this.HeaderPictureCenter = picture;
						result = true;
					}
				}
				else
				{
					this.HeaderPictureLeft = picture;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x000264F8 File Offset: 0x00022CF8
		internal void \u0013\u009D\u0004()
		{
			List<string> list;
			List<string> list2;
			List<string> list3;
			XLPrintSettings.\u0013\u0006\u0004(this.Header, out list, out list2, out list3);
			XLPrintSettings.\u0013\u009D\u0004(this.\u001C, list);
			XLPrintSettings.\u0013\u009D\u0004(this.\u001D, list2);
			XLPrintSettings.\u0013\u009D\u0004(this.\u001E, list3);
			this.Header = XLPrintSettings.\u0014\u009D\u0004(list, list2, list3);
			XLPrintSettings.\u0013\u0006\u0004(this.Footer, out list, out list2, out list3);
			XLPrintSettings.\u0013\u009D\u0004(this.\u001F, list);
			XLPrintSettings.\u0013\u009D\u0004(this.\u007F, list2);
			XLPrintSettings.\u0013\u009D\u0004(this.\u0080, list3);
			this.Footer = XLPrintSettings.\u0014\u009D\u0004(list, list2, list3);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0002658C File Offset: 0x00022D8C
		private static void \u0013\u009D\u0004(XLPictureShape picrure, List<string> list)
		{
			if (picrure != null && picrure.Image != null && !list.Contains("&G"))
			{
				list.Add("&G");
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000265B4 File Offset: 0x00022DB4
		private static void \u0013\u0006\u0004(string text, out List<string> left, out List<string> center, out List<string> right)
		{
			left = new List<string>();
			center = new List<string>();
			right = new List<string>();
			if (text == null || text.Length == 0)
			{
				return;
			}
			List<string> list = null;
			string[] array = text.Split(new char[]
			{
				'&'
			});
			if (array.Length == 1)
			{
				center.Add(array[0]);
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Length != 0)
				{
					string text2 = (i > 0) ? ('&' + array[i]) : array[i];
					if (text2.StartsWith("&L"))
					{
						text2 = text2.Substring(2);
						list = left;
					}
					else if (text2.StartsWith("&C"))
					{
						text2 = text2.Substring(2);
						list = center;
					}
					else if (text2.StartsWith("&R"))
					{
						text2 = text2.Substring(2);
						list = right;
					}
					else if (text2.Length > 0 && list == null)
					{
						list = center;
					}
					if (list != null && text2.Length > 0)
					{
						list.Add(text2);
					}
				}
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x000266B8 File Offset: 0x00022EB8
		private static string \u0014\u009D\u0004(List<string> left, List<string> center, List<string> right)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (left != null && left.Count > 0)
			{
				stringBuilder.Append("&L");
				foreach (string value in left)
				{
					stringBuilder.Append(value);
				}
			}
			if (center != null && center.Count > 0)
			{
				stringBuilder.Append("&C");
				foreach (string value2 in center)
				{
					stringBuilder.Append(value2);
				}
			}
			if (right != null && right.Count > 0)
			{
				stringBuilder.Append("&R");
				foreach (string value3 in right)
				{
					stringBuilder.Append(value3);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000305 RID: 773
		private string \u0001;

		// Token: 0x04000306 RID: 774
		private string \u0002;

		// Token: 0x04000307 RID: 775
		private bool \u0003;

		// Token: 0x04000308 RID: 776
		private bool \u0004;

		// Token: 0x04000309 RID: 777
		private double \u0005;

		// Token: 0x0400030A RID: 778
		private double \u0006;

		// Token: 0x0400030B RID: 779
		private double \u0007;

		// Token: 0x0400030C RID: 780
		private double \u0008;

		// Token: 0x0400030D RID: 781
		private bool \u000E;

		// Token: 0x0400030E RID: 782
		private bool \u000F;

		// Token: 0x0400030F RID: 783
		private short \u0010;

		// Token: 0x04000310 RID: 784
		private short \u0011;

		// Token: 0x04000311 RID: 785
		private short \u0012;

		// Token: 0x04000312 RID: 786
		private short \u0013;

		// Token: 0x04000313 RID: 787
		private short \u0014;

		// Token: 0x04000314 RID: 788
		private uint \u0015;

		// Token: 0x04000315 RID: 789
		private short \u0016;

		// Token: 0x04000316 RID: 790
		private short \u0017;

		// Token: 0x04000317 RID: 791
		private double \u0018;

		// Token: 0x04000318 RID: 792
		private double \u0019;

		// Token: 0x04000319 RID: 793
		private short \u001A;

		// Token: 0x0400031A RID: 794
		private short \u001B;

		// Token: 0x0400031B RID: 795
		private XLPictureShape \u001C;

		// Token: 0x0400031C RID: 796
		private XLPictureShape \u001D;

		// Token: 0x0400031D RID: 797
		private XLPictureShape \u001E;

		// Token: 0x0400031E RID: 798
		private XLPictureShape \u001F;

		// Token: 0x0400031F RID: 799
		private XLPictureShape \u007F;

		// Token: 0x04000320 RID: 800
		private XLPictureShape \u0080;

		// Token: 0x02000045 RID: 69
		[Flags]
		private enum \u0091\u008F\u0004
		{
			// Token: 0x04000322 RID: 802
			\u0001 = 1,
			// Token: 0x04000323 RID: 803
			\u0002 = 2,
			// Token: 0x04000324 RID: 804
			\u0003 = 4,
			// Token: 0x04000325 RID: 805
			\u0004 = 8,
			// Token: 0x04000326 RID: 806
			\u0005 = 16,
			// Token: 0x04000327 RID: 807
			\u0006 = 16,
			// Token: 0x04000328 RID: 808
			\u0007 = 64,
			// Token: 0x04000329 RID: 809
			\u0008 = 128
		}

		// Token: 0x02000046 RID: 70
		[Flags]
		private enum \u0092\u008F\u0004
		{
			// Token: 0x0400032B RID: 811
			\u0001 = 1,
			// Token: 0x0400032C RID: 812
			\u0002 = 16,
			// Token: 0x0400032D RID: 813
			\u0003 = 32,
			// Token: 0x0400032E RID: 814
			\u0004 = 64,
			// Token: 0x0400032F RID: 815
			\u0005 = 128,
			// Token: 0x04000330 RID: 816
			\u0006 = 256,
			// Token: 0x04000331 RID: 817
			\u0007 = 512,
			// Token: 0x04000332 RID: 818
			\u0008 = 1024,
			// Token: 0x04000333 RID: 819
			\u000E = 2048,
			// Token: 0x04000334 RID: 820
			\u000F = 16384,
			// Token: 0x04000335 RID: 821
			\u0010 = 32768
		}
	}
}
