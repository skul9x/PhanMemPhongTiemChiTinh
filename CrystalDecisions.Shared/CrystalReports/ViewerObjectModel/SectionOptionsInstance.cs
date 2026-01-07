using System;
using System.Collections;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001CB RID: 459
	public class SectionOptionsInstance
	{
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00021640 File Offset: 0x00020640
		// (set) Token: 0x060009C7 RID: 2503 RVA: 0x00021658 File Offset: 0x00020658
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

		// Token: 0x17000293 RID: 659
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00021664 File Offset: 0x00020664
		internal uint DefaultVector
		{
			set
			{
				PropertyMapItem propertyMapItem;
				propertyMapItem.Key = 1;
				propertyMapItem.KeyValue = ((value & 1U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 2;
				propertyMapItem.KeyValue = ((value & 128U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 3;
				propertyMapItem.KeyValue = ((value & 256U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
				propertyMapItem.Key = 4;
				propertyMapItem.KeyValue = ((value & 1024U) != 0U);
				this.m_PropertyMap.Add(propertyMapItem);
			}
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x00021728 File Offset: 0x00020728
		public bool IsOverridden(SectionOptionsProperty property)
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

		// Token: 0x040010BB RID: 4283
		private string m_StyleSheetName = null;

		// Token: 0x040010BC RID: 4284
		private ArrayList m_PropertyMap = new ArrayList();
	}
}
