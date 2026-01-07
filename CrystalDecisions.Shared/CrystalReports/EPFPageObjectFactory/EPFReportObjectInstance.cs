using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.EPFPageObjectFactory
{
	// Token: 0x020001D3 RID: 467
	internal class EPFReportObjectInstance
	{
		// Token: 0x06000A32 RID: 2610 RVA: 0x00025724 File Offset: 0x00024724
		internal EPFReportObjectInstance()
		{
			this.m_OffsetInSection.X = 0;
			this.m_OffsetInSection.Y = 0;
			this.m_Size.Width = 0;
			this.m_Size.Height = 0;
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x000257C8 File Offset: 0x000247C8
		internal bool HasReportPartBookmark
		{
			get
			{
				return this.m_bHasReportPartBookmark;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x000257E0 File Offset: 0x000247E0
		internal bool HasReportPartDrillDown
		{
			get
			{
				return this.m_bHasReportPartDrillDown;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x000257F8 File Offset: 0x000247F8
		internal ReportObjectInstanceKind Kind
		{
			get
			{
				return this.m_Kind;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x00025810 File Offset: 0x00024810
		internal TwipPoint OffsetInSection
		{
			get
			{
				return this.m_OffsetInSection;
			}
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00025828 File Offset: 0x00024828
		internal virtual void getInstanceProperties(ReportObjectInstance instance)
		{
			instance.SplitAtTop = this.m_SplitAtTop;
			instance.SplitAtBottom = this.m_SplitAtBottom;
			instance.Visible = this.m_Visible;
			instance.Offset = this.m_OffsetInSection;
			instance.Size = this.m_Size;
			instance.ToolTip = this.m_ToolTip;
			instance.HyperLink = this.m_HyperLink;
			instance.Adornment = this.m_Adornment;
			instance.ObjectFormat = this.m_ObjectFormat;
			instance.ReportObject = this.m_ReportObject;
			instance.ReportPartBookmark = this.m_ReportPartBookmark;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x000258C8 File Offset: 0x000248C8
		internal virtual ReportObjectInstance getObjectInstance()
		{
			return null;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x000258DC File Offset: 0x000248DC
		internal virtual bool load(TSLVReader tslvReader, PageObjectFactory factory)
		{
			this.m_Section = factory.getCurSectionInstance();
			bool flag = false;
			byte b = tslvReader.ReadByte(ref flag);
			bool result;
			if (flag)
			{
				result = flag;
			}
			else
			{
				this.m_SplitAtTop = ((b & 1) != 0);
				this.m_SplitAtBottom = ((b & 2) != 0);
				this.m_Visible = ((b & 8) != 0);
				this.m_bHasReportPartBookmark = (((int)b & PageObjectFactory.FLAGS_RPTPARTBOOKMARK_SAVED) != 0);
				this.m_bHasReportPartDrillDown = (((int)b & PageObjectFactory.FLAGS_RPTPARTDRILLDOWN_SAVED) != 0);
				bool flag2 = (b & 4) != 0;
				short index = tslvReader.Read8_16(ref flag);
				if (flag)
				{
					result = flag;
				}
				else
				{
					this.m_ObjectFormat = factory.getNthObjectFormat((int)index);
					index = tslvReader.Read8_16(ref flag);
					if (flag)
					{
						result = flag;
					}
					else
					{
						this.m_Adornment = factory.getNthAdornment((int)index);
						index = tslvReader.Read8_16(ref flag);
						if (flag)
						{
							result = flag;
						}
						else
						{
							this.m_ReportObject = factory.getCurReport().getNthReportObject((int)index);
							if (flag2)
							{
								this.m_OffsetInSection = tslvReader.ReadTwipPoint(ref flag);
								if (flag)
								{
									return flag;
								}
								this.m_Size = tslvReader.ReadTwipSize(ref flag);
								if (flag)
								{
									return flag;
								}
							}
							else
							{
								this.m_OffsetInSection = this.m_ReportObject.OffsetInSection;
								this.m_Size = this.m_ReportObject.Size;
							}
							result = flag;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x00025A60 File Offset: 0x00024A60
		internal bool loadToolTip(TSLVReader tslvReader)
		{
			bool result = false;
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				this.m_ToolTip = tslvReader.ReadString(ref result);
			}
			return result;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00025A94 File Offset: 0x00024A94
		internal bool loadHyperLink(TSLVReader tslvReader)
		{
			bool result = false;
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				this.m_HyperLink = tslvReader.ReadString(ref result);
			}
			return result;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x00025AC8 File Offset: 0x00024AC8
		internal bool loadReportPartBookmark(TSLVReader tslvReader, PageObjectFactory factory)
		{
			return factory.loadReportPartBookmark(tslvReader, this, out this.m_ReportPartBookmark);
		}

		// Token: 0x06000A3D RID: 2621 RVA: 0x00025AEC File Offset: 0x00024AEC
		internal bool loadRawData(TSLVReader tslvReader)
		{
			bool result = false;
			FieldObject fieldObject = (FieldObject)this.m_ReportObject;
			switch (fieldObject.ValueType)
			{
			case FieldValueType.Int8sField:
				tslvReader.ReadByte(ref result);
				break;
			case FieldValueType.Int8uField:
				tslvReader.ReadByte(ref result);
				break;
			case FieldValueType.Int16sField:
				tslvReader.ReadInt16(ref result);
				break;
			case FieldValueType.Int16uField:
				tslvReader.ReadInt16(ref result);
				break;
			case FieldValueType.Int32sField:
				tslvReader.ReadInt32(ref result);
				break;
			case FieldValueType.Int32uField:
				tslvReader.ReadInt32(ref result);
				break;
			case FieldValueType.NumberField:
			case FieldValueType.CurrencyField:
				tslvReader.ReadDouble(ref result);
				break;
			case FieldValueType.BooleanField:
				tslvReader.ReadInt16(ref result);
				break;
			case FieldValueType.DateField:
			case FieldValueType.TimeField:
				tslvReader.ReadInt32(ref result);
				break;
			case FieldValueType.StringField:
			case FieldValueType.TransientMemoField:
			case FieldValueType.PersistentMemoField:
				tslvReader.ReadString(ref result);
				break;
			case FieldValueType.DateTimeField:
				tslvReader.ReadInt32(ref result);
				tslvReader.ReadInt32(ref result);
				break;
			}
			return result;
		}

		// Token: 0x04001106 RID: 4358
		protected bool m_SplitAtTop = false;

		// Token: 0x04001107 RID: 4359
		protected bool m_SplitAtBottom = false;

		// Token: 0x04001108 RID: 4360
		protected bool m_Visible = true;

		// Token: 0x04001109 RID: 4361
		protected TwipPoint m_OffsetInSection;

		// Token: 0x0400110A RID: 4362
		protected TwipSize m_Size;

		// Token: 0x0400110B RID: 4363
		protected string m_ToolTip = null;

		// Token: 0x0400110C RID: 4364
		protected string m_HyperLink = null;

		// Token: 0x0400110D RID: 4365
		protected Adornment m_Adornment = null;

		// Token: 0x0400110E RID: 4366
		protected ObjectFormat m_ObjectFormat = null;

		// Token: 0x0400110F RID: 4367
		protected ReportObject m_ReportObject = null;

		// Token: 0x04001110 RID: 4368
		protected ReportObjectInstanceKind m_Kind = (ReportObjectInstanceKind)0;

		// Token: 0x04001111 RID: 4369
		protected EPFSectionInstance m_Section = null;

		// Token: 0x04001112 RID: 4370
		protected ReportPartBookmark m_ReportPartBookmark = null;

		// Token: 0x04001113 RID: 4371
		protected bool m_bHasReportPartBookmark = false;

		// Token: 0x04001114 RID: 4372
		protected bool m_bHasReportPartDrillDown = false;
	}
}
