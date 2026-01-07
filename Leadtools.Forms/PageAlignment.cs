using System;
using System.Collections.Generic;

namespace Leadtools.Forms
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class PageAlignment
	{
		// Token: 0x06000040 RID: 64 RVA: 0x00003760 File Offset: 0x00001960
		public PageAlignment()
		{
			this.c = 1.0;
			this.d = 1.0;
			this.l = null;
			this.m = null;
			this.r = -1;
			this.p = new List<PageAlignment>();
			this.q = new LineAlignmentEntityList();
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000041 RID: 65 RVA: 0x000037D4 File Offset: 0x000019D4
		internal List<RegionShifts> RegionsShift
		{
			get
			{
				return this.s;
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000037E8 File Offset: 0x000019E8
		internal PageAlignment(int size)
		{
			this.c = 1.0;
			this.d = 1.0;
			this.l = new int[size];
			this.m = new int[size];
			this.r = -1;
			this.p = new List<PageAlignment>();
			this.q = new LineAlignmentEntityList();
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00003864 File Offset: 0x00001A64
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003878 File Offset: 0x00001A78
		internal int Weight
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000045 RID: 69 RVA: 0x0000388C File Offset: 0x00001A8C
		// (set) Token: 0x06000046 RID: 70 RVA: 0x000038A0 File Offset: 0x00001AA0
		internal int MasterDpiX
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000047 RID: 71 RVA: 0x000038B4 File Offset: 0x00001AB4
		// (set) Token: 0x06000048 RID: 72 RVA: 0x000038C8 File Offset: 0x00001AC8
		internal int MasterDpiY
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000049 RID: 73 RVA: 0x000038DC File Offset: 0x00001ADC
		// (set) Token: 0x0600004A RID: 74 RVA: 0x000038F0 File Offset: 0x00001AF0
		internal int MasterWidth
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00003904 File Offset: 0x00001B04
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00003918 File Offset: 0x00001B18
		internal int MasterHeight
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600004D RID: 77 RVA: 0x0000392C File Offset: 0x00001B2C
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003940 File Offset: 0x00001B40
		internal int FormWidth
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003954 File Offset: 0x00001B54
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003968 File Offset: 0x00001B68
		internal int FormHeight
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000397C File Offset: 0x00001B7C
		// (set) Token: 0x06000052 RID: 82 RVA: 0x00003990 File Offset: 0x00001B90
		internal int ShiftX
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000039A4 File Offset: 0x00001BA4
		// (set) Token: 0x06000054 RID: 84 RVA: 0x000039B8 File Offset: 0x00001BB8
		internal int ShiftY
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000039CC File Offset: 0x00001BCC
		// (set) Token: 0x06000056 RID: 86 RVA: 0x000039E0 File Offset: 0x00001BE0
		internal int[] ShiftXs
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000039F4 File Offset: 0x00001BF4
		// (set) Token: 0x06000058 RID: 88 RVA: 0x00003A08 File Offset: 0x00001C08
		internal int[] ShiftYs
		{
			get
			{
				return this.m;
			}
			set
			{
				this.m = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003A1C File Offset: 0x00001C1C
		// (set) Token: 0x0600005A RID: 90 RVA: 0x00003A30 File Offset: 0x00001C30
		internal double ScaleX
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003A44 File Offset: 0x00001C44
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003A58 File Offset: 0x00001C58
		internal double ScaleY
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003A6C File Offset: 0x00001C6C
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003A80 File Offset: 0x00001C80
		internal ExpectedArea ExpectedArea
		{
			get
			{
				return this.o;
			}
			set
			{
				this.o = value;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003A94 File Offset: 0x00001C94
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003AA8 File Offset: 0x00001CA8
		internal int PageIndex
		{
			get
			{
				return this.r;
			}
			set
			{
				this.r = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003ABC File Offset: 0x00001CBC
		internal List<PageAlignment> Children
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003AD0 File Offset: 0x00001CD0
		private bool a(LogicalRectangle A_0)
		{
			int num = 9;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ExpectedArea.YEnd == -1)
					{
						num = 3;
						continue;
					}
					num = 13;
					continue;
				case 1:
					if (true)
					{
					}
					num = 10;
					continue;
				case 2:
					if (this.PageIndex == -1)
					{
						num = 11;
						continue;
					}
					num = 8;
					continue;
				case 3:
					return true;
				case 4:
					if ((double)this.ExpectedArea.YStart <= A_0.Bottom)
					{
						num = 1;
						continue;
					}
					return false;
				case 5:
					goto IL_112;
				case 6:
					return false;
				case 7:
					num = 2;
					continue;
				case 8:
					if (this.ExpectedArea.YStart != -1)
					{
						num = 12;
						continue;
					}
					return true;
				case 10:
					if ((double)this.ExpectedArea.YEnd < A_0.Top)
					{
						num = 5;
						continue;
					}
					return true;
				case 11:
					goto IL_139;
				case 12:
					num = 0;
					continue;
				case 13:
					if (this.ExpectedArea.YEnd - this.ExpectedArea.YStart < 1)
					{
						num = 6;
						continue;
					}
					num = 4;
					continue;
				}
				if (this.ExpectedArea == null)
				{
					return false;
				}
				num = 7;
			}
			return false;
			IL_112:
			return false;
			IL_139:
			return false;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003C7C File Offset: 0x00001E7C
		internal int PageIndexOfRect(LogicalRectangle rect)
		{
			int num = 9;
			PageAlignment pageAlignment;
			PageAlignment pageAlignment2;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_139;
				case 1:
					if ((double)pageAlignment.ExpectedArea.YEnd > rect.Y)
					{
						num = 12;
						continue;
					}
					goto IL_18E;
				case 2:
					if (pageAlignment.ExpectedArea != null)
					{
						num = 14;
						continue;
					}
					goto IL_139;
				case 3:
					if (true)
					{
					}
					if (pageAlignment != null)
					{
						num = 18;
						continue;
					}
					goto IL_18E;
				case 4:
					goto IL_241;
				case 5:
					goto IL_139;
				case 6:
					num = 1;
					continue;
				case 7:
					if (pageAlignment.ExpectedArea != null)
					{
						num = 6;
						continue;
					}
					goto IL_18E;
				case 8:
					goto IL_270;
				case 10:
					goto IL_107;
				case 11:
					return -1;
				case 12:
					goto IL_1D6;
				case 13:
					if (pageAlignment.PageIndex == -1)
					{
						num = 0;
						continue;
					}
					goto IL_270;
				case 14:
					num = 13;
					continue;
				case 15:
					if (this.Children.Count == 0)
					{
						num = 4;
						continue;
					}
					num2 = 0;
					num = 16;
					continue;
				case 16:
					goto IL_107;
				case 17:
				{
					if (num2 >= this.Children.Count)
					{
						num = 11;
						continue;
					}
					pageAlignment2 = this.Children[num2];
					pageAlignment = null;
					int num3 = num2;
					num = 5;
					continue;
				}
				case 18:
					num = 7;
					continue;
				case 19:
					num = 15;
					continue;
				case 20:
					if (pageAlignment2.a(rect))
					{
						num = 21;
						continue;
					}
					num = 3;
					continue;
				case 21:
					goto IL_298;
				case 22:
				{
					int num3;
					if (num3 >= this.Children.Count - 1)
					{
						num = 8;
						continue;
					}
					num3++;
					pageAlignment = this.Children[num3];
					num = 2;
					continue;
				}
				}
				if (this.Children != null)
				{
					num = 19;
					continue;
				}
				break;
				IL_107:
				num = 17;
				continue;
				IL_139:
				num = 22;
				continue;
				IL_18E:
				num2++;
				num = 10;
				continue;
				IL_270:
				num = 20;
			}
			return 0;
			IL_1D6:
			return pageAlignment.PageIndex;
			IL_241:
			return 0;
			IL_298:
			return pageAlignment2.PageIndex;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003F28 File Offset: 0x00002128
		internal RegionShifts RegionIndexOfRect(LogicalRectangle rect)
		{
			int num3;
			for (;;)
			{
				int num = this.PageIndexOfRect(rect);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num != 0)
						{
							num2 = 7;
							continue;
						}
						num2 = 12;
						continue;
					case 1:
						goto IL_10D;
					case 2:
						goto IL_137;
					case 3:
						goto IL_E5;
					case 4:
						goto IL_A9;
					case 5:
						if (num3 >= this.RegionsShift.Count)
						{
							num2 = 2;
							continue;
						}
						num2 = 13;
						continue;
					case 6:
					{
						LogicalRectangle area = this.RegionsShift[num3 + 1].Area;
						num2 = 11;
						continue;
					}
					case 7:
						goto IL_64;
					case 8:
						goto IL_10D;
					case 9:
						goto IL_172;
					case 10:
						if (num3 + 1 < this.RegionsShift.Count)
						{
							num2 = 6;
							continue;
						}
						goto IL_EA;
					case 11:
					{
						LogicalRectangle area;
						if (area.Top > rect.Bottom)
						{
							num2 = 4;
							continue;
						}
						goto IL_EA;
					}
					case 12:
						if (this.RegionsShift.Count < 2)
						{
							num2 = 3;
							continue;
						}
						num3 = 0;
						num2 = 8;
						continue;
					case 13:
						if (rect.IntersectsWith(this.RegionsShift[num3].Area))
						{
							num2 = 9;
							continue;
						}
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					break;
					IL_EA:
					num3++;
					num2 = 1;
					continue;
					IL_10D:
					num2 = 5;
				}
			}
			IL_64:
			return null;
			IL_A9:
			return this.RegionsShift[num3];
			IL_E5:
			return null;
			IL_137:
			return null;
			IL_172:
			return this.RegionsShift[num3];
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004100 File Offset: 0x00002300
		internal PageAlignment GetPageAlignmentAtIndex(int index)
		{
			int num = 3;
			int num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (index == 0)
					{
						num = 2;
						continue;
					}
					goto IL_111;
				case 1:
					goto IL_5B;
				case 2:
					return this;
				case 4:
					if (this.p[num2].PageIndex == index)
					{
						num = 6;
						continue;
					}
					if (true)
					{
					}
					num2++;
					num = 1;
					continue;
				case 5:
					num2 = 0;
					num = 9;
					continue;
				case 6:
					goto IL_AE;
				case 7:
					if (num2 >= this.p.Count)
					{
						num = 8;
						continue;
					}
					num = 4;
					continue;
				case 8:
					goto IL_7F;
				case 9:
					goto IL_5B;
				}
				if (this.p.Count > 0)
				{
					num = 5;
					continue;
				}
				num = 0;
				continue;
				IL_5B:
				num = 7;
			}
			IL_7F:
			return null;
			IL_AE:
			return this.p[num2];
			IL_111:
			return null;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004220 File Offset: 0x00002420
		internal LogicalRectangle AlignRectangle(LogicalRectangle rectangle, int pageIndex)
		{
			if (this.p.Count <= pageIndex)
			{
				if (true)
				{
				}
				return LogicalRectangle.Empty;
			}
			return this.p[pageIndex].AlignRectangle(rectangle);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004260 File Offset: 0x00002460
		public LogicalRectangle AlignRectangle(LogicalRectangle rectangle)
		{
			LogicalRectangle logicalRectangle;
			PageAlignment pageAlignment;
			LogicalRectangle result;
			PageAlignment pageAlignment2;
			for (;;)
			{
				logicalRectangle = rectangle.ConvertTo((double)this.f, (double)this.g, LogicalUnit.Pixel, (double)this.f, (double)this.g);
				int num = 9;
				for (;;)
				{
					int yshift;
					int num2;
					double num3;
					double num4;
					double num9;
					double num10;
					switch (num)
					{
					case 0:
					{
						RegionShifts regionShifts;
						yshift = regionShifts.YShift;
						num = 7;
						continue;
					}
					case 1:
						if (this.s.Count > 1)
						{
							num = 14;
							continue;
						}
						num = 5;
						continue;
					case 2:
						if (num2 < this.Children.Count - 1)
						{
							num = 29;
							continue;
						}
						goto IL_556;
					case 3:
						if (pageAlignment.ExpectedArea != null)
						{
							num = 11;
							continue;
						}
						goto IL_62C;
					case 4:
						goto IL_627;
					case 5:
					{
						if (this.l == null)
						{
							num = 8;
							continue;
						}
						num3 = logicalRectangle.X * this.c + (double)this.l[(int)Math.Min((double)(this.l.Length - 1), logicalRectangle.X * (double)this.l.Length / (double)this.h)];
						num4 = logicalRectangle.Y * this.d + (double)this.m[(int)Math.Min((double)(this.m.Length - 1), logicalRectangle.Y * (double)this.m.Length / (double)this.i)];
						double num5 = logicalRectangle.Right * this.c + (double)this.l[(int)Math.Min((double)(this.l.Length - 1), logicalRectangle.Right * (double)this.l.Length / (double)this.h)];
						double num6 = logicalRectangle.Bottom * this.d + (double)this.m[(int)Math.Min((double)(this.m.Length - 1), logicalRectangle.Bottom * (double)this.m.Length / (double)this.i)];
						double num7 = logicalRectangle.Width * this.c + num3;
						double num8 = logicalRectangle.Height * this.d + num4;
						num9 = (num7 + num5) / 2.0;
						num10 = (num8 + num6) / 2.0;
						result = new LogicalRectangle(num3, num4, num9 - num3, num10 - num4, LogicalUnit.Pixel);
						num = 25;
						continue;
					}
					case 6:
						goto IL_2E2;
					case 7:
						goto IL_163;
					case 8:
						num3 = logicalRectangle.X * this.c + (double)this.a;
						num4 = logicalRectangle.Y * this.d + (double)this.b;
						num9 = logicalRectangle.Right * this.c + (double)this.a;
						num10 = logicalRectangle.Bottom * this.d + (double)this.b;
						result = new LogicalRectangle(num3, num4, num9 - num3, num10 - num4, LogicalUnit.Pixel);
						num = 6;
						continue;
					case 9:
						if (this.Children.Count > 0)
						{
							num = 20;
							continue;
						}
						goto IL_ED;
					case 10:
						if (pageAlignment2.a(logicalRectangle))
						{
							num = 12;
							continue;
						}
						num = 28;
						continue;
					case 11:
						num = 16;
						continue;
					case 12:
						goto IL_57B;
					case 13:
					{
						RegionShifts regionShifts;
						if (regionShifts != null)
						{
							num = 0;
							continue;
						}
						goto IL_163;
					}
					case 14:
					{
						yshift = this.b;
						RegionShifts regionShifts = this.RegionIndexOfRect(rectangle);
						num = 13;
						continue;
					}
					case 15:
						goto IL_ED;
					case 16:
						if ((double)pageAlignment.ExpectedArea.YEnd > logicalRectangle.Y)
						{
							num = 4;
							continue;
						}
						goto IL_62C;
					case 17:
						goto IL_224;
					case 18:
						goto IL_12E;
					case 19:
						goto IL_1DF;
					case 20:
						num2 = 0;
						num = 17;
						continue;
					case 21:
					{
						if (num2 >= this.Children.Count)
						{
							if (true)
							{
							}
							num = 15;
							continue;
						}
						pageAlignment2 = this.Children[num2];
						pageAlignment = null;
						int num11 = num2;
						num = 18;
						continue;
					}
					case 22:
						if (pageAlignment.ExpectedArea != null)
						{
							num = 30;
							continue;
						}
						goto IL_12E;
					case 23:
						goto IL_224;
					case 24:
						goto IL_12E;
					case 25:
						goto IL_4E8;
					case 26:
					{
						int num11;
						if (num11 >= this.Children.Count - 1)
						{
							num = 27;
							continue;
						}
						num11++;
						pageAlignment = this.Children[num11];
						num = 22;
						continue;
					}
					case 27:
						goto IL_313;
					case 28:
						if (pageAlignment != null)
						{
							num = 32;
							continue;
						}
						goto IL_62C;
					case 29:
						pageAlignment = this.Children[num2 + 1];
						num = 33;
						continue;
					case 30:
						num = 31;
						continue;
					case 31:
						if (pageAlignment.PageIndex == -1)
						{
							num = 24;
							continue;
						}
						goto IL_313;
					case 32:
						num = 3;
						continue;
					case 33:
						goto IL_556;
					}
					break;
					IL_ED:
					ExpectedArea expectedArea = this.ExpectedArea;
					num = 1;
					continue;
					IL_12E:
					num = 26;
					continue;
					IL_163:
					num3 = logicalRectangle.X * this.c + (double)this.a;
					num4 = logicalRectangle.Y * this.d + (double)yshift;
					num9 = logicalRectangle.Right * this.c + (double)this.a;
					num10 = logicalRectangle.Bottom * this.d + (double)yshift;
					result = new LogicalRectangle(num3, num4, num9 - num3, num10 - num4, LogicalUnit.Pixel);
					num = 19;
					continue;
					IL_224:
					num = 21;
					continue;
					IL_313:
					num = 2;
					continue;
					IL_556:
					num = 10;
					continue;
					IL_62C:
					num2++;
					num = 23;
				}
			}
			IL_1DF:
			IL_2E2:
			IL_4E8:
			return result;
			IL_57B:
			return pageAlignment2.AlignRectangle(logicalRectangle);
			IL_627:
			return pageAlignment.AlignRectangle(logicalRectangle);
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000068 RID: 104 RVA: 0x000048D8 File Offset: 0x00002AD8
		internal LineAlignmentEntityList LinesAlignments
		{
			get
			{
				return this.q;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000048EC File Offset: 0x00002AEC
		internal int GetFilledPageIndexForMasterLine(int masterLineIndex)
		{
			int num = 13;
			int num2;
			int num3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_15E;
				case 1:
					if (num2 >= this.p.Count)
					{
						num = 10;
						continue;
					}
					num = 2;
					continue;
				case 2:
					if (this.p[num2].LinesAlignments.ContainIndex(masterLineIndex))
					{
						num = 4;
						continue;
					}
					num2++;
					num = 11;
					continue;
				case 3:
					return 0;
				case 4:
					goto IL_A8;
				case 5:
					if (true)
					{
					}
					goto IL_15E;
				case 6:
					if (this.LinesAlignments.GetFilledLineInfo(masterLineIndex) != null)
					{
						num = 3;
						continue;
					}
					return -1;
				case 7:
					goto IL_1F7;
				case 8:
					num2 = 0;
					num = 15;
					continue;
				case 9:
					num = 6;
					continue;
				case 10:
					return -1;
				case 11:
					goto IL_F6;
				case 12:
					if (num3 >= this.p.Count)
					{
						num = 8;
						continue;
					}
					num = 14;
					continue;
				case 14:
					if (this.p[num3].LinesAlignments.GetFilledLineInfo(masterLineIndex) != null)
					{
						num = 7;
						continue;
					}
					num3++;
					num = 5;
					continue;
				case 15:
					goto IL_F6;
				}
				if (this.p.Count == 0)
				{
					num = 9;
					continue;
				}
				num3 = 0;
				num = 0;
				continue;
				IL_F6:
				num = 1;
				continue;
				IL_15E:
				num = 12;
			}
			IL_A8:
			return this.p[num2].PageIndex;
			IL_1F7:
			return this.p[num3].PageIndex;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004AF8 File Offset: 0x00002CF8
		internal OcrLineInfo GetFilledLineInfo(int masterLineIndex)
		{
			int num = 1;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_D9;
				case 2:
				{
					OcrLineInfo filledLineInfo;
					return filledLineInfo;
				}
				case 3:
					goto IL_AF;
				case 4:
				{
					OcrLineInfo filledLineInfo;
					if (filledLineInfo != null)
					{
						num = 2;
						continue;
					}
					num2++;
					num = 7;
					continue;
				}
				case 5:
					goto IL_51;
				case 6:
				{
					if (num2 >= this.p.Count)
					{
						num = 0;
						continue;
					}
					OcrLineInfo filledLineInfo = this.p[num2].LinesAlignments.GetFilledLineInfo(masterLineIndex);
					num = 4;
					continue;
				}
				case 7:
					goto IL_AF;
				}
				if (this.p.Count == 0)
				{
					num = 5;
					continue;
				}
				num2 = 0;
				num = 3;
				continue;
				IL_AF:
				num = 6;
			}
			IL_51:
			if (true)
			{
			}
			return this.LinesAlignments.GetFilledLineInfo(masterLineIndex);
			IL_D9:
			return null;
		}

		// Token: 0x0400001D RID: 29
		private int a;

		// Token: 0x0400001E RID: 30
		private int b;

		// Token: 0x0400001F RID: 31
		private double c;

		// Token: 0x04000020 RID: 32
		private double d;

		// Token: 0x04000021 RID: 33
		private int e;

		// Token: 0x04000022 RID: 34
		private int f;

		// Token: 0x04000023 RID: 35
		private int g;

		// Token: 0x04000024 RID: 36
		private int h;

		// Token: 0x04000025 RID: 37
		private int i;

		// Token: 0x04000026 RID: 38
		private int j;

		// Token: 0x04000027 RID: 39
		private int k;

		// Token: 0x04000028 RID: 40
		private int[] l;

		// Token: 0x04000029 RID: 41
		private int[] m;

		// Token: 0x0400002A RID: 42
		private List<object> n = new List<object>();

		// Token: 0x0400002B RID: 43
		private ExpectedArea o;

		// Token: 0x0400002C RID: 44
		private List<PageAlignment> p;

		// Token: 0x0400002D RID: 45
		private LineAlignmentEntityList q;

		// Token: 0x0400002E RID: 46
		private int r;

		// Token: 0x0400002F RID: 47
		private List<RegionShifts> s = new List<RegionShifts>();
	}
}
