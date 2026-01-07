using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class DmucChidanKedonthuocCollection : ActiveList<DmucChidanKedonthuoc, DmucChidanKedonthuocCollection>
	{
		// Token: 0x06000282 RID: 642 RVA: 0x00008ED0 File Offset: 0x000070D0
		public DmucChidanKedonthuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucChidanKedonthuoc dmucChidanKedonthuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucChidanKedonthuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucChidanKedonthuoc, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(dmucChidanKedonthuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
