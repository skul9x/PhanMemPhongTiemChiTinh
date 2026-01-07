using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000297 RID: 663
	[Serializable]
	public class TTongChiphiCollection : ActiveList<TTongChiphi, TTongChiphiCollection>
	{
		// Token: 0x060051B0 RID: 20912 RVA: 0x00144420 File Offset: 0x00142620
		public TTongChiphiCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TTongChiphi ttongChiphi = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = ttongChiphi.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(ttongChiphi, null);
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
						base.Remove(ttongChiphi);
						break;
					}
				}
			}
			return this;
		}
	}
}
