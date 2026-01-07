using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000D RID: 13
	[Serializable]
	public class DmucBenhanCollection : ActiveList<DmucBenhan, DmucBenhanCollection>
	{
		// Token: 0x06000128 RID: 296 RVA: 0x000052C0 File Offset: 0x000034C0
		public DmucBenhanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucBenhan dmucBenhan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucBenhan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucBenhan, null);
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
						base.Remove(dmucBenhan);
						break;
					}
				}
			}
			return this;
		}
	}
}
