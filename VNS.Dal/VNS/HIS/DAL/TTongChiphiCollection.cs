using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FF RID: 511
	[Serializable]
	public class TTongChiphiCollection : ActiveList<TTongChiphi, TTongChiphiCollection>
	{
		// Token: 0x06003C50 RID: 15440 RVA: 0x000E91C4 File Offset: 0x000E73C4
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
