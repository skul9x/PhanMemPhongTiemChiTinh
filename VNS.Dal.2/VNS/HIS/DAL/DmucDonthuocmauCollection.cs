using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003E RID: 62
	[Serializable]
	public class DmucDonthuocmauCollection : ActiveList<DmucDonthuocmau, DmucDonthuocmauCollection>
	{
		// Token: 0x06000646 RID: 1606 RVA: 0x000163D4 File Offset: 0x000145D4
		public DmucDonthuocmauCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucDonthuocmau dmucDonthuocmau = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucDonthuocmau.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucDonthuocmau, null);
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
						base.Remove(dmucDonthuocmau);
						break;
					}
				}
			}
			return this;
		}
	}
}
