using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200013E RID: 318
	[XmlInclude(typeof(ParameterRangeValue))]
	[CLSCompliant(true)]
	[XmlRoot]
	[XmlInclude(typeof(ParameterDiscreteValue))]
	public abstract class ParameterValue
	{
		// Token: 0x06000486 RID: 1158 RVA: 0x00012DA9 File Offset: 0x00011DA9
		public ParameterValue()
		{
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000487 RID: 1159
		// (set) Token: 0x06000488 RID: 1160
		public abstract string Description { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00012DBC File Offset: 0x00011DBC
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x00012DD4 File Offset: 0x00011DD4
		[XmlAttribute]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int UKind
		{
			get
			{
				return (int)this.m_Kind;
			}
			set
			{
				this.m_Kind = (DiscreteOrRangeKind)value;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00012DE0 File Offset: 0x00011DE0
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00012DF8 File Offset: 0x00011DF8
		[XmlIgnore]
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DiscreteOrRangeKind Kind
		{
			get
			{
				return this.m_Kind;
			}
			set
			{
				this.m_Kind = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00012E04 File Offset: 0x00011E04
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00012E24 File Offset: 0x00011E24
		[XmlIgnore]
		public virtual bool IsRange
		{
			get
			{
				return this.m_Kind != DiscreteOrRangeKind.DiscreteValue;
			}
			set
			{
				if (value)
				{
					this.m_Kind = DiscreteOrRangeKind.RangeValue;
				}
				else
				{
					this.m_Kind = DiscreteOrRangeKind.DiscreteValue;
				}
			}
		}

		// Token: 0x04000E32 RID: 3634
		private DiscreteOrRangeKind m_Kind = DiscreteOrRangeKind.DiscreteValue;
	}
}
