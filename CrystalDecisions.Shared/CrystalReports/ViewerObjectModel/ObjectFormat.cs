using System;
using System.Collections;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000196 RID: 406
	public class ObjectFormat
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x0001CF14 File Offset: 0x0001BF14
		// (set) Token: 0x060007DB RID: 2011 RVA: 0x0001CF2C File Offset: 0x0001BF2C
		public Alignment HorizontalAlignment
		{
			get
			{
				return this.m_HAlignment;
			}
			set
			{
				this.m_HAlignment = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0001CF38 File Offset: 0x0001BF38
		// (set) Token: 0x060007DD RID: 2013 RVA: 0x0001CF50 File Offset: 0x0001BF50
		public bool CanGrow
		{
			get
			{
				return this.m_CanGrow;
			}
			set
			{
				this.m_CanGrow = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0001CF5C File Offset: 0x0001BF5C
		// (set) Token: 0x060007DF RID: 2015 RVA: 0x0001CF74 File Offset: 0x0001BF74
		public bool SplitAdornment
		{
			get
			{
				return this.m_SplitAdornment;
			}
			set
			{
				this.m_SplitAdornment = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0001CF80 File Offset: 0x0001BF80
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x0001CF98 File Offset: 0x0001BF98
		public short Rotation
		{
			get
			{
				return this.m_Rotation;
			}
			set
			{
				this.m_Rotation = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0001CFA4 File Offset: 0x0001BFA4
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x0001CFBC File Offset: 0x0001BFBC
		public bool Visible
		{
			get
			{
				return this.m_Visible;
			}
			set
			{
				this.m_Visible = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0001CFC8 File Offset: 0x0001BFC8
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x0001CFE0 File Offset: 0x0001BFE0
		public string StyleSheetName
		{
			get
			{
				return this.m_StyleSheetName;
			}
			set
			{
				this.m_StyleSheetName = value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0001CFEC File Offset: 0x0001BFEC
		internal uint DefaultVector
		{
			set
			{
				PropertyMapItem propertyMapItem;
				propertyMapItem.Key = 1;
				propertyMapItem.KeyValue = ((value & 1U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 2;
				propertyMapItem.KeyValue = ((value & 2U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 3;
				propertyMapItem.KeyValue = ((value & 4U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 4;
				propertyMapItem.KeyValue = ((value & 8U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 5;
				propertyMapItem.KeyValue = ((value & 16U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 6;
				propertyMapItem.KeyValue = ((value & 32U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0001D0FC File Offset: 0x0001C0FC
		public bool IsOverridden(ObjectFormatProperty property)
		{
			for (int i = 0; i < this.m_PropertyMap.Count; i++)
			{
				PropertyMapItem propertyMapItem = (PropertyMapItem)this.m_PropertyMap[i];
				if (propertyMapItem.Key == (int)property)
				{
					return propertyMapItem.KeyValue;
				}
			}
			return false;
		}

		// Token: 0x04000FFA RID: 4090
		private Alignment m_HAlignment = Alignment.DefaultAlign;

		// Token: 0x04000FFB RID: 4091
		private bool m_CanGrow = false;

		// Token: 0x04000FFC RID: 4092
		private bool m_SplitAdornment = false;

		// Token: 0x04000FFD RID: 4093
		private short m_Rotation = 0;

		// Token: 0x04000FFE RID: 4094
		private bool m_Visible = false;

		// Token: 0x04000FFF RID: 4095
		private string m_StyleSheetName = null;

		// Token: 0x04001000 RID: 4096
		private ArrayList m_PropertyMap = new ArrayList();
	}
}
