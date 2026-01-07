using System;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000045 RID: 69
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class PrintOptions : EngineObjectBase
	{
		// Token: 0x0600020B RID: 523 RVA: 0x00009394 File Offset: 0x00008394
		internal PrintOptions()
		{
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600020C RID: 524 RVA: 0x000093F8 File Offset: 0x000083F8
		private ISCRPrintOptions RasPrintOptions
		{
			get
			{
				return (ISCRPrintOptions)base.RasObject;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00009418 File Offset: 0x00008418
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int PageContentHeight
		{
			get
			{
				return this.RasPrintOptions.PageContentHeight;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00009438 File Offset: 0x00008438
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual int PageContentWidth
		{
			get
			{
				return this.RasPrintOptions.PageContentWidth;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00009458 File Offset: 0x00008458
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public virtual PageMargins PageMargins
		{
			get
			{
				if (base.RasObject != null)
				{
					ISCRPageMargins pageMargins = this.RasPrintOptions.PageMargins;
					this.m_PageMargins = new PageMargins(pageMargins.Left, pageMargins.Top, pageMargins.Right, pageMargins.Bottom);
				}
				return this.m_PageMargins;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000210 RID: 528 RVA: 0x000094B0 File Offset: 0x000084B0
		// (set) Token: 0x06000211 RID: 529 RVA: 0x000094F0 File Offset: 0x000084F0
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(PaperOrientation.DefaultPaperOrientation)]
		public virtual PaperOrientation PaperOrientation
		{
			get
			{
				PaperOrientation result;
				if (base.RasObject == null)
				{
					result = this.m_PaperOrientation;
				}
				else
				{
					result = PrintOptionsConverter.EROMPaperOrientationToDNETPaperOrientation(this.RasPrintOptions.PaperOrientation);
				}
				return result;
			}
			set
			{
				if (base.RasObject == null)
				{
					this.m_PaperOrientation = value;
				}
				else
				{
					base.RasDocument.PrintOutputController.ModifyPaperOrientation(PrintOptionsConverter.DNETPaperOrientationToEROMPaperOrientation(value));
				}
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000212 RID: 530 RVA: 0x00009534 File Offset: 0x00008534
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00009574 File Offset: 0x00008574
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(CrystalDecisions.Shared.PaperSize.DefaultPaperSize)]
		public virtual CrystalDecisions.Shared.PaperSize PaperSize
		{
			get
			{
				CrystalDecisions.Shared.PaperSize result;
				if (base.RasObject == null)
				{
					result = this.m_PaperSize;
				}
				else
				{
					result = PrintOptionsConverter.EROMPaperSizeToDNETPaperSize(this.RasPrintOptions.PaperSize);
				}
				return result;
			}
			set
			{
				if (base.RasObject == null)
				{
					this.m_PaperSize = value;
				}
				else
				{
					PrintOptions printOptions = this.RasPrintOptions.Clone(true);
					printOptions.PaperSize = PrintOptionsConverter.DNETPaperSizeToEROMPaperSize(value);
					base.RasDocument.PrintOutputController.ModifyPrintOptions(printOptions);
				}
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000095CC File Offset: 0x000085CC
		// (set) Token: 0x06000215 RID: 533 RVA: 0x0000960C File Offset: 0x0000860C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		[DefaultValue(CrystalDecisions.Shared.PaperSource.Auto)]
		public virtual CrystalDecisions.Shared.PaperSource PaperSource
		{
			get
			{
				CrystalDecisions.Shared.PaperSource result;
				if (base.RasObject == null)
				{
					result = this.m_PaperSource;
				}
				else
				{
					result = PrintOptionsConverter.EROMPaperSourceToDNETPaperSource(this.RasPrintOptions.PaperSource);
				}
				return result;
			}
			set
			{
				if (base.RasObject == null)
				{
					this.m_PaperSource = value;
				}
				else
				{
					PrintOptions printOptions = this.RasPrintOptions.Clone(true);
					printOptions.PaperSource = PrintOptionsConverter.DNETPaperSourceToEROMPaperSource(value);
					base.RasDocument.PrintOutputController.ModifyPrintOptions(printOptions);
				}
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00009664 File Offset: 0x00008664
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0000967C File Offset: 0x0000867C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		public virtual System.Drawing.Printing.PaperSource CustomPaperSource
		{
			get
			{
				return this.m_CustomPaperSource;
			}
			set
			{
				this.m_CustomPaperSource = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00009688 File Offset: 0x00008688
		// (set) Token: 0x06000219 RID: 537 RVA: 0x000096C8 File Offset: 0x000086C8
		[Browsable(true)]
		[DefaultValue(PrinterDuplex.Default)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public virtual PrinterDuplex PrinterDuplex
		{
			get
			{
				PrinterDuplex result;
				if (base.RasObject == null)
				{
					result = this.m_PrinterDuplex;
				}
				else
				{
					result = PrintOptionsConverter.EROMPrinterDuplexToDNETPrinterDuplex(this.RasPrintOptions.PrinterDuplex);
				}
				return result;
			}
			set
			{
				if (base.RasObject == null)
				{
					this.m_PrinterDuplex = value;
				}
				else
				{
					PrintOptions printOptions = this.RasPrintOptions.Clone(true);
					printOptions.PrinterDuplex = PrintOptionsConverter.DNETPrinterDuplexToEROMPrinterDuplex(value);
					base.RasDocument.PrintOutputController.ModifyPrintOptions(printOptions);
				}
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00009720 File Offset: 0x00008720
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00009758 File Offset: 0x00008758
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Browsable(true)]
		public virtual string PrinterName
		{
			get
			{
				string printerName;
				if (base.RasObject == null)
				{
					printerName = this.m_PrinterName;
				}
				else
				{
					printerName = this.RasPrintOptions.PrinterName;
				}
				return printerName;
			}
			set
			{
				if (base.RasObject == null)
				{
					this.m_PrinterName = value;
				}
				else
				{
					base.RasDocument.PrintOutputController.ModifyPrinterName(value);
				}
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00009798 File Offset: 0x00008798
		public virtual void ApplyPageMargins(PageMargins margin)
		{
			ReportDocument reportDocument = base.EngineObjectFactory.ReportDocument;
			reportDocument.EnsureLoadReport();
			base.RasDocument.PrintOutputController.ModifyPageMargins(margin.leftMargin, margin.rightMargin, margin.topMargin, margin.bottomMargin);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000097E8 File Offset: 0x000087E8
		internal void Copy(PrintOptions src)
		{
			if (src.PaperOrientation != PaperOrientation.DefaultPaperOrientation)
			{
				this.PaperOrientation = src.PaperOrientation;
			}
			if (src.PaperSize != CrystalDecisions.Shared.PaperSize.DefaultPaperSize)
			{
				this.PaperSize = src.PaperSize;
			}
			if (src.PaperSource != CrystalDecisions.Shared.PaperSource.Auto)
			{
				this.PaperSource = src.PaperSource;
			}
			if (src.CustomPaperSource != null)
			{
				this.CustomPaperSource = src.CustomPaperSource;
			}
			if (src.PrinterDuplex != PrinterDuplex.Default)
			{
				this.PrinterDuplex = src.PrinterDuplex;
			}
			if (src.PrinterName != null && src.PrinterName.Length > 0)
			{
				this.PrinterName = src.PrinterName;
			}
			bool flag = false;
			if (src.PageMargins.leftMargin > -2147483648)
			{
				this.m_PageMargins.leftMargin = src.PageMargins.leftMargin;
				flag = true;
			}
			if (src.PageMargins.rightMargin > -2147483648)
			{
				this.m_PageMargins.rightMargin = src.PageMargins.rightMargin;
				flag = true;
			}
			if (src.PageMargins.topMargin > -2147483648)
			{
				this.m_PageMargins.topMargin = src.PageMargins.topMargin;
				flag = true;
			}
			if (src.PageMargins.bottomMargin > -2147483648)
			{
				this.m_PageMargins.bottomMargin = src.PageMargins.bottomMargin;
				flag = true;
			}
			if (flag)
			{
				this.ApplyPageMargins(this.m_PageMargins);
			}
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00009998 File Offset: 0x00008998
		public virtual void CopyFrom(PrinterSettings printer, PageSettings page)
		{
			this.PrinterDuplex = PrintingConverter.DuplexToPrinterDuplex(printer.Duplex);
			this.PaperSize = PrintingConverter.PaperKindToPaperSize(page.PaperSize.Kind);
			this.PrinterName = (printer.IsDefaultPrinter ? string.Empty : printer.PrinterName);
			this.PaperOrientation = (page.Landscape ? PaperOrientation.Landscape : PaperOrientation.Portrait);
			if (page.PaperSource.Kind == PaperSourceKind.Custom)
			{
				this.CustomPaperSource = page.PaperSource;
			}
			else
			{
				this.PaperSource = PrintingConverter.PaperSourceKindToPaperSource(page.PaperSource.Kind);
				this.CustomPaperSource = null;
			}
			this.ApplyPageMargins(PrintingConverter.MarginsToPageMargins(page.Margins));
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00009A5C File Offset: 0x00008A5C
		public virtual void CopyTo(PrinterSettings printer, PageSettings page)
		{
			printer.Duplex = PrintingConverter.PrinterDuplexToDuplex(this.PrinterDuplex);
			if (this.PrinterName.Length == 0)
			{
				printer.PrinterName = null;
			}
			else
			{
				printer.PrinterName = this.PrinterName;
			}
			if (this.PaperOrientation == PaperOrientation.DefaultPaperOrientation)
			{
				page.Landscape = printer.DefaultPageSettings.Landscape;
			}
			else
			{
				page.Landscape = (this.PaperOrientation == PaperOrientation.Landscape);
			}
			System.Drawing.Printing.PaperSize paperSize = this.FindPaperSize(printer, this.PaperSize);
			if (paperSize == null)
			{
				IntPtr hdevmode = printer.GetHdevmode(page);
				if (hdevmode != IntPtr.Zero)
				{
					IntPtr intPtr = PrintOptions.GlobalLock(hdevmode);
					if (intPtr != IntPtr.Zero)
					{
						PrintOptions.DEVMODE devmode = (PrintOptions.DEVMODE)Marshal.PtrToStructure(intPtr, typeof(PrintOptions.DEVMODE));
						devmode.dmPaperSize = (short)this.PaperSize;
						Marshal.StructureToPtr(devmode, intPtr, true);
						PrintOptions.GlobalUnlock(hdevmode);
						printer.SetHdevmode(hdevmode);
					}
					PrintOptions.GlobalFree(hdevmode);
				}
			}
			else
			{
				page.PaperSize = paperSize;
			}
			if (this.CustomPaperSource == null)
			{
				page.PaperSource = this.FindPaperSource(printer, this.PaperSource);
			}
			else
			{
				page.PaperSource = this.CustomPaperSource;
			}
			page.Margins = PrintingConverter.PageMarginsToMargins(this.PageMargins);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00009BE0 File Offset: 0x00008BE0
		private System.Drawing.Printing.PaperSize FindPaperSize(PrinterSettings printer, CrystalDecisions.Shared.PaperSize size)
		{
			try
			{
				if (size == CrystalDecisions.Shared.PaperSize.DefaultPaperSize)
				{
					return printer.DefaultPageSettings.PaperSize;
				}
				PaperKind paperKind = PrintingConverter.PaperSizeToPaperKind(size);
				foreach (object obj in printer.PaperSizes)
				{
					System.Drawing.Printing.PaperSize paperSize = (System.Drawing.Printing.PaperSize)obj;
					if (paperSize.Kind == paperKind)
					{
						return paperSize;
					}
				}
			}
			catch (NotSupportedException)
			{
			}
			return null;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00009C98 File Offset: 0x00008C98
		private System.Drawing.Printing.PaperSource FindPaperSource(PrinterSettings printer, CrystalDecisions.Shared.PaperSource source)
		{
			try
			{
				PaperSourceKind paperSourceKind = PrintingConverter.PaperSourceToPaperSourceKind(source);
				foreach (object obj in printer.PaperSources)
				{
					System.Drawing.Printing.PaperSource paperSource = (System.Drawing.Printing.PaperSource)obj;
					if (paperSource.Kind == paperSourceKind)
					{
						return paperSource;
					}
				}
			}
			catch (NotSupportedException)
			{
			}
			return null;
		}

		// Token: 0x06000222 RID: 546
		[DllImport("kernel32.dll")]
		private static extern IntPtr GlobalFree(IntPtr hMem);

		// Token: 0x06000223 RID: 547
		[DllImport("kernel32.dll")]
		private static extern IntPtr GlobalLock(IntPtr hMem);

		// Token: 0x06000224 RID: 548
		[DllImport("kernel32.dll")]
		private static extern int GlobalUnlock(IntPtr hMem);

		// Token: 0x04000097 RID: 151
		private string m_PrinterName = string.Empty;

		// Token: 0x04000098 RID: 152
		private PaperOrientation m_PaperOrientation = PaperOrientation.DefaultPaperOrientation;

		// Token: 0x04000099 RID: 153
		private CrystalDecisions.Shared.PaperSize m_PaperSize = CrystalDecisions.Shared.PaperSize.DefaultPaperSize;

		// Token: 0x0400009A RID: 154
		private CrystalDecisions.Shared.PaperSource m_PaperSource = CrystalDecisions.Shared.PaperSource.Auto;

		// Token: 0x0400009B RID: 155
		private PrinterDuplex m_PrinterDuplex = PrinterDuplex.Default;

		// Token: 0x0400009C RID: 156
		private System.Drawing.Printing.PaperSource m_CustomPaperSource = null;

		// Token: 0x0400009D RID: 157
		private PageMargins m_PageMargins = new PageMargins(int.MinValue, int.MinValue, int.MinValue, int.MinValue);

		// Token: 0x02000046 RID: 70
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 1)]
		private struct DEVMODE
		{
			// Token: 0x0400009E RID: 158
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmDeviceName;

			// Token: 0x0400009F RID: 159
			public short dmSpecVersion;

			// Token: 0x040000A0 RID: 160
			public short dmDriverVersion;

			// Token: 0x040000A1 RID: 161
			public short dmSize;

			// Token: 0x040000A2 RID: 162
			public short dmDriverExtra;

			// Token: 0x040000A3 RID: 163
			public int dmFields;

			// Token: 0x040000A4 RID: 164
			public short dmOrientation;

			// Token: 0x040000A5 RID: 165
			public short dmPaperSize;

			// Token: 0x040000A6 RID: 166
			public short dmPaperLength;

			// Token: 0x040000A7 RID: 167
			public short dmPaperWidth;

			// Token: 0x040000A8 RID: 168
			public short dmScale;

			// Token: 0x040000A9 RID: 169
			public short dmCopies;

			// Token: 0x040000AA RID: 170
			public short dmDefaultSource;

			// Token: 0x040000AB RID: 171
			public short dmPrintQuality;

			// Token: 0x040000AC RID: 172
			public short dmColor;

			// Token: 0x040000AD RID: 173
			public short dmDuplex;

			// Token: 0x040000AE RID: 174
			public short dmYResolution;

			// Token: 0x040000AF RID: 175
			public short dmTTOption;

			// Token: 0x040000B0 RID: 176
			public short dmCollate;

			// Token: 0x040000B1 RID: 177
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string dmFormName;

			// Token: 0x040000B2 RID: 178
			public short dmLogPixels;

			// Token: 0x040000B3 RID: 179
			public int dmBitsPerPel;

			// Token: 0x040000B4 RID: 180
			public int dmPelsWidth;

			// Token: 0x040000B5 RID: 181
			public int dmPelsHeight;

			// Token: 0x040000B6 RID: 182
			public int dmDisplayFlags;

			// Token: 0x040000B7 RID: 183
			public int dmDisplayFrequency;
		}
	}
}
