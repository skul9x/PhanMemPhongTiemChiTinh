using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml.Serialization;
using Leadtools.MedicalViewer;

namespace App.Properties
{
	// Token: 0x02000052 RID: 82
	public class CellProperty
	{
		// Token: 0x0600021F RID: 543 RVA: 0x0000CC0C File Offset: 0x0000AE0C
		public CellProperty()
		{
			this.DisplayRuler = 1;
			this.AutohideThumbnails = true;
			this.AllowUsingDelkey = false;
			this.Apply4AllCells = false;
			this.AutoDetectRowsAndCols = false;
			this.ShowTag = false;
			this.ResetMedicalViewer = false;
			this.MedicalviewerBackColor = Color.Black;
			this.CellBackColor = Color.Black;
			this.ShowWLFitMag = false;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000CC7C File Offset: 0x0000AE7C
		// (set) Token: 0x06000221 RID: 545 RVA: 0x0000CC93 File Offset: 0x0000AE93
		[DisplayName("ShowWLFitMag")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Medicalviewer settings")]
		[Description("ShowWLFitMag")]
		public bool ShowWLFitMag { get; set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		// (set) Token: 0x06000223 RID: 547 RVA: 0x0000CCB3 File Offset: 0x0000AEB3
		[Description("ResetMedicalViewer")]
		[Category("Medicalviewer settings")]
		[DisplayName("ResetMedicalViewer")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool ResetMedicalViewer { get; set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000CCBC File Offset: 0x0000AEBC
		// (set) Token: 0x06000225 RID: 549 RVA: 0x0000CCD3 File Offset: 0x0000AED3
		[Browsable(true)]
		[Description("MedicalViewer BackColor")]
		[ReadOnly(false)]
		[XmlIgnore]
		[Category("Medicalviewer settings")]
		[DisplayName("BackColor")]
		public Color MedicalviewerBackColor { get; set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000226 RID: 550 RVA: 0x0000CCDC File Offset: 0x0000AEDC
		// (set) Token: 0x06000227 RID: 551 RVA: 0x0000CCFC File Offset: 0x0000AEFC
		[XmlElement("MedicalviewerBackColor")]
		[Browsable(false)]
		public string _MyMedicalviewerBackColor
		{
			get
			{
				return this.MedicalviewerBackColor.Name;
			}
			set
			{
				this.MedicalviewerBackColor = Color.FromName(value);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000CD0C File Offset: 0x0000AF0C
		// (set) Token: 0x06000229 RID: 553 RVA: 0x0000CD23 File Offset: 0x0000AF23
		[Browsable(true)]
		[DisplayName("CellBackColor")]
		[XmlIgnore]
		[ReadOnly(false)]
		[Category("Medicalviewer settings")]
		[Description("CellBackColor")]
		public Color CellBackColor { get; set; }

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000CD2C File Offset: 0x0000AF2C
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000CD4C File Offset: 0x0000AF4C
		[XmlElement("CellBackColor")]
		[Browsable(false)]
		public string _CellBackColor
		{
			get
			{
				return this.CellBackColor.Name;
			}
			set
			{
				this.CellBackColor = Color.FromName(value);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600022C RID: 556 RVA: 0x0000CD5C File Offset: 0x0000AF5C
		// (set) Token: 0x0600022D RID: 557 RVA: 0x0000CD73 File Offset: 0x0000AF73
		[ReadOnly(false)]
		[Browsable(true)]
		[Category("Medicalviewer settings")]
		[Description("Autohide Thumbnails if have only one image")]
		[DisplayName("AutohideThumbnails")]
		public bool AutohideThumbnails { get; set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000CD7C File Offset: 0x0000AF7C
		// (set) Token: 0x0600022F RID: 559 RVA: 0x0000CD93 File Offset: 0x0000AF93
		[DisplayName("Allow delete key")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Medicalviewer settings")]
		[Description("Allow delete key")]
		public bool AllowUsingDelkey { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000230 RID: 560 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		// (set) Token: 0x06000231 RID: 561 RVA: 0x0000CDB3 File Offset: 0x0000AFB3
		[Browsable(true)]
		[Description("Apply effect to all cells")]
		[DisplayName("Apply4AllCells")]
		[ReadOnly(false)]
		[Category("Medicalviewer settings")]
		public bool Apply4AllCells { get; set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000CDBC File Offset: 0x0000AFBC
		// (set) Token: 0x06000233 RID: 563 RVA: 0x0000CDD3 File Offset: 0x0000AFD3
		[Description("Auto detect rows and cols on viewer")]
		[DisplayName("AutoDetectRowsAndCols")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Medicalviewer settings")]
		public bool AutoDetectRowsAndCols { get; set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000CDDC File Offset: 0x0000AFDC
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000CDF3 File Offset: 0x0000AFF3
		[Category("Medicalviewer settings")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Description("Show tags on viewer")]
		[DisplayName("ShowTag")]
		public bool ShowTag { get; set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000CDFC File Offset: 0x0000AFFC
		// (set) Token: 0x06000237 RID: 567 RVA: 0x0000CE13 File Offset: 0x0000B013
		[DisplayName("DisplayRuler")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Medicalviewer settings")]
		[Description("Ruler on viewer")]
		public MedicalViewerRulers DisplayRuler { get; set; }
	}
}
