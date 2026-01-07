using System;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.CrystalReports.Engine.Migration;
using CrystalDecisions.ReportAppServer.ReportDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x0200000D RID: 13
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public abstract class DrawingObject : ReportObject
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00002FD1 File Offset: 0x00001FD1
		internal DrawingObject()
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002FDC File Offset: 0x00001FDC
		private ISCRDrawingObject RasDrawingObject
		{
			get
			{
				return (ISCRDrawingObject)base.RasObject;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002FFC File Offset: 0x00001FFC
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000301C File Offset: 0x0000201C
		public virtual bool EnableExtendToBottomOfSection
		{
			get
			{
				return this.RasDrawingObject.EnableExtendToBottomOfSection;
			}
			set
			{
				ISCRDrawingObject iscrdrawingObject = (ISCRDrawingObject)this.RasDrawingObject.Clone(true);
				iscrdrawingObject.EnableExtendToBottomOfSection = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasDrawingObject, iscrdrawingObject);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003064 File Offset: 0x00002064
		public virtual string EndSectionName
		{
			get
			{
				return this.RasDrawingObject.EndSectionName;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003084 File Offset: 0x00002084
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000030A8 File Offset: 0x000020A8
		public virtual Color LineColor
		{
			get
			{
				return ColorTranslator.FromOle((int)this.RasDrawingObject.LineColor);
			}
			set
			{
				ISCRDrawingObject iscrdrawingObject = (ISCRDrawingObject)this.RasDrawingObject.Clone(true);
				iscrdrawingObject.LineColor = (uint)ColorTranslator.ToOle(value);
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasDrawingObject, iscrdrawingObject);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000030F4 File Offset: 0x000020F4
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00003118 File Offset: 0x00002118
		public virtual LineStyle LineStyle
		{
			get
			{
				return FormatConverter.EROMLineStyleToDNETLineStyle(this.RasDrawingObject.LineStyle);
			}
			set
			{
				ISCRDrawingObject iscrdrawingObject = (ISCRDrawingObject)this.RasDrawingObject.Clone(true);
				iscrdrawingObject.LineStyle = FormatConverter.DNETLineStyleToEROMLineStyle(value);
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasDrawingObject, iscrdrawingObject);
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003164 File Offset: 0x00002164
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00003184 File Offset: 0x00002184
		public virtual int LineThickness
		{
			get
			{
				return this.RasDrawingObject.LineThickness;
			}
			set
			{
				ISCRDrawingObject iscrdrawingObject = (ISCRDrawingObject)this.RasDrawingObject.Clone(true);
				iscrdrawingObject.LineThickness = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasDrawingObject, iscrdrawingObject);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000031CC File Offset: 0x000021CC
		// (set) Token: 0x06000076 RID: 118 RVA: 0x000031EC File Offset: 0x000021EC
		public virtual int Right
		{
			get
			{
				return this.RasDrawingObject.Right;
			}
			set
			{
				ISCRDrawingObject iscrdrawingObject = (ISCRDrawingObject)this.RasDrawingObject.Clone(true);
				iscrdrawingObject.Right = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasDrawingObject, iscrdrawingObject);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003234 File Offset: 0x00002234
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00003254 File Offset: 0x00002254
		public virtual int Bottom
		{
			get
			{
				return this.RasDrawingObject.Bottom;
			}
			set
			{
				ISCRDrawingObject iscrdrawingObject = (ISCRDrawingObject)this.RasDrawingObject.Clone(true);
				iscrdrawingObject.Bottom = value;
				base.RasDocument.ReportDefController.ReportObjectController.Modify(this.RasDrawingObject, iscrdrawingObject);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000329C File Offset: 0x0000229C
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000032B4 File Offset: 0x000022B4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete]
		public override int Height
		{
			get
			{
				return base.Height;
			}
			set
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_OBSOLETEHEIGHTPROPERTY", EngineExceptionErrorID.InvalidArgument);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000032C8 File Offset: 0x000022C8
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000032E0 File Offset: 0x000022E0
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete]
		public override int Width
		{
			get
			{
				return base.Width;
			}
			set
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_OBSOLETEWIDTHPROPERTY", EngineExceptionErrorID.InvalidArgument);
			}
		}
	}
}
