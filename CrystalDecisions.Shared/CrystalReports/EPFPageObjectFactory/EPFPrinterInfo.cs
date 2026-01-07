using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001EA RID: 490
	internal class EPFPrinterInfo
	{
		// Token: 0x06000A97 RID: 2711 RVA: 0x00027B88 File Offset: 0x00026B88
		internal EPFPrinterInfo()
		{
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x00027BE0 File Offset: 0x00026BE0
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x00027BF8 File Offset: 0x00026BF8
		internal string PrinterName
		{
			get
			{
				return this.m_PrinterName;
			}
			set
			{
				this.m_PrinterName = value;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00027C04 File Offset: 0x00026C04
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00027C1C File Offset: 0x00026C1C
		internal string DriverName
		{
			get
			{
				return this.m_DriverName;
			}
			set
			{
				this.m_DriverName = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00027C28 File Offset: 0x00026C28
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x00027C40 File Offset: 0x00026C40
		internal string PortName
		{
			get
			{
				return this.m_PortName;
			}
			set
			{
				this.m_PortName = value;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x00027C4C File Offset: 0x00026C4C
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x00027C64 File Offset: 0x00026C64
		internal PaperSize PaperSize
		{
			get
			{
				return this.m_PaperSize;
			}
			set
			{
				this.m_PaperSize = value;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x00027C70 File Offset: 0x00026C70
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x00027C88 File Offset: 0x00026C88
		internal short PaperLength
		{
			get
			{
				return this.m_PaperLength;
			}
			set
			{
				this.m_PaperLength = value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00027C94 File Offset: 0x00026C94
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x00027CAC File Offset: 0x00026CAC
		internal short PaperWidth
		{
			get
			{
				return this.m_PaperWidth;
			}
			set
			{
				this.m_PaperWidth = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00027CB8 File Offset: 0x00026CB8
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x00027CD0 File Offset: 0x00026CD0
		internal PaperOrientation Orientation
		{
			get
			{
				return this.m_Orientation;
			}
			set
			{
				this.m_Orientation = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00027CDC File Offset: 0x00026CDC
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x00027CF4 File Offset: 0x00026CF4
		internal bool UseDefaultPrinter
		{
			get
			{
				return this.m_UseDefaultPrinter;
			}
			set
			{
				this.m_UseDefaultPrinter = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00027D00 File Offset: 0x00026D00
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00027D18 File Offset: 0x00026D18
		internal bool UseDefaultPrinterSettings
		{
			get
			{
				return this.m_UseDefaultPrinterSettings;
			}
			set
			{
				this.m_UseDefaultPrinterSettings = value;
			}
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x00027D24 File Offset: 0x00026D24
		internal bool load(TSLVReader tslvReader)
		{
			bool flag = false;
			this.m_DriverName = tslvReader.ReadString(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_PrinterName = tslvReader.ReadString(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_PortName = tslvReader.ReadString(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_Orientation = (PaperOrientation)tslvReader.ReadUInt16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_PaperSize = (PaperSize)tslvReader.ReadUInt16(ref flag);
							if (flag)
							{
								result = flag;
							}
							else
							{
								this.m_PaperLength = (short)tslvReader.ReadUInt16(ref flag);
								if (flag)
								{
									result = flag;
								}
								else
								{
									this.m_PaperWidth = (short)tslvReader.ReadUInt16(ref flag);
									if (flag)
									{
										result = flag;
									}
									else
									{
										if (tslvReader.UnreadBytesForCurRec() > 0)
										{
											byte b = tslvReader.ReadByte(ref flag);
											if (flag)
											{
												return flag;
											}
											this.m_UseDefaultPrinter = ((b & 1) != 0);
											this.m_UseDefaultPrinterSettings = ((b & 2) != 0);
										}
										result = flag;
									}
								}
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0400116B RID: 4459
		private string m_PrinterName = null;

		// Token: 0x0400116C RID: 4460
		private string m_DriverName = null;

		// Token: 0x0400116D RID: 4461
		private string m_PortName = null;

		// Token: 0x0400116E RID: 4462
		private PaperSize m_PaperSize = PaperSize.DefaultPaperSize;

		// Token: 0x0400116F RID: 4463
		private short m_PaperLength = 0;

		// Token: 0x04001170 RID: 4464
		private short m_PaperWidth = 0;

		// Token: 0x04001171 RID: 4465
		private PaperOrientation m_Orientation = PaperOrientation.DefaultPaperOrientation;

		// Token: 0x04001172 RID: 4466
		private bool m_UseDefaultPrinter = true;

		// Token: 0x04001173 RID: 4467
		private bool m_UseDefaultPrinterSettings = false;
	}
}
